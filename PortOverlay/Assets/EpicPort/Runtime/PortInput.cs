using System;
using UnityEngine;

namespace EpicPort.Input
{
    // Prototype bridge: both NGUI and gameplay read the same snapshot, once per frame.
    // Native PS4 bindings must be supplied from and checked on the target toolchain.
    public static class PortInput
    {
        [Serializable]
        public sealed class Profile
        {
            public string cursorX = "EpicPort Cursor X";
            public string cursorY = "EpicPort Cursor Y";
            public int confirmButton = 0;
            public int cancelButton = 1;
            public int zoomOutButton = 4;
            public int zoomInButton = 5;
            public float deadZone = .2f;
            public float cursorSpeedAt1080p = 800;
            public bool verifiedOnTarget;
        }

        private static PointerState pointer = new PointerState();
        private static Profile profile;
        private static int frame = -1;
        private static bool focused = true;
        private static bool paused;
        private static bool preview;
        private static bool controller;
        private static bool wasConnected;
        private static bool connected;
        private static bool waitForPadRelease;
        private static int nextConnectionPoll;
        private static bool requestCancel;
        private static bool back;
        private static float zoom;
        private static PortInputDriver driver;
        private static int consumedBackFrame = -1;

        public static bool ConsoleNavigation { get; internal set; }
        internal static void ConsumeBack() { consumedBackFrame = Time.frameCount; back = false; }

        public static bool ControllerActive { get { Sample(); return controller; } }
        public static bool CancelledThisFrame { get { Sample(); return pointer.Cancelled; } }
        public static bool BackPressed { get { Sample(); return back; } }
        public static Vector3 MousePosition { get { Sample(); return new Vector3(pointer.X, pointer.Y, 0); } }
        public static Vector2 MouseScrollDelta { get { Sample(); return new Vector2(0, zoom); } }
        public static bool GetMouseButton(int button) { Sample(); return button == 0 ? pointer.Held : focused && !paused && UnityEngine.Input.GetMouseButton(button); }
        public static bool GetMouseButtonDown(int button) { Sample(); return button == 0 ? pointer.Down : focused && !paused && UnityEngine.Input.GetMouseButtonDown(button); }
        public static bool GetMouseButtonUp(int button) { Sample(); return button == 0 ? pointer.Up : focused && !paused && UnityEngine.Input.GetMouseButtonUp(button); }
        public static float GetAxis(string axis) { return axis == "Mouse ScrollWheel" ? MouseScrollDelta.y : UnityEngine.Input.GetAxis(axis); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            pointer = new PointerState();
            profile = null;
            frame = -1;
            focused = true;
            paused = preview = controller = wasConnected = connected = requestCancel = back = false;
            waitForPadRelease = false;
            zoom = 0;
            nextConnectionPoll = 0;
            driver = null;
            consumedBackFrame = -1;
            ConsoleNavigation = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (driver != null) return;
#if UNITY_PS4
            TextAsset config = Resources.Load<TextAsset>("EpicPort/ps4-input");
            if (config == null) throw new InvalidOperationException("PS4 input profile missing. Validate target bindings before building the console player.");
            profile = JsonUtility.FromJson<Profile>(config.text);
            if (!profile.verifiedOnTarget) throw new InvalidOperationException("PS4 input bindings have not been verified on target hardware.");
#else
            profile = new Profile();
#endif
            var go = new GameObject("EpicPortInput");
            UnityEngine.Object.DontDestroyOnLoad(go);
            driver = go.AddComponent<PortInputDriver>();
        }

        internal static void SetFocus(bool value) { focused = value; requestCancel |= !value; frame = -1; }
        internal static void SetPause(bool value) { paused = value; requestCancel |= value; frame = -1; }
        private static KeyCode Button(int index) { return (KeyCode)((int)KeyCode.Joystick1Button0 + index); }
        private static bool ValidButton(int index) { return index >= 0 && index < 20; }
        private static bool Held(int index) { return connected && ValidButton(index) && UnityEngine.Input.GetKey(Button(index)); }
        private static bool Pressed(int index) { return connected && ValidButton(index) && UnityEngine.Input.GetKeyDown(Button(index)); }

