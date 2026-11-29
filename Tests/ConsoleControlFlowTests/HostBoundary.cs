// Actual ConsoleControls flow; Unity discovery, UI and game services are controlled boundaries.
namespace UnityEngine {
    public class Object {
        public static List<Object> Objects = new();
        public static T FindObjectOfType<T>() where T:Object => Objects.OfType<T>().FirstOrDefault();
        public static T[] FindObjectsOfType<T>() where T:Object => Objects.OfType<T>().ToArray();
    }
    public class GameObject : Object {
        public bool activeInHierarchy = true; public int layer; public string name = "fixture";
        public Transform transform = new(); public List<Object> Components = new();
        public T GetComponent<T>() where T:class => Components.OfType<T>().FirstOrDefault();
        public int TouchClicks; public void SendMessage(string name, SendMessageOptions options) { if(name=="OnTouchClicked") TouchClicks++; }
    }
    public class Transform { public UnityEngine.Vector3 InverseTransformPoint(UnityEngine.Vector3 p)=>p;public Transform parent; public bool IsChildOf(Transform t) => this == t || parent?.IsChildOf(t) == true; }
    public class MonoBehaviour : Object {
        public GameObject gameObject = new(); public Transform transform => gameObject.transform;
        public bool isActiveAndEnabled = true;
        public T GetComponent<T>() where T:class => gameObject.GetComponent<T>();
        public T GetComponentInParent<T>() where T:class => GetComponent<T>();
        public T[] GetComponentsInChildren<T>() where T:class => Object.Objects.OfType<T>().Where(x => x is MonoBehaviour b && b.transform.IsChildOf(transform)).ToArray();
    }
    public class Collider : MonoBehaviour {
        static int next; readonly int id = ++next;
        public bool enabled = true; public Bounds bounds = new(); public string name => gameObject.name;
        public int GetInstanceID() => id;
        public T GetComponentInParent<T>() where T:class => GetComponent<T>();
    }
    public class Camera : MonoBehaviour { public Vector3 WorldToScreenPoint(Vector3 p) => p; }
    public struct Vector2 {
        public float x,y; public Vector2(float x,float y){this.x=x;this.y=y;}
        public static implicit operator Vector2(Vector3 p)=>new(p.x,p.y);
        public static Vector2 Min(Vector2 a,Vector2 b)=>new(Math.Min(a.x,b.x),Math.Min(a.y,b.y));
        public static Vector2 Max(Vector2 a,Vector2 b)=>new(Math.Max(a.x,b.x),Math.Max(a.y,b.y));
    }
    public struct Vector3 {
        public static Vector3 zero=>new();public float x,y,z; public Vector3(float x,float y,float z){this.x=x;this.y=y;this.z=z;}
        public static Vector3 operator +(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);
        public static Vector3 Scale(Vector3 a,Vector3 b)=>new(a.x*b.x,a.y*b.y,a.z*b.z);
    }
    public class Bounds { public Vector3 min=>new(center.x-extents.x,center.y-extents.y,center.z-extents.z);public Vector3 max=>center+extents; public Vector3 center = new(100,100,1), extents = new(10,10,0); }
    public struct Rect {
        public float x,y,width,height; public float xMax=>x+width; public float yMax=>y+height;
        public Rect(float x,float y,float w,float h){this.x=x;this.y=y;width=w;height=h;}
        public static Rect MinMaxRect(float x,float y,float x2,float y2)=>new(x,y,x2-x,y2-y);
    }
    public struct Color {public static Color white=>new(1,1,1,1);public static Color black=>new(0,0,0,1); public float r,g,b,a; public Color(float r,float g,float b,float a){this.r=r;this.g=g;this.b=b;this.a=a;} }
    public enum KeyCode { Return,Tab,Escape,Space,H,RightArrow,LeftArrow,UpArrow,DownArrow }
    public static class Input {
        static HashSet<KeyCode> previous = new(), current = new();
        public static void Reset(){previous.Clear();current.Clear();}
        public static void Next(params KeyCode[] keys){previous=current;current=keys.ToHashSet();Time.unscaledTime+=.2f;}
        public static bool GetKey(KeyCode key)=>current.Contains(key);
        public static bool GetKeyDown(KeyCode key)=>current.Contains(key)&&!previous.Contains(key);
    }
    public static class Time {public static float unscaledTime=1;}
    public static class Screen {public static int width=1920,height=1080;}
    public static class LayerMask {public static int NameToLayer(string name)=>1;}
    public enum SendMessageOptions { DontRequireReceiver }
    public class Font {} public static class Resources {public static T Load<T>(string p) where T:new()=>new();} public class GUIStyleState {public Color textColor;}
    public class GUIStyle {public Font font;public GUIStyleState normal=new();public GUIStyle(GUIStyle s){} public int fontSize; public TextAnchor alignment;}
    public enum TextAnchor {MiddleCenter}
    public class GUISkin {public GUIStyle box,label;}
    public static class GUI {public static void Label(Rect r,string s,GUIStyle t){} public static int Boxes;public static Color color; public static GUISkin skin=new();public static void Box(Rect r,string s,GUIStyle t){Boxes++;}public static void DrawTexture(Rect r,Texture2D t){}}
    public class Texture2D {public static Texture2D whiteTexture=new();}
    public static class Mathf {public static int Max(int a,int b)=>Math.Max(a,b);public static float Max(float a,float b)=>Math.Max(a,b);}
    public static class Debug {public static void Log(string s){}}
}
public class UIRect : UnityEngine.MonoBehaviour {public float finalAlpha=1;}
public static class NGUITools {public static UnityEngine.Camera FindCameraForLayer(int layer)=>new();}
public static class UICamera {
    public struct Hit {public UnityEngine.Collider collider;}
    public static Hit lastHit;
    public static bool Raycast(UnityEngine.Vector3 point){lastHit.collider=UnityEngine.Object.Objects.OfType<UnityEngine.Collider>().FirstOrDefault(c=>c.bounds.center.x==point.x&&c.bounds.center.y==point.y);return lastHit.collider!=null;}
}
public class UIInputTrigger : UnityEngine.MonoBehaviour {
    public int Clicks; public bool Held; public Action<bool> PressAction;
    public bool IsPressAllowed()=>true;
    public void OnPress(bool value){Held=value;PressAction?.Invoke(value);}
    public void OnClick(){Clicks++;}
}
public class ComicCutsceneStateMgr : UnityEngine.MonoBehaviour {public int Advances,Skips;public void PortAdvance(){Advances++;}public void PortSkip(){Skips++;}}
public class VideoCutsceneStateMgr : UnityEngine.MonoBehaviour {public int Skips;public void PortSkip(){Skips++;}}
public class ConfirmationPopupController : UnityEngine.MonoBehaviour {public bool m_IsShowing;public UIInputTrigger m_AbortButton;}
public class Model {public bool IsParticipating=true,IsKnockedOut;public bool IsActive()=>true;}
public class CharacterControllerBattleGround : UnityEngine.MonoBehaviour {
    public UnityEngine.MonoBehaviour m_AssetController;public UnityEngine.Collider m_BoxCollider;public bool PortCanChooseActions=true;public bool PortCanAct=true;public Model GetModel()=>new();
    public bool InfoShown; public bool PortShowInfo(){InfoShown=true;return true;}public void PortHideInfo(){InfoShown=false;}
    public int Actions;public bool PortActOn(CharacterControllerBattleGround t,UnityEngine.Vector2 p){Actions++;return true;}
}
public class HotSpotWorldMapViewBase : UnityEngine.MonoBehaviour {public Model Model=new();}
public class DragController : UnityEngine.MonoBehaviour {public bool PortCanNavigate;public void PortFocusWorldPoint(UnityEngine.Vector3 p){}}
public class RageMeterController : UnityEngine.MonoBehaviour {public bool PortActivateFor(CharacterControllerBattleGround t)=>false;}
public class ScreenElements {public static ScreenElements Instance;public void ToggleSpeedUp(){}}
public class Core {public Loader SceneLoadingMgr=new();public ConfirmationPopupController m_ConfirmationPopup;public ShopWindowStateMgr m_ShopWindow;}
public class Loader {public bool Busy;public bool IsLoading(bool includeStartup=false)=>Busy;}
public class Tutorial {public bool IsCurrentlyLocked;}
public static class DIContainerInfrastructure {
    public static Core Core=new();public static DragController CurrentDragController;public static Tutorial TutorialMgr=new();
    public static Core GetCoreStateMgr()=>Core;
}
namespace EpicPort.Input {public static class PortInput {public static bool Consumed;public static void ConsumeBack(){Consumed=true;}}}

