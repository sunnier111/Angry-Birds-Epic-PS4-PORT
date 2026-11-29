import importlib.util
from pathlib import Path
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location("provider_audit", ROOT / "Tools/Audit-ResourceProviders.py")
audit = importlib.util.module_from_spec(spec)
spec.loader.exec_module(audit)


class ProviderAuditTests(unittest.TestCase):
    def test_runtime_lookup_priority_case_and_missing_entries(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            resource = root / "Assets/Resources/IBundles/live_test.assetbundle/Prefab"
            resource.mkdir(parents=True)
            (resource / "bird.prefab").write_text("fixture")
            scene = root / "Assets/test.unity"
            scene.write_text("--- !u!1 &1\nGameObject:\n  m_Name: Test\n--- !u!114 &2\nMonoBehaviour:\n  m_GameObject: {fileID: 1}\n  m_Script: {fileID: 1, guid: " + audit.PROVIDER_GUID + ", type: 3}\n  BundleMode: 1\n  AssetInfos:\n  - NameId: Bird\n    AssetLoadingType: 2\n    Path: unused\n    DeleteOnBuild: 0\n  - NameId: Missing\n    AssetLoadingType: 2\n    DeleteOnBuild: 0\n")
            report = audit.audit(root)
            self.assertEqual(report["EntryCounts"], {"resolved": 1, "missing-resource": 1})
            self.assertTrue(report["Providers"][0]["Entries"][0]["ResolvedFiles"][0].endswith("bird.prefab"))

    def test_memory_exclusions_root_path_and_duplicates_are_explicit(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            for folder in ("A", "B"):
                resource = root / "Assets" / folder / "Resources"
                resource.mkdir(parents=True)
                (resource / "same.prefab").write_text("fixture")
            body = "--- !u!1 &1\nGameObject:\n  m_Name: Test\n--- !u!114 &2\nMonoBehaviour:\n  m_GameObject: {fileID: 1}\n  m_Script: {fileID: 1, guid: " + audit.PROVIDER_GUID + ", type: 3}\n  AssetInfos:\n"
            for name, mode, extra in (("linked", 1, "    AssetLink: {fileID: 42}\n"), ("null", 1, "    AssetLink: {fileID: 0}\n"), ("excluded", 2, "    DeleteOnBuild: 1\n"), ("root", 0, "    Path: same\n")):
                body += f"  - NameId: {name}\n    AssetLoadingType: {mode}\n" + extra
            (root / "Assets/test.unity").write_text(body)
            report = audit.audit(root)
            self.assertEqual(report["EntryCounts"], {"memory-link": 1, "missing-memory-link": 1, "excluded": 1, "invalid-path": 1})
            self.assertEqual(len(report["DuplicateResourceKeys"]["same"]), 2)


if __name__ == "__main__":
    unittest.main()
