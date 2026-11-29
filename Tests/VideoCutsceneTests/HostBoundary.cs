using System.Collections;

// Actual cutscene source; Unity scheduling, video, UI and service access are controlled boundaries.
namespace UnityEngine {
    public class Object { public static implicit operator bool(Object o) => o != null; }
    public class SerializeField : Attribute { }
    public class MonoBehaviour : Object {
        public GameObject gameObject = new();
        public Transform transform = new();
        protected void Invoke(string name, float delay) { }
        protected object StartCoroutine(IEnumerator routine) { while (routine.MoveNext()) { } return null; }
    }
    public class GameObject : Object {
        public static object LastAdded;
        public static GameObject Find(string name) => new();
        public void SetActive(bool active) { }
        public T AddComponent<T>() where T : new() { var value = new T(); LastAdded = value; return value; }
    }
    public class BoxCollider : Object { public bool enabled; }
    public class Transform { public Transform parent => this; public GameObject gameObject = new(); public Transform Find(string name) => this; }
    public class AnimationClip { public string name = "Comic_01_A"; public float length = 1; }
    public class AnimationState { public float length = 1; }
    public class Animation : Object {
        public GameObject gameObject = new(); public AnimationClip clip = new(); public bool isPlaying;
        public string LastPlayed; public HashSet<string> Clips = new() { "Comic_01_A", "Comic_01_B" };
        public AnimationState this[string name] => new();
        public void Play() { isPlaying = true; LastPlayed = clip.name; }
        public void Play(string name) { isPlaying = true; LastPlayed = name; }
        public AnimationClip GetClip(string name) => Clips.Contains(name) ? new AnimationClip { name=name } : null;
    }
    public class WaitForSeconds { public WaitForSeconds(float seconds) { } }
    public class WaitForEndOfFrame { }
    public class WaitUntil { public readonly Func<bool> Predicate; public WaitUntil(Func<bool> predicate) { Predicate = predicate; } }
    public static class Application { public static void Quit() { } }
}
namespace UnityEngine.Video {
    public enum VideoRenderMode { CameraNearPlane }
    public enum VideoAspectRatio { FitInside }
    public class VideoPlayer {
        public VideoRenderMode renderMode; public VideoAspectRatio aspectRatio; public string url;
        public event Action<VideoPlayer> loopPointReached; public void Play() { }
        public event Action<VideoPlayer, string> errorReceived;
        public bool Stopped;
        public void Stop() { Stopped = true; }
        public void Fail(string message) { errorReceived?.Invoke(this, message); }
        public void Complete() { loopPointReached?.Invoke(this); }
    }
}
namespace Prime31 { public static class EtceteraAndroidManager { public static event Action<string> alertButtonClickedEvent; } }
namespace ABH.Shared.BalancingData { public class Placeholder { } }
namespace ABH.Shared.Models { public class Placeholder { } }
namespace ABH.GameDatas {
    public interface IInventoryItemGameData { ItemBoundary ItemData { get; } }
    public class ItemBoundary { public bool IsNew = true; }
    public class InventoryItemBoundary : IInventoryItemGameData { public ItemBoundary ItemData { get; } = new(); }
}
public class UIInputTrigger : UnityEngine.Object { public event Action Clicked; }
public class AssetInfo { public string GetFilePathWithPixedFileTripleSlashes() => "file:///intro.mp4"; }
public class BarRegistry { public uint Depth; }
public class ContentLoader : UnityEngine.Object { public static ContentLoader Instance; public void SetDownloadProgress(float f) { } }
public static class DebugLog { public static void Log(string message) { } public static void Error(string message) { } }
public class CoreBoundary {
    public GenericUIBoundary m_GenericUI = new(); public OverlayBoundary m_InfoOverlays = new();
    public LoadingBoundary SceneLoadingMgr = new(); public string m_CurrentPendingStorySequence = "intro";
    public int Transitions;
    public Action CancelPopup;
    public void GotoWorldMap() { Transitions++; }
    public void ShowConfirmationPopup(string text, Action yes, Action no) { CancelPopup = no; }
}
public class GenericUIBoundary { public void RegisterBar(BarRegistry bar, bool b) { } public void DeRegisterBar(uint d) { } }
public class OverlayBoundary { public void HideAllTooltips() { } }
public class LoadingBoundary {
    public List<string> Scenes = new();
    public ScreenBoundary LoadingScreen = new(); public bool IsLoading() => false;
    public void LoadGameScene(string name) { Scenes.Add(name); }
}
public class ScreenBoundary { public float HideLength() => 0; }
public class BackBoundary {
    public void Reset() { } public void RegisterAction(int priority, Action action) { } public void DeRegisterAction(int priority) { }
}
public class TutorialBoundary { public void ShowTutorialGuideIfNecessary(string a, string b) { } }
public class LocaBoundary { public string Tr(string key, string fallback = null) => fallback ?? key; }
public class AssetsBoundary { public AssetInfo GetAssetInfoFor(string key) => new(); }
public class AudioBoundary {
    public IEnumerator FadeOut(float length) { yield break; }
    public void StopSound(string name) { } public void SetVolume(float volume, int channel) { }
}
public class PlayerBoundary { public object InventoryGameData = new(); }
public static class DIContainerInfrastructure {
    public static CoreBoundary Core = new(); public static BackBoundary BackButtonMgr = new();
    public static TutorialBoundary TutorialMgr = new(); public static AudioBoundary AudioManager = new();
    public static CoreBoundary GetCoreStateMgr() => Core;
    public static LocaBoundary GetLocaService() => new(); public static string GetTargetBuildGroup() => "live";
    public static AssetsBoundary GetAssetData() => new(); public static PlayerBoundary GetCurrentPlayer() => new();
}
public class InventoryBoundary {
    public int Calls; public ABH.GameDatas.InventoryItemBoundary Item = new();
    public bool TryGetItemGameData(object inventory, string name, out ABH.GameDatas.IInventoryItemGameData item) {
        _ = name.ToLower(); Calls++; item = Item; return true;
    }
}
public static class DIContainerLogic { public static InventoryBoundary InventoryService = new(); }