public class CharacterControllerCamp : UnityEngine.MonoBehaviour {public UnityEngine.MonoBehaviour m_AssetController;public Model GetModel()=>new();}
public class CampProp : UnityEngine.MonoBehaviour {public bool PortCanSelect=true;}
namespace EpicPort.Input {public class ConsoleSelectionVisual {public void Select(UnityEngine.Transform t){} public void Clear(){} public void Dispose(){} public static List<UnityEngine.Color> Colors=new(); public void DrawOutline(UnityEngine.Transform t,UnityEngine.Camera c,UnityEngine.Color color,bool widgets=false){Colors.Add(color);}}}

public class ShopWindowStateMgr : UnityEngine.MonoBehaviour {public bool PortCanNavigate=true;}

public class ShopOfferBlindBase : UnityEngine.MonoBehaviour {}
public class UIScrollView : UnityEngine.MonoBehaviour {public UIPanel panel; public UnityEngine.Vector3 currentMomentum;public void DisableSpring(){}public void MoveRelative(UnityEngine.Vector3 v){}}
public class UIPanel : UnityEngine.MonoBehaviour {public UnityEngine.Vector4 finalClipRegion;}
namespace UnityEngine {public struct Vector4 {public float x,y,z,w;}}

namespace EpicPort.Input {public class ConsoleLoadingVisual {public bool DrawStartup()=>false;}}
