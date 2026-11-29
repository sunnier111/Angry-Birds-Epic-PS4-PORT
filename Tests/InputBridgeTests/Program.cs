using System.Reflection;
using System.Text.Json;
using EpicPort.Input;
using UnityEngine;

int checks = 0;
void Check(bool value, string name)
{
    checks++;
    if (!value) throw new Exception(name);
    Console.WriteLine("PASS " + name);
}
typeof(PortInput).GetMethod("Reset", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
Input.Next();
Check(!PortInput.GetMouseButton(0), "idle snapshot");
Input.Next(KeyCode.Joystick1Button0);
Check(PortInput.GetMouseButtonDown(0) && PortInput.GetMouseButton(0), "controller press before connection poll deadline");
Check(PortInput.GetMouseButtonDown(0), "multiple readers see the same press snapshot");
Input.Names = new[] { "" };
Input.Next();
Check(PortInput.GetMouseButtonUp(0) && PortInput.CancelledThisFrame && !PortInput.BackPressed,
    "disconnect on the next frame cancels instead of committing the gesture");
Input.Next();
Check(!PortInput.GetMouseButtonUp(0) && !PortInput.CancelledThisFrame, "disconnect cancellation releases exactly once");
Input.Names = new[] { "Test controller" };
for (int i = 0; i < 16; i++) { Input.Next(KeyCode.Joystick1Button0); _ = PortInput.ControllerActive; }
Check(!PortInput.GetMouseButton(0), "reconnection with held confirm cannot click");
Input.Next();
_ = PortInput.ControllerActive;
Input.Next(KeyCode.Joystick1Button0);
Check(PortInput.GetMouseButtonDown(0), "neutral controller rearms after reconnection");
PortInput.SetPause(true);
Check(PortInput.CancelledThisFrame && PortInput.GetMouseButtonUp(0), "pause after sampling cancels an active gesture");
PortInput.SetPause(false);
Input.Next(KeyCode.Joystick1Button0);
Check(!PortInput.GetMouseButton(0), "resume while confirm remains held cannot click");
Input.Next();
_ = PortInput.ControllerActive;
Input.Next(KeyCode.Joystick1Button0);
Check(PortInput.GetMouseButtonDown(0), "neutral controller rearms after resume");
Input.Next(KeyCode.Joystick1Button0, (KeyCode)((int)KeyCode.Joystick1Button0 + 1));
Check(PortInput.CancelledThisFrame && PortInput.GetMouseButtonUp(0) && !PortInput.BackPressed, "cancel aborts drag before navigating back");
Input.Next();
_ = PortInput.ControllerActive;
Input.Next((KeyCode)((int)KeyCode.Joystick1Button0 + 1));
Check(PortInput.BackPressed && !PortInput.GetMouseButtonUp(0), "cancel without a gesture navigates back");
PortInput.ConsumeBack();
Check(!PortInput.BackPressed, "console target cancel consumes an already sampled back press");
Input.Next(); _ = PortInput.ControllerActive;
Input.Next((KeyCode)((int)KeyCode.Joystick1Button0 + 1));
Check(PortInput.BackPressed, "consuming target cancel does not swallow future back presses");
if (args.Length == 1)
    File.WriteAllText(args[0], JsonSerializer.Serialize(new { GeneratedUtc = DateTime.UtcNow, Checks = checks, Failures = 0, Boundary = "Actual PortInput and PointerState with deterministic Unity input/clock test doubles; no controller hardware" }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"{checks} bridge checks passed.");
