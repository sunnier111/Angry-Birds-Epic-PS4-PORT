# Build preparation and attempts on the PS4

Current result: **BLOCKED**, Unity was not started. Missing are the 2021.3.6f1
editor, the standard Unity PS4 set and a verified entry profile.
Regardless of these gaps, the engine route on the homebrew console remains
unresolved. OpenOrbis passed a native linking test, but it does not build a Unity game.

## Local commands

```powershell
.\Tools\Prepare-Port.ps1
.\Tools\Build-Port.ps1 -Target WindowsLab -InspectOnly
.\Tools\Build-Port.ps1 -Target PS4Standard -InspectOnly
```

Once a compatible editor is supplied, `-InspectOnly` can be omitted to perform the build.
The optional `-UnityEditorPath` points to Unity.exe; the script checks the file
version and does not accept an arbitrary editor as compatible. Do not replace Unity 2021 with Unity 6000.
PS4Standard means the standard Unity backend; it is not a homebrew export command.

The script refuses to overwrite a non-empty output directory and to start a
second editor on an open project. The existing build must be kept or moved by
hand. It does not delete results or saves. The `Reports/build-*.json` report is
written even after an error. The Unity invocation has a separate log. A build
that completes successfully writes a fresh `Game/Builds/build-*.json`
confirmation with the Unity result, engine version, scene count, path and size
of the output. Exit 0 alone is not enough.
Reports and logs are not proof of correct gameplay.

## Console attempt after obtaining a working backend

First establish the compatibility of the resulting format and packaging method
with the user's actual environment. Do not derive compatibility from the reported
HEN name or from the FTP connection alone. At this stage there is no game file to install.

Before the transfer, keep the hash and report of the specific build and confirm
the console identity and the versions of its environment. Choose a test profile
with a separate save; do not overwrite the existing EpicPC or other saves.
Packaging, installation and launching each require separate evidence. None of
the current scripts deploys the game.

The first session should record, in order: a cold offline start to the map, a full
initial fight with the gamepad, the return to the map, saving and restarting,
disconnecting the gamepad during a gesture, pause/resume, and a save refusal and
recovery after it. Check Polish/English and the CJK switch with fonts. Measure frame
times and memory on a base PS4; 1080p/60 remains a goal, not a measurement result.
Keep hardware observations separate from .NET test results and from compiler logs.

Known data gap: `UpgradeChest_Large` does not occur in the reference; the
reachability of that declaration requires a game test. Do not replace the chest
with another prefab without analysis.
