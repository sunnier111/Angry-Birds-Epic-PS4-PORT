"""Read back the shop update and prove current user files match the backup."""
import ftplib
import hashlib
import json
import sys
import tarfile
from datetime import datetime, timezone
from pathlib import Path, PurePosixPath

library = Path('/opt/epic-library')
slug = 'epic-port-lab'
manifest = json.loads((library / '.pw' / (slug + '.json')).read_text())
assert manifest['slug'] == slug and manifest['files'], 'Missing successful push manifest'
sys.path.insert(0, '/opt/prospero-win/tools')
from pw_prefix import local_tree, CPU_DLL, to_pc
assert set(local_tree(library / 'prefixes' / slug)[0]) | {CPU_DLL} <= set(manifest['files']), 'Push manifest is incomplete'
selected = json.loads(Path('/workspace/Reports/orbis-win-coin-store-fix-validation.json').read_text())
assert not selected['Blockers'], 'Selected player did not pass local validation'
for entry in selected['Files']:
    assert manifest['files']['drive_c/Games/EpicPortLab/' + entry['Path']] == [entry['Bytes'], entry['SHA256']], 'Push manifest selects another player'

backup = Path('/workspace/Artifacts/ps4-save-before-coin-store-fix-push.tar.gz')
backup_files = {}
with tarfile.open(backup, 'r:gz') as archive:
    for member in archive.getmembers():
        if member.isfile():
            stream = archive.extractfile(member)
            assert stream is not None
            digest = hashlib.sha256()
            while chunk := stream.read(1024 * 1024):
                digest.update(chunk)
            backup_files[member.name] = [member.size, digest.hexdigest()]
for key, expected in backup_files.items():
    if key != 'system.reg':
        assert manifest['files'].get(key) == expected, 'Local prefix no longer matches saved user data: ' + key

previous = json.loads(Path('/workspace/Reports/ps4-sync-after-native-startup-bar.json').read_text())['files']
assert not (set(previous) - set(manifest['files'])), 'Files disappeared from the known prefix'
changed = {key: entry for key, entry in manifest['files'].items() if previous.get(key) != entry}
game_files = {'drive_c/Games/EpicPortLab/' + entry['Path'] for entry in selected['Files']}
assert {key for key in changed if key.startswith('drive_c/Games/EpicPortLab/')} <= game_files, 'Changed game file is outside the selected build'
assert {key for key in changed if key not in game_files} <= set(backup_files), 'Unexpected change outside the selected build and saved user files'
readback = dict(changed)
readback.update({key: manifest['files'][key] for key in backup_files})

report = {'GeneratedUtc': datetime.now(timezone.utc).isoformat(), 'Status': 'verifying',
          'VerifiedFiles': [], 'VerifiedBytes': 0, 'BackupUserFiles': len(backup_files),
          'BackupSHA256': hashlib.sha256(backup.read_bytes()).hexdigest(),
          'ChangedFiles': sorted(changed), 'RemovedFiles': 0,
          'HardwareGameplayVerified': False}
destination = Path('/workspace/Reports/ps4-coin-store-fix-verified.json')
try:
    with ftplib.FTP() as ftp:
        ftp.connect('192.168.100.212', 2121, timeout=30)
        ftp.login()
        for key, entry in sorted(readback.items()):
            relative = PurePosixPath(key)
            assert not relative.is_absolute() and '..' not in relative.parts, 'Unsafe manifest path'
            size, expected = entry
            content = bytearray()
            ftp.retrbinary(f'RETR /data/prospero-win/prefixes/{slug}/{key}', content.extend, blocksize=1024 * 1024)
            assert [len(content), hashlib.sha256(content).hexdigest()] == entry, 'Remote SHA-256 mismatch: ' + key
            if key in backup_files:
                saved = to_pc('system.reg', bytes(content)) if key == 'system.reg' else bytes(content)
                assert [len(saved), hashlib.sha256(saved).hexdigest()] == backup_files[key], 'Console user data differs from its pre-update backup: ' + key
            report['VerifiedFiles'].append({'Path': key, 'Bytes': size, 'SHA256': expected})
            report['VerifiedBytes'] += size
        profile = bytearray()
        ftp.retrbinary(f'RETR /data/prospero-win/profiles/{slug}.profile', profile.extend)
        assert bytes(profile) == (library / 'profiles' / (slug + '.profile')).read_bytes(), 'Remote profile mismatch'
        report['ProfileSHA256'] = hashlib.sha256(profile).hexdigest()
        report['Status'] = 'changed-files-profile-and-saved-user-data-verified'
except Exception as error:
    report['Status'] = 'failed'
    report['Error'] = str(error)
    raise
finally:
    destination.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps({k: v for k, v in report.items() if k != 'VerifiedFiles'}, indent=2), flush=True)
