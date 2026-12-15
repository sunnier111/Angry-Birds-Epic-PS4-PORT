# Epic via orbis-win — the chosen attempt

## Latest findings: private deployment and library compilation

The user confirmed a private installation on their own PS4; no public release.
The actual log of the user's earlier attempt was found:
Reports/UnityBuild-WindowsLab-38b3a58f45054ee3b372c995af0f8696.log (around 18:01 UTC).
It confirms start-up/import in Unity 2021.3.6f1 and package compilation errors:
Unity Ads 3.7.5: CS0619 ScreenOrientation.Landscape;
Shader Graph 12.1.7: CS1061 Material.rawRenderQueue.
This corrects the historical statements that "import was never performed". The
import did not complete successfully and no player was produced.

Through Prepare-Port, the unused Ads and Shader Graph were removed from the Game
manifest. In the Assets code and assets, no references to their APIs and no
shadergraph files were found; GraphicsSettings uses the built-in pipeline. The
lock keeps the versions of the remaining packages and removes the unreachable
render-pipelines.core and searcher. The engine and the reference were not
changed. Now 29 adapted files instead of 27. 6/6 PreparationGuard tests pass,
including dependency consistency, no version updates and protection against
foreign edits to the manifest. Report: unity-package-compatibility.json.
No re-import was performed after this fix; the tool session still lacks
proper access to WMI/the licensing service. Do not delete the licence.

Tools/Test-UnityAssemblyCompile.ps1 used the C# compiler shipped with Unity2021
and three compiler responses written by the real import.
Firstpass, Assembly-CSharp and Assembly-CSharp-Editor: each exit 0.
Only references to libraries belonging to the removed packages were deleted from
the copy of the responses, according to their asmdef; outputs and references
between the three compiled libraries were directed to a separate
Artifacts/UnityAssemblyCompile-*. The Unity cache was not swapped.
Report: Reports/unity-assembly-compile.json.
This is a C# compilation with editor settings, not import/asset serialization,
a Windows Player, a game test or a PS4 build. Do not treat the DLL as a game to run.

REA inspected the new DLL: IL-only, no 32-bit forcing. Main has 1560 P/Invoke
declarations (1559 RCSSDK, 1 chimera), firstpass has 0. Do not confuse this with
the earlier result of 0 for the 12 delivered plugin DLLs. P/Invoke reachability
during offline gameplay was not exercised here. Report: unity-compiled-native-boundaries.json.

Current environment checks: FTP 192.168.100.212:2121 rejected by host socket
permissions; WSL E_ACCESSDENIED; no Docker Desktop Linux Engine. The reference
contains no ready-made EXE. Standard PS4Standard refuses: no PS4Support, no
standard SDK and no entry profile confirmed on hardware. There is no deployment.
The orbis-win author's source confirms the requirement of a complete prefix on
compatible Wine prepared on Linux: https://github.com/plastikman/orbis-win .
Downloading the exact instructions for v0.0.9 is still unavailable (host DNS /
reader error). Do not generate a guessed profile or prefix stubs. The next real
step: a full Unity WindowsLab build in an environment with a working licence,
then the Wine host, prefix and private deployment over the available console
connection; a hardware test separately.

## Automatic continuation: project lock and WindowsLab

The user instructed that processes be checked and scripts executed
independently, instead of handing him further commands. Act autonomously within
the available scope; report real environment limitations without suggesting an
unconfirmed failure of the computer or the console.

Earlier, UnityLockfile did refuse the exclusive open, but a subsequent
attempt at an exclusive open succeeded. The previous owner was not determined.
CIM, tasklist and Restart Manager did not provide an owner list in this session;
REA/Frida does not work because frida_binding.node is missing.
The file was not deleted and no existing process was stopped.

The launcher was fixed: the mere presence of UnityLockfile does not mean the
editor is open. An exclusive open serves as the check; an access error still
blocks the start. Unity keeps its own lock check at start-up. Two additional
tests distinguish a busy file from an unused leftover and check its behaviour.
In total 7/7 launcher tests pass in Windows PowerShell 5.1.
Report: Reports/unity-lock-diagnosis.json and Reports/build-launcher-checks.json.

WindowsLab was re-run independently through Windows PowerShell 5.1.
Report of this attempt: Reports/build-WindowsLab-autonomous.json; Unity log
UnityBuild-WindowsLab-4eb6f75ff80a43deb74b6013d6de9f5f.log in Reports.
The initial log again indicates WMI errors and no licensing service channel.
Do not equate starting a process or exit 0 with performing an import or build.
The licence, the reference and the Unity installation in the PS3 project were
not changed.

The result of this attempt: Unity started, after 60 s it reported a licensing
channel timeout, and the fallback mechanism rejected the machine identification.
It ended with exit 0, with no import, no BuildReport confirmation and no
EpicPortLab.exe. The launcher returned a failure; no completed build was
reported. The result is a limitation of the current execution session; it does
not confirm the absence of a valid licence in a normal user session.
No desktop play test, PS4 build or hardware observation was performed.


