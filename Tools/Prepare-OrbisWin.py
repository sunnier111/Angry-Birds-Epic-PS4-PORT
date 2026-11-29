"""Validate local inputs for the experimental orbis-win route. No downloads or console writes."""
import argparse
import configparser
import hashlib
import json
from pathlib import Path
import struct

ROOT = Path(__file__).resolve().parents[1]


def pe_architecture(path):
    with path.open('rb') as stream:
        header = stream.read(64)
        if len(header) != 64 or header[:2] != b'MZ':
            raise ValueError('Not a Windows PE executable')
        offset = struct.unpack_from('<I', header, 60)[0]
        stream.seek(offset)
        coff = stream.read(26)
        if len(coff) != 26 or coff[:4] != b'PE\0\0':
            raise ValueError('Missing PE header')
        machine = struct.unpack_from('<H', coff, 4)[0]
        magic = struct.unpack_from('<H', coff, 24)[0]
        if (machine, magic) == (0x8664, 0x20b):
            return 'x86_64'
        if (machine, magic) == (0x14c, 0x10b):
            return 'x86'
        raise ValueError('Unsupported or inconsistent PE architecture')


def sha256(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()


def inspect(game, runtime, library, config):
    blockers = []
    files = []
    executable = game / config['gameExecutable']
    arch = None
    required = [config['gameExecutable'], 'UnityPlayer.dll',
                'EpicPortLab_Data/globalgamemanagers',
                'EpicPortLab_Data/Managed/Assembly-CSharp.dll',
                'MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll']
    for relative in required:
        path = game / relative
        if not path.is_file() or path.stat().st_size == 0:
            blockers.append('Missing Windows Mono player file: ' + relative)
    for path in sorted(game.rglob('*')):
        if path.is_file():
            files.append({'Path': path.relative_to(game).as_posix(),
                          'Bytes': path.stat().st_size, 'SHA256': sha256(path)})
    if executable.is_file():
        try:
            arch = pe_architecture(executable)
            if arch != 'x86_64':
                blockers.append('Expected the current WindowsLab x86_64 build; do not mix architectures.')
        except ValueError as error:
            blockers.append(str(error))
    if not runtime.is_file():
        blockers.append('Pinned orbis-win runtime package is missing.')
    elif sha256(runtime).lower() != config['runtimeSHA256'].lower():
        blockers.append('Runtime package SHA256 differs from the pinned author release.')
    prefix = library / 'prefixes' / config['profileId']
    for relative in ('system.reg', 'user.reg', 'userdef.reg', 'drive_c/windows/system32/ntdll.dll'):
        file = prefix / relative
        if not file.is_file() or file.stat().st_size == 0:
            blockers.append('Incomplete Wine prefix: ' + relative)
    staged_exe = prefix / config['gameDirectoryInPrefix'] / config['gameExecutable']
    if not staged_exe.is_file():
        blockers.append('Windows player has not been staged into the Wine prefix.')
    for file in files:
        staged = prefix / config['gameDirectoryInPrefix'] / file['Path']
        if not staged.is_file():
            blockers.append('Missing staged Windows player file: ' + file['Path'])
        elif staged.stat().st_size != file['Bytes'] or sha256(staged) != file['SHA256']:
            blockers.append('Prefix player file differs from the selected WindowsLab build: ' + file['Path'])
    profile = library / 'profiles' / (config['profileId'] + '.profile')
    if not profile.is_file():
        blockers.append('Missing upstream-compatible application profile; no unverified profile generated.')
    else:
        try:
            parsed = configparser.ConfigParser(interpolation=None, strict=True, inline_comment_prefixes=(';',))
            parsed.read_string(profile.read_text(encoding='utf-8'))
            app = parsed['application']
            expected = 'C:\\Games\\EpicPortLab\\EpicPortLab.exe'
            if app.get('id') != config['profileId'] or app.get('prefix') != config['profileId'] or app.get('executable', '').casefold() != expected.casefold():
                blockers.append('Profile id, prefix or executable does not match EpicPortLab.')
        except (ValueError, KeyError, configparser.Error) as error:
            blockers.append('Malformed application profile: ' + str(error))
    return {'Route': config['route'], 'Status': 'blocked' if blockers else 'inputs-present-unverified',
            'Game': str(game), 'Library': str(library), 'RuntimePackage': str(runtime),
            'Architecture': arch, 'PinnedRelease': config['release'], 'Files': files, 'Blockers': blockers,
            'UnityBuildPerformed': False, 'PrefixCreated': False, 'RuntimeExecuted': False,
            'ConsoleTransferred': False, 'HardwareVerified': False,
            'Limitations': ['Input checks do not validate the upstream profile parser, complete player dependencies, Wine revision, DXVK, Mono compatibility or gameplay.',
                            'Create the prefix with the Wine revision matching the installed runtime release; use upstream tools for transfer, never a symlink-following generic upload.']}


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--game', type=Path, default=ROOT / 'Game/Builds/WindowsLab')
    parser.add_argument('--runtime', type=Path, default=ROOT / 'Toolchains/orbis-win-runtime/IV0000-GLDS10043_00-GLDS100430000000.pkg')
    parser.add_argument('--library', type=Path, default=ROOT / 'Artifacts/orbis-win-library')
    parser.add_argument('--report', type=Path, default=ROOT / 'Reports/orbis-win-preparation.json')
    args = parser.parse_args()
    config = json.loads((ROOT / 'Config/orbis-win.json').read_text(encoding='utf-8'))
    report = inspect(args.game.resolve(), args.runtime.resolve(), args.library.resolve(), config)
    args.report.parent.mkdir(parents=True, exist_ok=True)
    args.report.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps(report, indent=2))
    raise SystemExit(2 if report['Blockers'] else 0)
