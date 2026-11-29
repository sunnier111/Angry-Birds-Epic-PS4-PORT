using EpicPort.Input;

int checks = 0;
void Check(bool ok, string name) { if (!ok) throw new Exception(name); checks++; Console.WriteLine("PASS " + name); }
void Step(PointerState p, bool held = false, bool available = true, bool cancel = false, float x = 0, float y = 0, float dt = 1f / 60, bool controller = true)
    => p.Step(1920, 1080, 10, 20, controller, x, y, .2f, 800, dt, held, available, cancel);

var p = new PointerState();
Step(p, held: true);
Check(p.Down && p.Held && !p.Up, "press edge");
Step(p, held: true);
Check(!p.Down && p.Held && !p.Up, "hold does not repeat press");
Step(p);
Check(p.Up && !p.Held && !p.Cancelled, "normal release");
Step(p);
Check(!p.Up && !p.Down, "release lasts one frame");
Step(p, held: true);
Step(p, held: true, available: false);
Check(p.Cancelled && p.Up && !p.Held, "focus loss cancels held press");
Step(p, held: true);
Check(!p.Held && !p.Down, "held confirm cannot click after resume");
Step(p);
Step(p, held: true);
Check(p.Down, "neutral input rearms confirm");
Step(p, held: true, cancel: true);
Check(p.Cancelled && p.Up, "cancel action aborts a drag");
Step(p, held: true, cancel: true);
Check(!p.Up, "repeated cancellation cannot repeat release");
var idle = new PointerState();
Step(idle, x: .1f, y: .1f);
Check(idle.X == 960 && idle.Y == 540, "radial deadzone prevents drift");
var diagonal = new PointerState();
Step(diagonal, x: 1, y: 1);
double distance = Math.Sqrt(Math.Pow(diagonal.X - 960, 2) + Math.Pow(diagonal.Y - 540, 2));
Check(Math.Abs(distance - 800f / 60) < .01, "diagonal does not accelerate cursor");
var a = new PointerState(); var b = new PointerState();
for (int i = 0; i < 30; i++) Step(a, x: 1, dt: 1f / 30);
for (int i = 0; i < 60; i++) Step(b, x: 1, dt: 1f / 60);
Check(Math.Abs(a.X - b.X) < .02, "30 and 60 fps produce equal movement");
for (int i = 0; i < 500; i++) Step(a, x: 1, y: -1);
Check(a.X == 1919 && a.Y == 0, "cursor stays within viewport");
var mouse = new PointerState(); Step(mouse, controller: false);
Check(mouse.X == 10 && mouse.Y == 20, "mouse passthrough");
mouse.Step(0, 0, 0, 0, true, 1, 1, 1, 800, 1, false, true, false);
Check(mouse.X == 0 && mouse.Y == 0, "zero viewport remains finite");
Console.WriteLine($"{checks} checks passed.");
