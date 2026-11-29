from pathlib import Path
p=Path('Tests/ConsoleControlFlowTests/HostBoundary.cs');s=p.read_text();s=s.replace('public T[] GetComponentsInChildren<T>()', 'public T GetComponentInParent<T>() where T:class => GetComponent<T>();\n        public T[] GetComponentsInChildren<T>()');s=s.replace('public class Bounds { public Vector3 center', 'public class Bounds { public Vector3 min=>new(center.x-extents.x,center.y-extents.y,center.z-extents.z);public Vector3 max=>center+extents; public Vector3 center');s=s.replace('public Transform parent;', 'public UnityEngine.Vector3 InverseTransformPoint(UnityEngine.Vector3 p)=>p;public Transform parent;');s=s.replace('public float x,y,z; public Vector3', 'public static Vector3 zero=>new();public float x,y,z; public Vector3');s=s.replace('public class ShopWindowStateMgr : UnityEngine.MonoBehaviour {}', 'public class ShopWindowStateMgr : UnityEngine.MonoBehaviour {public bool PortCanNavigate=true;}');s+='''
public class ShopOfferBlindBase : UnityEngine.MonoBehaviour {}
public class UIScrollView : UnityEngine.MonoBehaviour {public UIPanel panel; public UnityEngine.Vector3 currentMomentum;public void DisableSpring(){}public void MoveRelative(UnityEngine.Vector3 v){}}
public class UIPanel : UnityEngine.MonoBehaviour {public UnityEngine.Vector4 finalClipRegion;}
namespace UnityEngine {public struct Vector4 {public float x,y,z,w;}}
''';p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlsTests/Program.cs');s=p.read_text();i=s.index('if (args.Length == 1)');s=s[:i]+'''Check(ConsoleFocusState.HorizontalRevealOffset(600,700,-500,500)==-200,"shop reveals an offscreen right offer with horizontal movement only");
Check(ConsoleFocusState.HorizontalRevealOffset(-700,-600,-500,500)==200,"shop reveals an offscreen left offer without moving a visible offer");
Check(ConsoleFocusState.HorizontalRevealOffset(-200,200,-500,500)==0,"visible shop offers do not recenter or jump");
'''+s[i:];p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlFlowTests/Program.cs');s=p.read_text();s=s.replace('Environment.ExitCode=failures==0?0:1;', '''Check("shop transition blocks confirm until its animation finishes",()=>{
    var shop=new ShopWindowStateMgr{PortCanNavigate=false};DIContainerInfrastructure.Core.m_ShopWindow=shop;
    var button=Button(shop.transform);var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();Expect(button.Clicks==0);
    shop.PortCanNavigate=true;Input.Next();driver.Tick();Input.Next(KeyCode.Return);driver.Tick();Expect(button.Clicks==1);
});
Environment.ExitCode=failures==0?0:1;''');p.write_text(s,encoding='utf-8')
