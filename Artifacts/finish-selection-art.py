from pathlib import Path
p=Path('Tools/Prepare-Port.ps1');s=p.read_text(encoding='utf-8-sig');s=s.replace("@('AndroidBackButtonMgr','BattleResultWon'", "@('CampProp','AndroidBackButtonMgr','BattleResultWon'")
s=s.replace("    if ($name -eq 'AndroidBackButtonMgr') {", """    if ($name -eq 'CampProp') {
        $changed = Replace-Exact $changed 'private bool m_ClickDisabled;' 'private bool m_ClickDisabled;
    public bool PortCanSelect { get { return m_IsInitialized && m_Model != null && !m_ClickDisabled; } }'
    }
    if ($name -eq 'AndroidBackButtonMgr') {""")
p.write_text(s,encoding='utf-8')
p=Path('PortOverlay/Assets/EpicPort/Resources/EpicConsole/HotspotsSelected.png.meta')
p.write_text(Path('Game/Assets/Texture2D/Hotspots_01.png.meta').read_text().replace('bd69c422a5631ff438d84506d2237ed9','c5a145d845694872846b64267bca7812'),encoding='utf-8')
