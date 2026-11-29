from pathlib import Path
p=Path('PortOverlay/Assets/EpicPort/Runtime/ConsoleControls.cs');s=p.read_text().replace('if (Loading()) { loadingVisual.Draw(); return; }','if (loadingVisual.DrawStartup()) return;\n            if (Loading()) return;');p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlFlowTests/HostBoundary.cs');s=p.read_text().replace('public class ConsoleLoadingVisual {public void Draw(){}}','public class ConsoleLoadingVisual {public bool DrawStartup()=>false;}');p.write_text(s,encoding='utf-8')
p=Path('Tools/Prepare-Port.ps1');s=p.read_text().replace("@('ShopWindowStateMgr','CampProp'", "@('SceneLoadingMgr','ShopWindowStateMgr','CampProp'")
s=s.replace("    if ($name -eq 'ShopWindowStateMgr') {", """    if ($name -eq 'SceneLoadingMgr') {
        $changed = Replace-Exact $changed 'private bool LoadedFirstTime;' 'private bool LoadedFirstTime;
    public float PortStartupSceneProgress
    {
        get { if (m_LoadedLevels.Count <= 1) return 0; int loaded = 0; foreach (bool ready in m_LoadedLevels.Values) if (ready) loaded++; return (float)loaded / m_LoadedLevels.Count; }
    }'
    }
    if ($name -eq 'ShopWindowStateMgr') {""")
with p.open('w',encoding='utf-8',newline='\r\n') as f:f.write(s)
