---
type: "query"
date: "2026-11-22T18:19:31.472377+00:00"
question: "Czy projekt miał rzeczywisty import Unity i co blokowało jego kompilację?"
contributor: "graphify"
outcome: "corrected"
correction: "Actual import failed in package compilation; isolated three-assembly compilation now succeeds, but player build and hardware execution remain unperformed."
source_nodes: ["Build-Port.ps1", "SourceCompileAudit/Program.cs"]
---

# Q: Czy projekt miał rzeczywisty import Unity i co blokowało jego kompilację?

## Answer

Correction to prior no-import claims: a real user-run Unity2021 log at Reports/UnityBuild-WindowsLab-38b3a58f45054ee3b372c995af0f8696.log records import and package compiler failures (Ads ScreenOrientation.Landscape, ShaderGraph Material.rawRenderQueue). Removed unused packages through Prepare-Port, not engine upgrade; preserved other dependency versions and reference. Six preparation tests pass. Three isolated editor-context assemblies compile with bundled Unity compiler and cached rsp, excluding references to removed packages. This is not an asset/player build. Native Unity PS4 module absent; selected orbis-win route still needs Windows Player, complete Wine prefix and hardware test. Host blocks license IPC/WMI, WSL and FTP. Compiled main assembly has 1560 native import declarations, not zero; earlier zero concerned supplied plugin DLLs.

## Outcome

- Signal: corrected
- Correction: Actual import failed in package compilation; isolated three-assembly compilation now succeeds, but player build and hardware execution remain unperformed.

## Source Nodes

- Build-Port.ps1
- SourceCompileAudit/Program.cs