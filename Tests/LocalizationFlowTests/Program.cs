using System.Globalization;
using System.Text.Json;
using ABH.Shared.Models;
using ChBgLib.Text;
using UnityEngine;

string game = Path.GetFullPath(args.Length > 0 ? args[0] : "Game");
Resources.Root = Path.Combine(game, "Assets/Resources");
string local = Path.Combine(game, "Assets/StreamingAssets/local");
var results = new List<object>();
int failures = 0;
var originalCulture = CultureInfo.CurrentUICulture;
void Check(string name, Action test)
{
    string error = null;
    try { test(); } catch (Exception ex) { failures++; error = ex.ToString(); }
    results.Add(new { Name = name, Passed = error == null, Error = error });
    Console.WriteLine((error == null ? "PASS " : "FAIL ") + name);
}
void Expect(bool condition) { if (!condition) throw new Exception("Expected condition was false."); }
ABHLocaService Service(bool live)
{
    var serializer = new BinarySerializerProtoBufPrecompiledImpl();
    return new ABHLocaService(live ? new ProtobufSerializedSkynestLocaLoaderImpl().Init(serializer) : new ProtobufSerializedLocaLoaderImpl().Init(serializer), new LocaHelper());
}
void AssertLanguage(SystemLanguage system, string culture, string key)
{
    Application.systemLanguage = system;
    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
    var service = Service(false);
    service.InitDefaultLoca();
    Expect(service.CurrentLanguageKey == key && service.Initialized && service.LocaConfig.LocaDictionary.Count == 5603);
}
try
{
    foreach (var row in new[] {
        (SystemLanguage.Japanese,"ja-JP","Japanese"), (SystemLanguage.Korean,"ko-KR","Korean"),
        (SystemLanguage.ChineseSimplified,"zh-CN","Chinese__Simplified_"),
        (SystemLanguage.ChineseTraditional,"zh-TW","Chinese__Traditional_"),
        (SystemLanguage.Chinese,"zh-CN","Chinese__Simplified_"),
        (SystemLanguage.Chinese,"zh-TW","Chinese__Traditional_"),
        (SystemLanguage.Chinese,"zh-HK","Chinese__Traditional_"),
        (SystemLanguage.Chinese,"zh-MO","Chinese__Traditional_"),
        (SystemLanguage.Portuguese,"pt-PT","Portuguese__Brazil_"),
        (SystemLanguage.Polish,"pl-PL","English") })
        Check("system locale " + row.Item1 + " / " + row.Item2, () => AssertLanguage(row.Item1, row.Item2, row.Item3));
    DIContainerInfrastructure.Data = new AssetData();
    foreach (string file in Directory.GetFiles(local, "live_*.bytes"))
        DIContainerInfrastructure.Data.Assets[Path.GetFileNameWithoutExtension(file)] = new AssetInfo { Name = Path.GetFileName(file), FilePath = file, ClientVersion = "1.0.0" };
    foreach (string key in new[] { "Chinese__Simplified_", "Chinese__Traditional_", "English", "French", "German", "Italian", "Japanese", "Korean", "Portuguese__Brazil_", "Russian", "Spanish" })
        Check("live selection and actual serializer " + key, () =>
        {
            var service = Service(true);
            service.InitDefaultLoca(new MonoBehaviour(), key);
            Expect(service.CurrentLanguageKey == key && service.Initialized && service.LocaConfig.LocaDictionary.Count == 5662);
            var serializer = new BinarySerializerProtoBufPrecompiledImpl();
            var bytes = DIContainerInfrastructure.GetCompressionService().DecompressIfNecessary(File.ReadAllBytes(Path.Combine(local, "live_" + key + ".bytes")));
            var expected = serializer.Deserialize<SerializedLocalizedTexts>(bytes).Texts;
            Expect(expected.Count == service.LocaConfig.LocaDictionary.Count && expected.All(pair => service.LocaConfig.LocaDictionary.TryGetValue(pair.Key, out string text) && text == pair.Value));
        });
    Check("font replacement references survive multiple language switches", () =>
    {
        var baseFont = new UIFont();
        var japanese = new UIFont { name = "Japanese_Small_lite" };
        var korean = new UIFont { name = "Korean_Small_lite" };
        var initializer = new FontInitializer { m_FontSets = new List<FontSet> {
            new() { m_Language = "Japanese", m_FontPairs = new List<FontPair> { new() { m_Font = baseFont, m_FontReplacement = japanese } } },
            new() { m_Language = "Korean", m_FontPairs = new List<FontPair> { new() { m_Font = baseFont, m_FontReplacement = korean } } } } };
        initializer.ReplaceFontsIfNeeded("English", false);
        initializer.ReplaceFontsIfNeeded("Japanese", false);
        Expect(ReferenceEquals(baseFont.replacement, japanese));
        initializer.ReplaceFontsIfNeeded("Korean", false);
        Expect(ReferenceEquals(baseFont.replacement, korean));
        initializer.ReplaceFontsIfNeeded("English", false);
        Expect(baseFont.replacement == null);
        initializer.ReplaceFontsIfNeeded("Japanese", false);
        Expect(ReferenceEquals(baseFont.replacement, japanese));
        Expect(ReferenceEquals(initializer.m_FontSets[1].m_FontPairs[0].m_FontReplacement, korean));
    });
}
finally { CultureInfo.CurrentUICulture = originalCulture; }
if (args.Length > 1)
    File.WriteAllText(args[1], JsonSerializer.Serialize(new { GeneratedUtc = DateTime.UtcNow, Checks = results.Count, Failures = failures, Boundary = "Actual locale service, loaders, binary serializer, DLL models/compression and font-switch logic; Unity language/Resources/WWW/scheduler/font objects are controlled test doubles, no glyph rendering", Results = results }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Localization flow checks: {results.Count}; failures: {failures}");
return failures == 0 ? 0 : 1;
