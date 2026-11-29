from pathlib import Path
import re
s=Path('Game/Assets/Scenes/ContentLoader.unity').read_text()
for id in [59,56,61,79,162,163,164,168,186]:
 m=re.search(r'--- !u!(\d+) &'+str(id)+r'\n([\s\S]*?)(?=--- !u!|\Z)',s)
 if m:
  print(id, '\n'.join(x.strip() for x in m[2].splitlines() if any(k in x for k in ['m_Name:','m_Father:','m_GameObject:','m_IsActive:','m_Children:','fileID: 162','fileID: 168','fileID: 186'])))
