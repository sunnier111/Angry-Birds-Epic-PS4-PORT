using System.Reflection;
using System.Runtime.ExceptionServices;
using ABH.Shared.Models;
using Chimera.Library.Components.Interfaces;

namespace UnityEngine
{
    public class Object { public static implicit operator bool(Object value) => value != null; }
    public enum RuntimePlatform { WindowsPlayer, IPhonePlayer }
    public static partial class Application { public static RuntimePlatform platform = RuntimePlatform.WindowsPlayer; }
    public static class Mathf { public static int FloorToInt(float value) => (int)Math.Floor(value); public static int Max(int a, int b) => Math.Max(a, b); }
}
public static class DebugLog
{
    public static List<string> Errors = new();
    public static void Log(params object[] value) { }
    public static void Error(params object[] value) => Errors.Add(string.Join(" ", value));
}
// Fault injection only at the existing serializer/storage interfaces; their default targets are the actual game code.
public class FaultProxy<T> : DispatchProxy where T : class
{
    public T Target;
    public Func<MethodInfo, object[], (bool handled, object result)> Intercept;
    protected override object Invoke(MethodInfo method, object[] args)
    {
        if (Intercept != null) { var response = Intercept(method, args); if (response.handled) return response.result; }
        try { return method.Invoke(Target, args); }
        catch (TargetInvocationException ex) { ExceptionDispatchInfo.Capture(ex.InnerException).Throw(); throw; }
    }
}
public class TestClock
{
    public DateTime Now = new(2026, 11, 22, 12, 0, 0, DateTimeKind.Utc);
    public uint GetCurrentTimestamp() => (uint)(Now - DateTime.UnixEpoch).TotalSeconds;
    public DateTime GetDateTimeFromTimestamp(uint stamp) => DateTime.UnixEpoch.AddSeconds(stamp);
    public DateTime GetPresentTime() => Now;
    public TimeSpan TimeSince(DateTime stamp) => Now - stamp;
    public bool IsSameDay(DateTime a, DateTime b) => a.Date == b.Date;
}
namespace Assets.Scripts.Services.Infrastructure.Time
{
    public sealed class TimingServiceSkynestStrictImpl : TestClock { public void OnAppPaused() { } public void OnAppResumed() { } }
}
public sealed class TimingServiceSkynestOnlyImpl : TestClock { public void OnAppPaused() { } public void OnAppResumed() { } }
namespace Rcs { }
public sealed class CronJob : UnityEngine.Object
{
    public HashSet<string> Blocks = new();
    public int SyncCalls;
    public string LocalValueAtSync;
    public void RegisterCronJobBlock(string reason) => Blocks.Add(reason);
    public void DeRegisterCronJobBlockReason(string reason) => Blocks.Remove(reason);
    public void SyncProfile() { SyncCalls++; LocalValueAtSync = DIContainerInfrastructure.GetPlayerPrefsService().GetString("player", ""); }
}
public sealed class CoreStateMgr
{
    public CronJob m_CronJob = new();
    public void ResetProfileAfterMessage(PlayerData profile) { }
}
public sealed class SessionService { public int Calls; public void StartSession() => Calls++; }
public sealed class BeaconConnectionMgr { public bool IsInitialized; }
public sealed class ContentLoader { public static ContentLoader Instance = new(); public BeaconConnectionMgr m_BeaconConnectionMgr; }
public sealed class TestRemoteStorage : IRemoteStorageService
{
    public bool Defer, Throw;
    public int Calls;
    public Action Pending;
    public void SyncProfileAndResolveConflict(PlayerData data, Func<PlayerData, PlayerData, PlayerData> resolver, Action complete, bool force = false)
    {
        Calls++;
        if (Throw) throw new IOException("Injected remote scheduling failure");
        if (Defer) Pending = complete; else complete?.Invoke();
    }
    public void Complete() { var callback = Pending; Pending = null; callback?.Invoke(); }
    public void EnableProfileSync(string reason) { }
    public void DisableProfileSync(string reason, bool publicProfileAlso) { }
    public void SyncProfile(PlayerData data, Action<bool> callback = null, bool force = false) => callback?.Invoke(true);
    public void SyncProfileAndGetConflictedProfile(PlayerData data, Action<bool, PlayerData> callback = null) => callback?.Invoke(true, null);
    public void PushProfile(PlayerData data) { }
    public void GetPrivateProfile(Action<PlayerData> callback, Action<string> error) { }
    public void GetPublicPlayerDatas(string[] ids, Action<Dictionary<string, PublicPlayerData>> callback, Action<string> error) { }
    public void PushPublicProfile(PublicPlayerData data) { }
    public void RefreshPublicPlayerDataFromFriends(IEnumerable<string> ids) { }
}
public static class DIContainerLogic
{
    public static TestClock Clock = new();
    public static TestClock GetDeviceTimingService() => Clock;
    public static TestClock GetTimingService() => Clock;
    public static TestClock GetServerOnlyTimingService() => Clock;
}
public static class DIContainerConfig
{
    public sealed class Constants { public string ProfileKey = "player"; }
    public static Constants GetConstants() => new();
}
public static class DIContainerInfrastructure
{
    public static ISerializer TextSerializer, BinarySerializer;
    public static IStorageService Store;
    public static ProfileStringSerializedImpl<PlayerData> Profile;
    public static CoreStateMgr Core;
    public static TestRemoteStorage RemoteStorageService;
    public static SessionService Analytics = new(), Ads = new();
    public static ISerializer GetStringSerializer() => TextSerializer;
    public static ISerializer GetBinarySerializer() => BinarySerializer;
    public static IStorageService GetPlayerPrefsService() => Store;
    public static ProfileStringSerializedImpl<PlayerData> GetProfileMgr() => Profile;
    public static CoreStateMgr GetCoreStateMgr() => Core;
    public sealed class Version { public string StoreVersion => "2.0.0-port-lab"; }
    public static Version GetVersionService() => new();
    public static SessionService GetAnalyticsSystem() => Analytics;
    public static SessionService AdService => Ads;
}
