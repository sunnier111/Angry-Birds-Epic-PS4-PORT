---
type: "query"
date: "2026-11-22T17:05:27.211868+00:00"
question: "Czy dwa błędy starego API NGUI wymagają zmiany gry w Unity 2021?"
contributor: "graphify"
outcome: "useful"
source_nodes: ["SourceCompileAudit/Program.cs"]
---

# Q: Czy dwa błędy starego API NGUI wymagają zmiany gry w Unity 2021?

## Answer

Expanded from graph vocabulary: [unity, editor, compile]. Corrected live SourceCompileAudit showed the two Game errors were false positives caused by missing UNITY_5_5_OR_NEWER. Existing source already guards both removed APIs. Added the missing symbol and recorded PreprocessorSymbols in report. New static Roslyn/.NET8 comparison against installed Unity2021 APIs: reference 2 errors, Game 0, introduced 0. Initial result retained separately. This is not a Unity import/build and does not address licensing IPC/WMI failure. Graph remains historical.

## Outcome

- Signal: useful

## Source Nodes

- SourceCompileAudit/Program.cs