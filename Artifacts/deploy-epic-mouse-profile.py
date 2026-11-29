from ftplib import FTP
from pathlib import Path
from io import BytesIO
import hashlib, json, datetime
root = Path(__file__).resolve().parents[1]
remote = '/data/prospero-win/profiles/epic-port-lab.profile'
expected = 'fded91dded6392872bc5023014af0c000ed86c2e1d5f93b0a2b17b3cede46d8c'
candidate = (root/'Artifacts/epic-port-lab-mouse.profile').read_bytes()
sha = lambda data: hashlib.sha256(data).hexdigest()
assert sha(candidate) == '07d1cbfc77c55e8ee5db8378f604a0b0b6d5a2c7c53e0239c9610de5dcc02480'
with FTP() as ftp:
    ftp.connect('192.168.100.212', 2121, timeout=20)
    ftp.login()
    old = BytesIO()
    ftp.retrbinary('RETR '+remote, old.write)
    assert sha(old.getvalue()) == expected, 'Remote baseline changed; aborting'
    (root/'Artifacts/ps4-profile-before-mouse.profile').write_bytes(old.getvalue())
    ftp.storbinary('STOR '+remote, BytesIO(candidate))
    check = BytesIO()
    ftp.retrbinary('RETR '+remote, check.write)
    assert check.getvalue() == candidate, 'Remote read-back mismatch'
report = dict(timeUtc=datetime.datetime.now(datetime.timezone.utc).isoformat(), status='profile-uploaded-readback-verified-hardware-test-pending', remote=remote, beforeSha256=expected, afterSha256=sha(candidate), changedFiles=1, gameFilesChanged=0, savesChanged=0, controls={'leftStick':'mouse pointer','cross':'left mouse button','circle':'escape','options':'escape'}, hardwareTest='pending')
(root/'Reports/ps4-mouse-profile-verified.json').write_text(json.dumps(report, indent=2)+'\n', encoding='utf-8')
print(json.dumps(report))
