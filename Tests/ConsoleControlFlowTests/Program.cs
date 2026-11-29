using EpicPort.Input;
using UnityEngine;
using Object = UnityEngine.Object;

int failures=0;
void Check(string name,Action test){try{Object.Objects.Clear();Input.Reset();PortInput.Consumed=false;DIContainerInfrastructure.Core=new();test();Console.WriteLine("PASS "+name);}catch(Exception e){failures++;Console.WriteLine("FAIL "+name+": "+e.Message);}}
void Expect(bool value){if(!value)throw new Exception("Unexpected control routing");}
UIInputTrigger Button(Transform parent=null){var b=new UIInputTrigger();b.transform.parent=parent;var c=new Collider{gameObject=b.gameObject};b.gameObject.Components.Add(c);Object.Objects.Add(b);Object.Objects.Add(c);return b;}
Check("comic exit popup receives X instead of advancing the comic",()=>{
    var comic=new ComicCutsceneStateMgr();Object.Objects.Add(comic);
    var popup=new ConfirmationPopupController{m_IsShowing=true};DIContainerInfrastructure.Core.m_ConfirmationPopup=popup;
    var abort=Button(popup.transform);popup.m_AbortButton=abort;
    var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();Input.Next();driver.Tick();
    Expect(comic.Advances==0&&abort.Clicks==1);
});
Check("video exit popup cannot be skipped behind its buttons",()=>{
    var video=new VideoCutsceneStateMgr();Object.Objects.Add(video);
    var popup=new ConfirmationPopupController{m_IsShowing=true};DIContainerInfrastructure.Core.m_ConfirmationPopup=popup;
    var abort=Button(popup.transform);popup.m_AbortButton=abort;
    var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();Input.Next();driver.Tick();
    Expect(video.Skips==0&&abort.Clicks==1);
});
Check("a confirm pulse cannot leave a menu button held after focus loss",()=>{
    var button=Button();var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();driver.SetAvailable(false);
    Expect(!button.Held);
});
Check("cancel takes priority over a simultaneous menu confirm",()=>{
    var button=Button();var driver=new ConsoleControls();Input.Next(KeyCode.Return,KeyCode.Escape);driver.Tick();Input.Next();driver.Tick();
    Expect(button.Clicks==0);
});
Check("a confirmation defaults to cancel and excludes controls behind it",()=>{
    var popup=new ConfirmationPopupController{m_IsShowing=true};DIContainerInfrastructure.Core.m_ConfirmationPopup=popup;
    var abort=Button(popup.transform);popup.m_AbortButton=abort;
    var confirm=Button(popup.transform);confirm.GetComponent<Collider>().bounds.center=new(960,540,1);
    var behind=Button();behind.GetComponent<Collider>().bounds.center=new(400,400,1);
    var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();Input.Next();driver.Tick();
    Expect(abort.Clicks==1&&confirm.Clicks==0&&behind.Clicks==0);
});
Check("opening a modal during press prevents a click through to the old control",()=>{
    var button=Button();button.PressAction=down=>{if(down)DIContainerInfrastructure.Core.m_ConfirmationPopup=new(){m_IsShowing=true};};
    var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();Input.Next();driver.Tick();
    Expect(!button.Held&&button.Clicks==0);
});
Check("controller details opens for a focused bird and circle closes only the overlay",()=>{
    var bird=new CharacterControllerBattleGround();var collider=new Collider{gameObject=bird.gameObject};bird.m_BoxCollider=collider;
    bird.gameObject.Components.Add(collider);Object.Objects.Add(bird);Object.Objects.Add(collider);
    var driver=new ConsoleControls();Input.Next();driver.Tick();Input.Next(KeyCode.H);driver.Tick();Expect(bird.InfoShown);
    Input.Next(KeyCode.Escape);driver.Tick();Expect(!bird.InfoShown&&PortInput.Consumed);
});
Check("details blocks combat confirms and closes on focus loss",()=>{
    var bird=new CharacterControllerBattleGround();var collider=new Collider{gameObject=bird.gameObject};bird.m_BoxCollider=collider;
    bird.gameObject.Components.Add(collider);Object.Objects.Add(bird);Object.Objects.Add(collider);
    var driver=new ConsoleControls();Input.Next();driver.Tick();Input.Next(KeyCode.Return);driver.Tick();
    Input.Next(KeyCode.H);driver.Tick();Input.Next(KeyCode.Return);driver.Tick();
    Expect(bird.InfoShown&&bird.Actions==0);driver.SetAvailable(false);Expect(!bird.InfoShown);
});
Check("holding confirm does not repeat a menu activation",()=>{
    var button=Button();var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();Input.Next(KeyCode.Return);driver.Tick();
    Expect(button.Clicks==1&&!button.Held);
});
Check("a control disabled on press is released without a stale click",()=>{
    var button=Button();button.PressAction=down=>{if(down)button.GetComponent<Collider>().enabled=false;};
    var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();
    Expect(!button.Held&&button.Clicks==0);
});
Check("camp bird can be selected and confirmed without a mouse",()=>{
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
Check("stick moves from a camp bird to a prop before X opens it",()=>{
    var bird=new CharacterControllerCamp();var a=new Collider{gameObject=bird.gameObject};a.bounds.center=new(900,540,1);bird.gameObject.Components.Add(bird);bird.gameObject.Components.Add(a);Object.Objects.Add(bird);Object.Objects.Add(a);
    var prop=new CampProp();var b=new Collider{gameObject=prop.gameObject};b.bounds.center=new(1200,540,1);prop.gameObject.Components.Add(prop);prop.gameObject.Components.Add(b);Object.Objects.Add(prop);Object.Objects.Add(b);
    var driver=new ConsoleControls();Input.Next();driver.Tick();Input.Next(KeyCode.RightArrow);driver.Tick();Expect(bird.gameObject.TouchClicks==0&&prop.gameObject.TouchClicks==0);
    Input.Next(KeyCode.Return);driver.Tick();Expect(bird.gameObject.TouchClicks==0&&prop.gameObject.TouchClicks==1);
});
Check("shop focus never selects the world map behind its offer buttons",()=>{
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
Check("shop transition blocks confirm until its animation finishes",()=>{
    var shop=new ShopWindowStateMgr{PortCanNavigate=false};DIContainerInfrastructure.Core.m_ShopWindow=shop;
    var button=Button(shop.transform);var driver=new ConsoleControls();Input.Next(KeyCode.Return);driver.Tick();Expect(button.Clicks==0);
    shop.PortCanNavigate=true;Input.Next();driver.Tick();Input.Next(KeyCode.Return);driver.Tick();Expect(button.Clicks==1);
});
Check("battle outline disappears during action playback and returns only for selection",()=>{
    var bird=new CharacterControllerBattleGround{m_AssetController=new UnityEngine.MonoBehaviour()};var c=new Collider{gameObject=bird.gameObject};bird.m_BoxCollider=c;bird.gameObject.Components.Add(c);Object.Objects.Add(bird);Object.Objects.Add(c);
    var driver=new ConsoleControls();Input.Next();driver.Tick();ConsoleSelectionVisual.Colors.Clear();driver.Draw();Expect(ConsoleSelectionVisual.Colors.Count==1);
    bird.PortCanChooseActions=false;ConsoleSelectionVisual.Colors.Clear();driver.Draw();Expect(ConsoleSelectionVisual.Colors.Count==0);
    bird.PortCanChooseActions=true;driver.Draw();Expect(ConsoleSelectionVisual.Colors.Count==1);
});
Check("controller hints never draw a background box",()=>{
    var button=Button();var driver=new ConsoleControls();Input.Next();driver.Tick();GUI.Boxes=0;driver.Draw();Expect(GUI.Boxes==0);
});
Environment.ExitCode=failures==0?0:1;
