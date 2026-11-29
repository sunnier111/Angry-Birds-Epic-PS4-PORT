from pathlib import Path
p=Path('PortOverlay/Assets/EpicPort/Runtime/ConsoleControls.cs');s=p.read_text()
s=s.replace('public MonoBehaviour Camp; public ConsoleTarget Value;', 'public MonoBehaviour Camp; public UIScrollView Scroll; public ConsoleTarget Value;')
s=s.replace('private CharacterControllerBattleGround infoCharacter;', 'private CharacterControllerBattleGround infoCharacter;\n        private ShopWindowStateMgr lastShop;')
s=s.replace('            bool modal = Confirmation() != null;', '''            var core = DIContainerInfrastructure.GetCoreStateMgr();
            var shop = core == null ? null : core.m_ShopWindow;
            if (shop != lastShop) { visual.Clear(); HideInfo(); focus.Clear(); refreshAt = 0; lastShop = shop; }
            if (shop != null && !shop.PortCanNavigate) { visual.Clear(); refreshAt = 0; return; }
            bool modal = Confirmation() != null;''')
s=s.replace('if (focus.Move(x, y, Time.unscaledTime)) CenterLevel();','if (focus.Move(x, y, Time.unscaledTime)) CenterSelection();')
s=s.replace('var popup = Confirmation(); var drag = DIContainerInfrastructure.CurrentDragController;', 'var popup = Confirmation(); var drag = DIContainerInfrastructure.CurrentDragController;\n            var shop = DIContainerInfrastructure.GetCoreStateMgr().m_ShopWindow;')
s=s.replace('var buttons = popup == null ? FindObjectsOfType<UIInputTrigger>() : popup.GetComponentsInChildren<UIInputTrigger>();','var buttons = popup != null ? popup.GetComponentsInChildren<UIInputTrigger>() : shop != null ? shop.GetComponentsInChildren<UIInputTrigger>() : FindObjectsOfType<UIInputTrigger>();')
s=s.replace('            if (popup == null)\n            {', '            if (popup == null && shop == null)\n            {')
s=s.replace('            if (!onScreen && level == null) return;', '''            var shop = DIContainerInfrastructure.GetCoreStateMgr().m_ShopWindow;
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
            if (!onScreen && level == null && scroll == null) return;''')
s=s.replace('if (onScreen && UICamera.Raycast(point)', 'if (!clippedOffer && onScreen && UICamera.Raycast(point)')
s=s.replace('if (button != null && !UICamera.Raycast(point)) return;', 'if (button != null && !clippedOffer && !UICamera.Raycast(point)) return;')
s=s.replace('Button = button, Character = character, Level = level,', 'Button = button, Character = character, Level = level, Scroll = scroll,')
s=s.replace('private void CenterLevel()', 'private void CenterSelection()')
needle='            if (target != null && target.Level != null && drag != null && drag.PortCanNavigate)'
s=s.replace(needle, '''            if (target != null && target.Scroll != null && target.Scroll.panel != null)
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
'''+needle)
s=s.replace('            var target = Find(focus.Selected); if (target == null) return;', '''            var target = Find(focus.Selected); if (target == null) return;
            if (target.Button != null && target.Scroll != null && (!UICamera.Raycast(target.Camera.WorldToScreenPoint(target.Collider.bounds.center)) || UICamera.lastHit.collider != target.Collider)) return;''')
s=s.replace('DrawTarget(Find(focus.Selected), new Color(1f, 1f, .95f, 1));','DrawTarget(Find(focus.Selected), focus.Actor != 0 && focus.Actor == focus.Selected ? new Color(.1f, .85f, 1f, 1) : new Color(1f, 1f, .95f, 1));')
p.write_text(s,encoding='utf-8')
p=Path('PortOverlay/Assets/EpicPort/Runtime/ConsoleFocusState.cs');s=p.read_text();s=s.replace('        public bool SelectActor()', '''        public static float HorizontalRevealOffset(float left, float right, float viewportLeft, float viewportRight)
        {
            if (right - left > viewportRight - viewportLeft) return (viewportLeft + viewportRight - left - right) * .5f;
            if (left < viewportLeft) return viewportLeft - left;
            if (right > viewportRight) return viewportRight - right;
            return 0;
        }

        public bool SelectActor()''');p.write_text(s,encoding='utf-8')
p=Path('PortOverlay/Assets/EpicPort/Runtime/ConsoleSelectionVisual.cs');s=p.read_text();s=s.replace('material.mainTexture = source.mainTexture;', 'material.SetFloat("_Cutoff", .15f);\n                    material.mainTexture = source.mainTexture;');s=s.replace('material.mainTexture = widget.mainTexture;', 'material.SetFloat("_Cutoff", .5f);\n                material.mainTexture = widget.mainTexture;');s=s.replace('edge.SetColor("_Color", color);','edge.SetColor("_Color", color);\n            edge.SetFloat("_Radius", widgets ? 2f : 1.5f);');p.write_text(s,encoding='utf-8')
p=Path('PortOverlay/Assets/EpicPort/Resources/EpicConsole/SelectionMask.shader');s=p.read_text().replace('_MainTex ("Texture", 2D) = "white" {}','_MainTex ("Texture", 2D) = "white" {} _Cutoff ("Alpha threshold", Float) = .15');s=s.replace('sampler2D _MainTex;','float _Cutoff; sampler2D _MainTex;').replace('step(.15,','step(_Cutoff,');p.write_text(s,encoding='utf-8')
p=Path('PortOverlay/Assets/EpicPort/Resources/EpicConsole/SelectionEdge.shader');s=p.read_text().replace('_Color ("Contour", Color) = (1,1,1,1)','_Color ("Contour", Color) = (1,1,1,1) _Radius ("Radius", Float) = 1.5').replace('sampler2D _MainTex;', 'float _Radius; sampler2D _MainTex;').replace('_MainTex_TexelSize.xy*1.5','_MainTex_TexelSize.xy*_Radius').replace('for(int y=-1;y<=1;y++) for(int x=-1;x<=1;x++) a=max(a,tex2D(_MainTex,i.uv+float2(x,y)*d).a);','for(int n=0;n<16;n++) { float angle=n*0.392699082; a=max(a,tex2D(_MainTex,i.uv+float2(cos(angle),sin(angle))*d).a); }');p.write_text(s,encoding='utf-8')
p=Path('Tools/Prepare-Port.ps1');s=p.read_text();s=s.replace("@('CampProp','AndroidBackButtonMgr'", "@('ShopWindowStateMgr','CampProp','AndroidBackButtonMgr'")
s=s.replace("    if ($name -eq 'CampProp') {", """    if ($name -eq 'ShopWindowStateMgr') {
        $changed = Replace-Exact $changed 'private bool m_leaving;' 'private bool m_leaving;
    public bool PortCanNavigate { get { return !m_leaving && !m_movingToIndex && (m_offerRootAnimation == null || (!m_offerRootAnimation.IsPlaying("ShopOffers_Out") && !m_offerRootAnimation.IsPlaying("ShopOffers_In") && !m_offerRootAnimation.IsPlaying("ShopOffers_Enter") && !m_offerRootAnimation.IsPlaying("ShopOffers_Leave"))); } }'
    }
    if ($name -eq 'CampProp') {""")
with p.open('w',encoding='utf-8',newline='\r\n') as f:f.write(s)
