from pathlib import Path
p=Path('PortOverlay/Assets/EpicPort/Runtime/ConsoleSelectionVisual.cs');s=p.read_text()
s=s.replace('private readonly Dictionary<Material, Material> masks', 'private readonly Dictionary<UIWidget, Mesh> widgetMeshes = new Dictionary<UIWidget, Mesh>();\n        private readonly Dictionary<Material, Material> masks')
s=s.replace('public void DrawOutline(Transform root, Camera camera, Color color)', 'public void DrawOutline(Transform root, Camera camera, Color color, bool widgets = false)')
s=s.replace('GL.GetGPUProjectionMatrix(camera.projectionMatrix, true)', 'GL.GetGPUProjectionMatrix(camera.projectionMatrix, false)')
s=s.replace('            foreach (var renderer in root.GetComponentsInChildren<Renderer>())\n            {\n                if (!renderer.enabled', '            // GUI displays the texture directly, so use the screen projection without the RT Y flip.\n            if (!widgets) foreach (var renderer in root.GetComponentsInChildren<Renderer>())\n            {\n                if (!renderer.enabled')
needle='            var previous = RenderTexture.active;'
s=s.replace(needle, '''            if (widgets) foreach (var widget in root.GetComponentsInChildren<UIWidget>())
            {
                if (!(widget is UIBasicSprite) || !widget.isActiveAndEnabled || widget.finalAlpha < .01f || widget.mainTexture == null || widget.material == null) continue;
                var geometry = widget.geometry;
                if (geometry == null || geometry.verts.Count == 0 || geometry.verts.Count % 4 != 0) continue;
                Mesh mesh;
                if (!widgetMeshes.TryGetValue(widget, out mesh)) { mesh = new Mesh(); widgetMeshes.Add(widget, mesh); }
                mesh.Clear(); mesh.SetVertices(geometry.verts); mesh.SetUVs(0, geometry.uvs); mesh.SetColors(geometry.cols);
                var triangles = new int[geometry.verts.Count / 4 * 6];
                for (int q = 0; q < geometry.verts.Count / 4; q++)
                {
                    int v = q * 4, t = q * 6;
                    triangles[t] = v; triangles[t+1] = v+1; triangles[t+2] = v+2;
                    triangles[t+3] = v; triangles[t+4] = v+2; triangles[t+5] = v+3;
                }
                mesh.triangles = triangles;
                Material material;
                if (!masks.TryGetValue(widget.material, out material)) { material = new Material(shaderMask); masks.Add(widget.material, material); }
                material.mainTexture = widget.mainTexture;
                material.mainTextureScale = Vector2.one; material.mainTextureOffset = Vector2.zero;
                commands.DrawMesh(mesh, widget.transform.localToWorldMatrix, material);
            }
'''+needle)
s=s.replace('public void Clear() { Restore(); }','public void Clear() { Dispose(); }')
s=s.replace('            masks.Clear();','            masks.Clear();\n            foreach (var mesh in widgetMeshes.Values) Object.Destroy(mesh);\n            widgetMeshes.Clear();')
p.write_text(s,encoding='utf-8')
p=Path('PortOverlay/Assets/EpicPort/Runtime/ConsoleControls.cs');s=p.read_text(encoding='utf-8-sig')
s=s.replace('private GUIStyle hintStyle, pointerStyle;', 'private GUIStyle hintStyle;')
a=s.index('            var point = target.Camera.WorldToScreenPoint',s.index('private void DrawTarget'))
s=s[:a]+'''            visual.DrawOutline(target.Camp != null ? target.Camp.transform : target.Button.transform,
                target.Camera, new Color(.12f, .48f, 1f, 1f), target.Button != null);
'''+s[s.index('        }',a):]
s=s.replace('visual.DrawOutline(target.Character != null ? target.Character.transform : target.Camp.transform, target.Camera, color); return;', '''var asset = target.Character != null ? target.Character.m_AssetController : ((CharacterControllerCamp)target.Camp).m_AssetController;
                if (asset != null) visual.DrawOutline(asset.transform, target.Camera, color);
                return;''')
p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlFlowTests/HostBoundary.cs');s=p.read_text();s=s.replace('public UnityEngine.Collider m_BoxCollider;', 'public UnityEngine.MonoBehaviour m_AssetController;public UnityEngine.Collider m_BoxCollider;');s=s.replace('public class CharacterControllerCamp : UnityEngine.MonoBehaviour {', 'public class CharacterControllerCamp : UnityEngine.MonoBehaviour {public UnityEngine.MonoBehaviour m_AssetController;');s=s.replace('UnityEngine.Color color){}','UnityEngine.Color color,bool widgets=false){}');p.write_text(s,encoding='utf-8')