## PowerShell 5.1: script execution blocked

The user's screenshot showed a PSSecurityException before Unity started.
Build-Port.ps1 was adapted for .NET Framework/PowerShell 5.1: it uses
ProcessStartInfo.Arguments with quoted paths instead of the unavailable ArgumentList.
The WindowsLab inspection through Windows PowerShell 5.1 passed; Unity was not
started during that inspection. Report: Reports/build-WindowsLab-ps51-inspection.json.

In the user's normal terminal, in the PS4 PORT directory, run:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\Build-Port.ps1 -Target WindowsLab -UnityEditorPath 'C:\Users\brun1\Documents\ChatGPT\PS3 PORT-private\tools\Unity2021\2021.3.6f1\Editor\Unity.exe'
```

ExecutionPolicy applies only to the new process; it does not change the
settings permanently. This removes the local script block. It does not confirm
that the earlier licence problem is gone, nor a Unity import, a completed
Windows Player or operation on the PS4.

## Update: Unity 2021 found, WindowsLab attempt

The editor indicated by the user exists:
`C:\Users\brun1\Documents\ChatGPT\PS3 PORT-private\tools\Unity2021\2021.3.6f1\Editor\Unity.exe`.
File version: `2021.3.6f1_7da38d85baf6`; the WindowsStandaloneSupport module is present.
The PS3 project and the editor installation were not changed.
Build-Port.ps1 was fixed: it accepts the exact version with an optional revision hash.
A test with the real editor reproduced the refusal before the fix; after the fix
5/5 launcher checks pass, without the tests starting Unity.

The real WindowsLab attempt started Unity but ended before import:
WMI errors, licensing service IPC timeout and rejection of the computer
identifier by the fallback licensing mechanism. The causes beyond session
limitations were not confirmed. Do not delete or change the user's licence on
that basis. Unity returned exit 0, but the launcher did not consider the build
successful: no player and no fresh BuildReport confirmation. Report:
Reports/build-WindowsLab.json; log indicated in the report. Installation:
Reports/unity-2021-installation-observed.json.
No import/compilation in Unity, no PC game test, no PS4 build and no PS4
observation was performed.

The user reminded about ponytail, graphify and REA. The ponytail and graphify
instructions were read from the locations he provided. Graphify query pointed
to the launcher, PortBuild and SourceCompileAudit; the graph is historical and
does not prove the current state. The whole graph was not rebuilt. REA statically
read CoreModule from the indicated installation (Reports/unity-2021-rea.json),
without running the library.

The next attempt in the user's normal PowerShell (with the licensing service
available):

```powershell
Set-Location -LiteralPath 'C:\Users\brun1\Documents\ChatGPT\PS4 PORT'
.\Tools\Build-Port.ps1 -Target WindowsLab -UnityEditorPath 'C:\Users\brun1\Documents\ChatGPT\PS3 PORT-private\tools\Unity2021\2021.3.6f1\Editor\Unity.exe'
```

If the normal session also reports a licence, check its activation in Unity Hub.
The tool session error alone does not justify deleting an existing licence.
### Unity 2021 API static check

Reports/source-compile-audit-unity2021.json: reference 2 errors, Game 0 errors,
0 new errors. This is a comparison of Roslyn/.NET 8 with the API of the indicated
Unity 2021, without asset import and without reproducing Unity's assembly/package
boundaries. The first result (13 reference errors, 2 in Game) is kept in the report
source-compile-audit-unity2021-initial-probe.json. The two Game errors came
from a missing UNITY_5_5_OR_NEWER in the auditor, not from a needed NGUI change.
The auditor was fixed and a symbol list was added to the report; the game was not
changed. This update replaces earlier statements about no installed editor.

## Update after download, 22 November 2026, 16:49 UTC

Both files from `Reports/prerequisite-downloads.json` are locally available.
A re-check of SHA-256 confirmed the pinned orbis-win package and the Unity
2021.3.6f1 installer (A17EFFB06C2CE56D3699F5713E47E9F7BDFFC797ABE6E13595A2D867093083FD).
The installer signature has status Valid and points to Unity Technologies ApS.
The historical information about missing downloaded files below is out of date.

An attempt to start the installer through Process.Start, with `/S` and the target
directory `Toolchains/Unity/2021.3.6f1`, was rejected before a process was obtained:
"Nieprawidłowa relokacja biblioteki DLL systemu" (invalid system DLL relocation). The cause was not determined.
No privilege escalation or system changes were made to work around the error.
Exact result: `Reports/unity-2021-install.json`. There is no installed 2021.3.6f1
editor and no performed import, Unity compilation or game test.

A re-run of `Prepare-Port.ps1` succeeded: 27 adaptations and 12 font prefabs;
the reference remains unchanged. The WindowsLab inspection still reports
no pinned editor. The runtime package is no longer the missing input,
but a Windows Player and a complete Wine prefix with a profile are still needed.
No PS4 build, transfer or hardware observation was performed.

The next step requires running the installer in a normal Windows session:

```powershell
& 'C:\Users\brun1\Documents\ChatGPT\PS4 PORT\Toolchains\orbis-win-runtime\UnitySetup64-2021.3.6f1.exe'
```

Choose the installation directory `C:\Users\brun1\Documents\ChatGPT\PS4 PORT\Toolchains\Unity\2021.3.6f1`.
After the installation completes and an active licence is in place:

```powershell
Set-Location -LiteralPath 'C:\Users\brun1\Documents\ChatGPT\PS4 PORT'
.\Tools\Build-Port.ps1 -Target WindowsLab -UnityEditorPath "$PWD\Toolchains\Unity\2021.3.6f1\Editor\Unity.exe"
```

If the installation uses a different directory, pass the real path through
`-UnityEditorPath`. Do not open the project in Unity 6000 as a substitute.

The user chose this route on 22 November 2026. It is an experimental
run of a Windows Player through Wine on the PS4. It is not a native PS4 build
of the game. The engine, data and gameplay implementation were not changed to
another version.

Configuration: `Config/orbis-win.json`. The author's release v0.0.9 was pinned,
APP_VER 02.99 and the published SHA-256 of the installer. The installer was not
downloaded. Do not automatically use any file described as latest.

## Local sequence

```powershell
.\Tools\Prepare-Port.ps1
.\Tools\Build-Port.ps1 -Target WindowsLab
& 'C:\Users\brun1\AppData\Local\Python\pythoncore-3.14-64\python.exe' Tools/Prepare-OrbisWin.py
```

The first build requires Unity 2021.3.6f1 Windows, without the PS4 module. Standard
WindowsLab uses Mono and a separate save identity. Do not read the existing
EpicPC profile. The build, the import and the first fight on PC were not performed.

`Prepare-OrbisWin.py` checks by default:

- Game/Builds/WindowsLab: an x86_64 EXE and the basic Mono player files;
- Toolchains/orbis-win-runtime: an installer with the hash of the pinned release;
- Artifacts/orbis-win-library: the epic-port-lab prefix and its matching profile.

Paths can be given through `--game`, `--runtime`, `--library` and `--report`.
The tool only reads inputs and writes a report. It does not create a profile with
guessed syntax, does not copy saves and sends nothing to the console. The game
files, the prefix and the installer remain excluded from the tool package.

On a working Linux, prepare a complete Wine prefix with the upstream tools at a
revision consistent with the chosen runtime. Place the player in
`drive_c/Games/EpicPortLab` and the profile in `profiles/epic-port-lab.profile`.
The profile must name the correct EXE, prefix, architecture and renderer. The
pe32 example documentation is not enough to confirm the parser for our x86_64.
Then check the full dependencies, DXVK and Mono, and the behaviour on hardware.
The `inputs-present-unverified` result confirms only the local conditions,
not the correctness of the whole prefix or that the game runs.

## Results of the current attempt

`Reports/orbis-win-preparation.json`: blocked — no player, runtime
and prefix. `Reports/build-WindowsLab.json`: blocked — no editor.
The orbis-win git clone stopped at `Could not resolve host: github.com`.
From earlier attempts: WSL returns E_ACCESSDENIED, Docker Linux Engine unavailable.
No external code was downloaded or run. There is no console installation.

Six validator tests pass on synthetic files. They cover a wrong hash,
an invalid EXE, an old copy in the prefix, a foreign profile, a missing registry
and the absence of a false confirmation of execution. They are not tests of Wine itself.

## Sources and further measurement

- [Runtime release](https://github.com/plastikman/orbis-win/releases/tag/v0.0.9)
- [Installing games](https://github.com/plastikman/orbis-win/blob/main/docs/INSTALLING-GAMES.md)
- [Upstream architecture](https://github.com/mpereiraesaa/prospero-win/blob/main/docs/ARCHITECTURE.md)

The author of release v0.0.8 describes rendering of some 64-bit titles, but
also stalls during start-up. This does not confirm Epic. Once all inputs are
supplied, a separate console compatibility attempt is needed for start-up,
Mono/UnityPlayer, image, sound, input, save and resume. Keep the logs of that
specific session. The orbis-win package is a runtime host, not a ready Epic package.

## Full player copy check — 22 November 2026

Prepare-OrbisWin now checks every file of the selected WindowsLab build against
the copy in the prefix: presence, size and SHA-256. Previously only the EXE was compared.
Three regressions reproduced acceptance of a missing UnityPlayer.dll, an old
Assembly-CSharp.dll and a missing additional asset. After the fix 9/9 synthetic
tests pass. Real validation remains blocked: no player, prefix and profile.
The runtime has a matching pinned hash; no installation was performed.
The author's main instructions, available through search, confirm the need for a
complete prefix. The exact v0.0.9 parser and the Wine revision were not obtained;
no guessed profile was generated. No Unity import, PC test, PS4 build
or hardware observation. Reference, saves and console unchanged.
Reports: Reports/orbis-win-payload-change.json,
Reports/orbis-win-checks.json, Reports/orbis-win-full-player-validation.json.
