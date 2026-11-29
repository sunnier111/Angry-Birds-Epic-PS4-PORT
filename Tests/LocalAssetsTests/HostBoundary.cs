using System.Collections;
using ABH.Shared.Models;

// The actual provider, cache, filesystem loader and path extensions are linked from Game.
// Only Unity's scheduler/logging and persistence of asset-index metadata are replaced.
namespace UnityEngine
{
    public static class Application { public static string streamingAssetsPath; }
    public class MonoBehaviour
    {
        public void StartCoroutine(IEnumerator work)
        {
            int remaining = 1000;
            while (work.MoveNext()) if (--remaining == 0) throw new Exception("Coroutine did not complete within the fixture budget.");
        }
    }
    public static class Time { public static float realtimeSinceStartup => 1; }
    public static class Mathf { public static int Min(int x, int y) => Math.Min(x, y); }
}
namespace UnityEngine.Networking { }
namespace AOT { }
namespace ABH.GameDatas { }
namespace Interfaces.GameClient { }
namespace Rcs { public static class Assets { public enum ErrorCode { Unknown } } }
public static class DebugLog
{
    public static void Log(params object[] values) { }
    public static void Warn(params object[] values) { }
    public static void Error(params object[] values) { }
}
public sealed class ContentLoader : UnityEngine.MonoBehaviour { public static ContentLoader Instance = new(); }
public static class DIContainerInfrastructure
{
    private static AssetData data;
    private static SkynestMetaDataCache cache;
    public static void Reset()
    {
        data = new AssetData();
        cache = new SkynestMetaDataCache();
        bool initialized = false;
        cache.Init(value => initialized = value);
        if (!initialized) throw new Exception("Fixture metadata failed to initialize.");
    }
    public static AssetData GetAssetData() => data;
    public static SkynestMetaDataCache GetSkynestMetaDataCache() => cache;
    public static UnityEngine.MonoBehaviour GetCoreStateMgr() => ContentLoader.Instance;
}
public static class AssetDataExtensions { public static void Save(this AssetData data) { } }
