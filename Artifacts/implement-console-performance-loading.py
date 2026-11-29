from pathlib import Path
p=Path('Tools/Prepare-Port.ps1');s=p.read_text();s=s.replace('    public bool PortCanAct\n', '''    public bool PortCanChooseActions
    {
        get { return m_BattleMgr != null && m_BattleMgr.m_BirdTurnStarted && !m_BattleMgr.m_blocked && !m_BattleMgr.m_LockControlHUDs && !m_BattleMgr.AutoBattle && !m_BattleMgr.AnyCharacterIsActingOrInQueue(); }
    }
    public bool PortCanAct
''')
with p.open('w',encoding='utf-8',newline='\r\n') as f:f.write(s)
p=Path('PortOverlay/Assets/EpicPort/Runtime/ConsoleControls.cs');s=p.read_text();s=s.replace('private readonly ConsoleSelectionVisual visual', 'private readonly ConsoleLoadingVisual loadingVisual = new ConsoleLoadingVisual();\n        private readonly ConsoleSelectionVisual visual')
s=s.replace('core.SceneLoadingMgr.IsLoading();','core.SceneLoadingMgr.IsLoading(true);')
s=s.replace('Time.unscaledTime + .15f', 'Time.unscaledTime + .25f')
s=s.replace('            if (!available || Loading()) return;','            if (!available) return;\n            if (Loading()) { loadingVisual.Draw(); return; }\n            if (lastShop != null && !lastShop.PortCanNavigate) return;')
s=s.replace('            if (focus.Selected != 0)\n', '            if (focus.Selected != 0 && (Find(focus.Selected) == null || Find(focus.Selected).Character == null || CanChooseBattleAction()))\n')
a=s.index('            if (hintStyle == null)',s.index('private void Hint'))
b=s.index('        private void DrawTarget',a)
s=s[:a]+'''            if (hintStyle == null)
            {
                hintStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter,
                    font = Resources.Load<Font>("EpicConsole/AngryBirds-Regular") };
                hintStyle.normal.textColor = Color.white;
            }
            hintStyle.fontSize = Mathf.Max(16, Screen.height / 40);
            var rect = new Rect(Screen.width * .1f, Screen.height * .94f, Screen.width * .8f, Screen.height * .05f);
            var previous = GUI.color; GUI.color = Color.black;
            GUI.Label(new Rect(rect.x + 1, rect.y + 2, rect.width, rect.height), text, hintStyle);
            GUI.color = Color.white; GUI.Label(rect, text, hintStyle); GUI.color = previous;
        }
        private bool CanChooseBattleAction()
        {
            foreach (var target in targets)
                if (target.Character != null && target.Character.PortCanAct && target.Character.PortCanChooseActions) return true;
            return false;
        }
'''+s[b:]
s=s.replace('            if (target.Character != null || target.Camp is CharacterControllerCamp)\n', '            if (target.Character != null && (!target.Character.PortCanChooseActions || !CanChooseBattleAction())) return;\n            if (target.Character != null || target.Camp is CharacterControllerCamp)\n')
p.write_text(s,encoding='utf-8')
p=Path('PortOverlay/Assets/EpicPort/Runtime/PortInputDriver.cs');s=p.read_text();s=s.replace('                Cursor.visible = false;', '                Cursor.visible = false;\n                Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);',1);p.write_text(s,encoding='utf-8')
p=Path('PortOverlay/Assets/EpicPort/Runtime/ConsoleSelectionVisual.cs');s=p.read_text();s=s.replace('private Material edge;', '''private Material edge;
        private Shader maskShader;
        private CommandBuffer commands;
        private readonly List<Renderer> renderers = new List<Renderer>();
        private readonly List<UIWidget> widgetsToDraw = new List<UIWidget>();''')
