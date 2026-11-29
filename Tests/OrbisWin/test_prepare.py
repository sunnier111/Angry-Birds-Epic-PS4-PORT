import importlib.util
import json
from pathlib import Path
import shutil
import struct
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('orbis_prepare', ROOT / 'Tools/Prepare-OrbisWin.py')
tool = importlib.util.module_from_spec(spec)
spec.loader.exec_module(tool)


class PreparationTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        root = Path(self.temp.name)
        self.game, self.runtime, self.library = root / 'game', root / 'runtime.pkg', root / 'library'
        self.config = json.loads((ROOT / 'Config/orbis-win.json').read_text())
        # All files are synthetic. No player, runtime or console execution.
        self.runtime.write_bytes(b'synthetic package fixture')
        self.config['runtimeSHA256'] = tool.sha256(self.runtime)
        header = bytearray(90)
        header[:2] = b'MZ'
        struct.pack_into('<I', header, 60, 64)
        header[64:68] = b'PE\0\0'
        struct.pack_into('<H', header, 68, 0x8664)
        struct.pack_into('<H', header, 88, 0x20b)
        for relative in ('EpicPortLab.exe', 'UnityPlayer.dll', 'EpicPortLab_Data/globalgamemanagers',
                         'EpicPortLab_Data/Managed/Assembly-CSharp.dll', 'MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll'):
            path = self.game / relative
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(header if path.suffix == '.exe' else b'fixture')
        self.prefix = self.library / 'prefixes/epic-port-lab'
        for relative in ('system.reg', 'user.reg', 'userdef.reg', 'drive_c/windows/system32/ntdll.dll'):
            path = self.prefix / relative
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(b'fixture')
        self.staged = self.prefix / 'drive_c/Games/EpicPortLab/EpicPortLab.exe'
        shutil.copytree(self.game, self.staged.parent)
        self.profile = self.library / 'profiles/epic-port-lab.profile'
        self.profile.parent.mkdir(parents=True)
        self.profile.write_text('[application]\nid=epic-port-lab\nprefix=epic-port-lab\nexecutable=C:\\Games\\EpicPortLab\\EpicPortLab.exe\n')

    def inspect(self):
        return tool.inspect(self.game, self.runtime, self.library, self.config)

    def test_present_inputs_never_claim_hardware_success(self):
        result = self.inspect()
        self.assertEqual(result['Status'], 'inputs-present-unverified')
        self.assertFalse(result['HardwareVerified'] or result['RuntimeExecuted'] or result['ConsoleTransferred'])

    def test_wrong_package_is_rejected(self):
        self.runtime.write_bytes(b'changed')
        self.assertTrue(any('SHA256' in b for b in self.inspect()['Blockers']))

    def test_invalid_executable_is_rejected(self):
        (self.game / 'EpicPortLab.exe').write_bytes(b'not a PE')
        self.assertTrue(any('PE executable' in b for b in self.inspect()['Blockers']))

    def test_stale_staged_executable_is_rejected(self):
        self.staged.write_bytes(b'old build')
        self.assertTrue(any('differs' in b for b in self.inspect()['Blockers']))

    def test_missing_staged_unity_runtime_is_rejected(self):
        (self.staged.parent / 'UnityPlayer.dll').unlink()
        self.assertEqual(self.inspect()['Status'], 'blocked')

    def test_stale_staged_managed_assembly_is_rejected(self):
        (self.staged.parent / 'EpicPortLab_Data/Managed/Assembly-CSharp.dll').write_bytes(b'old assembly')
        self.assertEqual(self.inspect()['Status'], 'blocked')

    def test_missing_additional_player_asset_is_rejected(self):
        (self.game / 'EpicPortLab_Data/sharedassets0.assets').write_bytes(b'new asset')
        self.assertEqual(self.inspect()['Status'], 'blocked')

    def test_profile_cannot_select_another_game(self):
        self.profile.write_text('[application]\nid=another\nprefix=another\nexecutable=C:\\Other.exe\n')
        self.assertTrue(any('does not match' in b for b in self.inspect()['Blockers']))

    def test_incomplete_prefix_is_rejected(self):
        (self.prefix / 'system.reg').unlink()
        self.assertTrue(any('Incomplete Wine prefix' in b for b in self.inspect()['Blockers']))


if __name__ == '__main__':
    suite = unittest.defaultTestLoader.loadTestsFromTestCase(PreparationTests)
    result = unittest.TextTestRunner(verbosity=2).run(suite)
    (ROOT / 'Reports/orbis-win-checks.json').write_text(json.dumps({
        'Checks': result.testsRun, 'Failures': len(result.failures) + len(result.errors),
        'Scope': 'Synthetic local input validation only; no upstream profile parser, real Wine, player or console execution'
    }, indent=2) + '\n')
    raise SystemExit(not result.wasSuccessful())
