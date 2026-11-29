"""Materialize a user-supplied OpenOrbis archive in the private project workspace.

Does not execute archive contents or change global environment variables.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path, PurePosixPath
import tarfile


def main():
    root = Path(__file__).resolve().parent.parent
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("archive", type=Path)
    parser.add_argument("--destination", type=Path, default=root / "Toolchains" / "OpenOrbis-llvm18")
    parser.add_argument("--report", type=Path, default=root / "Reports" / "toolchain-install.json")
    args = parser.parse_args()
    archive_path = args.archive.resolve(strict=True)
    destination = args.destination.resolve()
    if destination.exists():
        raise ValueError(f"Destination already exists; refusing to overwrite: {destination}")
    if not destination.is_relative_to(root):
        raise ValueError("The SDK destination must be inside this project's workspace.")
    with archive_path.open("rb") as source:
        digest = hashlib.file_digest(source, "sha256").hexdigest().upper()
    with tarfile.open(archive_path, "r:gz") as archive:
        members = archive.getmembers()
        seen = set()
        for member in members:
            path = PurePosixPath(member.name)
            if path.is_absolute() or ".." in path.parts or "\\" in member.name or ":" in member.name:
                raise ValueError(f"Unsafe member path: {member.name}")
            if path.parts[:2] != ("OpenOrbis", "PS4Toolchain"):
                raise ValueError(f"Unexpected archive root: {member.name}")
            if not (member.isfile() or member.isdir()):
                raise ValueError(f"Unsupported member type: {member.name}")
            key = os.path.normcase(str(path)).casefold()
            if key in seen:
                raise ValueError(f"Duplicate or case-colliding archive member: {member.name}")
            seen.add(key)
        names = {member.name for member in members if member.isfile()}
        required = ["README.md", "link.x", "lib/libc.a", "lib/libc++.a", "lib/crt1.o", "bin/windows/create-fself.exe"]
        for suffix in required:
            if "OpenOrbis/PS4Toolchain/" + suffix not in names:
                raise ValueError(f"Missing SDK component: {suffix}")
        destination.mkdir(parents=True, exist_ok=False)
        archive.extractall(destination, members=members, filter="data")
        sdk = destination / "OpenOrbis" / "PS4Toolchain"
        report = {
            "Archive": str(archive_path), "SHA256": digest, "SdkRoot": str(sdk),
            "Entries": len(members), "Files": sum(m.isfile() for m in members),
            "UncompressedBytes": sum(m.size for m in members if m.isfile()),
            "IncludesCompiler": any(PurePosixPath(n).name in ("clang", "clang.exe", "clang++", "clang++.exe") for n in names),
            "IncludesUnityExportBackend": any("PS4Support" in n or PurePosixPath(n).name in ("UnityPlayer.dll", "UnityPlayer.so") for n in names),
            "ArchiveProgramsExecuted": False,
            "Extraction": "completed", "BuildOrHardwareVerification": "not performed by this installer",
        }
    args.report.parent.mkdir(parents=True, exist_ok=True)
    args.report.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(report, indent=2))


if __name__ == "__main__":
    main()
