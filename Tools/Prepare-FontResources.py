"""Derive the 12 missing Resources font prefabs from the supplied lite prefabs and full TTFs."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import uuid

FONTS = (
    ("live_japanesefontassetprovider.assetbundle", "Japanese", "HGSoeiKakupoptai.ttf"),
    ("live_koreanfontassetprovider.assetbundle", "Korean", "HoonSomsatang Regular.ttf"),
    ("live_simplifiedchinesefontassetprovider.assetbundle", "Chinese_Simplified", "FangYuan_Simplified.ttf"),
    ("live_traditionalchinesefontassetprovider.assetbundle", "Chinese_Traditional", "FangYuan_Traditional.ttf"),
)
RESOURCE = Path("Assets/Resources/IBundles")


def sha(data):
    return hashlib.sha256(data).hexdigest().upper()


def prepare(source, destination):
    source, destination = Path(source).resolve(), Path(destination).resolve()
    if source == destination or destination.is_relative_to(source):
        raise ValueError("Font variants must be outside the reference project")
    pending, report = [], []
    for folder, prefix, font in FONTS:
        font_relative = Path("Assets/Font") / font
        font_bytes = (source / font_relative).read_bytes()
        metadata = (source / (str(font_relative) + ".meta")).read_text(encoding="utf-8")
        guids = re.findall(r"^guid: ([0-9a-f]{32})$", metadata, re.M)
        if len(guids) != 1 or not re.search(r"^\s+includeFontData: 1$", metadata, re.M):
            raise ValueError("Full font must have a unique GUID and include its font data")
        if font_bytes[:4] not in (b"\x00\x01\x00\x00", b"OTTO"):
            raise ValueError("Unexpected supplied font file signature")
        for size in ("Small", "Medium", "Large"):
            name = prefix + "_" + size
            original_relative = Path("Assets/Prefab") / (name + "_lite.prefab")
            original = (source / original_relative).read_bytes()
            text = original.decode("utf-8").replace("\r\n", "\n")
            old_name = "  m_Name: " + name + "_lite"
            if text.count(old_name + "\n") != 1:
                raise ValueError("Expected exactly one lite font object name")
            text = text.replace(old_name + "\n", "  m_Name: " + name + "\n")
            pattern = r"(?m)^  mDynamicFont: \{fileID: 12800000, guid: [0-9a-f]{32}, type: [23]\}$"
            if len(re.findall(pattern, text)) != 1:
                raise ValueError("Expected exactly one dynamic font reference")
            text = re.sub(pattern, "  mDynamicFont: {fileID: 12800000, guid: " + guids[0] + ", type: 3}", text)
            # The supplied provider's FromBundle branch resolves this Resources key before its flat-bundle fallback.
            relative = RESOURCE / folder / "Prefab" / (name.lower() + ".prefab")
            guid = uuid.uuid5(uuid.NAMESPACE_URL, "epic-port/resources-font/" + relative.as_posix()).hex
            variant = text.encode("utf-8")
            meta = ("fileFormatVersion: 2\nguid: " + guid + "\n").encode("ascii")
            for path, data in ((relative, variant), (Path(str(relative) + ".meta"), meta)):
                target = destination / path
                if target.exists() and target.read_bytes() != data:
                    raise ValueError(f"Refusing to overwrite other edits: {path}")
                pending.append((target, data))
            report.append({"SourcePrefab": original_relative.as_posix(), "SourcePrefabSHA256": sha(original),
                           "FullFont": font_relative.as_posix(), "FullFontSHA256": sha(font_bytes), "FullFontGUID": guids[0],
                           "Path": relative.as_posix(), "SHA256": sha(variant), "MetaSHA256": sha(meta), "GUID": guid})
    # Validate every existing generated file before creating any of the variants.
    for target, data in pending:
        if target.exists() and target.read_bytes() == data:
            continue
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(data)
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path)
    parser.add_argument("destination", type=Path)
    parser.add_argument("report", type=Path)
    args = parser.parse_args()
    result = prepare(args.source, args.destination)
    args.report.parent.mkdir(parents=True, exist_ok=True)
    args.report.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(f"Prepared {len(result)} derived font prefabs with full TTF references. Reference unchanged.")
