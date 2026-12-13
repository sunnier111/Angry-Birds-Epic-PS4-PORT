# Angry Birds Epic — PS4 Port

An experimental port of Angry Birds Epic to a PS4 homebrew environment (HEN/GoldHEN),
built from an offline-modified PC decompilation on **Unity 2021.3.6f1**.

The game is not rebuilt as a native Unity PS4 title. A WindowsLab Mono player is
packed into a single `.pkg` and started through an experimental orbis-win runtime on
the console. That route is unusual and unfinished: see **Status** below for what has
actually been verified.

## Route

```
eboot.bin (OpenOrbis launcher)
  → sceSystemServiceLoadExec
  → embedded orbis-win runtime (Wine)
  → WindowsLab Mono player (Game/)
  → port overlay (PortOverlay/)
```

Preparation, Unity build and PKG packaging are scripted and repeatable
(`Tools/Prepare-Port.ps1` guards against overwriting diverged files).

## What is included

- `Tools/` — preparation scripts, Unity build wrapper, single-PKG builder, audits, helpers.
- `PortOverlay/` — console overlay: focus navigation, input driver, selection outlines,
  level-info overlay, local save files.
- `Game/` — the adapted Unity project: game scripts, assets and the prepared WindowsLab player.
- `Tests/` — host-side checks for pointer, input bridge, storage, profile lifecycle,
  local assets, localization flow and Unity API compile.
- `Artifacts/` — the current PS4 package `AngryBirdsEpic-PS4-OnePkg-30.pkg` and build metadata.
- `Reports/` — exact verification records, including failures.
- `docs/` — handoff notes, route analysis, console run procedure.
- `graphify-out/` — knowledge graph of the project and its route report.

## Requirements

- Unity **2021.3.6f1** with WindowsStandaloneSupport. Do not upgrade the engine silently:
  the reference project and the overlay are pinned to it.
- An offline reference copy of the game used to produce `Game/`
  (this repository does not ship that reference).
- The OpenOrbis toolchain and the orbis-win runtime (not included; supply your own).
- A PS4 with GoldHEN, plus FTP for transferring the package.
- The Wine prefix is not a requirement of your own: the package carries one and unpacks it
  on first launch. Building that package needs a prefix to pack, which
  `Tools/Pull-ConsolePrefix.ps1` copies from a console that already has one.

## Build

```powershell
.\Tools\Prepare-Port.ps1
dotnet run --project Tests/PointerTests
.\Tools\Build-Port.ps1 -Target WindowsLab -UnityEditorPath <Unity 2021.3.6f1 Editor>
.\Tools\Pull-ConsolePrefix.ps1 -ConsoleHost <CONSOLE_IP>
.\Tools\Build-StandaloneLauncherPkg.ps1 -PackagePath Artifacts\AngryBirdsEpic-PS4-OnePkg.pkg
```

`Prepare-Port` refuses to overwrite foreign edits in adapted files and is idempotent.
The PKG builder writes `launcher.oelf` separately, asserts the SELF magic of `eboot.bin`
and validates the package with `PkgTool`.

## Install on a console

One package, no console preparation: `AngryBirdsEpic-PS4-OnePkg-30.pkg` carries the
player, the orbis-win runtime, a complete Wine prefix and the runtime profile. On its first
launch the launcher unpacks the prefix to `/data/prospero-win/prefixes/epic-port-lab` and
installs the profile, then starts the game. An existing prefix is left alone, so saves
survive a reinstall.

```powershell
.\Tools\Install-Port.ps1 -ConsoleHost 192.168.100.212 -PackagePath Artifacts\AngryBirdsEpic-PS4-OnePkg-30.pkg
```

That checks the SHA-256, uploads the PKG to `/data/pkg/` and verifies the size on the
console. What it cannot do is press buttons: confirm the install in
**Debug Settings → Game → Package Installer**, then start the tile. Step-by-step, with
troubleshooting, in **[docs/INSTALL.md](docs/INSTALL.md)**.

## Console navigation

Focus-based navigation replaces the mouse: direction keys move focus between birds, pigs,
buttons, chests and elixirs; the focused element is outlined; `X` confirms; `L2` opens the
game's own level-info parchment while held. Elite skins, Lucky Coin packs and class
switching are enabled through patched game services.

## Status

Separate statements, because they are separate facts:

| Layer | State |
|-------|-------|
| Implementation | Present: overlay, patches, builder, tests |
| Static checks | Passing: preparation guard 6/6, PKG digest and metadata, FTP read-back |
| Unity import/compilation | Passing on 2021.3.6f1 (build log in `Reports/`) |
| Desktop play testing | Performed on WindowsLab for navigation, shop, elixirs, outlines |
| PS4 build | Built: single PKG, 2 574 712 832 bytes, prefix and profile included |
| PS4 hardware observation | Partial: installs, launches, navigation works; several newer features not yet confirmed on hardware |

Known gaps: two Asian localizations have 5603 entries versus 5662 in the Western ones and
are left incomplete rather than silently substituted; `SourceCompileAudit` uses installed
Unity 6000 APIs and .NET 8 as a comparison probe only, so its errors are not proof of a
2021 build failure. Read `docs/HANDOFF.md` and `Reports/` for the exact record.

Do not read this repository as a claim of gameplay parity with the original game.

## Credits and license

The decompilation this port was built from comes from the **Angry Birds Epic Modding Hub**
Discord community — <https://discord.gg/angry-birds-epic-modding-hub-1224277794037698640>.
Credit for that work belongs to the people who produced it there.

Original game code, assets and text remain the property of their respective rights holders
and are included here only because this repository publishes the port as a whole; no
additional license to the game is granted. Port tooling and overlay code were written for
this port with AI assistance (OpenCode). No generated art, audio or voice assets are used.

Tooling and overlay code are offered under the MIT license.
