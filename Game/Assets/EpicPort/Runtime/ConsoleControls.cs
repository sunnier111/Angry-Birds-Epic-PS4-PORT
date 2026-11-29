using System.Collections.Generic;
using UnityEngine;

namespace EpicPort.Input
{
    public sealed class ConsoleControls : MonoBehaviour
    {
        private sealed class Target
        {
            public Collider Collider; public Camera Camera; public UIInputTrigger Button;
            public CharacterControllerBattleGround Character; public HotSpotWorldMapViewBase Level;
            public ConsumableBattleButtonController Consumable; public ChestController Chest;
            public MonoBehaviour Camp; public UIScrollView Scroll; public ConsoleTarget Value;
        }
        private readonly ConsoleFocusState focus = new ConsoleFocusState();
        private readonly List<Target> targets = new List<Target>();
        private readonly List<ConsoleTarget> positions = new List<ConsoleTarget>();
        private readonly ConsoleLoadingVisual loadingVisual = new ConsoleLoadingVisual();
        private readonly ConsoleSelectionVisual visual = new ConsoleSelectionVisual();
        private bool available = true, waitForNeutral, wasModal;
        private float refreshAt;
        private ComicCutsceneStateMgr comic; private VideoCutsceneStateMgr video;
        private GUIStyle hintStyle;
        private int loggedFocus;
        private CharacterControllerBattleGround infoCharacter;
        private HotSpotWorldMapViewBase infoLevelTarget;
        private ShopWindowStateMgr lastShop;
        private ConsumableBattleButtonController consumable;
        private bool consumablePending;
        private void OnDestroy() { visual.Dispose(); }
        private void OnDisable() { visual.Clear(); }
        private void HideInfo() { if (infoCharacter != null) infoCharacter.PortHideInfo(); infoCharacter = null; }
        public void SetAvailable(bool value)
        {
            available = value;
            if (!value) { visual.Clear(); HideInfo(); focus.Clear(); consumable = null; consumablePending = false; waitForNeutral = true; }
        }
        private bool Loading()
        {
            var core = DIContainerInfrastructure.GetCoreStateMgr();
            return core == null || core.SceneLoadingMgr == null || core.SceneLoadingMgr.IsLoading(true);
        }
        private ConfirmationPopupController Confirmation()
        {
            var core = DIContainerInfrastructure.GetCoreStateMgr();
            var popup = core == null ? null : core.m_ConfirmationPopup;
            return popup != null && popup.m_IsShowing ? popup : null;
        }
        public void Tick()
        {
            bool confirm = UnityEngine.Input.GetKey(KeyCode.Return);
            if (!available || Loading()) { visual.Clear(); HideInfo(); focus.Clear(); waitForNeutral = true; return; }
            if (consumablePending && consumable == null) { consumablePending = false; focus.Clear(); Refresh(); refreshAt = 0; }
            if (waitForNeutral)
            {
                if (!confirm && !UnityEngine.Input.GetKey(KeyCode.Tab)) waitForNeutral = false;
                return;
            }
            var core = DIContainerInfrastructure.GetCoreStateMgr();
            var shop = core == null ? null : core.m_ShopWindow;
            if (shop != lastShop) { visual.Clear(); HideInfo(); focus.Clear(); refreshAt = 0; lastShop = shop; }
            if (shop != null && !shop.PortCanNavigate) { visual.Clear(); refreshAt = 0; return; }
            bool modal = Confirmation() != null;
            if (modal != wasModal) { visual.Clear(); HideInfo(); focus.Clear(); refreshAt = 0; wasModal = modal; }
            if (Time.unscaledTime >= refreshAt)
            {
                comic = FindObjectOfType<ComicCutsceneStateMgr>(); video = FindObjectOfType<VideoCutsceneStateMgr>();
                if (comic != null || video != null) refreshAt = Time.unscaledTime + .25f;
            }
            bool speed = UnityEngine.Input.GetKeyDown(KeyCode.Tab);
            if (comic != null && !modal)
            {
                visual.Clear(); focus.Clear();
                if (speed) comic.PortSkip(); else if (UnityEngine.Input.GetKeyDown(KeyCode.Return)) comic.PortAdvance();
                return;
            }
            if (video != null && !modal)
            {
                visual.Clear(); focus.Clear();
                if (speed || UnityEngine.Input.GetKeyDown(KeyCode.Return)) video.PortSkip(); return;
            }
            if (speed && !modal && ScreenElements.Instance != null) ScreenElements.Instance.ToggleSpeedUp();
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                if (consumable != null) { consumable = null; consumablePending = false; Debug.Log("[EpicConsole] Elixir cancelled"); }
                else if (infoCharacter != null) { HideInfo(); PortInput.ConsumeBack(); }
                else if (focus.CancelActor()) PortInput.ConsumeBack();
                refreshAt = 0; return;
            }
            if (Time.unscaledTime >= refreshAt || UnityEngine.Input.GetKeyDown(KeyCode.Return) || UnityEngine.Input.GetKeyDown(KeyCode.H))
            {
                Refresh();
                visual.RefreshSelection();
            }
            if (infoLevelTarget != null && !UnityEngine.Input.GetKey(KeyCode.H))
            {
                DIContainerInfrastructure.GetCoreStateMgr().m_InfoOverlays.HideBattleOverlay();
                infoLevelTarget = null;
            }
            if (!modal && UnityEngine.Input.GetKeyDown(KeyCode.H))
            {
                var detail = Find(focus.Selected);
                if (detail != null && detail.Character != null)
                {
                    if (infoCharacter != null) HideInfo();
                    else if (detail.Character.PortShowInfo()) infoCharacter = detail.Character;
                }
                else if (detail != null && detail.Level != null)
                {
                    // Keep the hotspot reference: focus may move to the popup's own
                    // buttons, but the tooltip must stay until L2 is released.
                    infoLevelTarget = detail.Level;
                    infoLevelTarget.gameObject.SendMessage("ShowTooltip", SendMessageOptions.DontRequireReceiver);
                }
                return;
            }
            if (infoLevelTarget != null) return;
            if (infoCharacter != null) return;
            int x = (UnityEngine.Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (UnityEngine.Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
            int y = (UnityEngine.Input.GetKey(KeyCode.UpArrow) ? 1 : 0) - (UnityEngine.Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
            if (focus.Move(x, y, Time.unscaledTime)) CenterSelection();
            if (UnityEngine.Input.GetKeyDown(KeyCode.Return)) Confirm();
            else if (!modal && UnityEngine.Input.GetKeyDown(KeyCode.Space))
            {
                var target = Find(focus.Actor != 0 ? focus.Actor : focus.Selected); var rage = FindObjectOfType<RageMeterController>();
                if (target != null && target.Character != null && rage != null && rage.PortActivateFor(target.Character))
                { Debug.Log("[EpicConsole] Chili action accepted"); focus.CancelActor(); }
            }
            if (loggedFocus != focus.Selected)
            {
                loggedFocus = focus.Selected; var current = Find(loggedFocus);
                if (current != null) Debug.Log("[EpicConsole] Focus: " + current.Value.Kind + " " + current.Collider.name);
            }
            var selected = Find(focus.Selected);
            visual.Select(selected != null && selected.Level != null ? selected.Level.transform : null);
        }
        private void Refresh()
        {
            targets.Clear(); positions.Clear();
            var popup = Confirmation(); var drag = DIContainerInfrastructure.CurrentDragController;
            var shop = DIContainerInfrastructure.GetCoreStateMgr().m_ShopWindow;
            var buttons = popup != null ? popup.GetComponentsInChildren<UIInputTrigger>() : shop != null ? shop.GetComponentsInChildren<UIInputTrigger>() : FindObjectsOfType<UIInputTrigger>();
            foreach (var button in buttons)
                if (button.isActiveAndEnabled && button.IsPressAllowed()) Add(button.GetComponent<Collider>(), button, null, null);
            // Consumable elixirs use UIDragTrigger, not UIInputTrigger, and were
            // invisible to focus navigation. Add them as selectable targets.
            foreach (var trigger in FindObjectsOfType<UIDragTrigger>())
            {
                var elixir = trigger.GetComponent<ConsumableBattleButtonController>();
                if (elixir == null) elixir = trigger.GetComponentInParent<ConsumableBattleButtonController>();
                if (elixir != null && elixir.PortHasConsumable) AddConsumable(trigger, elixir);
            }
            if (popup == null && shop == null)
            {
                foreach (var character in FindObjectsOfType<CharacterControllerBattleGround>())
                {
                    var model = character.GetModel();
                    if (model != null && model.IsParticipating && !model.IsKnockedOut) Add(character.m_BoxCollider, null, character, null);
                }
                if (drag != null && drag.PortCanNavigate)
                    foreach (var level in FindObjectsOfType<HotSpotWorldMapViewBase>())
                        if (level.Model != null && level.Model.IsActive()) Add(level.GetComponent<Collider>(), null, null, level);
                foreach (var bird in FindObjectsOfType<CharacterControllerCamp>()) if (bird.GetModel() != null) AddCamp(bird);
                foreach (var prop in FindObjectsOfType<CampProp>()) if (prop.PortCanSelect) AddCamp(prop);
                foreach (var chest in FindObjectsOfType<ChestController>()) if (chest.isActiveAndEnabled) AddChest(chest);
            }
            foreach (var target in targets) positions.Add(target.Value);
            Vector3 initial = new Vector3(Screen.width * .5f, Screen.height * .5f, 0);
            if (popup != null && popup.m_AbortButton != null)
            {
                var abort = targets.Find(target => target.Button == popup.m_AbortButton);
                if (abort != null) initial = new Vector3(abort.Value.X, abort.Value.Y, 0);
            }
            focus.Refresh(positions, initial.x, initial.y); refreshAt = Time.unscaledTime + .25f;
        }
        private void AddCamp(MonoBehaviour camp)
        {
            var collider = camp.GetComponent<Collider>();
            if (collider == null || targets.Exists(t => t.Collider == collider)) return;
            int count = targets.Count; Add(collider, null, null, null);
            if (targets.Count > count) targets[targets.Count - 1].Camp = camp;
        }
        private void Add(Collider collider, UIInputTrigger button, CharacterControllerBattleGround character, HotSpotWorldMapViewBase level)
        {
            if (collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy) return;
            var rect = collider.GetComponentInParent<UIRect>();
            if (rect != null && rect.finalAlpha < .01f) return;
            var camera = NGUITools.FindCameraForLayer(collider.gameObject.layer);
            if (camera == null || !camera.isActiveAndEnabled) return;
            Vector3 point = camera.WorldToScreenPoint(collider.bounds.center);
            if (point.z <= 0) return;
            bool onScreen = point.x >= 0 && point.x < Screen.width && point.y >= 0 && point.y < Screen.height;
            var shop = DIContainerInfrastructure.GetCoreStateMgr().m_ShopWindow;
            var offer = button == null || shop == null ? null : button.GetComponentInParent<ShopOfferBlindBase>();
            var scroll = offer == null ? null : button.GetComponentInParent<UIScrollView>();
            bool clippedOffer = false;
            if (scroll != null && scroll.panel != null)
            {
                var local = scroll.transform.InverseTransformPoint(collider.bounds.center);
                var clip = scroll.panel.finalClipRegion;
                if (local.y < clip.y - clip.w * .5f || local.y > clip.y + clip.w * .5f) return;
                clippedOffer = local.x < clip.x - clip.z * .5f || local.x > clip.x + clip.z * .5f;
            }
            if (!onScreen && level == null && scroll == null) return;
            if ((character != null || collider.GetComponent<CharacterControllerCamp>() != null || collider.GetComponent<CampProp>() != null) && DIContainerInfrastructure.TutorialMgr.IsCurrentlyLocked && collider.gameObject.layer != LayerMask.NameToLayer("TutorialScenery")) return;
            if (consumable == null && !clippedOffer && onScreen && UICamera.Raycast(point) && UICamera.lastHit.collider != null && UICamera.lastHit.collider != collider)
            {
                var hit = UICamera.lastHit.collider;
                if (button != null || hit.GetComponentInParent<UIRect>() != null) return;
            }
            if (button != null && consumable == null && !clippedOffer && !UICamera.Raycast(point)) return;
            var kind = level != null ? ConsoleTargetKind.Level : character != null ? (character.PortCanAct ? ConsoleTargetKind.Actor : ConsoleTargetKind.Target) : ConsoleTargetKind.Control;
            targets.Add(new Target { Collider = collider, Camera = camera, Button = button, Character = character, Level = level, Scroll = scroll,
                Value = new ConsoleTarget(collider.GetInstanceID(), point.x, point.y, kind) });
        }
        private void AddChest(ChestController chest)
        {
            // The game subscribes to ChestController.Clicked only when the chest is
            // actually lootable. Chests with no handler are decorative/closed.
            try
            {
                var field = typeof(ChestController).GetField("Clicked",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                if (field != null && field.GetValue(chest) as System.Action == null) return;
            }
            catch (System.Exception) { }
            var collider = chest.GetComponent<Collider>();
            if (collider == null) collider = chest.GetComponentInChildren<Collider>();
            if (collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy) return;
            var camera = NGUITools.FindCameraForLayer(collider.gameObject.layer);
            if (camera == null || !camera.isActiveAndEnabled) return;
            var point = camera.WorldToScreenPoint(collider.bounds.center);
            if (point.z <= 0 || point.x < 0 || point.x >= Screen.width || point.y < 0 || point.y >= Screen.height) return;
            targets.Add(new Target { Collider = collider, Camera = camera, Chest = chest,
                Value = new ConsoleTarget(collider.GetInstanceID(), point.x, point.y, ConsoleTargetKind.Control) });
        }
        private void AddConsumable(UIDragTrigger drag, ConsumableBattleButtonController elixir)
        {
            var collider = drag.GetComponent<Collider>();
            if (collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy) return;
            var camera = NGUITools.FindCameraForLayer(collider.gameObject.layer);
            if (camera == null || !camera.isActiveAndEnabled) return;
            var point = camera.WorldToScreenPoint(collider.bounds.center);
            if (point.z <= 0 || point.x < 0 || point.x >= Screen.width || point.y < 0 || point.y >= Screen.height) return;
            if (targets.Exists(target => target.Consumable == elixir)) return;
            targets.Add(new Target { Collider = collider, Camera = camera, Consumable = elixir,
                Value = new ConsoleTarget(collider.GetInstanceID(), point.x, point.y, ConsoleTargetKind.Control) });
        }
        private Target Find(int id) { return targets.Find(target => target.Value.Id == id && target.Collider != null && target.Collider.enabled && target.Collider.gameObject.activeInHierarchy); }
        private void CenterSelection()
        {
            var target = Find(focus.Selected); var drag = DIContainerInfrastructure.CurrentDragController;
            if (target != null && target.Scroll != null && target.Scroll.panel != null)
            {
                var scroll = target.Scroll;
                var clip = scroll.panel.finalClipRegion;
                var left = scroll.transform.InverseTransformPoint(target.Collider.bounds.min).x;
                var right = scroll.transform.InverseTransformPoint(target.Collider.bounds.max).x;
                float offset = ConsoleFocusState.HorizontalRevealOffset(left, right, clip.x - clip.z * .5f + 12, clip.x + clip.z * .5f - 12);
                if (offset != 0)
                {
                    scroll.DisableSpring(); scroll.currentMomentum = Vector3.zero;
                    scroll.MoveRelative(new Vector3(offset, 0, 0)); Refresh();
                }
            }
            if (target != null && target.Level != null && drag != null && drag.PortCanNavigate) { drag.PortFocusWorldPoint(target.Collider.bounds.center); Refresh(); }
        }
        private void Confirm()
        {
            var target = Find(focus.Selected); if (target == null) return;
            if (target.Button != null && target.Scroll != null && (!UICamera.Raycast(target.Camera.WorldToScreenPoint(target.Collider.bounds.center)) || UICamera.lastHit.collider != target.Collider)) return;
            if (consumable != null && target.Character != null)
            {
                consumable.PortUseOn(target.Character == null ? null : target.Character.GetModel(),
                    target.Camera.WorldToScreenPoint(target.Collider.bounds.center));
                // Buying a paid elixir rebuilds the consumable bar and destroys the
                // old button; drop the stale reference and rebuild focus targets.
                consumable = null; consumablePending = false;
                focus.Clear();
                Refresh();
                visual.RefreshSelection();
                Debug.Log("[EpicConsole] Elixir applied");
                refreshAt = 0;
                return;
            }
            if (focus.Actor != 0)
            {
                var actor = Find(focus.Actor);
                if (actor == null || actor.Character == null || !actor.Character.PortCanAct) { focus.Clear(); return; }
                if (target.Character != null && actor.Character.PortActOn(target.Character, target.Camera.WorldToScreenPoint(target.Collider.bounds.center)))
                { Debug.Log("[EpicConsole] Battle action accepted"); focus.CancelActor(); }
            }
            else if (target.Character != null) { if (focus.SelectActor()) Debug.Log("[EpicConsole] Bird selected: " + target.Collider.name); }
            else if (target.Consumable != null)
            {
                consumable = target.Consumable; consumablePending = true;
                Debug.Log("[EpicConsole] Elixir selected");
                refreshAt = 0;
                return;
            }
            else if (target.Button != null)
            {
                var button = target.Button;
                var elixir = button.GetComponent<ConsumableBattleButtonController>();
                if (elixir == null) elixir = button.GetComponentInParent<ConsumableBattleButtonController>();
                if (elixir != null && elixir.PortHasConsumable)
                {
                    consumable = elixir; consumablePending = true;
                    Debug.Log("[EpicConsole] Elixir selected");
                    refreshAt = 0;
                    return;
                }
                button.OnPress(true); if (button != null) button.OnPress(false);
                var popup = Confirmation();
                if (button != null && button.isActiveAndEnabled && target.Collider != null && target.Collider.enabled && (popup == null || button.transform.IsChildOf(popup.transform))) button.OnClick();
                refreshAt = 0;
            }
            else if (target.Chest != null) { target.Chest.gameObject.SendMessage("OnTouchClicked", SendMessageOptions.DontRequireReceiver); refreshAt = 0; }
            else if (target.Camp != null) { target.Camp.gameObject.SendMessage("OnTouchClicked", SendMessageOptions.DontRequireReceiver); refreshAt = 0; }
            else if (target.Level != null) { target.Level.gameObject.SendMessage("OnTouchClicked", SendMessageOptions.DontRequireReceiver); refreshAt = 0; }
        }
        public void Draw()
        {
            if (!available) return;
            if (loadingVisual.DrawStartup()) return;
            if (Loading()) return;
            if (lastShop != null && !lastShop.PortCanNavigate) return;
            if (comic != null && Confirmation() == null) { Hint("X: Next     R1: Skip comic"); return; }
            if (video != null && Confirmation() == null) { Hint("X / R1: Skip"); return; }
            if (infoCharacter != null) { Hint("L2 / O: Close details"); return; }
            if (infoLevelTarget != null) { Hint("L2 held: Level info    Release L2 to close"); return; }
            if (consumable != null)
            {
                var pending = targets.Find(t => t.Consumable == consumable);
                if (pending != null) DrawTarget(pending, new Color(.1f, .85f, 1f, 1));
                var birdTarget = Find(focus.Selected);
                if (birdTarget != null && birdTarget.Character != null) DrawTarget(birdTarget, new Color(.1f, .85f, 1f, 1));
                Hint("Stick: Choose bird    X: Apply elixir    O: Cancel");
                return;
            }
            if (focus.Actor != focus.Selected) DrawTarget(Find(focus.Actor), new Color(.1f, .85f, 1f, 1));
            DrawTarget(Find(focus.Selected), focus.Actor != 0 && focus.Actor == focus.Selected ? new Color(.1f, .85f, 1f, 1) : new Color(1f, 1f, .95f, 1));
            if (focus.Selected != 0 && (Find(focus.Selected) == null || Find(focus.Selected).Character == null || CanChooseBattleAction()))
            {
                var selected = Find(focus.Selected);
                Hint(focus.Actor != 0 ? "Stick: Target    X: Act    Triangle: Chili    L2: Info    O: Cancel" : selected != null && selected.Character != null ? "Stick: Select    X: Confirm    Triangle: Chili    L2: Info    O: Back" : "Stick: Select    X: Confirm    L2: Level info    O: Back    R1: Scene speed");
            }
        }
        private void Hint(string text)
        {
            if (hintStyle == null)
            {
                // Start from an empty style so no inherited skin background draws a dark bar.
                hintStyle = new GUIStyle(GUIStyle.none) { alignment = TextAnchor.MiddleCenter,
                    font = Resources.Load<Font>("EpicConsole/AngryBirds-Regular") };
                hintStyle.normal.textColor = Color.white;
                hintStyle.normal.background = null;
                hintStyle.hover.background = null;
                hintStyle.active.background = null;
                hintStyle.focused.background = null;
            }
            hintStyle.fontSize = Mathf.Max(16, Screen.height / 40);
            var rect = new Rect(Screen.width * .1f, Screen.height * .94f, Screen.width * .8f, Screen.height * .05f);
            var previous = GUI.color; GUI.color = Color.white;
            GUI.Label(rect, text, hintStyle); GUI.color = previous;
        }
        private bool CanChooseBattleAction()
        {
            foreach (var target in targets)
                if (target.Character != null && target.Character.PortCanChooseActions) return true;
            return false;
        }
        private void DrawTarget(Target target, Color color)
        {
            if (target == null || target.Camera == null) return;
            // Every participating bird and pig gets an outline, including targets
            // that cannot act (pigs) and consumable targets.
            if (target.Character == null && target.Consumable == null && target.Button == null && target.Camp == null && target.Level == null && target.Chest == null) return;
            if (target.Character != null || target.Camp is CharacterControllerCamp)
            {
                var asset = target.Character != null ? target.Character.m_AssetController : ((CharacterControllerCamp)target.Camp).m_AssetController;
                if (asset != null) visual.DrawOutline(asset.transform, target.Camera, color, false, true,
                    target.Collider != null ? target.Collider.bounds : (Bounds?)null);
                return;
            }
            if (target.Consumable != null) { visual.DrawOutline(target.Consumable.transform, target.Camera, color, true); return; }
            if (target.Chest != null) { visual.DrawOutline(target.Chest.transform, target.Camera, color); return; }
            if (target.Level != null) return;
            visual.DrawOutline(target.Camp != null ? target.Camp.transform : target.Button.transform,
                target.Camera, new Color(.12f, .48f, 1f, 1f), target.Button != null);
        }
    }
}
