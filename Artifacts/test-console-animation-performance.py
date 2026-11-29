from pathlib import Path
p=Path('PortOverlay/Assets/EpicPort/Runtime/ConsoleControls.cs');s=p.read_text().replace('target.Character.PortCanAct && target.Character.PortCanChooseActions', 'target.Character.PortCanChooseActions');p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlFlowTests/HostBoundary.cs');s=p.read_text();s=s.replace('public bool PortCanAct=true;', 'public bool PortCanChooseActions=true;public bool PortCanAct=true;');s=s.replace('public bool IsLoading()=>Busy;', 'public bool IsLoading(bool includeStartup=false)=>Busy;');s=s.replace('public class GUIStyle {public GUIStyle(GUIStyle s){}', 'public class Font {} public static class Resources {public static T Load<T>(string p) where T:new()=>new();} public class GUIStyleState {public Color textColor;}\n    public class GUIStyle {public Font font;public GUIStyleState normal=new();public GUIStyle(GUIStyle s){}');s=s.replace('public static Color color;', 'public static int Boxes;public static Color color;');s=s.replace('public static void Box(Rect r,string s,GUIStyle t){}', 'public static void Box(Rect r,string s,GUIStyle t){Boxes++;}');s=s.replace('public struct Color { public float', 'public struct Color {public static Color white=>new(1,1,1,1);public static Color black=>new(0,0,0,1); public float');s+='\nnamespace EpicPort.Input {public class ConsoleLoadingVisual {public void Draw(){}}}\n';p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlFlowTests/Program.cs');s=p.read_text();s=s.replace('Environment.ExitCode=failures==0?0:1;', '''Check("battle outline disappears during action playback and returns only for selection",()=>{
    var bird=new CharacterControllerBattleGround{m_AssetController=new UnityEngine.MonoBehaviour()};var c=new Collider{gameObject=bird.gameObject};bird.m_BoxCollider=c;bird.gameObject.Components.Add(c);Object.Objects.Add(bird);Object.Objects.Add(c);
    var driver=new ConsoleControls();Input.Next();driver.Tick();ConsoleSelectionVisual.Colors.Clear();driver.Draw();Expect(ConsoleSelectionVisual.Colors.Count==1);
    bird.PortCanChooseActions=false;ConsoleSelectionVisual.Colors.Clear();driver.Draw();Expect(ConsoleSelectionVisual.Colors.Count==0);
    bird.PortCanChooseActions=true;driver.Draw();Expect(ConsoleSelectionVisual.Colors.Count==1);
});
Check("controller hints never draw a background box",()=>{
    var button=Button();var driver=new ConsoleControls();Input.Next();driver.Tick();GUI.Boxes=0;driver.Draw();Expect(GUI.Boxes==0);
});
Environment.ExitCode=failures==0?0:1;''');p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlsTests/ConsoleControlsTests.csproj');s=p.read_text();s=s.replace('</ItemGroup>', '<Compile Include="../../PortOverlay/Assets/EpicPort/Runtime/ConsoleOutlineRegion.cs" Link="ConsoleOutlineRegion.cs" />\n  </ItemGroup>');p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlsTests/Program.cs');s=p.read_text();i=s.index('if (args.Length == 1)');s=s[:i]+'''ConsoleOutlineRegion region;
Check(ConsoleOutlineRegion.TryCreate(200,300,400,500,1920,1080,out region),"outline crop contains the selected character with padding");
Check(region.Left==192&&region.Bottom==292&&region.Width==216&&region.Height==216,"crop placement retains the original screen position");
Check(region.TextureWidth*region.TextureHeight < (1920/2)*(1080/2)/20,"character mask uses less than one twentieth of the previous full-screen pixel area");
Check(!ConsoleOutlineRegion.TryCreate(-400,10,-200,100,1920,1080,out region),"fully offscreen selection does not allocate a render surface");
Check(ConsoleOutlineRegion.TryCreate(-10,10,90,110,1920,1080,out region)&&region.Left==0,"partial edge selection clamps to the visible screen");
'''+s[i:];p.write_text(s,encoding='utf-8')