s=s.replace('            int width = Mathf.Max(1, Screen.width / 2), height = Mathf.Max(1, Screen.height / 2);\n            if (mask == null || mask.width != width || mask.height != height)', '''            renderers.Clear(); widgetsToDraw.Clear();
            if (widgets) root.GetComponentsInChildren<UIWidget>(false, widgetsToDraw);
            else root.GetComponentsInChildren<Renderer>(false, renderers);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            foreach (var renderer in renderers)
            {
                if (!renderer.enabled || !(renderer is MeshRenderer || renderer is SkinnedMeshRenderer)) continue;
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
            ConsoleOutlineRegion region;
            if (!ConsoleOutlineRegion.TryCreate(min.x, min.y, max.x, max.y, Screen.width, Screen.height, out region)) return;
            int width = region.TextureWidth, height = region.TextureHeight;
            if (mask == null || mask.width < width || mask.height < height || mask.width > width * 2 || mask.height > height * 2)''')
s=s.replace('            var shaderMask = Resources.Load<Shader>("EpicConsole/SelectionMask");\n            if (shaderMask == null) return;\n            var commands = new CommandBuffer { name = "Epic character selection contour" };', '''            if (maskShader == null) maskShader = Resources.Load<Shader>("EpicConsole/SelectionMask");
            if (maskShader == null) return;
            if (commands == null) commands = new CommandBuffer { name = "Epic cropped selection contour" };
            commands.Clear();''')
s=s.replace('commands.SetViewProjectionMatrices(camera.worldToCameraMatrix, GL.GetGPUProjectionMatrix(camera.projectionMatrix, false));', '''var crop = Matrix4x4.identity;
            crop.m00 = Screen.width / region.Width; crop.m03 = (Screen.width - 2 * region.Left - region.Width) / region.Width;
            crop.m11 = Screen.height / region.Height; crop.m13 = (Screen.height - 2 * region.Bottom - region.Height) / region.Height;
            commands.SetViewProjectionMatrices(camera.worldToCameraMatrix, crop * GL.GetGPUProjectionMatrix(camera.projectionMatrix, false));''')
s=s.replace('if (!widgets) foreach (var renderer in root.GetComponentsInChildren<Renderer>())', 'if (!widgets) foreach (var renderer in renderers)').replace('if (widgets) foreach (var widget in root.GetComponentsInChildren<UIWidget>())','if (widgets) foreach (var widget in widgetsToDraw)')
s=s.replace('new Material(shaderMask)', 'new Material(maskShader)')
s=s.replace('                mesh.Clear(); mesh.SetVertices(geometry.verts); mesh.SetUVs(0, geometry.uvs); mesh.SetColors(geometry.cols);\n                var triangles', '                bool topologyChanged = mesh.vertexCount != geometry.verts.Count;\n                if (topologyChanged) mesh.Clear();\n                mesh.SetVertices(geometry.verts); mesh.SetUVs(0, geometry.uvs); mesh.SetColors(geometry.cols);\n                if (topologyChanged) {\n                var triangles')
s=s.replace('                mesh.triangles = triangles;', '                mesh.triangles = triangles;\n                }')
s=s.replace('            commands.Release();\n', '')
s=s.replace('edge.SetFloat("_Radius", widgets ? 2f : 1.5f);', 'float radius = widgets ? 4f : 3f;\n            edge.SetVector("_OutlineStep", new Vector4(radius / region.Width, radius / region.Height, 0, 0));')
s=s.replace('GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), outlined);','GUI.DrawTexture(new Rect(region.Left, Screen.height - region.Bottom - region.Height, region.Width, region.Height), outlined);')
s=s.replace('            edge = null;','            edge = null;\n            if (commands != null) commands.Release();\n            commands = null; renderers.Clear(); widgetsToDraw.Clear();')
p.write_text(s,encoding='utf-8')
p=Path('PortOverlay/Assets/EpicPort/Resources/EpicConsole/SelectionEdge.shader');s=p.read_text().replace('_Radius ("Radius", Float) = 1.5','_OutlineStep ("Outline UV distance", Vector) = (.01,.01,0,0)').replace('float _Radius;', 'float4 _OutlineStep;').replace('_MainTex_TexelSize.xy*_Radius','_OutlineStep.xy');p.write_text(s,encoding='utf-8')
