using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

if (args.Length != 4)
{
    Console.Error.WriteLine("Usage: SourceCompileAudit <reference-project> <port-project> <Unity-Managed-directory> <report.json>");
    return 2;
}
string unity = Path.GetFullPath(args[2]);
// NGUI uses this older minimum-version symbol to exclude removed Unity APIs.
var platforms = new[] { "UNITY_EDITOR", "UNITY_EDITOR_WIN", "UNITY_STANDALONE", "UNITY_STANDALONE_WIN", "UNITY_2021_3", "UNITY_2021_3_OR_NEWER", "UNITY_5_5_OR_NEWER" };
var parse = new CSharpParseOptions(LanguageVersion.CSharp9, preprocessorSymbols: platforms);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
    .Concat(Directory.GetFiles(Path.Combine(unity, "UnityEngine"), "*.dll"))
    .Concat(Directory.Exists(Path.Combine(unity, "UnityEditor")) ? Directory.GetFiles(Path.Combine(unity, "UnityEditor"), "*.dll") : Array.Empty<string>())
    .Concat(Directory.GetFiles(Path.Combine(Path.GetFullPath(args[0]), "Assets", "Plugins"), "*.dll"))
    .Distinct().Select(path => MetadataReference.CreateFromFile(path)).ToArray();
var baseline = Audit(args[0]);
var port = Audit(args[1]);
var inherited = baseline.Errors.Select(e => e.Key).ToHashSet();
var added = port.Errors.Where(e => !inherited.Contains(e.Key)).ToArray();
var report = new { GeneratedUtc = DateTimeOffset.UtcNow, UnityApiDirectory = unity, PreprocessorSymbols = platforms,
    Limitation = "Diagnostic comparison using installed Unity APIs and .NET 8 reference assemblies. Does not import assets, reproduce Unity assembly boundaries/package resolution, execute gameplay, or compile for PS4. Not a substitute for a build in Unity 2021.3.6f1.",
    Baseline = baseline, Port = port, IntroducedErrors = added };
string output = Path.GetFullPath(args[3]);
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
File.WriteAllText(output, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Reference errors: {baseline.Errors.Length}; port errors: {port.Errors.Length}; introduced: {added.Length}. Not a Unity build.");
foreach (var error in added.Take(15)) Console.WriteLine($"{error.File}:{error.Line}: {error.Id}: {error.Message}");
return added.Length == 0 ? 0 : 1;

AuditResult Audit(string project)
{
    string assets = Path.Combine(Path.GetFullPath(project), "Assets");
    var trees = Directory.GetFiles(assets, "*.cs", SearchOption.AllDirectories)
        .Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), parse, Path.GetRelativePath(assets, path))).ToArray();
    var compilation = CSharpCompilation.Create("EpicAudit", trees, references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));
    var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error)
        .Select(d => new ErrorRow(d.Id, d.Location.SourceTree?.FilePath ?? "", d.Location.GetLineSpan().StartLinePosition.Line + 1, d.GetMessage()))
        .OrderBy(e => e.File).ThenBy(e => e.Line).ThenBy(e => e.Id).ToArray();
    return new AuditResult(trees.Length, errors);
}
record AuditResult(int SourceFiles, ErrorRow[] Errors);
record ErrorRow(string Id, string File, int Line, string Message)
{
    public string Key => $"{Id}|{File}|{Line}|{Message}";
}
