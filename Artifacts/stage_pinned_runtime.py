import ftplib
import hashlib
import json
from datetime import datetime, timezone
from pathlib import Path

root = Path(__file__).resolve().parents[1]
config = json.loads((root / 'Config/orbis-win.json').read_text(encoding='utf-8'))
target = json.loads((root / 'Config/target.json').read_text(encoding='utf-8'))
package = root / 'Toolchains/orbis-win-runtime' / config['runtimePackage']
expected = config['runtimeSHA256'].lower()
with package.open('rb') as stream:
    assert hashlib.file_digest(stream, 'sha256').hexdigest() == expected, 'Local package hash mismatch'
remote = '/data/pkg/' + config['runtimePackage']
temporary = remote + '.epic-port-lab.part'
report = {'GeneratedUtc': datetime.now(timezone.utc).isoformat(),
          'Remote': remote, 'ExpectedSHA256': expected, 'Bytes': package.stat().st_size,
          'Status': 'starting', 'Installed': False, 'GameTransferred': False,
          'Observation': 'Runtime package staging only; this is not the Epic game port.'}
try:
    with ftplib.FTP() as ftp:
        ftp.connect(target['consoleHost'], target['ftpPort'], timeout=30)
        ftp.login()
        names = {Path(name).name for name in ftp.nlst('/data/pkg')}
        assert Path(remote).name not in names, 'Existing package preserved'
        assert Path(temporary).name not in names, 'Existing partial transfer preserved'
        print('Uploading pinned runtime package; existing console files are preserved.', flush=True)
        with package.open('rb') as stream:
            ftp.storbinary('STOR ' + temporary, stream, blocksize=1024 * 1024)
        ftp.voidcmd('TYPE I')
        assert ftp.size(temporary) == package.stat().st_size, 'Remote size mismatch'
        digest = hashlib.sha256()
        ftp.retrbinary('RETR ' + temporary, digest.update, blocksize=1024 * 1024)
        report['RemoteSHA256'] = digest.hexdigest()
        assert digest.hexdigest() == expected, 'Remote package hash mismatch'
        names = {Path(name).name for name in ftp.nlst('/data/pkg')}
        assert Path(remote).name not in names, 'Destination appeared during transfer; preserved'
        ftp.rename(temporary, remote)
        report['Status'] = 'runtime-staged-hash-verified'
except Exception as error:
    report['Status'] = 'failed'
    report['Error'] = str(error)
    raise
finally:
    (root / 'Reports/runtime-ftp-staging.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
    print(json.dumps(report, indent=2), flush=True)
