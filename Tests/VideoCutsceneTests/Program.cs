using System.Reflection;

static class Program
{
    static int failures;
    static void Check(string name, Action test)
    {
        try { test(); Console.WriteLine("PASS " + name); }
        catch (Exception e) { failures++; Console.WriteLine("FAIL " + name + ": " + e.GetBaseException().Message); }
    }
    static void Require(bool value) { if (!value) throw new Exception("Unexpected transition state"); }
    static VideoCutsceneStateMgr Create()
    {
        DIContainerInfrastructure.Core = new CoreBoundary();
        DIContainerLogic.InventoryService = new InventoryBoundary();
        return new VideoCutsceneStateMgr { m_PlayButton = new(), m_PlayButtonTrigger = new() };
    }
    static void Ready(VideoCutsceneStateMgr manager)
    {
        typeof(VideoCutsceneStateMgr).GetField("m_ReadyToLeave", BindingFlags.NonPublic | BindingFlags.Instance)?.SetValue(manager, true);
    }
    static void Set(VideoCutsceneStateMgr manager, string name, object value) =>
        typeof(VideoCutsceneStateMgr).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(manager, value);
    static void Main()
    {
        Check("early click does not consume story or request transition", () => {
            var manager = Create();
            typeof(VideoCutsceneStateMgr).GetMethod("HandleClicked", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(manager, null);
            Require(DIContainerInfrastructure.Core.Transitions == 0);
            Require(DIContainerInfrastructure.Core.m_CurrentPendingStorySequence == "intro");
        });
        Check("skip and video completion finish only once", () => {
            var manager = Create(); Ready(manager); int callbacks = 0;
            manager.Leave(() => callbacks++);
            manager.Leave(() => callbacks++);
            Require(callbacks == 1 && DIContainerLogic.InventoryService.Calls == 1);
            Require(!DIContainerLogic.InventoryService.Item.ItemData.IsNew);
        });
        Check("intro without a story item still transitions", () => {
            var manager = Create(); Ready(manager);
            DIContainerInfrastructure.Core.m_CurrentPendingStorySequence = null;
            int callbacks = 0; manager.Leave(() => callbacks++);
            Require(callbacks == 1 && DIContainerLogic.InventoryService.Calls == 0);
        });
        Check("unsupported video falls back once and never skips the comic", () => {
            var manager = Create(); Ready(manager);
            Set(manager, "m_CameraObject", new UnityEngine.GameObject());
            Set(manager, "m_VideoAssetInfo", new AssetInfo());
            Set(manager, "m_FallbackSceneTitle", "ComicCutscene_01");
            var enter = (System.Collections.IEnumerator)typeof(VideoCutsceneStateMgr).GetMethod("EnterCoroutine", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(manager, null)!;
            Require(enter.MoveNext()); Require(enter.MoveNext());
            var wait = (UnityEngine.WaitUntil)enter.Current;
            var video = (UnityEngine.Video.VideoPlayer)UnityEngine.GameObject.LastAdded;
            video.Fail("Unsupported bytestream type"); video.Fail("Repeated decoder error"); video.Complete();
            Require(wait.Predicate()); Require(!enter.MoveNext());
            Require(video.Stopped);
            Require(DIContainerInfrastructure.Core.SceneLoadingMgr.Scenes.SequenceEqual(new[] { "ComicCutscene_01" }));
            Require(DIContainerInfrastructure.Core.Transitions == 0);
            Require(DIContainerInfrastructure.Core.m_CurrentPendingStorySequence == "intro");
            Require(DIContainerLogic.InventoryService.Item.ItemData.IsNew);
        });
        Check("normal video completion still advances and ignores late decoder errors", () => {
            var manager = Create(); Ready(manager);
            Set(manager, "m_CameraObject", new UnityEngine.GameObject());
            Set(manager, "m_VideoAssetInfo", new AssetInfo());
            var enter = (System.Collections.IEnumerator)typeof(VideoCutsceneStateMgr).GetMethod("EnterCoroutine", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(manager, null)!;
            Require(enter.MoveNext()); Require(enter.MoveNext());
            var wait = (UnityEngine.WaitUntil)enter.Current;
            var video = (UnityEngine.Video.VideoPlayer)UnityEngine.GameObject.LastAdded;
            video.Complete(); Require(wait.Predicate()); Require(!enter.MoveNext());
            video.Fail("Late decoder error");
            Require(DIContainerInfrastructure.Core.Transitions == 1 && DIContainerLogic.InventoryService.Calls == 1);
            Require(DIContainerInfrastructure.Core.SceneLoadingMgr.Scenes.Count == 0);
        });
        Check("missing video fallback is also idempotent", () => {
            var manager = Create(); Set(manager, "m_FallbackSceneTitle", "ComicCutscene_01");
            var fallback = typeof(VideoCutsceneStateMgr).GetMethod("FallbackToComicCutscene", BindingFlags.NonPublic | BindingFlags.Instance)!;
            fallback.Invoke(manager, null); fallback.Invoke(manager, null);
            Require(DIContainerInfrastructure.Core.SceneLoadingMgr.Scenes.Count == 1);
        });
        Check("comic X is ignored before ready and advances without pointer position", () => {
            _ = Create();
            var comic = new ComicCutsceneStateMgr { m_PlayButton = new(), m_IntroAnimation = new() };
            comic.PortAdvance();
            Require(comic.m_IntroAnimation.LastPlayed == null);
            typeof(ComicCutsceneStateMgr).GetField("m_PortReady", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(comic, true);
            typeof(ComicCutsceneStateMgr).GetField("m_currentPartChar", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(comic, 'A');
            typeof(ComicCutsceneStateMgr).GetField("m_HandRoot", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(comic, new UnityEngine.GameObject());
            comic.PortAdvance();
            Require(comic.m_IntroAnimation.LastPlayed == "Comic_01_B" && DIContainerInfrastructure.Core.Transitions == 0);
        });
        Check("comic skip consumes story and transitions exactly once", () => {
            _ = Create();
            var comic = new ComicCutsceneStateMgr { m_PlayButton = new() };
            comic.PortSkip();
            Require(DIContainerInfrastructure.Core.Transitions == 0);
            typeof(ComicCutsceneStateMgr).GetField("m_PortReady", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(comic, true);
            comic.PortSkip(); comic.PortSkip(); comic.PortAdvance();
            Require(DIContainerInfrastructure.Core.Transitions == 1 && DIContainerLogic.InventoryService.Calls == 1);
            Require(!DIContainerLogic.InventoryService.Item.ItemData.IsNew && !comic.m_PlayButton.enabled);
        });
        Check("X after the final comic panel leaves once without a click target", () => {
            _ = Create();
            var comic = new ComicCutsceneStateMgr { m_PlayButton = new(), m_IntroAnimation = new() };
            typeof(ComicCutsceneStateMgr).GetField("m_PortReady", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(comic, true);
            typeof(ComicCutsceneStateMgr).GetField("m_currentPartChar", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(comic, 'B');
            comic.PortAdvance(); comic.PortAdvance();
            Require(DIContainerInfrastructure.Core.Transitions == 1 && DIContainerLogic.InventoryService.Calls == 1);
        });
        Check("comic skip with no pending story does not dereference a missing id", () => {
            _ = Create(); DIContainerInfrastructure.Core.m_CurrentPendingStorySequence = null;
            var comic = new ComicCutsceneStateMgr { m_PlayButton = new() };
            typeof(ComicCutsceneStateMgr).GetField("m_PortReady", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(comic, true);
            comic.PortSkip();
            Require(DIContainerInfrastructure.Core.Transitions == 1 && DIContainerLogic.InventoryService.Calls == 0);
        });
        Check("cancelling the comic exit popup restores X and skip controls", () => {
            _ = Create();
            var comic = new ComicCutsceneStateMgr { m_PlayButton = new() };
            typeof(ComicCutsceneStateMgr).GetField("m_PortReady", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(comic, true);
            typeof(ComicCutsceneStateMgr).GetMethod("HandleBackButton", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(comic, null);
            comic.PortSkip(); Require(DIContainerInfrastructure.Core.Transitions == 0);
            DIContainerInfrastructure.Core.CancelPopup(); comic.PortSkip();
            Require(DIContainerInfrastructure.Core.Transitions == 1);
        });
        Environment.ExitCode = failures == 0 ? 0 : 1;
    }
}
