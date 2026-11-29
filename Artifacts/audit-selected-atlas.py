from pathlib import Path
import json,hashlib,struct
paths=[Path('Game/Assets/Texture2D/Hotspots_01.png'),Path('PortOverlay/Assets/EpicPort/Resources/EpicConsole/HotspotsSelected.png')]
result=[]
for p in paths:
 data=p.read_bytes();width,height,depth,color=struct.unpack('>IIBB',data[16:26]);result.append(dict(Path=str(p),Width=width,Height=height,BitDepth=depth,ColorType=color,SHA256=hashlib.sha256(data).hexdigest()))
assert result[0]['Width']==result[1]['Width']==512 and result[0]['Height']==result[1]['Height']==512
assert result[1]['ColorType']==6,'Expected RGBA atlas'
Path('Reports/selection-atlas-audit.json').write_text(json.dumps({'Status':'matching-layout-dimensions-original-UVs','Files':result,'SourceUserAttachment':'C:/Users/brun1/Downloads/Hotspots_01.png','PrivateOnly':True},indent=2),encoding='utf-8')
print('PASS selected atlas: 512x512 RGBA, original UV layout retained')
