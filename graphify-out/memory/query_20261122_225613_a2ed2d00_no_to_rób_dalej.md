---
type: "query"
date: "2026-11-22T22:56:13.849516+00:00"
question: "no to rób dalej"
contributor: "graphify"
outcome: "useful"
source_nodes: ["Complete matching Wine prefix", "Prepare-OrbisWin validator"]
---

# Q: no to rób dalej

## Answer

Expanded vocabulary: wine prefix preparation player. The graph points to Prepare-OrbisWin and complete matching Wine prefix. Found and fixed a real validation gap: only staged EXE was compared, allowing missing UnityPlayer.dll, stale managed assembly and missing additional assets. Three new regressions failed before the fix; all nine tests pass after it. Validator now records every source player file and compares its size and SHA256 to the corresponding prefix copy. Real input validation remains blocked because no Windows Player, complete prefix or verified profile exists. No Unity import, desktop play or console execution. Exact v0.0.9 documentation and parser fetch failed; no Wine revision or profile was guessed.

## Outcome

- Signal: useful

## Source Nodes

- Complete matching Wine prefix
- Prepare-OrbisWin validator