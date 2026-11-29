using EpicPort.Input;
using System.Text.Json;

int checks = 0;
void Check(bool condition, string name) { if (!condition) throw new Exception(name); checks++; Console.WriteLine("PASS " + name); }
var state = new ConsoleFocusState();
var targets = new List<ConsoleTarget> {
    new(1, 100, 100, ConsoleTargetKind.Actor), new(2, 100, 300, ConsoleTargetKind.Actor),
    new(3, 700, 100, ConsoleTargetKind.Target), new(4, 700, 300, ConsoleTargetKind.Target),
    new(5, 350, 30, ConsoleTargetKind.Control)
};
state.Refresh(targets);
Check(state.Selected == 1 && state.Actor == 0, "initial focus prefers a playable bird and does not activate it");
state.Move(0, 1, 0);
Check(state.Selected == 2, "stick selects the bird above instead of moving a free cursor");
Check(!state.Move(0, 1, .1f), "held stick has a repeat delay");
Check(state.SelectActor() && state.Actor == 2, "first confirm selects the acting bird");
Check(state.Move(1, 0, .2f) && state.Selected == 4, "target selection follows direction and ignores menu controls");
Check(state.Actor == 2 && !state.SelectActor(), "moving or confirming a target never silently replaces the actor");
Check(state.CancelActor() && state.Actor == 0 && state.Selected == 2, "circle cancels target selection and returns to the bird");
state.Move(0, 0, .3f); state.Move(0, -1, .31f);
Check(state.Selected == 1, "neutral stick rearms a new directional press");
state.SelectActor();
state.Refresh(new[] { targets[2] });
Check(state.Actor == 0 && state.Selected == 3, "a removed or unavailable actor cancels a pending action");
Check(!state.SelectActor(), "an enemy cannot become the acting bird");
state.Refresh(Array.Empty<ConsoleTarget>());
Check(state.Selected == 0 && state.Actor == 0, "loading or empty screens retain no stale selection");
state.Refresh(new[] { new ConsoleTarget(8, 2400, 100, ConsoleTargetKind.Level), new ConsoleTarget(7, 100, 100, ConsoleTargetKind.Level) });
Check(state.Selected == 7 && state.Move(1, 0, 1) && state.Selected == 8, "directional level selection can reach an offscreen unlocked level");
state.Refresh(new[] { new ConsoleTarget(10, 100, 100, ConsoleTargetKind.Control) });
Check(state.Selected == 10 && state.Actor == 0, "a modal replaces world selection without committing a world action");
state.Clear();
Check(state.Selected == 0 && state.Actor == 0, "focus loss clears selection before resume");
state.Refresh(new[] { targets[2] });
state.Refresh(targets);
Check(state.Selected == 1, "a newly ready bird replaces temporary enemy focus after loading");
state.SelectActor();
state.Refresh(new[] { new ConsoleTarget(1, 100, 100, ConsoleTargetKind.Target), targets[1], targets[2] });
Check(state.Actor == 0 && state.Selected == 2, "an actor that lost its turn cannot retain a pending action");
state.Clear();
state.Refresh(new[] { targets[0], targets[2] });
state.Move(1, 0, 2);
state.Refresh(new[] { targets[0], targets[2] });
Check(state.Selected == 3, "explicit enemy focus remains stable for opening its details");
Check(ConsoleFocusState.HorizontalRevealOffset(600,700,-500,500)==-200,"shop reveals an offscreen right offer with horizontal movement only");
Check(ConsoleFocusState.HorizontalRevealOffset(-700,-600,-500,500)==200,"shop reveals an offscreen left offer without moving a visible offer");
Check(ConsoleFocusState.HorizontalRevealOffset(-200,200,-500,500)==0,"visible shop offers do not recenter or jump");
ConsoleOutlineRegion region;
Check(ConsoleOutlineRegion.TryCreate(200,300,400,500,1920,1080,out region),"outline crop contains the selected character with padding");
Check(region.Left==192&&region.Bottom==292&&region.Width==216&&region.Height==216,"crop placement retains the original screen position");
Check(region.TextureWidth*region.TextureHeight < (1920/2)*(1080/2)/20,"character mask uses less than one twentieth of the previous full-screen pixel area");
Check(!ConsoleOutlineRegion.TryCreate(-400,10,-200,100,1920,1080,out region),"fully offscreen selection does not allocate a render surface");
Check(ConsoleOutlineRegion.TryCreate(-10,10,90,110,1920,1080,out region)&&region.Left==0,"partial edge selection clamps to the visible screen");
var startup=new StartupProgressState();var milestones=new Dictionary<string,float>();
startup.Observe(milestones,0,false,true);Check(startup.Value==0&&!startup.Finished,"startup waits at zero when no work has completed");
milestones["06_BalancingLoaded"]=999;startup.Observe(milestones,0,false,true);Check(startup.Value==.25f,"real balancing completion advances the startup bar");
startup.Observe(milestones,0,false,true);Check(startup.Value==.25f,"elapsed time without new work never advances the bar");
milestones["13_LocaInitialized"]=123;startup.Observe(milestones,.5f,false,true);Check(Math.Abs(startup.Value-.775f)<.0001,"completed scene fraction advances the current startup phase");
startup.Observe(milestones,.2f,false,true);Check(Math.Abs(startup.Value-.775f)<.0001,"registering more pending scenes does not move the bar backward");
milestones["15_RootDone"]=0;startup.Observe(milestones,1,true,true);Check(startup.Value==.95f&&!startup.Finished,"bar does not claim full readiness while original startup is still visible");
startup.Observe(milestones,1,true,false);Check(startup.Value==1&&startup.Finished,"completion requires initialized game and original startup dismissal");
startup.Observe(new Dictionary<string,float>(),0,false,true);Check(startup.Value==1&&startup.Finished,"later scene loads cannot restart the edition startup screen");
if (args.Length == 1) File.WriteAllText(args[0], JsonSerializer.Serialize(new { Checks=checks, Failures=0, Boundary="Actual deterministic focus, outline crop and startup progress state; no Unity scene or controller hardware" }, new JsonSerializerOptions { WriteIndented=true }));
