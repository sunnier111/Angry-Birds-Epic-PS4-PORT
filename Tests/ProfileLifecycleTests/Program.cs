using System.Reflection;
using System.Text.Json;
using ABH.Shared.Models;
using Chimera.Library.Components.Interfaces;
using UnityEngine;

string temp = Path.GetFullPath(Path.GetTempPath());
string root = Path.GetFullPath(Path.Combine(temp, "EpicPortProfileTests-" + Guid.NewGuid().ToString("N")));
if (!root.StartsWith(temp.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new Exception("Invalid fixture directory");
Directory.CreateDirectory(root);
var results = new List<object>();
int failures = 0;
IStorageService store = null;
FaultProxy<IStorageService> storageFault = null;
FaultProxy<ISerializer> textFault = null, binaryFault = null;
ProfileStringSerializedImpl<PlayerData> manager = null;
PlayerData player = null;
string file = null;
T Proxy<T>(T target, out FaultProxy<T> fault) where T : class { var value = DispatchProxy.Create<T, FaultProxy<T>>(); fault = (FaultProxy<T>)(object)value; fault.Target = target; return value; }
void Setup()
{
    Application.persistentDataPath = Path.Combine(root, results.Count.ToString());
    PlayerPrefs.DeleteAll(); DebugLog.Errors.Clear();
    DIContainerLogic.Clock = new();
    store = Proxy<IStorageService>(new StorageUnityImpl(), out storageFault);
    DIContainerInfrastructure.Store = store;
    DIContainerInfrastructure.TextSerializer = Proxy<ISerializer>(new StringSerializerProtoBufPrecompiledImpl(), out textFault);
    DIContainerInfrastructure.BinarySerializer = Proxy<ISerializer>(new BinarySerializerProtoBufPrecompiledImpl(), out binaryFault);
    manager = new(); DIContainerInfrastructure.Profile = manager;
    player = new PlayerData { LastSaveTimestamp = DIContainerLogic.Clock.GetCurrentTimestamp() - 2 * 86400, ActivityIndicator = 4, ClientVersion = "old", SkynestAnalyticsSessionId = 1 };
    manager.CurrentProfile = player;
    DIContainerInfrastructure.Core = new();
    DIContainerInfrastructure.RemoteStorageService = new();
    DIContainerInfrastructure.Analytics = new(); DIContainerInfrastructure.Ads = new();
    file = Path.Combine(Application.persistentDataPath, "prefs", "player");
}
void Check(string name, Action test)
{
    string error = null;
    try { Setup(); test(); } catch (Exception ex) { failures++; error = ex.ToString(); }
    results.Add(new { Name = name, Passed = error == null, Error = error });
    Console.WriteLine((error == null ? "PASS " : "FAIL ") + name);
}
void Expect(bool value) { if (!value) throw new Exception("Expected condition was false."); }
void Throws<T>(Action action) where T : Exception { try { action(); } catch (T) { return; } throw new Exception("Expected " + typeof(T).Name); }
PlayerData Read() => new StringSerializerProtoBufPrecompiledImpl().Deserialize<PlayerData>(File.ReadAllText(file));
try
{
    Check("one save persists the new timestamp, activity and version", () =>
    {
        Expect(manager.SaveCurrentProfile()); var saved = Read();
        Expect(saved.LastSaveTimestamp == DIContainerLogic.Clock.GetCurrentTimestamp() && saved.ActivityIndicator == 2 && saved.ClientVersion == "2.0.0-port-lab");
        var next = new ProfileStringSerializedImpl<PlayerData>(); Expect(next.LoadCurrentProfile());
        Expect(next.CurrentProfile.LastSaveTimestamp == player.LastSaveTimestamp && next.CurrentProfile.ActivityIndicator == player.ActivityIndicator);
    });
    Check("rejected save preserves timestamp/activity/version and current profile", () =>
    {
        var previous = new PlayerData(); manager.CurrentProfile = previous;
        uint stamp = player.LastSaveTimestamp;
        storageFault.Intercept = (method, values) => method.Name == "SetString" ? (true, false) : (false, null);
        Expect(!manager.SaveProfile(player));
        Expect(player.LastSaveTimestamp == stamp && player.ActivityIndicator == 4 && player.ClientVersion == "old" && ReferenceEquals(manager.CurrentProfile, previous));
    });
    Check("failed replacement preserves the old file and mutable save metadata", () =>
    {
        Expect(manager.SaveCurrentProfile()); byte[] previous = File.ReadAllBytes(file);
        DIContainerLogic.Clock.Now = DIContainerLogic.Clock.Now.AddDays(2); uint stamp = player.LastSaveTimestamp; int activity = player.ActivityIndicator;
        using (var locked = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read)) Throws<IOException>(() => manager.SaveCurrentProfile());
        Expect(File.ReadAllBytes(file).SequenceEqual(previous) && player.LastSaveTimestamp == stamp && player.ActivityIndicator == activity);
    });
    Check("empty serialization cannot erase an existing profile", () =>
    {
        Expect(manager.SaveCurrentProfile()); string previous = File.ReadAllText(file);
        textFault.Intercept = (method, values) => method.Name == "Serialize" ? (true, "") : (false, null);
        Throws<InvalidOperationException>(() => manager.SaveCurrentProfile()); Expect(File.ReadAllText(file) == previous);
    });
    Check("null profile fails without writing", () => { Expect(!manager.SaveProfile(null)); Expect(!File.Exists(file)); });
    Check("null deserialization is rejected", () =>
    {
        store.SetString("player", "fixture");
        textFault.Intercept = (method, values) => method.Name == "Deserialize" ? (true, null) : (false, null);
        Expect(!manager.LoadCurrentProfile() && manager.CurrentProfile == null);
    });
    Check("malformed profile is preserved for inspection", () =>
    {
        store.SetString("player", "not base64!"); Expect(!manager.LoadCurrentProfile()); Expect(File.ReadAllText(file) == "not base64!");
    });
    Check("null resume profile leaves no cron blocker", () =>
    {
        manager.CurrentProfile = null; Expect(!new AppResumeService().OnAppResumed()); Expect(DIContainerInfrastructure.Core.m_CronJob.Blocks.Count == 0);
    });
    Check("null resume snapshot leaves no cron blocker", () =>
    {
        binaryFault.Intercept = (method, values) => method.Name == "SerializeToBytes" ? (true, null) : (false, null);
        Expect(!new AppResumeService().OnAppResumed()); Expect(DIContainerInfrastructure.Core.m_CronJob.Blocks.Count == 0);
    });
    Check("serialization exception during resume releases all resume state", () =>
    {
        binaryFault.Intercept = (method, values) => method.Name == "SerializeToBytes" ? throw new InvalidDataException("Injected serialization failure") : (false, null);
        Expect(!new AppResumeService().OnAppResumed()); Expect(DIContainerInfrastructure.Core.m_CronJob.Blocks.Count == 0 && DebugLog.Errors.Count > 0);
    });
    Check("resume hashes one actual serialized snapshot", () =>
    {
        int calls = 0; binaryFault.Intercept = (method, values) => { if (method.Name == "SerializeToBytes") calls++; return (false, null); };
        Expect(new AppResumeService().OnAppResumed()); Expect(calls == 1 && DIContainerInfrastructure.Core.m_CronJob.Blocks.Count == 0);
    });
    Check("remote scheduling exception unblocks resume and permits retry", () =>
    {
        var resume = new AppResumeService(); var remote = DIContainerInfrastructure.RemoteStorageService; remote.Throw = true;
        Expect(!resume.OnAppResumed()); Expect(DIContainerInfrastructure.Core.m_CronJob.Blocks.Count == 0);
        remote.Throw = false; Expect(resume.OnAppResumed()); Expect(remote.Calls == 2);
    });
    Check("a pending resume request cannot overlap another request", () =>
    {
        var resume = new AppResumeService(); var remote = DIContainerInfrastructure.RemoteStorageService; remote.Defer = true;
        Expect(resume.OnAppResumed()); DIContainerLogic.Clock.Now = DIContainerLogic.Clock.Now.AddSeconds(30);
        Expect(resume.OnAppResumed()); Expect(remote.Calls == 1 && DIContainerInfrastructure.Core.m_CronJob.Blocks.Contains("app_resume"));
        remote.Complete(); Expect(DIContainerInfrastructure.Core.m_CronJob.Blocks.Count == 0);
        DIContainerLogic.Clock.Now = DIContainerLogic.Clock.Now.AddSeconds(30); Expect(resume.OnAppResumed()); Expect(remote.Calls == 2); remote.Complete();
    });
    Check("pause writes the actual profile before the cron sync", () =>
    {
        new AppResumeService().OnAppPaused(); var cron = DIContainerInfrastructure.Core.m_CronJob;
        Expect(File.Exists(file) && cron.SyncCalls == 1 && cron.LocalValueAtSync == File.ReadAllText(file));
        Expect(Read().LastSaveTimestamp == DIContainerLogic.Clock.GetCurrentTimestamp());
    });
    Check("pause with no profile skips local and remote writes", () =>
    {
        manager.CurrentProfile = null; new AppResumeService().OnAppPaused(); Expect(!File.Exists(file) && DIContainerInfrastructure.Core.m_CronJob.SyncCalls == 0);
    });
    Check("a rejected pause save is reported before any sync", () =>
    {
        storageFault.Intercept = (method, values) => method.Name == "SetString" ? (true, false) : (false, null);
        new AppResumeService().OnAppPaused(); Expect(DIContainerInfrastructure.Core.m_CronJob.SyncCalls == 0 && DebugLog.Errors.Count > 0);
    });
    Check("pause I/O failure is reported and retried after resume", () =>
    {
        Expect(manager.SaveCurrentProfile()); byte[] previous = File.ReadAllBytes(file);
        DIContainerLogic.Clock.Now = DIContainerLogic.Clock.Now.AddDays(2);
        uint stamp = player.LastSaveTimestamp; var resume = new AppResumeService();
        using (var locked = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            resume.OnAppPaused();
            Expect(DIContainerInfrastructure.Core.m_CronJob.SyncCalls == 0 && DebugLog.Errors.Count > 0);
            Expect(player.LastSaveTimestamp == stamp && File.ReadAllBytes(file).SequenceEqual(previous));
            Expect(!resume.OnAppResumed() && DIContainerInfrastructure.Core.m_CronJob.Blocks.Count == 0);
        }
        Expect(resume.OnAppResumed());
        Expect(Read().LastSaveTimestamp == DIContainerLogic.Clock.GetCurrentTimestamp());
    });
}
finally { Directory.Delete(root, true); PlayerPrefs.DeleteAll(); }
if (args.Length > 0) File.WriteAllText(args[0], JsonSerializer.Serialize(new { GeneratedUtc = DateTime.UtcNow, Checks = results.Count, Failures = failures, Boundary = "Actual profile manager, string/binary serializer, original DLL models and file storage; clocks, cron/session/remote scheduling and Unity path/preferences are controlled boundaries; no Unity or console suspend", Results = results }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Profile lifecycle checks: {results.Count}; failures: {failures}");
return failures == 0 ? 0 : 1;
