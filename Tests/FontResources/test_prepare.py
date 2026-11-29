import importlib.util
import hashlib
from pathlib import Path
import tempfile
import unittest
import re

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location("prepare_fonts", ROOT / "Tools/Prepare-FontResources.py")
fonts = importlib.util.module_from_spec(spec)
spec.loader.exec_module(fonts)


def audit_runtime_links(source, target, rows):
    source, target = Path(source), Path(target)
    scene = source / "Assets/Scenes/ContentLoader.unity"
    text = scene.read_text(encoding="utf-8")
    documents = re.findall(r"^--- !u!(\d+) &(\d+)\n(.*?)(?=^--- !u!|\Z)", text, re.M | re.S)
    objects = {identity: re.search(r"^  m_Name: (.+)$", body, re.M).group(1)
               for kind, identity, body in documents if kind == "1"}
    keys, providers = set(), []
    for kind, _, body in documents:
        if kind != "114" or "guid: 23bb5db3c4e975ff84291fbc86a14fbd," not in body:
            continue
        name = objects[re.search(r"m_GameObject: \{fileID: (\d+)\}", body).group(1)]
        if not name.endswith("FontAssetProvider"):
            continue
        assert re.search(r"^  BundleMode: 1$", body, re.M)
        entries = re.findall(r"^  - NameId: ([^\n]+)\n    AssetLoadingType: (\d+)", body, re.M)
        assert len(entries) == 3 and all(mode == "2" for _, mode in entries)
        providers.append(name)
        keys.update("IBundles/live_" + name.lower() + ".assetbundle/Prefab/" + entry.lower() for entry, _ in entries)
    code = (source / "Assets/Scripts/Assembly-CSharp/GenericAssetProvider.cs").read_text(encoding="utf-8")
    assert 'Resources.Load($"IBundles/{m_AssetbundleFileName}/Prefab/{key}")' in code
    actual = {row["Path"].removeprefix("Assets/Resources/").removesuffix(".prefab") for row in rows}
    assert len(providers) == 4 and len(keys) == 12 and keys == actual
    for row in rows:
        data = (target / row["Path"]).read_bytes()
        assert fonts.sha(data) == row["SHA256"]
        assert ("mDynamicFont: {fileID: 12800000, guid: " + row["FullFontGUID"] + ", type: 3}").encode() in data
    component = text.split("guid: 0843f9a9adfb29cba63dc1ef26a38761,", 1)[1].split("\n--- !u!", 1)[0]
    groups = re.split(r"^  - m_Language: ([^\n]+)\n", component, flags=re.M)
    base_sets = {groups[i]: set(re.findall(r"^\s+- m_Font: \{fileID: [0-9]+, guid: ([0-9a-f]{32}),", groups[i+1], re.M)) for i in range(1, len(groups), 2)}
    assert len(base_sets) == 5 and all(len(values) == 7 for values in base_sets.values())
    assert len({tuple(sorted(values)) for values in base_sets.values()}) == 1
    return {"SceneSHA256": hashlib.sha256(scene.read_bytes()).hexdigest().upper(), "FontProviders": sorted(providers),
            "FirstRuntimeLookupKeys": sorted(keys), "ResolvedVariants": 12, "LoadingType": "FromBundle (2), Resources IBundles adapter",
            "LanguageSets": {key: len(value) for key, value in base_sets.items()}, "SharedBaseFontTargets": 7,
            "Verified": True, "UnityImported": False, "GlyphRenderingAndCoverageTested": False,
            "Limitation": "Static scene/provider/resource/TTF-reference checks; not a Unity import, glyph render, or PS4 observation."}


class FontTests(unittest.TestCase):
    def setUp(self):
        self.temporary = tempfile.TemporaryDirectory()
        self.addCleanup(self.temporary.cleanup)
        self.source = Path(self.temporary.name) / "source"
        self.target = Path(self.temporary.name) / "game"
        (self.source / "Assets/Font").mkdir(parents=True)
        (self.source / "Assets/Prefab").mkdir(parents=True)
        for i, (_, prefix, font) in enumerate(fonts.FONTS):
            (self.source / "Assets/Font" / font).write_bytes(b"\x00\x01\x00\x00fixture")
            (self.source / "Assets/Font" / (font + ".meta")).write_text(f"guid: {i + 1:032x}\n  includeFontData: 1\n")
            for size in ("Small", "Medium", "Large"):
                (self.source / "Assets/Prefab" / (prefix + "_" + size + "_lite.prefab")).write_text(
                    "  m_Name: " + prefix + "_" + size + "_lite\n  mDynamicFont: {fileID: 12800000, guid: " + "a" * 32 + ", type: 2}\n")

    def test_twelve_variants_preserve_source_and_are_repeatable(self):
        before = {p: p.read_bytes() for p in self.source.rglob("*") if p.is_file()}
        report = fonts.prepare(self.source, self.target)
        self.assertEqual(len(report), 12)
        self.assertEqual(len({row["GUID"] for row in report}), 12)
        self.assertEqual(fonts.prepare(self.source, self.target), report)
        self.assertEqual({p: p.read_bytes() for p in before}, before)
        for row in report:
            data = (self.target / row["Path"]).read_bytes()
            self.assertEqual(fonts.sha(data), row["SHA256"])
            self.assertIn(row["FullFontGUID"].encode(), data)
            self.assertNotIn(b"_lite", data)

    def test_an_edited_variant_blocks_all_writes(self):
        report = fonts.prepare(self.source, self.target)
        missing = self.target / report[0]["Path"]
        missing.unlink()
        edited = self.target / report[-1]["Path"]
        edited.write_bytes(b"user edit")
        with self.assertRaises(ValueError):
            fonts.prepare(self.source, self.target)
        self.assertFalse(missing.exists())
        self.assertEqual(edited.read_bytes(), b"user edit")

    def test_reference_or_missing_embedded_font_is_rejected(self):
        with self.assertRaises(ValueError):
            fonts.prepare(self.source, self.source)
        font = self.source / "Assets/Font" / (fonts.FONTS[-1][2] + ".meta")
        font.write_text(font.read_text().replace("includeFontData: 1", "includeFontData: 0"))
        with self.assertRaises(ValueError):
            fonts.prepare(self.source, self.target)
        self.assertFalse(self.target.exists())

    @unittest.skipUnless(Path(r"C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp").is_dir(), "Requires the user's reference project")
    def test_real_scene_uses_the_generated_resources_lookup_keys(self):
        source = Path(r"C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp")
        rows = fonts.prepare(source, self.target)
        audit = audit_runtime_links(source, self.target, rows)
        self.assertTrue(audit["Verified"])
        self.assertEqual(audit["ResolvedVariants"], 12)


if __name__ == "__main__":
    unittest.main()
