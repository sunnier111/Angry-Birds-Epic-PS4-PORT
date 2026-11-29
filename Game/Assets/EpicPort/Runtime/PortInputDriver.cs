using UnityEngine;

namespace EpicPort.Input
{
    [DefaultExecutionOrder(-10000)]
    public sealed class PortInputDriver : MonoBehaviour
    {
        private ConsoleControls console;
        private void Awake()
        {
            Debug.developerConsoleVisible = false;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-epic-console") >= 0)
            {
                console = gameObject.AddComponent<ConsoleControls>();
                PortInput.ConsoleNavigation = true;
                Cursor.visible = false;
                Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            }
#if UNITY_PS4
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = 60;
#endif
        }
        private bool focused = true, paused;
        private void Update()
        {
            Debug.developerConsoleVisible = false;
            if (console != null)
            {
                Cursor.visible = false;
                console.Tick();
            }
            PortInput.Sample();
        }
        private void OnApplicationFocus(bool value) { focused = value; if (console != null) console.SetAvailable(focused && !paused); PortInput.SetFocus(value); }
        private void OnApplicationPause(bool value) { paused = value; if (console != null) console.SetAvailable(focused && !paused); PortInput.SetPause(value); }
        private void OnGUI() { if (console != null) console.Draw(); }
    }
}
