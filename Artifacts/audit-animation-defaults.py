from pathlib import Path
import re,json
root=Path('Game/Assets')
miss=[]; count=0
for p in list(root.rglob('*.prefab'))+list(root.rglob('*.unity')):
 text=p.read_text(encoding='utf-8-sig',errors='replace')
 if 'mDefaultAnimationName:' not in text:continue
 for block in re.split(r'^--- ',text,flags=re.M):
  m=re.search(r'^  mDefaultAnimationName: (.+)$',block,re.M)
  if not m:continue
  count+=1;default=m.group(1).strip();clips=re.findall(r'^\s+- animationName: (.+)$',block,re.M)
  if default and default not in clips:miss.append({'path':str(p),'default':default,'clips':clips[:12]})
Path('Reports/animation-default-audit.json').write_text(json.dumps({'components':count,'missing':miss},indent=2))
print(json.dumps({'components':count,'missingCount':len(miss),'examples':miss[:6]}))
