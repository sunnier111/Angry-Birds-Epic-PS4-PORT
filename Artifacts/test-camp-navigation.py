from pathlib import Path
p=Path('Tests/ConsoleControlFlowTests/HostBoundary.cs');s=p.read_text();s=s.replace('public void SendMessage(string name, SendMessageOptions options) { }','public int TouchClicks; public void SendMessage(string name, SendMessageOptions options) { if(name=="OnTouchClicked") TouchClicks++; }')
s=s.replace('public class GUISkin {public GUIStyle box;}', 'public class GUISkin {public GUIStyle box,label;}')
s=s.replace('public static Color color;', 'public static void Label(Rect r,string s,GUIStyle t){} public static Color color;')
s+='''
public class CharacterControllerCamp : UnityEngine.MonoBehaviour {public Model GetModel()=>new();}
public class CampProp : UnityEngine.MonoBehaviour {public bool PortCanSelect=true;}
namespace EpicPort.Input {public class ConsoleSelectionVisual {public void Select(UnityEngine.Transform t){} public void Clear(){} public void Dispose(){} public void DrawOutline(UnityEngine.Transform t,UnityEngine.Camera c,UnityEngine.Color color){}}}
'''
p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlFlowTests/Program.cs');s=p.read_text();s=s.replace('Environment.ExitCode=failures==0?0:1;', '''Check("camp bird can be selected and confirmed without a mouse",()=>{
    var bird=new CharacterControllerCamp();var c=new Collider{gameObject=bird.gameObject};bird.gameObject.Components.Add(bird);bird.gameObject.Components.Add(c);Object.Objects.Add(bird);Object.Objects.Add(c);
    var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();Expect(bird.gameObject.TouchClicks==1);
});
Check("camp prop can be confirmed but disabled props cannot",()=>{
    var prop=new CampProp();var c=new Collider{gameObject=prop.gameObject};prop.gameObject.Components.Add(prop);prop.gameObject.Components.Add(c);Object.Objects.Add(prop);Object.Objects.Add(c);
    var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();Expect(prop.gameObject.TouchClicks==1);
    prop.PortCanSelect=false;Input.Next();driver.Tick();Input.Next(KeyCode.Return);driver.Tick();Expect(prop.gameObject.TouchClicks==1);
});
Check("confirmation excludes camp objects behind it",()=>{
    var prop=new CampProp();var c=new Collider{gameObject=prop.gameObject};prop.gameObject.Components.Add(prop);prop.gameObject.Components.Add(c);Object.Objects.Add(prop);Object.Objects.Add(c);
    var popup=new ConfirmationPopupController{m_IsShowing=true};DIContainerInfrastructure.Core.m_ConfirmationPopup=popup;
    var abort=Button(popup.transform);popup.m_AbortButton=abort;abort.GetComponent<Collider>().bounds.center=new(300,300,1);
    var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();Expect(prop.gameObject.TouchClicks==0&&abort.Clicks==1);
});
Environment.ExitCode=failures==0?0:1;''')
p.write_text(s,encoding='utf-8')
