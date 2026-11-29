from pathlib import Path
p=Path('Tests/ConsoleControlFlowTests/HostBoundary.cs');s=p.read_text();s=s.replace('public ConfirmationPopupController m_ConfirmationPopup;', 'public ConfirmationPopupController m_ConfirmationPopup;public ShopWindowStateMgr m_ShopWindow;')
s+='\npublic class ShopWindowStateMgr : UnityEngine.MonoBehaviour {}\n'
s=s.replace('public void DrawOutline(UnityEngine.Transform t,UnityEngine.Camera c,UnityEngine.Color color,bool widgets=false){}','public static List<UnityEngine.Color> Colors=new(); public void DrawOutline(UnityEngine.Transform t,UnityEngine.Camera c,UnityEngine.Color color,bool widgets=false){Colors.Add(color);}')
p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlFlowTests/Program.cs');s=p.read_text();s=s.replace('Environment.ExitCode=failures==0?0:1;', '''Check("shop focus never selects the world map behind its offer buttons",()=>{
    var shop=new ShopWindowStateMgr();DIContainerInfrastructure.Core.m_ShopWindow=shop;
    var offer=Button(shop.transform);offer.GetComponent<Collider>().bounds.center=new(900,540,1);
    var level=new HotSpotWorldMapViewBase();var c=new Collider{gameObject=level.gameObject};c.bounds.center=new(2400,540,1);level.gameObject.Components.Add(c);Object.Objects.Add(level);Object.Objects.Add(c);
    DIContainerInfrastructure.CurrentDragController=new(){PortCanNavigate=true};
    var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();
    Expect(offer.Clicks==1&&level.gameObject.TouchClicks==0);DIContainerInfrastructure.CurrentDragController=null;
});
Check("confirming a bird immediately changes its outline even before choosing a target",()=>{
    var bird=new CharacterControllerBattleGround{m_AssetController=new UnityEngine.MonoBehaviour()};var c=new Collider{gameObject=bird.gameObject};bird.m_BoxCollider=c;
    bird.gameObject.Components.Add(c);Object.Objects.Add(bird);Object.Objects.Add(c);
    ConsoleSelectionVisual.Colors.Clear();var driver=new ConsoleControls();Input.Next();driver.Tick();driver.Draw();var before=ConsoleSelectionVisual.Colors.Last();
    Input.Next(KeyCode.Return);driver.Tick();driver.Draw();var after=ConsoleSelectionVisual.Colors.Last();
    Expect(before.r!=after.r||before.g!=after.g||before.b!=after.b);
});
Environment.ExitCode=failures==0?0:1;''');p.write_text(s,encoding='utf-8')
