namespace UnityEngine
{
    // Deterministic Unity boundary for the actual PortInput facade; no engine or hardware is simulated beyond these values.
    public enum KeyCode { Return = 13, Escape = 27, I = 105, J = 106, K = 107, L = 108, O = 111, U = 117, F8 = 289, Joystick1Button0 = 350 }
    public struct Vector2 { public float x, y; public Vector2(float x, float y) { this.x = x; this.y = y; } }
    public struct Vector3 { public float x, y, z; public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; } }
    public static class Screen { public static int width = 1920, height = 1080; }
    public static class Time { public static int frameCount; public static float unscaledDeltaTime = 1f / 60; }
    public enum RuntimeInitializeLoadType { SubsystemRegistration, BeforeSceneLoad }
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class RuntimeInitializeOnLoadMethodAttribute : Attribute { public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType type) { } }
    public class Object { public static void DontDestroyOnLoad(Object value) { } }
    public sealed class GameObject : Object
    {
        public GameObject(string name) { }
        public T AddComponent<T>() where T : new() => new T();
    }
    public static class Input
    {
        private static HashSet<KeyCode> previous = new();
        private static HashSet<KeyCode> current = new();
        public static string[] Names = { "Test controller" };
        public static float AxisX, AxisY;
        public static Vector3 mousePosition = new(10, 20, 0);
        public static Vector2 mouseScrollDelta;
        public static bool MouseHeld;
        private static bool previousMouse;
        public static void Next(params KeyCode[] keys)
        {
            previous = current;
            current = keys.ToHashSet();
            previousMouse = MouseHeld;
            Time.frameCount++;
        }
        public static string[] GetJoystickNames() => Names;
        public static bool GetKey(KeyCode key) => current.Contains(key);
        public static bool GetKeyDown(KeyCode key) => current.Contains(key) && !previous.Contains(key);
        public static bool GetMouseButton(int button) => button == 0 && MouseHeld;
        public static bool GetMouseButtonDown(int button) => GetMouseButton(button) && !previousMouse;
        public static bool GetMouseButtonUp(int button) => button == 0 && !MouseHeld && previousMouse;
        public static float GetAxisRaw(string name) => name.EndsWith(" X") ? AxisX : AxisY;
        public static float GetAxis(string name) => GetAxisRaw(name);
    }
}

namespace EpicPort.Input { public sealed class PortInputDriver { } }
