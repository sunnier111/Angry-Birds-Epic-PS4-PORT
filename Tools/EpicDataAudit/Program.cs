using System.Collections;
using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

// Uses the serializer and DTOs from the user's exact game, without copying them
// into this tool or downloading an executable from a third party.
if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: EpicDataAudit <Unity-project> <report.json>");
    return 2;
}
try
{
    string game = Path.GetFullPath(args[0]);
    string plugins = Path.Combine(game, "Assets", "Plugins");
    AssemblyLoadContext.Default.Resolving += (_, name) =>
    {
        string candidate = Path.Combine(plugins, name.Name + ".dll");
        return File.Exists(candidate) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(candidate) : null;
    };
    var assemblies = new[] { "protobuf-net.dll", "ABHSharedClient.dll", "ABH.Chimera.Library.Components.dll", "ABH.Shared.Models.Serialization.dll" }
        .Select(name => AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(plugins, name))).ToArray();
    Type[] types = assemblies.SelectMany(a => a.GetTypes()).ToArray();
    Type serializerType = types.Single(t => t.Name == "ABHModelSerializer");
    object serializer = Activator.CreateInstance(serializerType)!;
    MethodInfo deserialize = serializerType.GetMethod("Deserialize", new[] { typeof(Stream), typeof(object), typeof(Type) })!;
    Type containerType = types.Single(t => t.Name == "SerializedBalancingDataContainer");
    var containers = new List<object>();
    int failures = 0;
    foreach (string file in Directory.GetFiles(Path.Combine(game, "Assets", "StreamingAssets"), "*Serialized*Container*.bytes", SearchOption.AllDirectories).Order())
    {
        byte[] original = File.ReadAllBytes(file);
        bool gzip = original.Length >= 2 && original[0] == 0x1f && original[1] == 0x8b;
        byte[] payload = Unpack(original, gzip);
        using var stream = new MemoryStream(payload, false);
        object decoded = deserialize.Invoke(serializer, new object?[] { stream, null, containerType })!;
        var properties = new List<object>();
        var tables = new List<object>();
        foreach (PropertyInfo property in containerType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            object? value = property.GetValue(decoded);
            properties.Add(new { property.Name, Type = property.PropertyType.FullName, Count = (value as ICollection)?.Count });
            if (value is not IDictionary dict) continue;
            foreach (DictionaryEntry entry in dict)
            {
                if (entry.Value is not byte[] tableBytes) continue;
                string key = entry.Key.ToString()!;
                Type? tableType = types.SingleOrDefault(t => t.FullName == key)
                    ?? types.SingleOrDefault(t => t.Name == key);
                int? count = null;
                string? error = null;
                if (tableType != null)
                {
                    try
                    {
                        Type listType = typeof(List<>).MakeGenericType(tableType);
                        using var tableStream = new MemoryStream(tableBytes, false);
                        count = ((ICollection)deserialize.Invoke(serializer, new object?[] { tableStream, null, listType })!).Count;
                    }
                    catch (Exception ex) { error = ex.GetBaseException().Message; }
                }
                if (tableType == null || error != null) failures++;
                tables.Add(new { Name = key, Bytes = tableBytes.Length, SHA256 = Convert.ToHexString(SHA256.HashData(tableBytes)), Records = count, SchemaResolved = tableType != null, Error = error });
            }
        }
        containers.Add(new { File = Path.GetRelativePath(game, file), CompressedBytes = original.Length, PayloadBytes = payload.Length, GZip = gzip,
            SHA256 = Convert.ToHexString(SHA256.HashData(original)), Properties = properties, Tables = tables });
    }
    var localizations = new List<object>();
    Type locaType = types.Single(t => t.Name == "SerializedLocalizedTexts");
    var locaFiles = Directory.GetFiles(Path.Combine(game, "Assets", "StreamingAssets", "local"), "*.bytes")
        .Concat(Directory.GetFiles(Path.Combine(game, "Assets", "Resources", "Loca"), "*.bytes"));
    foreach (string file in locaFiles.Order())
    {
        string name = Path.GetFileName(file);
        if (name.Contains("Container") || name.Contains("LocaBalancingData") || name.StartsWith("dev_")) continue;
        byte[] original = File.ReadAllBytes(file);
        bool gzip = original.Length >= 2 && original[0] == 0x1f && original[1] == 0x8b;
        try
        {
            using var stream = new MemoryStream(Unpack(original, gzip), false);
            object decoded = deserialize.Invoke(serializer, new object?[] { stream, null, locaType })!;
            var texts = (IDictionary)locaType.GetProperty("Texts")!.GetValue(decoded)!;
            localizations.Add(new { File = Path.GetRelativePath(game, file), Entries = texts.Count, TextsSHA256 = HashTexts(texts), GZip = gzip,
                SHA256 = Convert.ToHexString(SHA256.HashData(original)), Error = (string?)null });
        }
        catch (Exception ex)
        {
            failures++;
            string error = ex.GetBaseException().Message;
            localizations.Add(new { File = Path.GetRelativePath(game, file), Error = error });
            Console.Error.WriteLine($"Localization {name}: {error}");
        }
    }
    var enums = types.Where(t => t.IsEnum && (t.Name.Contains("Skill") || t.Name.Contains("Effect") || t.Name.Contains("Target")))
        .OrderBy(t => t.FullName).Select(t => new { Type = t.FullName, Values = Enum.GetNames(t).Select(n => new { Name = n, Value = Convert.ToInt64(Enum.Parse(t, n)) }) });
    var report = new { GeneratedUtc = DateTimeOffset.UtcNow, Game = game, Serializer = serializerType.FullName,
        SchemaAssemblies = assemblies.Select(a => new { Name = a.GetName().Name, SHA256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))) }), Containers = containers, Localizations = localizations, Enums = enums, Failures = failures };
    string output = Path.GetFullPath(args[1]);
    Directory.CreateDirectory(Path.GetDirectoryName(output)!);
    File.WriteAllText(output, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine($"Decoded {containers.Count} balancing containers and {localizations.Count} localizations using {serializerType.FullName}. Schema failures: {failures}. Report: {output}");
    return containers.Count > 0 && failures == 0 ? 0 : 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex.GetBaseException().ToString());
    return 1;
}

static string HashTexts(IDictionary texts)
{
    using var buffer = new MemoryStream();
    byte[] length = new byte[4];
    foreach (string key in texts.Keys.Cast<string>().OrderBy(key => key, StringComparer.Ordinal))
    {
        foreach (string? value in new[] { key, (string?)texts[key] })
        {
            byte[]? bytes = value == null ? null : Encoding.UTF8.GetBytes(value);
            BinaryPrimitives.WriteInt32LittleEndian(length, bytes?.Length ?? -1);
            buffer.Write(length);
            if (bytes != null) buffer.Write(bytes);
        }
    }
    return Convert.ToHexString(SHA256.HashData(buffer.ToArray()));
}

static byte[] Unpack(byte[] data, bool gzip)
{
    if (!gzip) return data;
    using var source = new MemoryStream(data, false);
    using var compressed = new GZipStream(source, CompressionMode.Decompress);
    using var output = new MemoryStream();
    byte[] buffer = new byte[65536];
    int read;
    while ((read = compressed.Read(buffer)) != 0)
    {
        if (output.Length + read > 64 * 1024 * 1024) throw new InvalidDataException("Decompressed data exceeds 64 MiB.");
        output.Write(buffer, 0, read);
    }
    return output.ToArray();
}
