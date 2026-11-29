using UnityEngine;

namespace EpicPort.Input
{
    public sealed class ConsoleLoadingVisual
    {
        private Texture2D background;
        private readonly StartupProgressState progress = new StartupProgressState();
        private NativeLoadingSprite body, fill, marker;
        private bool completionShown;

        public bool DrawStartup()
        {
            if (completionShown) return false;
            var core = DIContainerInfrastructure.GetCoreStateMgr();
            var loader = ContentLoader.Instance;
            bool startupVisible = loader != null && loader.m_contentLoaderUI != null && loader.m_contentLoaderUI.activeSelf;
            progress.Observe(ClientInfo.LoadingTracking, core == null || core.SceneLoadingMgr == null ? 0 : core.SceneLoadingMgr.PortStartupSceneProgress,
                core != null && core.m_isInitialized, startupVisible);
            if (background == null) background = Resources.Load<Texture2D>("EpicConsole/PlayStationStartup1080");
            if (background == null) return false;
            if (body == null && loader != null && loader.m_contentLoaderUI != null)
                foreach (var sprite in loader.m_contentLoaderUI.transform.parent.GetComponentsInChildren<UISprite>(true))
                {
                    if (sprite.spriteName == "GenericProgressBar_Body") body = new NativeLoadingSprite(sprite);
                    if (sprite.spriteName == "EnchantmentBar_Fill") fill = new NativeLoadingSprite(sprite);
                    if (sprite.spriteName == "GenericProgressBar_ProgressIndicator") marker = new NativeLoadingSprite(sprite);
                }
            int depth = GUI.depth; var color = GUI.color;
            GUI.depth = -1000; GUI.color = Color.white;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), background, ScaleMode.ScaleAndCrop);
            float width = Screen.width * .32f, height = width / 7.5f;
            var bar = new Rect((Screen.width - width) * .5f, Screen.height * .92f - height * .5f, width, height);
            if (body != null) body.Draw(bar);
            var inside = new Rect(bar.x + width * .01f, bar.y + height * .1f, width * .98f, height * .8f);
            if (fill != null && progress.Value > 0)
            {
                GUI.BeginGroup(new Rect(inside.x, inside.y, inside.width * progress.Value, inside.height));
                fill.Draw(new Rect(0, 0, inside.width, inside.height));
                GUI.EndGroup();
            }
            if (marker != null && progress.Value > 0)
                marker.Draw(new Rect(inside.x + inside.width * progress.Value - height * .8f, bar.y + height * .15f, height * 1.6f, height * .7f));
            GUI.color = color; GUI.depth = depth;
            if (progress.Finished && Event.current.type == EventType.Repaint) completionShown = true;
            return true;
        }
    }
}
