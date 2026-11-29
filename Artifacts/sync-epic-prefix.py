"""Pinned upstream sync; leave one unreadable, transient runtime diagnostic untouched."""
import json
from pathlib import Path
import sys

sys.path.insert(0, '/opt/prospero-win/tools')
import pw_prefix

PREFIX = '/data/prospero-win/prefixes/epic-port-lab'


class EpicRemote(pw_prefix.FtpRemote):
    def listdir(self, path):
        entries = super().listdir(path)
        # The runtime clears this exec diagnostic at startup; it is not a game save.
        if path == PREFIX and '.pw-exec-refused' in entries:
            entries.pop('.pw-exec-refused')
            pw_prefix.log('Left runtime diagnostic untouched: ' + path + '/.pw-exec-refused')
        return entries


class FakeFtp:
    def cwd(self, path):
        pass

    def mlsd(self):
        return [('.pw-exec-refused', {'type': 'file', 'size': '69'}),
                ('user.reg', {'type': 'file', 'size': '100'})]


test_remote = object.__new__(EpicRemote)
test_remote.ftp = FakeFtp()
assert test_remote.listdir(PREFIX) == {'user.reg': ('file', 100)}
assert '.pw-exec-refused' in test_remote.listdir(PREFIX + '/drive_c/users/prospero')

if __name__ == '__main__':
    target = json.loads(Path('/workspace/Config/target.json').read_text())
    remote = EpicRemote(target['consoleHost'], target['ftpPort'])
    try:
        raise SystemExit(pw_prefix.main(remote=remote))
    finally:
        remote.close()
