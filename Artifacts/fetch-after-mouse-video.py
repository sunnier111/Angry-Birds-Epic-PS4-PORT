from pathlib import Path
from ftplib import FTP
root=Path.cwd()
with FTP() as f:
 f.connect('192.168.100.212',2121,timeout=15); f.login()
 with (root/'Reports/ps4-after-mouse-video.log').open('wb') as out:
  f.retrbinary('RETR /data/prospero-win/prefixes/epic-port-lab/drive_c/users/prospero/AppData/LocalLow/PS4PortLab/EpicPortLab/Player.log',out.write)
print('Player.log saved')
