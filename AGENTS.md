# PS4 PORT

The user requests Angry Birds Epic on their PS4 homebrew environment. See
`Config/target.json` for the user-reported console endpoint and environment.
Those details have not been verified on the console. Do not infer firmware
compatibility or a successful deployment from an FTP address or a HEN label.

Use only `C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp` as the gameplay reference.
It is an offline-modified PC decompilation, pinned to Unity 2021.3.6f1. Preserve
the reference. Make adaptations in `Game/` through `Tools/Prepare-Port.ps1` and
`PortOverlay/`. Do not silently upgrade the engine or import other game versions.

Read `docs/HANDOFF.md` and `docs/MIGRATION_STATUS.md` first on continuation.
The port is NOT playable on PS4 yet. HEN/GoldHEN and FTP are deployment/runtime
facilities, not a Unity PS4 build backend. The homebrew engine route is unresolved.
Do not describe a desktop build, C# API check, native hello-world or PKG wrapper
as the completed game port. Do not assume OpenOrbis compiles Unity C# scenes.

Report separately: implementation, static checks, Unity import/compilation,
desktop play testing, PS4 build, PS4 hardware observation. Never claim a run
that did not happen. `Reports/` contains exact results, including failures.
Do not hide four failing live Asian localizations by substituting different
data silently. Packaged Resources localizations deserialize successfully but
contain 5603 entries versus 5662 in the valid live Western localizations.

SourceCompileAudit uses installed Unity 6000 APIs and .NET 8 as a comparison
probe only. Its inherited API errors are not proof of Unity 2021 build failure.
Keep development saves separate from the user's existing EpicPC profile.
