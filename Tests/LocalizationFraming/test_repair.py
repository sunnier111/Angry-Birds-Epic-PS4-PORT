import gzip
import importlib.util
from pathlib import Path
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location("repair_localization", ROOT / "Tools/Repair-LocalizationFraming.py")
repair = importlib.util.module_from_spec(spec)
spec.loader.exec_module(repair)


def payload(language, pairs, corrupt=False):
    result = b"\x0a" + repair.encode(len(language)) + language
    for key, value in pairs:
        length = 1 if corrupt else len(value)
        entry = b"\x0a" + repair.encode(len(key)) + key + b"\x12" + repair.encode(length) + value
        result += b"\x12" + repair.encode(1 if corrupt else len(entry)) + entry
    return result


class FramingTests(unittest.TestCase):
    def setUp(self):
        self.pairs = [(b"first_key", ("日本語" * 60).encode()), (b"second_key", "下一行\n文字".encode())]
        self.keys = {key for key, _ in self.pairs}

    def test_recovers_text_order_and_multibyte_lengths(self):
        good = payload(b"Japanese", self.pairs)
        fixed, report = repair.recover(payload(b"Japanese", self.pairs, corrupt=True), self.keys)
        self.assertEqual(fixed, good)
        self.assertEqual(repair.decode(fixed), (b"Japanese", self.pairs))
        self.assertEqual(report["ValueLengthFixes"], 2)
        self.assertEqual(repair.recover(fixed, self.keys)[0], fixed)

    def test_valid_payload_is_byte_identical(self):
        good = payload(b"Japanese", self.pairs)
        fixed, report = repair.recover(good, self.keys)
        self.assertEqual(fixed, good)
        self.assertEqual(report["EntryLengthFixes"], 0)

    def test_rejects_missing_duplicate_or_nontext_data(self):
        for pairs in (self.pairs[:1], self.pairs + self.pairs[:1], [(b"first_key", b"\xff"), self.pairs[1]]):
            with self.subTest(pairs=pairs), self.assertRaises(ValueError):
                repair.recover(payload(b"Japanese", pairs, corrupt=True), self.keys)
        with self.assertRaises(ValueError):
            repair.recover(payload(b"Japanese", self.pairs) + b"\x1a\x01x", self.keys)

    def test_unrelated_edit_prevents_all_file_writes(self):
        with tempfile.TemporaryDirectory() as directory:
            source, target = Path(directory) / "source", Path(directory) / "game"
            for root in (source, target):
                (root / repair.LOCAL).mkdir(parents=True)
                (root / repair.LOCAL / "live_English.bytes").write_bytes(gzip.compress(payload(b"English", self.pairs)))
                for language in repair.LANGUAGES:
                    (root / repair.LOCAL / ("live_" + language + ".bytes")).write_bytes(gzip.compress(payload(language.encode(), self.pairs, corrupt=True)))
            edited = target / repair.LOCAL / "live_Korean.bytes"
            edited.write_bytes(b"user edit")
            before = {p: p.read_bytes() for p in (target / repair.LOCAL).iterdir()}
            with self.assertRaises(ValueError):
                repair.repair_project(source, target)
            self.assertEqual({p: p.read_bytes() for p in before}, before)

    @unittest.skipUnless(Path(r"C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp").is_dir(), "Requires the user's reference game")
    def test_real_files_keep_all_keys_and_western_payloads(self):
        local = Path(r"C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp") / repair.LOCAL
        _, english = repair.decode(repair.unpack((local / "live_English.bytes").read_bytes()))
        keys = {key for key, _ in english}
        self.assertEqual(len(keys), 5662)
        for file in local.glob("live_*.bytes"):
            if "Container" in file.name or "LocaBalancing" in file.name:
                continue
            with self.subTest(file=file.name):
                original = repair.unpack(file.read_bytes())
                fixed, details = repair.recover(original, keys)
                self.assertEqual(len(repair.decode(fixed)[1]), 5662)
                is_repaired = any(file.name == "live_" + language + ".bytes" for language in repair.LANGUAGES)
                self.assertEqual(fixed != original, is_repaired)
                self.assertEqual(details["ValueLengthFixes"] > 0, is_repaired)


if __name__ == "__main__":
    unittest.main()
