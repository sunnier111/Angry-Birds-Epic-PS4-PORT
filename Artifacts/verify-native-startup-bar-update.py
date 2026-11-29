from pathlib import Path
from ftplib import FTP
from io import BytesIO
from datetime import datetime, timezone
import hashlib, json

root = Path(__file__).resolve().parents[1]
before = json.loads((root/'Reports/ps4-sync-before-native-startup-bar.json').read_text())['files']
after = json.loads((root/'Reports/ps4-sync-after-native-startup-bar.json').read_text())['files']
changed = {key: value for key, value in after.items() if before.get(key) != value}
allowed = {'drive_c/Games/EpicPortLab/EpicPortLab_Data/' + name for name in ('Managed/Assembly-CSharp.dll', 'Managed/Assembly-CSharp.pdb', 'boot.config')}
assert set(changed) and set(before) == set(after), 'Unexpected update or deletion'
userdata = {key: value for key, value in before.items() if key.startswith('drive_c/users/') or key in ('system.reg', 'user.reg', 'userdef.reg')}
assert userdata and all(after[key] == value for key, value in userdata.items()), 'User data changed locally'
profile = (root/'Artifacts/epic-port-lab-console.profile').read_bytes()
validation = json.loads((root/'Reports/orbis-win-native-startup-bar-validation.json').read_text())
assert not validation['Blockers']
allowed = {'drive_c/Games/EpicPortLab/' + entry['Path'] for entry in validation['Files']}
assert set(changed) <= allowed, 'Change outside the validated player'
for entry in validation['Files']:
    assert after['drive_c/Games/EpicPortLab/' + entry['Path']] == [entry['Bytes'], entry['SHA256']], 'Transferred build differs from validated player'
verified = {}
with FTP() as ftp:
    ftp.connect('192.168.100.212', 2121, timeout=20); ftp.login()
    for key, expected in (changed | userdata).items():
        result = BytesIO()
        ftp.retrbinary('RETR /data/prospero-win/prefixes/epic-port-lab/' + key, result.write)
        data = result.getvalue()
        assert [len(data), hashlib.sha256(data).hexdigest()] == expected, 'Read-back mismatch: ' + key
        verified[key] = expected
    result = BytesIO()
    ftp.retrbinary('RETR /data/prospero-win/profiles/epic-port-lab.profile', result.write)
    assert result.getvalue() == profile, 'Profile read-back mismatch'
    table = BytesIO()
    ftp.retrbinary('RETR /data/prospero-win/prefixes/epic-port-lab/dosdevices/.pw-symlinks', table.write)
    assert hashlib.sha256(table.getvalue()).hexdigest() == '2038ab1deb13232df5aaf6c4b1a4a7c067a04d020c736d583dbb3468def45337'
report = {'GeneratedUtc': datetime.now(timezone.utc).isoformat(), 'Status': 'native-startup-bar-build-readback-verified', 'ChangedFiles': changed, 'ProfileSHA256': hashlib.sha256(profile).hexdigest(), 'UserDataFilesReadBackVerified': len(userdata), 'PreservedConsoleUserData': True, 'RemovedFiles': 0, 'SaveArchive': 'Artifacts/ps4-save-before-native-startup-bar.tar.gz', 'SaveArchiveSHA256': hashlib.sha256((root/'Artifacts/ps4-save-before-native-startup-bar.tar.gz').read_bytes()).hexdigest(), 'HardwareRetest': 'pending-hardware-test', 'UnchangedAssetsEvidence': 'Reports/ps4-full-prefix-readback.json plus unchanged manifest hashes'}
(root/'Reports/ps4-native-startup-bar-verified.json').write_text(json.dumps(report, indent=2)+'\n', encoding='utf-8')
print(json.dumps(report))



