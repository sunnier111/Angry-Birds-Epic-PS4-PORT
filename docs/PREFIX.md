# Building the Wine prefix

The PS4 package starts a Windows player through orbis-win, so it needs a **win64 Wine
prefix** on the console at:

```
/data/prospero-win/prefixes/epic-port-lab
```

That prefix is built once on a Linux x86_64 host with the orbis-win tooling. A copy of it
travels inside the setup package, which installs it on the console the first time its tile
is started; the prefix is never built on the console itself. Two things need it:

- a console that already runs the port the older way, where the prefix lives on the console
  and the game package only adds the player and the runtime;
- building the setup package, which carries a copy of the prefix and installs it once
  (that copy is pulled back from a console with `Tools/Pull-ConsolePrefix.ps1`).

This page is the procedure actually used for this port; `Artifacts/prepare-epic-prefix.sh`
is the executable version of steps 2–4 and stays authoritative if the two ever disagree.

## What ends up inside

| Part | Detail |
|------|--------|
| Wine registry and system files | `system.reg`, `user.reg`, `userdef.reg`, `drive_c/windows/system32/ntdll.dll`, `drive_c/windows/syswow64/ntdll.dll` |
| User | `drive_c/users/prospero` (the runtime runs as `prospero`) |
| Game | `drive_c/Games/EpicPortLab` — the WindowsLab player built by `Tools/Build-Port.ps1 -Target WindowsLab` (792 files) |
| Graphics | DXVK 2.6.2 x64: `d3d8.dll`, `d3d9.dll`, `d3d10core.dll`, `d3d11.dll`, `dxgi.dll` in `system32` |
| Profile | `epic-port-lab.profile` in the library's `profiles/` directory |

Result: about 1.9 GB, roughly 2600 files. Saves created later live inside this prefix, in
the game's `LocalLow` directory — that is why a backup of the prefix is a backup of the
save.

## 1. Host requirements

- Linux x86_64 with Docker (the development host used container `epic-wine-lab`).
- An orbis-win checkout at `/opt/prospero-win`, pinned to commit
  `2e7f5a52641047a7079cacdc0dd7a6d514e6a3fc`, with its Wine host source at
  `490f6d5dcbb2a5047345b8af88d114bbcaad69a8`.
- Wine built from that source (11.17 in the development run); the script asserts
  `/opt/prospero-win/.deps/wine-host/install/usr/bin/wine` exists and is executable.
- DXVK 2.6.2 unpacked at `/opt/dxvk/dxvk-2.6.2/x64/`.
- This repository at `/workspace`, with a finished WindowsLab build in
  `Game/Builds/WindowsLab` (see the README build steps).
- Upstream project: <https://github.com/plastikman/orbis-win> (release v0.0.9 is what the
  PS4 runtime package in `Config/orbis-win.json` refers to).

The script stops on every one of those checks rather than guessing.

## 2. Create the prefix and initialize Wine

Create the runtime user and an empty prefix directory, then run `wineboot` under a virtual
display so it can finish without a screen:

```sh
useradd --create-home prospero            # skip if it exists
install -d -o prospero -g prospero /opt/epic-library/prefixes/epic-port-lab

runuser -u prospero -- env USER=prospero LOGNAME=prospero WINEARCH=win64 \
    WINEPREFIX=/opt/epic-library/prefixes/epic-port-lab WINEDEBUG=-all \
    WINEDLLOVERRIDES='winemenubuilder.exe=d;mshtml=;mscoree=' \
    xvfb-run -a /opt/prospero-win/.deps/wine-host/install/usr/bin/wine wineboot --init

runuser -u prospero -- env WINEPREFIX=/opt/epic-library/prefixes/epic-port-lab \
    /opt/prospero-win/.deps/wine-host/install/usr/bin/wineserver -w
```

Then prove it is a real prefix before putting anything into it:

```sh
P=/opt/epic-library/prefixes/epic-port-lab
test -s "$P/system.reg" && test -s "$P/user.reg" && test -s "$P/userdef.reg"
test -s "$P/drive_c/windows/system32/ntdll.dll"
test -s "$P/drive_c/windows/syswow64/ntdll.dll"
test -d "$P/drive_c/users/prospero"
```

All five must pass. A prefix without the `syswow64` ntdll is a win32 prefix and the runtime
will refuse it.

## 3. Add the player, DXVK and the profile

```sh
P=/opt/epic-library/prefixes/epic-port-lab

install -d "$P/drive_c/Games/EpicPortLab"
cp -a /workspace/Game/Builds/WindowsLab/. "$P/drive_c/Games/EpicPortLab/"

for dll in d3d8 d3d9 d3d10core d3d11 dxgi; do
    cp "/opt/dxvk/dxvk-2.6.2/x64/$dll.dll" "$P/drive_c/windows/system32/"
done

install -d /opt/epic-library/profiles
cp /workspace/Artifacts/orbis-win-library/profiles/epic-port-lab.profile /opt/epic-library/profiles/
```

Use a **fresh** prefix for the console. Do not copy a prefix that was used for desktop
testing: it carries test saves and a registry state that the console run was never
validated against.

## 4. Validate the prefix locally

```sh
python3 /workspace/Tools/Prepare-OrbisWin.py \
    --library /opt/epic-library \
    --report /workspace/Reports/orbis-win-complete-prefix-validation.json
```

Expected: no blockers, `x86_64`, and all 792 player files accounted for. This is a local
check only — it says nothing about the console.

## 5. Push the prefix to the console

Start GoldHEN's FTP server, then push from the same container:

```sh
python3 pw_prefix.py push epic-port-lab --library /opt/epic-library \
  --host <CONSOLE_IP> --port 2121 \
  --cpu-dll /opt/prospero-win/.deps/wine-host/build/dlls/wowprospero/x86_64-windows/wowprospero.dll
```

Notes from the real run:

- `pw_prefix.py` lives in the orbis-win tools (`/opt/prospero-win/tools`).
- Do not add `--force`, `--delete` or `--trust-size`. The push refuses to clobber data it
  did not create, which is what protects the console's existing games and saves.
- Progress is tracked in `/opt/epic-library/.pw/epic-port-lab.json`. The push is
  resumable: after an interruption, stop the old run, check that nothing else is pushing,
  then repeat the same command. Never run two pushes at once.
- Expect a long transfer — 1.9 GB over the console's FTP.

## 6. Verify what landed on the console

```sh
python3 /workspace/Artifacts/verify-console-prefix.py
```

It reads the whole manifest back over FTP, compares every file's SHA-256, the 792 player
files, and the profile, and writes `Reports/ps4-full-prefix-readback.json`. A good result
looks like:

```
"Status": "all-manifest-files-and-profile-sha256-verified"
"VerifiedFiles": <count>   "VerifiedBytes": 1935339470
```

Only after that does it make sense to install the PKG and launch the game.

## 7. Back up or restore the prefix

The same `sync-epic-prefix.py` wrapper pulls the prefix back to the library:

```sh
python3 /workspace/Artifacts/sync-epic-prefix.py pull
```

It deliberately leaves the runtime's own transient diagnostic files alone and excludes
nothing else, so a pull is a faithful copy. Use it instead of a hand-written `lftp`
mirror — the ad-hoc adapter that skipped files was abandoned for a reason.

Keep the pulled copy separate from any other profile you care about; this prefix is the
console's state, not a scratch area.
