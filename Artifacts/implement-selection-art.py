from pathlib import Path
p=Path('PortOverlay/Assets/EpicPort/Runtime/ConsoleControls.cs')
s=p.read_text()
s=s.replace('public HotSpotWorldMapViewBase Level;', 'public HotSpotWorldMapViewBase Level;\n            public MonoBehaviour Camp;')
s=s.replace('private CharacterControllerBattleGround infoCharacter;', 'private CharacterControllerBattleGround infoCharacter;\n        private readonly ConsoleSelectionVisual visual = new ConsoleSelectionVisual();\n        private void OnDestroy() { visual.Dispose(); }\n        private void OnDisable() { visual.Clear(); }')
s=s.replace('if (!value) { HideInfo();', 'if (!value) { visual.Clear(); HideInfo();')
s=s.replace('if (!available || Loading()) { HideInfo();', 'if (!available || Loading()) { visual.Clear(); HideInfo();')
s=s.replace('if (modal != wasModal) { HideInfo();', 'if (modal != wasModal) { visual.Clear(); HideInfo();')
needle='            foreach (var target in targets) positions.Add(target.Value);'
s=s.replace(needle, '''            if (popup == null)
            {
                foreach (var bird in FindObjectsOfType<CharacterControllerCamp>())
                    if (bird.GetModel() != null) AddCamp(bird);
                foreach (var prop in FindObjectsOfType<CampProp>())
                    if (prop.PortCanSelect) AddCamp(prop);
            }
'''+needle)
s=s.replace('private void Add(Collider collider, UIInputTrigger button, CharacterControllerBattleGround character, HotSpotWorldMapViewBase level)', '''private void AddCamp(MonoBehaviour camp)
        {
            var collider = camp.GetComponent<Collider>();
            if (collider == null || targets.Exists(t => t.Collider == collider)) return;
            int count = targets.Count;
            Add(collider, null, null, null);
            if (targets.Count > count) targets[targets.Count - 1].Camp = camp;
        }

        private void Add(Collider collider, UIInputTrigger button, CharacterControllerBattleGround character, HotSpotWorldMapViewBase level)''')
s=s.replace('if (character != null && DIContainerInfrastructure.TutorialMgr.IsCurrentlyLocked', 'if ((character != null || collider.GetComponent<CharacterControllerCamp>() != null || collider.GetComponent<CampProp>() != null) && DIContainerInfrastructure.TutorialMgr.IsCurrentlyLocked')
s=s.replace('            else if (target.Level != null)\n', '''            else if (target.Camp != null)
            {
                target.Camp.gameObject.SendMessage("OnTouchClicked", SendMessageOptions.DontRequireReceiver);
                refreshAt = 0;
            }
            else if (target.Level != null)
''')
s=s.replace('            DrawTarget(Find(focus.Actor), new Color(.1f, .9f, 1f, 1));\n            DrawTarget(Find(focus.Selected), new Color(1f, .85f, .1f, 1));', '''            var current = Find(focus.Selected);
            visual.Select(current != null && current.Level != null ? current.Level.transform : null);
            if (focus.Actor != focus.Selected) DrawTarget(Find(focus.Actor), new Color(.1f, .85f, 1f, 1));
            DrawTarget(current, new Color(1f, 1f, .95f, 1));''')
a=s.index('            Bounds bounds = target.Collider.bounds;',s.index('private void DrawTarget'))
b=s.index('            GUI.color = previous;',a)+len('            GUI.color = previous;')
s=s[:a]+'''            bool character = target.Character != null || target.Camp is CharacterControllerCamp;
            if (character)
            {
                Transform root = target.Character != null ? target.Character.transform : target.Camp.transform;
                visual.DrawOutline(root, target.Camera, color);
                return;
            }
            // The atlas itself distinguishes map nodes. Other controls get a small pointer.
            if (target.Level != null) return;
            Vector3 point = target.Camera.WorldToScreenPoint(target.Collider.bounds.center);
            var previous = GUI.color; GUI.color = color;
            var style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(24, Screen.height / 24), alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(point.x - 18, Screen.height - point.y - 50, 36, 36), "▼", style);
            GUI.color = previous;'''+s[b:]
p.write_text(s)
p=Path('Tools/Prepare-Port.ps1');s=p.read_text();s=s.replace("@('AndroidBackButtonMgr','BattleResultWon'", "@('CampProp','AndroidBackButtonMgr','BattleResultWon'")
needle="    if ($name -eq 'AndroidBackButtonMgr') {"
s=s.replace(needle,"""    if ($name -eq 'CampProp') {
        $changed = Replace-Exact $changed 'private bool m_ClickDisabled;' 'private bool m_ClickDisabled;
    public bool PortCanSelect { get { return m_IsInitialized && m_Model != null && !m_ClickDisabled; } }'
    }
"""+needle)
p.write_text(s)
# Keep import settings identical to the original atlas, with a unique identity.
p=Path('PortOverlay/Assets/EpicPort/Resources/EpicConsole/HotspotsSelected.png.meta')
s=Path('Game/Assets/Texture2D/Hotspots_01.png.meta').read_text().replace('bd69c422a5631ff438d84506d2237ed9','c5a145d845694872846b64267bca7812')
p.write_text(s)
