"""Repair framing in the four supplied live localization files, never their text."""
import argparse
import gzip
import hashlib
import io
import json
import os
from pathlib import Path
import tempfile

LANGUAGES = ("Chinese__Simplified_", "Chinese__Traditional_", "Japanese", "Korean")
LOCAL = Path("Assets/StreamingAssets/local")


def varint(data, position, end=None):
    end = len(data) if end is None else end
    value = 0
    for shift in range(0, 35, 7):
        if position >= end:
            raise ValueError("Truncated length varint")
        byte = data[position]
        position += 1
        value |= (byte & 127) << shift
        if byte < 128:
            if value > 0xFFFFFFFF:
                raise ValueError("Length exceeds uint32")
            return value, position
    raise ValueError("Oversized length varint")


def encode(value):
    output = bytearray()
    while value >= 128:
        output.append((value & 127) | 128)
        value >>= 7
    output.append(value)
    return bytes(output)


def field(data, position, tag, end=None):
    end = len(data) if end is None else end
    if position >= end or data[position] != tag:
        raise ValueError(f"Expected field {tag} at {position}")
    length, start = varint(data, position + 1, end)
    finish = start + length
    if finish > end:
        raise ValueError(f"Field exceeds enclosing message at {position}")
    return data[start:finish], finish


def decode(payload):
    language, position = field(payload, 0, 10)
    language.decode("utf-8", errors="strict")
    pairs = []
    while position < len(payload):
        entry, position = field(payload, position, 18)
        key, p = field(entry, 0, 10)
        value, p = field(entry, p, 18)
        if p != len(entry):
            raise ValueError("Unexpected bytes after dictionary entry")
        key.decode("utf-8", errors="strict")
        value.decode("utf-8", errors="strict")
        pairs.append((key, value))
    if not pairs or len({key for key, _ in pairs}) != len(pairs):
        raise ValueError("Missing or duplicate localization keys")
    return language, pairs


def recover(payload, keys):
    language, language_end = field(payload, 0, 10)
    language.decode("utf-8", errors="strict")
    anchors = []
    for key in keys:
        marker = b"\x0a" + encode(len(key)) + key + b"\x12"
        position = payload.find(marker, language_end)
        if position < 0 or payload.find(marker, position + 1) >= 0:
            raise ValueError("Every reference key must have exactly one unambiguous anchor")
        candidates = []
        for width in range(1, 6):
            start = position - width - 1
            if start < language_end or payload[start] != 18:
                continue
            try:
                declared, end = varint(payload, start + 1, position)
            except ValueError:
                continue
            if end == position and encode(declared) == payload[start + 1:position]:
                candidates.append((start, declared))
        if len(candidates) != 1:
            raise ValueError("Ambiguous or missing entry prefix")
        start, declared = candidates[0]
        length, value_start = varint(payload, position + len(marker))
        anchors.append((start, key, length, value_start, declared))
    anchors.sort()
    if not anchors or anchors[0][0] != language_end:
        raise ValueError("Unrecognized bytes before the first entry")
    output = bytearray(payload[:language_end])
    pairs = []
    value_fixes = entry_fixes = 0
    for i, (start, key, length, value_start, declared) in enumerate(anchors):
        end = anchors[i + 1][0] if i + 1 < len(anchors) else len(payload)
        if value_start > end:
            raise ValueError("Overlapping dictionary entries")
        value = payload[value_start:end]
        text = value.decode("utf-8", errors="strict")
        if any(ord(c) < 32 and c not in "\t\r\n" for c in text):
            raise ValueError("Unexpected control bytes in recovered text")
        body = b"\x0a" + encode(len(key)) + key + b"\x12" + encode(len(value)) + value
        output += b"\x12" + encode(len(body)) + body
        pairs.append((key, value))
        value_fixes += length != len(value)
        entry_fixes += declared != len(body)
    repaired = bytes(output)
    if decode(repaired) != (language, pairs):
        raise ValueError("Repaired payload does not preserve keys, text bytes and order")
    text_hash = hashlib.sha256(b"".join(len(k).to_bytes(4, "little") + k + len(v).to_bytes(4, "little") + v
                                      for k, v in sorted(pairs))).hexdigest().upper()
    return repaired, {"Entries": len(pairs), "ValueLengthFixes": value_fixes,
                      "EntryLengthFixes": entry_fixes, "PreservedTextBytesSHA256": text_hash}


def unpack(data):
    with gzip.GzipFile(fileobj=io.BytesIO(data)) as source:
        result = source.read(64 * 1024 * 1024 + 1)
    if len(result) > 64 * 1024 * 1024:
        raise ValueError("Localization exceeds 64 MiB")
    return result


def repair_project(source, destination):
    source, destination = Path(source).resolve(), Path(destination).resolve()
    if source == destination or destination.is_relative_to(source):
        raise ValueError("The working copy must be separate from the reference")
    _, reference = decode(unpack((source / LOCAL / "live_English.bytes").read_bytes()))
    keys = {key for key, _ in reference}
    pending = []
    for language in LANGUAGES:
        relative = LOCAL / ("live_" + language + ".bytes")
        original = (source / relative).read_bytes()
        payload = unpack(original)
        repaired, details = recover(payload, keys)
        if decode(repaired)[0].decode("utf-8") != language:
            raise ValueError("Language identifier mismatch")
        changed = repaired != payload
        replacement = gzip.compress(repaired, mtime=0) if changed else original
        target = destination / relative
        current = target.read_bytes()
        if current not in (original, replacement):
            raise ValueError(f"Refusing to overwrite other edits: {relative}")
        details.update(Path=str(relative), SourceSHA256=hashlib.sha256(original).hexdigest().upper(),
                       PatchedSHA256=hashlib.sha256(replacement).hexdigest().upper(),
                       TextBytesPreserved=True, PayloadChanged=changed)
        pending.append((target, current, replacement, details))
    # Validate every destination before writing any of the four files.
    for target, current, replacement, _ in pending:
        if current == replacement:
            continue
        if target.read_bytes() != current:
            raise ValueError(f"Working copy changed during repair: {target}")
        temporary = None
        try:
            with tempfile.NamedTemporaryFile(dir=target.parent, prefix=".localization-", delete=False) as output:
                temporary = Path(output.name)
                output.write(replacement)
            os.replace(temporary, target)
        finally:
            if temporary is not None:
                temporary.unlink(missing_ok=True)
    return [details for _, _, _, details in pending]


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path)
    parser.add_argument("destination", type=Path)
    parser.add_argument("report", type=Path)
    arguments = parser.parse_args()
    result = repair_project(arguments.source, arguments.destination)
    arguments.report.parent.mkdir(parents=True, exist_ok=True)
    arguments.report.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(f"Validated {len(result)} localizations; repaired framing without replacing text.")
