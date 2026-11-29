using System;
using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;
using EpicPort.Input;

namespace EpicPort.Editor
{
    public static class StartupLoadingAudit
    {
        [Serializable] private class Receipt
        {
            public string Status;
            public int Width, Height, CyanPixels25, CyanPixels75;
            public string Boundary;
        }

        public static void Run()
        {
            var background = Resources.Load<Texture2D>("EpicConsole/PlayStationStartup1080");
            if (background == null || background.width != 1920 || background.height != 1080)
                throw new Exception("Startup texture must import at exactly 1920x1080.");
            EditorSceneManager.OpenScene("Assets/Scenes/ContentLoader.unity");
            var loader = UnityEngine.Object.FindObjectOfType<ContentLoader>(true);
            if (loader == null || loader.m_contentLoaderUI == null) throw new Exception("Original startup UI missing.");
            NativeLoadingSprite body = null, fill = null, marker = null;
            foreach (var sprite in loader.m_contentLoaderUI.transform.parent.GetComponentsInChildren<UISprite>(true))
            {
                if (sprite.spriteName == "GenericProgressBar_Body") body = new NativeLoadingSprite(sprite);
                if (sprite.spriteName == "EnchantmentBar_Fill") fill = new NativeLoadingSprite(sprite);
                if (sprite.spriteName == "GenericProgressBar_ProgressIndicator") marker = new NativeLoadingSprite(sprite);
            }
            if (body == null || fill == null || marker == null || body.Vertices.Count == 0 || fill.Vertices.Count == 0)
                throw new Exception("Original progress bar geometry or atlases missing.");
            Directory.CreateDirectory("../Reports");
            int low = Render(background, body, fill, marker, .25f, "../Reports/startup-bar-25.png");
            int high = Render(background, body, fill, marker, .75f, "../Reports/startup-bar-75.png");
            if (high < low + 1000 || high < low * 1.5f) throw new Exception("Native progress fill did not visibly advance.");
            File.WriteAllText("../Reports/startup-bar-render-audit.json", JsonUtility.ToJson(new Receipt {
                Status = "passed", Width = background.width, Height = background.height,
                CyanPixels25 = low, CyanPixels75 = high,
                Boundary = "Unity2021 D3D11 GPU rendering of original ContentLoader sprite geometry and atlas UVs; 25% and 75% fixtures, not PS4 or live loading timing."
            }, true));
        }

        private static int Render(Texture2D background, NativeLoadingSprite body, NativeLoadingSprite fill, NativeLoadingSprite marker, float progress, string path)
        {
            var previous = RenderTexture.active;
            var target = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32);
            target.Create(); Graphics.Blit(background, target); RenderTexture.active = target;
            GL.PushMatrix(); GL.LoadPixelMatrix(0, 1920, 1080, 0);
            var bar = new Rect((1920 - 1920 * .32f) * .5f, 1080 * .92f - (1920 * .32f / 7.5f) * .5f, 1920 * .32f, 1920 * .32f / 7.5f);
            var inside = new Rect(bar.x + bar.width * .01f, bar.y + bar.height * .1f, bar.width * .98f, bar.height * .8f);
            Draw(body, bar, 1); Draw(fill, inside, progress);
            Draw(marker, new Rect(inside.x + inside.width * progress - bar.height * .8f, bar.y + bar.height * .15f, bar.height * 1.6f, bar.height * .7f), 1);
            GL.PopMatrix();
            var capture = new Texture2D(1920, 1080, TextureFormat.RGBA32, false);
            capture.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); capture.Apply();
            File.WriteAllBytes(path, capture.EncodeToPNG());
            int count = 0;
            for (int y = (int)(1080 - bar.yMax); y < (int)(1080 - bar.y); y++)
                for (int x = (int)bar.x; x < (int)bar.xMax; x++)
                {
                    var color = capture.GetPixel(x, y);
                    if (color.b > color.r + .15f && color.g > color.r + .12f) count++;
                }
            RenderTexture.active = previous;
            target.Release(); UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(capture);
            return count;
        }

        private static void Draw(NativeLoadingSprite sprite, Rect destination, float fraction)
        {
            var material = new Material(Shader.Find("Unlit/Transparent Color VertexColor")) { mainTexture = sprite.Texture };
            material.SetPass(0); GL.Begin(GL.QUADS); GL.Color(sprite.Color);
            float right = destination.x + destination.width * fraction;
            for (int i = 0; i + 3 < sprite.Vertices.Count; i += 4)
            {
                Rect rect = sprite.QuadRect(i, destination), uv = sprite.QuadUV(i);
                if (rect.width <= 0 || rect.height <= 0 || rect.x >= right) continue;
                float width = Mathf.Min(rect.width, right - rect.x);
                uv.width *= width / rect.width; rect.width = width;
                GL.TexCoord2(uv.x, uv.yMax); GL.Vertex3(rect.x, rect.y, 0);
                GL.TexCoord2(uv.xMax, uv.yMax); GL.Vertex3(rect.xMax, rect.y, 0);
                GL.TexCoord2(uv.xMax, uv.y); GL.Vertex3(rect.xMax, rect.yMax, 0);
                GL.TexCoord2(uv.x, uv.y); GL.Vertex3(rect.x, rect.yMax, 0);
            }
            GL.End(); UnityEngine.Object.DestroyImmediate(material);
        }
    }
}