        internal static void Sample()
        {
            if (frame == Time.frameCount) return;
            if (profile == null) profile = new Profile();
            frame = Time.frameCount;
#if UNITY_EDITOR || UNITY_STANDALONE
            if (UnityEngine.Input.GetKeyDown(KeyCode.F8))
            {
                preview = !preview;
                requestCancel = true;
                controller = preview;
            }
#endif
            if (controller || pointer.Held || frame >= nextConnectionPoll)
            {
                string[] names = UnityEngine.Input.GetJoystickNames();
                connected = names.Length > 0 && !string.IsNullOrEmpty(names[0]);
                nextConnectionPoll = frame + 15;
            }
            bool lostController = wasConnected && !connected && controller;
            if (connected && !wasConnected) waitForPadRelease = true;
            wasConnected = connected;
            if (lostController) { requestCancel = true; controller = preview; }
            // Console navigation uses the left stick; free mode uses the right stick for the cursor.
            string cursorAxisX = ConsoleNavigation ? profile.cursorX : "EpicPort Free Cursor X";
            string cursorAxisY = ConsoleNavigation ? profile.cursorY : "EpicPort Free Cursor Y";
            float x = connected ? UnityEngine.Input.GetAxisRaw(cursorAxisX) : 0;
            float y = connected ? UnityEngine.Input.GetAxisRaw(cursorAxisY) : 0;
            if (preview)
            {
                x += (UnityEngine.Input.GetKey(KeyCode.L) ? 1 : 0) - (UnityEngine.Input.GetKey(KeyCode.J) ? 1 : 0);
                y += (UnityEngine.Input.GetKey(KeyCode.I) ? 1 : 0) - (UnityEngine.Input.GetKey(KeyCode.K) ? 1 : 0);
            }
            bool hardwareConfirm = Held(profile.confirmButton);
            if (!hardwareConfirm) waitForPadRelease = false;
            bool padConfirm = hardwareConfirm && !waitForPadRelease || preview && UnityEngine.Input.GetKey(KeyCode.Return);
            bool padCancel = Pressed(profile.cancelButton) || UnityEngine.Input.GetKeyDown(KeyCode.Escape);
            bool padActivity = x * x + y * y > profile.deadZone * profile.deadZone || padConfirm || Pressed(profile.cancelButton);
            bool mouseDown = UnityEngine.Input.GetMouseButtonDown(0);
            if (!controller && padActivity && !pointer.Held) controller = true;
            if (controller && !preview && mouseDown && !pointer.Held) controller = false;
            bool hadPress = pointer.Held;
            bool available = focused && !paused;
            bool cancel = requestCancel || padCancel && hadPress;
            requestCancel = false;
            back = available && padCancel && !hadPress && !cancel && consumedBackFrame != frame;
            Vector3 mouse = UnityEngine.Input.mousePosition;
            bool confirm = UnityEngine.Input.GetMouseButton(0) || controller && padConfirm;
            pointer.Step(Screen.width, Screen.height, mouse.x, mouse.y, controller, x, y,
                profile.deadZone, profile.cursorSpeedAt1080p * Screen.height / 1080f,
                Time.unscaledDeltaTime, confirm, available, cancel);
            zoom = available && !cancel ? UnityEngine.Input.mouseScrollDelta.y : 0;
            if (available && controller && !cancel)
            {
                zoom += ((Held(profile.zoomInButton) || preview && UnityEngine.Input.GetKey(KeyCode.O) ? 1 : 0)
                    - (Held(profile.zoomOutButton) || preview && UnityEngine.Input.GetKey(KeyCode.U) ? 1 : 0)) * Time.unscaledDeltaTime * 5;
            }
        }
    }
}
