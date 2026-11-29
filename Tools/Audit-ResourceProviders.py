"""Check serialized provider lookup keys against local Resources without importing Unity assets."""
import argparse
import json
from pathlib import Path
import re

PROVIDER_GUID = "23bb5db3c4e975ff84291fbc86a14fbd"


def scalar(value):
    value = value.strip()
    if value.startswith('"'):
        return json.loads(value)
    if value.startswith("'") and value.endswith("'"):
        return value[1:-1].replace("''", "'")
    return value


def audit(project):
    project = Path(project).resolve()
    assets = project / "Assets"
    resources = {}
    files = list(assets.rglob("*"))
    for file in files:
        if not file.is_file() or file.suffix == ".meta":
            continue
        relative = file.relative_to(assets)
        parts = relative.parts
        indexes = [i for i, part in enumerate(parts[:-1]) if part.lower() == "resources"]
        if not indexes:
            continue
        key = Path(*parts[indexes[-1] + 1:]).with_suffix("").as_posix().casefold()
        resources.setdefault(key, []).append(file.relative_to(project).as_posix())
    providers, skipped = [], []
    for file in files:
        if file.suffix not in (".unity", ".prefab") or not file.is_file():
            continue
        try:
            text = file.read_text(encoding="utf-8-sig")
        except UnicodeError:
            skipped.append(file.relative_to(project).as_posix())
            continue
        if PROVIDER_GUID not in text:
            continue
        documents = re.findall(r"^--- !u!(\d+) &(-?\d+)\n(.*?)(?=^--- !u!|\Z)", text, re.M | re.S)
        objects = {}
        for kind, identity, body in documents:
            if kind == "1":
                match = re.search(r"^  m_Name: (.*)$", body, re.M)
                if match:
                    objects[identity] = scalar(match[1])
        for kind, identity, body in documents:
            if kind != "114" or ("guid: " + PROVIDER_GUID + ",") not in body:
                continue
            owner = re.search(r"^  m_GameObject: \{fileID: (-?\d+)\}", body, re.M)
            name = objects.get(owner[1] if owner else "", "")
            mode = re.search(r"^  BundleMode: (\d+)$", body, re.M)
            suffix = ".assetbundle" if mode is None or mode[1] == "1" else ".unity3d"
            bundle = "live_" + name.lower() + suffix
            addition = re.search(r"^  PathAddition: (.*)$", body, re.M)
            addition = scalar(addition[1]) if addition else ""
            entries = []
            chunks = re.split(r"^  - NameId: (.*)\n", body, flags=re.M)
            for i in range(1, len(chunks), 2):
                entry_name, entry = scalar(chunks[i]), chunks[i+1]
                type_match = re.search(r"^    AssetLoadingType: (\d+)$", entry, re.M)
                if not type_match:
                    continue
                loading = int(type_match[1])
                deleted = re.search(r"^    DeleteOnBuild: 1$", entry, re.M) is not None
                path = re.search(r"^    Path: (.*)$", entry, re.M)
                path = scalar(path[1]) if path else ""
                candidates, status = [], "unsupported"
                if deleted:
                    status = "excluded"
                elif loading == 0:
                    split = path.rfind("/")
                    if split < 0:
                        status = "invalid-path"
                    else:
                        candidates = [path[:split] + addition + path[split:]]
                elif loading == 1:
                    link = re.search(r"^    AssetLink: \{fileID: (-?\d+)", entry, re.M)
                    status = "memory-link" if link and link[1] != "0" else "missing-memory-link"
                elif loading == 2:
                    candidates = [f"IBundles/{bundle}/Prefab/{entry_name.lower()}", f"IBundles/{bundle}/{entry_name.lower()}"]
                elif loading == 3:
                    status = "streamed-scene"
                resolved = []
                if candidates:
                    for candidate in candidates:
                        if candidate.casefold() in resources:
                            resolved = resources[candidate.casefold()]
                            break
                    status = "resolved" if resolved else "missing-resource"
                entries.append({"Name": entry_name, "LoadingType": loading, "Status": status, "LookupKeys": candidates, "ResolvedFiles": resolved})
            providers.append({"File": file.relative_to(project).as_posix(), "Component": identity, "Name": name, "Entries": entries})
    counts = {}
    for provider in providers:
        for entry in provider["Entries"]:
            counts[entry["Status"]] = counts.get(entry["Status"], 0) + 1
    return {"Scope": "All serialized GenericAssetProvider declarations; includes potentially unused objects and scenes. Build group live from the supplied PC reference.",
            "ResourceKeys": len(resources), "ProviderCount": len(providers), "EntryCounts": counts,
            "DuplicateResourceKeys": {key: value for key, value in resources.items() if len(value) > 1},
            "SkippedNonUtf8Files": skipped, "Providers": providers,
            "Limitations": ["File/key resolution does not prove Unity import, asset type correctness, dependencies, or gameplay reachability.", "Memory links are checked only for nonzero fileID; GUID/fileID resolution is not covered.", "No Unity, desktop gameplay, PS4 build or hardware observation was performed."]}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("project", type=Path)
    parser.add_argument("report", type=Path)
    args = parser.parse_args()
    result = audit(args.project)
    args.report.parent.mkdir(parents=True, exist_ok=True)
    args.report.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({"Providers": result["ProviderCount"], "Entries": result["EntryCounts"], "DuplicateKeys": len(result["DuplicateResourceKeys"]), "SkippedFiles": len(result["SkippedNonUtf8Files"])}))
