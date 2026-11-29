namespace UnityEngine {
    public class Texture2D { }
    public class GameObject { public bool activeSelf=true; public Transform transform=new(); }
    public class Transform { public Transform parent=>this; public T[] GetComponentsInChildren<T>(bool inactive)=>Array.Empty<T>(); }
    public class UISprite { public string spriteName; }
    public struct Color { public static Color white=>new(); }
    public struct Rect { public float x,y,width,height; public Rect(float x,float y,float w,float h){this.x=x;this.y=y;width=w;height=h;} }
    public static class Screen { public static int width=1920,height=1080; }
    public enum ScaleMode { ScaleAndCrop }
    public enum EventType { Repaint,Layout }
    public class Event { public static Event current=new(); public EventType type=EventType.Repaint; }
    public static class Resources { public static T Load<T>(string path) where T:new()=>new(); }
    public static class GUI {
        public static int depth,BackgroundDraws; public static Color color;
        public static void DrawTexture(Rect r,Texture2D t,ScaleMode s){BackgroundDraws++;}
        public static void BeginGroup(Rect r){} public static void EndGroup(){}
    }
}
public class ContentLoader { public static ContentLoader Instance; public UnityEngine.GameObject m_contentLoaderUI=new(); }
public static class ClientInfo { public static Dictionary<string,float> LoadingTracking=new(); }
public class SceneLoadingMgr { public float PortStartupSceneProgress; }
public class Core { public bool m_isInitialized; public SceneLoadingMgr SceneLoadingMgr=new(); }
public static class DIContainerInfrastructure { public static Core Core; public static Core GetCoreStateMgr()=>Core; }
namespace EpicPort.Input { public class NativeLoadingSprite { public NativeLoadingSprite(UnityEngine.UISprite s){} public void Draw(UnityEngine.Rect r){} } }
