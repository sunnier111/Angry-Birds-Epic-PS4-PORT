# Engine routes — check of 22 November 2026

No PS4 build was produced. No confirmed public replacement for the Unity backend
was found for this 2021.3.6f1 project. An additional experimental route was
found: running a Windows Player through orbis-win on the PS4.

| Candidate | Finding | Usefulness for Epic |
|---|---|---|
| Official Unity PlayStation module | Unity routes access through the PlayStation developer programme and Unity Pro | The right kind of backend; the public page does not confirm the availability of the historical 2021.3.6f1/SDK pair or that it works on the user's console |
| UnityOrbisBridge | A PRX/DLL library installed into Plugins of an existing Unity project | Integration of system functions; the documentation does not indicate that it replaces the Unity exporter/runtime |
| OpenOrbis | Headers, import libraries and native tools | Available locally; they do not implement scenes, NGUI, SmoothMoves or the Unity Player |
| Homebrodot | The project's platform list includes PSP, Vita and Switch, among others; it does not list PS4 | Not a confirmed backend for this task |
| ps4-kit | A native runtime, GPU layer and tools for C/C++ ports | An infrastructure candidate for a separate rebuild; not a Unity project importer |
| orbis-win | The author describes Wine on Orbis OS and results of other games from a single PS4 Pro console | A candidate for a separate Windows Player attempt, without scene conversion; no Epic result |

## The nearest experiment without Unity PS4

Keep Game and Unity 2021.3.6f1. Build WindowsLab; the Unity Windows backend is
still needed to create a program from the decompilation itself. First play a
fight and check saving on the PC. That is a separate observation from running on the PS4.

Then evaluate WindowsLab in orbis-win. The author requires a complete prefix
prepared on Linux using a Wine consistent with the runtime release.
The profile must match the real architecture of the EXE. Our WindowsLab plan is
64-bit; do not copy the example pe32 profile into it. Confirm support for the
architecture, UnityPlayer and the supplied Mono before creating a profile for deployment.
Renderer and input selection requires an attempt; there is no verified Epic preset.

Do not upload the EXE alone or an empty prefix. Do not copy the user's existing
saves. Do not change the firmware or the console installation based on the
author's results from another device. This route is a compatibility layer, not a native port.

## Execution status in this session

- No WindowsLab produced and no local 2021.3.6f1 editor.
- WSL: the distribution list call returned Wsl/E_ACCESSDENIED.
- Docker: no available Docker Desktop Linux Engine server.
- No Wine prefix created; the runtime was not downloaded or run.
- No Epic test in Wine, no PS4 packaging, installation or console observation.

The active backend and engine version were not changed. The next useful attempt
at this alternative requires a Windows Player and a working Linux host, and only
then verification of the runtime on the target console.

## Primary sources

- https://unity.com/solutions/playstation
- https://github.com/ItsJokerZz/UnityOrbisBridge
- https://github.com/OpenOrbis/OpenOrbis-PS4-Toolchain
- https://github.com/Homebrodot
- https://github.com/iHaiDeeZ/ps4-kit
- https://github.com/plastikman/orbis-win
- https://github.com/plastikman/orbis-win/blob/main/docs/INSTALLING-GAMES.md
- https://github.com/plastikman/orbis-win/blob/main/docs/HARDWARE-STATUS.md
