# Angry Birds Epic — PS4 Port

An experimental port of Angry Birds Epic to a PS4 homebrew environment (HEN/GoldHEN),
built from an offline-modified PC decompilation on **Unity 2021.3.6f1**.

The game is not rebuilt as a native Unity PS4 title. A WindowsLab Mono player is
packed into a `.pkg` (with a second, smaller setup package for the Wine prefix) and
started through an experimental orbis-win runtime on the console. That route is
unusual and unfinished: see **Status** below for what has actually been verified.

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

- `Tools/` — preparation scripts, Unity build wrapper, package builder (game and setup modes), audits, helpers.
- `PortOverlay/` — console overlay: focus navigation, input driver, selection outlines,
  level-info overlay, local save files.
- `Game/` — the adapted Unity project: game scripts, assets and the prepared WindowsLab player.
- `Tests/` — host-side checks for pointer, input bridge, storage, profile lifecycle,
  local assets, localization flow and Unity API compile.
- `Artifacts/` — build metadata; locally built packages and build metadata (see **Install on a console**).
- `Reports/` — exact verification records, including failures.
- `docs/` — handoff notes, route analysis, console run procedure.

## Requirements

- Unity **2021.3.6f1** with WindowsStandaloneSupport. Do not upgrade the engine silently:
  the reference project and the overlay are pinned to it.
- An offline reference copy of the game used to produce `Game/`
  (this repository does not ship that reference).
- The OpenOrbis toolchain and the orbis-win runtime (not included; supply your own).
- A PS4 with GoldHEN, plus FTP for transferring the packages.
- The Wine prefix is not a requirement of your own: the setup package carries one and
  installs it once. Building that package needs a prefix to pack, which
  `Tools/Pull-ConsolePrefix.ps1` copies from a console that already has one.

## Build

```powershell
.\Tools\Prepare-Port.ps1
dotnet run --project Tests/PointerTests
.\Tools\Build-Port.ps1 -Target WindowsLab -UnityEditorPath <Unity 2021.3.6f1 Editor>
.\Tools\Pull-ConsolePrefix.ps1 -ConsoleHost <CONSOLE_IP>
.\Tools\Build-StandaloneLauncherPkg.ps1 -Mode Game  -PackagePath Artifacts\AngryBirdsEpic-PS4-Game.pkg
.\Tools\Build-StandaloneLauncherPkg.ps1 -Mode Setup -PackagePath Artifacts\EpicPort-Setup.pkg
```

`Prepare-Port` refuses to overwrite foreign edits in adapted files and is idempotent.
The PKG builder writes `launcher.oelf` separately, asserts the SELF magic of `eboot.bin`
and validates the package with `PkgTool`. Both modes share one launcher: it unpacks
whatever state the package carries, then starts the runtime if the package has one.

## Install on a console

Both packages are attached to the [release](https://github.com/sunnier111/Angry-Birds-Epic-PS4-PORT/releases/tag/setup-01.03-game-01.02). Download them, or build them locally, then follow the installation guide for setup 01.03 and game 01.02.

| Package | What it installs |
|---------|------------------|
| `EpicPort-Setup.pkg` (`ABEP00002`, 01.03) | the Wine prefix and the runtime profile, unpacked to `/data/prospero-win/` when the tile is started once |
| `AngryBirdsEpic-PS4-Game.pkg` (`ABEP00001`, 01.02) | the player, the orbis-win runtime and the profile |

They are separate because the player plus the runtime already fill a 2 GiB release asset;
the setup package carries the prefix instead. An existing prefix is left alone, so saves
survive a reinstall.

```powershell
.\Tools\Install-Port.ps1 -ConsoleHost <CONSOLE_IP>
```

That checks both SHA-256 values, uploads both packages to `/data/pkg/` and verifies their
size on the console. What it cannot do is press buttons: install both in
**Debug Settings → Game → Package Installer**, start the setup tile once, then start the
game. Step-by-step, with troubleshooting, in **[docs/INSTALL.md](docs/INSTALL.md)**.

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
| PS4 build | Built: game package 2 143 879 168 B + setup package 471 924 736 B, both digest-validated |
| PS4 hardware observation | Setup 01.03 completed and returned to the XMB on the development console with an existing Wine prefix. Fresh extraction, compatibility on additional consoles and the Game 01.02 tile launch are unverified. |

Known gaps: the packaged `Assets/Resources/Loca` tables deserialize but hold 5603 entries
where the valid live Western tables hold 5662, so they are not a full substitute for them;
the four live Asian tables (Chinese simplified/traditional, Japanese, Korean) were repaired
to 5662 entries by `Tools/Repair-LocalizationFraming.py` instead of being silently replaced.
`SourceCompileAudit` uses installed Unity 6000 APIs and .NET 8 as a comparison probe only,
so its errors are not proof of a 2021 build failure. Read `docs/HANDOFF.md` and `Reports/`
for the exact record.

Do not read this repository as a claim of gameplay parity with the original game.

## Credits and license

The decompilation this port was built from was published by **chuck6900**
(<https://github.com/chuck6900>) and comes from the **Angry Birds Epic Modding Hub**
Discord community — <https://discord.gg/angry-birds-epic-modding-hub-1224277794037698640>.
Credit for that work belongs to the people who produced it there.

Original game code, assets and text remain the property of their respective rights holders
and are included here only because this repository publishes the port as a whole; no
additional license to the game is granted. Port tooling and overlay code were written for
this port with AI assistance (OpenCode). No generated art, audio or voice assets are used.

Tooling and overlay code are offered under the MIT license.
