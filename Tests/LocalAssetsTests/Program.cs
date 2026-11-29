using System.Security.Cryptography;
using System.Text.Json;
using ABH.Shared.Models;

var root = Path.Combine(Path.GetTempPath(), "EpicPortAssetsTests-" + Guid.NewGuid().ToString("N"));
string local = Path.Combine(root, "local");
Directory.CreateDirectory(local);
UnityEngine.Application.streamingAssetsPath = root;
string asset = Path.Combine(local, "asset.bytes");
File.WriteAllText(Path.Combine(local, "metadata.txt"), "asset.bytes:1\n");
var results = new List<object>();
int failures = 0;
void Check(string name, Action run)
{
    string error = null;
    try
    {
        File.WriteAllText(asset, "synthetic asset");
        DIContainerInfrastructure.Reset();
        run();
    }
    catch (Exception ex) { error = ex.ToString(); failures++; }
    results.Add(new { Name = name, Passed = error == null, Error = error });
    Console.WriteLine((error == null ? "PASS " : "FAIL ") + name);
}
void Expect(bool value) { if (!value) throw new Exception("Expected condition was false."); }
void Load(AssetsServiceLocalImpl service)
{
    int success = 0, error = 0;
    service.Load(new[] { "asset.bytes" }, files => { success++; Expect(File.Exists(files["asset.bytes"])); }, (_, _) => error++, (_, _, _, _) => { });
    Expect(success == 1 && error == 0);
}
try
{
    Check("interface initialization returns the offline provider", () =>
    {
        IAssetsService service = new AssetsServiceLocalImpl();
        Expect(ReferenceEquals(service.Initialize(), service));
    });
    Check("metadata and an asset load through the actual local pipeline", () => Load(new AssetsServiceLocalImpl()));
    Check("missing metadata reports one terminal error with the requested name", () =>
    {
        int success = 0, error = 0;
        new AssetsServiceLocalImpl().Load(new[] { "missing.bytes" }, _ => success++, (files, code) => { error++; Expect(files.SequenceEqual(new[] { "missing.bytes" }) && code == 2); }, (_, _, _, _) => { });
        Expect(success == 0 && error == 1);
    });
    Check("single missing asset returns null rather than throwing or hanging", () =>
    {
        int complete = 0;
        new AssetsServiceLocalImpl().Load("missing.bytes", path => { complete++; Expect(path == null); }, _ => { });
        Expect(complete == 1);
    });
    Check("a vanished cached asset is rejected rather than returned as success", () =>
    {
        var service = new AssetsServiceLocalImpl();
        Load(service);
        File.Delete(asset);
        int success = 0, error = 0;
        service.Load(new[] { "asset.bytes" }, _ => success++, (_, _) => error++, (_, _, _, _) => { });
        Expect(success == 0 && error == 1);
    });
    Check("an already cached batch still completes exactly once", () =>
    {
        var service = new AssetsServiceLocalImpl();
        Load(service);
        int complete = 0;
        service.LoadAllNewAssets(files => { complete++; Expect(files.Count == 0); }, (_, _) => throw new Exception("Unexpected load error"), (_, _, _, _) => { }, null, null, null);
        Expect(complete == 1);
    });
    Check("unchanged offline balancing does not request map restart on repeated entry", () =>
    {
        int restarts = 0;
        var service = new AssetsServiceLocalImpl();
        service.ReloadBalancingIfneeded(() => restarts++);
        service.ReloadBalancingIfneeded(() => restarts++);
        service.ReloadBalancingIfneeded(null);
        Expect(restarts == 0);
    });
    Check("absolute path existence and MD5 match actual file bytes", () =>
    {
        var info = new AssetInfo { FilePath = asset };
        Expect(info.FileExistsCheck());
        Expect(info.GetMD5().SequenceEqual(MD5.HashData(File.ReadAllBytes(asset))));
    });
    Check("file URI with escaped spaces and Unicode maps to the correct local file", () =>
    {
        string path = Path.Combine(local, "space # \u017c.txt");
        File.WriteAllText(path, "fixture");
        var info = new AssetInfo { FilePath = new Uri(path).AbsoluteUri };
        Expect(info.FileExistsCheck());
        Expect(info.GetMD5().SequenceEqual(MD5.HashData(File.ReadAllBytes(path))));
    });
    Check("physical deletion removes only the selected fixture", () =>
    {
        string neighbor = Path.Combine(local, "keep.txt");
        File.WriteAllText(neighbor, "keep");
        var info = new AssetInfo { FilePath = asset };
        Expect(info.DeletePhysical() && !File.Exists(asset));
        Expect(File.ReadAllText(neighbor) == "keep");
    });
}
finally { Directory.Delete(root, true); }
if (args.Length == 1)
    File.WriteAllText(args[0], JsonSerializer.Serialize(new { GeneratedUtc = DateTime.UtcNow, Checks = results.Count, Failures = failures, Boundary = "Actual local asset provider/cache/loader/path code; original model DLLs; .NET 8 temporary files; Unity scheduler and index persistence test doubles", Results = results }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Local asset checks: {results.Count}; failures: {failures}");
return failures == 0 ? 0 : 1;
