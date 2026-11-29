"""Read back the complete upstream push manifest; never write console files."""
import ftplib
import hashlib
import json
import sys
from datetime import datetime, timezone
from pathlib import Path, PurePosixPath

library = Path('/opt/epic-library')
slug = 'epic-port-lab'
manifest = json.loads((library / '.pw' / (slug + '.json')).read_text())
assert manifest['slug'] == slug and manifest['files'], 'Missing successful push manifest'
sys.path.insert(0, '/opt/prospero-win/tools')
from pw_prefix import local_tree, CPU_DLL
assert set(local_tree(library / 'prefixes' / slug)[0]) | {CPU_DLL} <= set(manifest['files']), 'Push manifest is incomplete'
selected = json.loads(Path('/workspace/Reports/orbis-win-complete-prefix-validation.json').read_text())
assert not selected['Blockers'], 'Selected player did not pass local validation'
for entry in selected['Files']:
    assert manifest['files']['drive_c/Games/EpicPortLab/' + entry['Path']] == [entry['Bytes'], entry['SHA256']], 'Push manifest selects another player'
report = {'GeneratedUtc': datetime.now(timezone.utc).isoformat(), 'Status': 'verifying',
          'VerifiedFiles': [], 'VerifiedBytes': 0, 'HardwareGameplayVerified': False}
destination = Path('/workspace/Reports/ps4-full-prefix-readback.json')
try:
    with ftplib.FTP() as ftp:
        ftp.connect('192.168.100.212', 2121, timeout=30)
        ftp.login()
        for key, entry in sorted(manifest['files'].items()):
            relative = PurePosixPath(key)
            assert not relative.is_absolute() and '..' not in relative.parts, 'Unsafe manifest path'
            size, expected = entry
            digest = hashlib.sha256()
            ftp.retrbinary(f'RETR /data/prospero-win/prefixes/{slug}/{key}', digest.update, blocksize=1024 * 1024)
            assert digest.hexdigest() == expected, 'Remote SHA-256 mismatch: ' + key
            report['VerifiedFiles'].append({'Path': key, 'Bytes': size, 'SHA256': expected})
            report['VerifiedBytes'] += size
            if len(report['VerifiedFiles']) % 100 == 0:
                print(f"Verified {len(report['VerifiedFiles'])}/{len(manifest['files'])} remote files", flush=True)
                destination.write_text(json.dumps(report, indent=2))
        profile = bytearray()
        ftp.retrbinary(f'RETR /data/prospero-win/profiles/{slug}.profile', profile.extend)
        assert bytes(profile) == (library / 'profiles' / (slug + '.profile')).read_bytes(), 'Remote profile mismatch'
        report['ProfileSHA256'] = hashlib.sha256(profile).hexdigest()
        report['Status'] = 'all-manifest-files-and-profile-sha256-verified'
except Exception as error:
    report['Status'] = 'failed'
    report['Error'] = str(error)
    raise
finally:
    destination.write_text(json.dumps(report, indent=2))
    print(json.dumps({k: v for k, v in report.items() if k != 'VerifiedFiles'}, indent=2), flush=True)
