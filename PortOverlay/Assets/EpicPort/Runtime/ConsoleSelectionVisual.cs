using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace EpicPort.Input
{
    // The selected atlas uses the original UVs; never edit shared game materials.
    public sealed class ConsoleSelectionVisual
    {
        private sealed class SavedTexture
        {
            public Renderer Renderer;
            public int Index;
            public MaterialPropertyBlock Block;
        }
        private readonly List<SavedTexture> saved = new List<SavedTexture>();
        private readonly Dictionary<UIWidget, Mesh> widgetMeshes = new Dictionary<UIWidget, Mesh>();
        private readonly Dictionary<Material, Material> masks = new Dictionary<Material, Material>();
        private Transform selected;
        private Texture2D atlas;
        private Material edge;
        private Shader maskShader;
        private CommandBuffer commands;
        private readonly List<Renderer> renderers = new List<Renderer>();
        private readonly List<UIWidget> widgetsToDraw = new List<UIWidget>();
        private RenderTexture mask, outlined;

        public void RefreshSelection()
        {
            var current = selected;
            selected = null;
            Select(current);
        }
        public void Select(Transform root)
        {
            if (selected == root) return;
            Restore();
            selected = root;
            if (root == null) return;
            if (atlas == null) atlas = Resources.Load<Texture2D>("EpicConsole/HotspotsSelected");
            if (atlas == null) return;
            foreach (var renderer in root.GetComponentsInChildren<Renderer>())
            {
                var materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    var material = materials[i];
                    if (material == null || material.mainTexture == null || material.mainTexture.name != "Hotspots_01") continue;
                    var previous = new MaterialPropertyBlock();
                    renderer.GetPropertyBlock(previous, i);
                    saved.Add(new SavedTexture { Renderer = renderer, Index = i, Block = previous });
                    var replacement = new MaterialPropertyBlock();
                    renderer.GetPropertyBlock(replacement, i);
                    replacement.SetTexture("_MainTex", atlas);
                    renderer.SetPropertyBlock(replacement, i);
                }
            }
        }

        private void Restore()
        {
            foreach (var entry in saved)
                if (entry.Renderer != null) entry.Renderer.SetPropertyBlock(entry.Block, entry.Index);
            saved.Clear(); selected = null;
        }

        public void DrawOutline(Transform root, Camera camera, Color color, bool widgets = false, bool allowLarge = false, Bounds? regionBounds = null)
        {
            if (root == null || camera == null || Event.current.type != EventType.Repaint) return;
            if (edge == null)
            {
                var shader = Resources.Load<Shader>("EpicConsole/SelectionEdge");
                if (shader == null) return;
                edge = new Material(shader);
            }
            renderers.Clear(); widgetsToDraw.Clear();
            if (widgets) root.GetComponentsInChildren<UIWidget>(false, widgetsToDraw);
            else root.GetComponentsInChildren<Renderer>(false, renderers);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            if (regionBounds.HasValue)
            {
                var box = regionBounds.Value;
                for (int i = 0; i < 8; i++)
                {
                    var corner = box.center + Vector3.Scale(box.extents, new Vector3((i&1)==0?-1:1, (i&2)==0?-1:1, (i&4)==0?-1:1));
                    var point = camera.WorldToScreenPoint(corner);
                    if (point.z <= 0) continue;
                    min = Vector2.Min(min, point); max = Vector2.Max(max, point);
                }
            }
            else
            {
                foreach (var renderer in renderers)
                {
                    if (!renderer.enabled || !(renderer is MeshRenderer || renderer is SkinnedMeshRenderer) || renderer is ParticleSystemRenderer) continue;
                    var bounds = renderer.bounds;
                    for (int i = 0; i < 8; i++)
                    {
                        var corner = bounds.center + Vector3.Scale(bounds.extents, new Vector3((i&1)==0?-1:1, (i&2)==0?-1:1, (i&4)==0?-1:1));
                        var point = camera.WorldToScreenPoint(corner);
                        if (point.z <= 0) continue;
                        min = Vector2.Min(min, point); max = Vector2.Max(max, point);
                    }
                }
                foreach (var widget in widgetsToDraw)
                {
                    if (!(widget is UIBasicSprite) || !widget.isActiveAndEnabled || widget.finalAlpha < .01f) continue;
                    foreach (var corner in widget.worldCorners)
                    {
                        var point = camera.WorldToScreenPoint(corner);
                        if (point.z <= 0) continue;
                        min = Vector2.Min(min, point); max = Vector2.Max(max, point);
                    }
                }
            }
            ConsoleOutlineRegion region;
            if (!ConsoleOutlineRegion.TryCreate(min.x, min.y, max.x, max.y, Screen.width, Screen.height, out region)) return;
            // A full-width background widget can produce a dark band across the
            // screen when outlined; never draw contours for oversized regions.
            if (!allowLarge && (region.Width > Screen.width * .25f || region.Height > Screen.height * .3f)) return;
            int width = region.TextureWidth, height = region.TextureHeight;
            if (mask == null || mask.width < width || mask.height < height || mask.width > width * 2 || mask.height > height * 2)
            {
                ReleaseTextures();
                mask = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
                outlined = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
                mask.Create(); outlined.Create();
            }
            if (maskShader == null) maskShader = Resources.Load<Shader>("EpicConsole/SelectionMask");
            if (maskShader == null) return;
            if (commands == null) commands = new CommandBuffer { name = "Epic cropped selection contour" };
            commands.Clear();
            commands.SetRenderTarget(mask);
            commands.ClearRenderTarget(false, true, Color.clear);
            var crop = Matrix4x4.identity;
            crop.m00 = Screen.width / region.Width; crop.m03 = (Screen.width - 2 * region.Left - region.Width) / region.Width;
            crop.m11 = Screen.height / region.Height; crop.m13 = (Screen.height - 2 * region.Bottom - region.Height) / region.Height;
            commands.SetViewProjectionMatrices(camera.worldToCameraMatrix, crop * GL.GetGPUProjectionMatrix(camera.projectionMatrix, false));
            // GUI displays the texture directly, so use the screen projection without the RT Y flip.
            if (!widgets) foreach (var renderer in renderers)
            {
                if (!renderer.enabled || !(renderer is MeshRenderer || renderer is SkinnedMeshRenderer) || renderer is ParticleSystemRenderer) continue;
                var materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    var source = materials[i];
                    if (source == null || source.mainTexture == null) continue;
                    Material material;
                    if (!masks.TryGetValue(source, out material))
                    {
                        material = new Material(maskShader); masks.Add(source, material);
                    }
                    material.SetFloat("_Cutoff", .15f);
                    material.mainTexture = source.mainTexture;
                    material.mainTextureScale = source.mainTextureScale;
                    material.mainTextureOffset = source.mainTextureOffset;
                    commands.DrawRenderer(renderer, material, i);
                }
            }
            if (widgets) foreach (var widget in widgetsToDraw)
            {
                if (!(widget is UIBasicSprite) || !widget.isActiveAndEnabled || widget.finalAlpha < .01f || widget.mainTexture == null || widget.material == null) continue;
                var geometry = widget.geometry;
                if (geometry == null || geometry.verts.Count == 0 || geometry.verts.Count % 4 != 0) continue;
                Mesh mesh;
                if (!widgetMeshes.TryGetValue(widget, out mesh)) { mesh = new Mesh(); widgetMeshes.Add(widget, mesh); }
                bool topologyChanged = mesh.vertexCount != geometry.verts.Count;
                if (topologyChanged) mesh.Clear();
                mesh.SetVertices(geometry.verts); mesh.SetUVs(0, geometry.uvs); mesh.SetColors(geometry.cols);
                if (topologyChanged) {
                var triangles = new int[geometry.verts.Count / 4 * 6];
                for (int q = 0; q < geometry.verts.Count / 4; q++)
                {
                    int v = q * 4, t = q * 6;
                    triangles[t] = v; triangles[t+1] = v+1; triangles[t+2] = v+2;
                    triangles[t+3] = v; triangles[t+4] = v+2; triangles[t+5] = v+3;
                }
                mesh.triangles = triangles;
                }
                Material material;
                if (!masks.TryGetValue(widget.material, out material)) { material = new Material(maskShader); masks.Add(widget.material, material); }
                material.SetFloat("_Cutoff", .5f);
                material.mainTexture = widget.mainTexture;
                material.mainTextureScale = Vector2.one; material.mainTextureOffset = Vector2.zero;
                commands.DrawMesh(mesh, widget.transform.localToWorldMatrix, material);
            }
            var previous = RenderTexture.active;
            Graphics.ExecuteCommandBuffer(commands);
            edge.SetColor("_Color", color);
            float radius = widgets ? 4f : 3f;
            edge.SetVector("_OutlineStep", new Vector4(radius / region.Width, radius / region.Height, 0, 0));
            Graphics.Blit(mask, outlined, edge);
            RenderTexture.active = previous;
            var tint = GUI.color; GUI.color = Color.white;
            GUI.DrawTexture(new Rect(region.Left, Screen.height - region.Bottom - region.Height, region.Width, region.Height), outlined);
            GUI.color = tint;
        }

        private void ReleaseTextures()
        {
            if (mask != null) { mask.Release(); Object.Destroy(mask); }
            if (outlined != null) { outlined.Release(); Object.Destroy(outlined); }
            mask = outlined = null;
        }

        public void Clear() { Dispose(); }
        public void Dispose()
        {
            Restore(); ReleaseTextures();
            foreach (var material in masks.Values) Object.Destroy(material);
            masks.Clear();
            foreach (var mesh in widgetMeshes.Values) Object.Destroy(mesh);
            widgetMeshes.Clear();
            if (edge != null) Object.Destroy(edge);
            edge = null;
            if (commands != null) commands.Release();
            commands = null; renderers.Clear(); widgetsToDraw.Clear();
        }
    }
}
