# Angry Birds Epic — PS4 Port (tooling only)

This repository contains **only the adaptation tooling**: preparation scripts, the
Unity console overlay source, and host-side tests. It deliberately contains **no game
binaries, no decompiled game source, no extracted game assets, no SDKs, no console
credentials and no build outputs**. No distribution license for the game was supplied;
the game itself must be obtained and prepared locally by the user.

## What is here

- `Tools/Prepare-Port.ps1` — applies the documented adaptations to a local copy of a
  Unity 2021.3.6f1 game project. Pass your own reference project with `-Source`.
- `PortOverlay/Assets/EpicPort/` — runtime console-navigation overlay, input bridge,
  selection outlines, local-save handling.
- `Tools/Build-StandaloneLauncherPkg.ps1` — builds a private PS4 package from a locally
  prepared WindowsLab build using a user-supplied toolchain and runtime.
- `Tests/` — host-side checks for input, pointer, storage, profile and preparation
  repeatability.

## What is not here

`Game/`, `Artifacts/`, `Toolchains/`, `Reports/`, configuration with console endpoints,
font/image assets and the decompiled reference project are intentionally excluded by
`.gitignore`. Nothing in this repository grants rights to the game or to console SDKs.

## Requirements

- Unity 2021.3.6f1 with WindowsStandaloneSupport, a local legally obtained game source
  project, and (optionally) an OpenOrbis toolchain the user provides themselves.
- PowerShell on Windows for the preparation scripts; .NET for the host tests.

## Status

Experimental. A private single-PKG WindowsLab build has been prepared and launched on
one PS4. Desktop and hardware test results are recorded in local reports, not in this
repository.

## Credits and license

Tooling and overlay code in this repository was authored for this port with help from
the OpenCode agent `hy4-flash-free`; no generative-media assets are included. The
Angry Birds Epic game code and assets remain under their original terms and are not
licensed by this repository. The reference project used was the user's own offline
modified PC decompilation pinned to Unity 2021.3.6f1. Tooling code is offered under the
MIT license; game assets and third-party SDKs keep their respective licenses.
