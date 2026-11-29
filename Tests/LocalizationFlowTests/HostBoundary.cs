using System.Collections;
using ABH.Shared.Models;
using Chimera.Library.Components.Services;

namespace UnityEngine
{
    public class Object
    {
        public string name;
        public static implicit operator bool(Object value) => value != null;
        public static bool operator !(Object value) => value == null;
    }
    public class MonoBehaviour : Object
    {
        public T GetComponent<T>() where T : class => null;
        public object StartCoroutine(IEnumerator work)
        {
            int steps = 0;
            while (work.MoveNext()) if (++steps > 1000) throw new Exception("Fixture coroutine did not finish.");
            return null;
        }
    }
    public sealed class GameObject : Object
    {
        public T GetComponent<T>() where T : class => null;
    }
    public sealed class WaitForEndOfFrame { }
    public sealed class Font { public int fontSize = 16; public void RequestCharactersInTexture(string text, int size, int style) { } }
    public enum SystemLanguage { English, French, German, Italian, Japanese, Korean, Chinese, ChineseSimplified, ChineseTraditional, Portuguese, Russian, Spanish, Polish }
    public static class Application { public static SystemLanguage systemLanguage; }
    public sealed class TextAsset : Object { public byte[] bytes; }
    public static class Resources
    {
        public static string Root;
        public static Object Load(string path, Type type)
        {
            string file = Directory.EnumerateFiles(Root, "*.bytes", SearchOption.AllDirectories)
                .SingleOrDefault(file => Path.ChangeExtension(Path.GetRelativePath(Root, file), null).Replace('\\', '/').Equals(path, StringComparison.OrdinalIgnoreCase));
            return file == null ? null : new TextAsset { name = Path.GetFileNameWithoutExtension(file), bytes = File.ReadAllBytes(file) };
        }
        public static void UnloadAsset(Object value) { }
    }
    public sealed class WWW : IDisposable
    {
        public bool isDone => true;
        public float progress => 1;
        public byte[] bytes;
        public WWW(string path) { bytes = File.ReadAllBytes(new Uri(path).LocalPath); }
        public void Dispose() { }
    }
    public sealed class AndroidJavaClass : IDisposable
    {
        public AndroidJavaClass(string name) { throw new PlatformNotSupportedException("JNI is unavailable on the desktop/PS4 test boundary."); }
        public T CallStatic<T>(string method, object[] values) => throw new NotSupportedException();
        public void Dispose() { }
    }
    public sealed class AndroidJavaObject : IDisposable
    {
        public T Call<T>(string method, object[] values) => throw new NotSupportedException();
        public void Dispose() { }
    }
}
public class UIFont : UnityEngine.Object
{
    public UIFont replacement;
    public UnityEngine.Font dynamicFont = new();
    public int dynamicFontStyle;
}
public class GenericAssetProvider : UnityEngine.Object
{
    public bool m_Initialized = true;
    public IEnumerator InitializeCoroutine() { yield break; }
    public UnityEngine.Object GetObject(string name) => null;
}
public sealed class ContentLoader : UnityEngine.MonoBehaviour { public static ContentLoader Instance; public bool LoadedFonts; }
public static class DebugLog
{
    public static void Log(params object[] values) { }
    public static void Error(params object[] values) { }
    public static void Warn(params object[] values) { }
}
public static class SkynestAssets { public struct AssetInfo { public string Name, Hash; public uint Size; } }
namespace Rcs { }
public static class DIContainerInfrastructure
{
    public static AssetData Data = new();
    public static AssetData GetAssetData() => Data;
    public static string GetTargetBuildGroup() => "live";
    public static CompressionDotNetZipImpl GetCompressionService() => new();
}
