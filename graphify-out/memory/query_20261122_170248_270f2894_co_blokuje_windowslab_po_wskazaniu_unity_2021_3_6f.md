---
type: "query"
date: "2026-11-22T17:02:48.540299+00:00"
question: "Co blokuje WindowsLab po wskazaniu Unity 2021.3.6f1?"
contributor: "graphify"
outcome: "useful"
source_nodes: ["Build-Port.ps1", "PortBuild.cs", "SourceCompileAudit/Program.cs"]
---

# Q: Co blokuje WindowsLab po wskazaniu Unity 2021.3.6f1?

## Answer

Expanded from original query via vocab: [unity, editor, build, compile, windows]. Graph identifies Tools/Build-Port.ps1 L1, PortOverlay/Assets/EpicPort/Editor/PortBuild.cs L1 and Tools/SourceCompileAudit/Program.cs L1 as inspection points. Historical graph is stale and does not prove the current blocker. Live inspection confirmed 2021.3.6f1_7da38d85baf6; launcher incorrectly rejected the revision suffix, now fixed with a regression test. Real Unity launch exited before import after licensing IPC timeout, WMI errors and fallback machine-binding mismatch. No build, gameplay or hardware observation. Do not delete or alter the user licence based on this restricted-session result.

## Outcome

- Signal: useful

## Source Nodes

- Build-Port.ps1
- PortBuild.cs
- SourceCompileAudit/Program.cs