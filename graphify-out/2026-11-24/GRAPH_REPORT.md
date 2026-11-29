> Scope: tooling and documentation only; Game, SDKs, reports and build outputs excluded.
> Coverage: 59 input files. AST emitted no symbols for 14 data/project/top-level files.
> Token usage: unavailable from the host agent; zero counters below are placeholders, not measured cost.
> Integrity: raw extraction has 125 edges with undeclared endpoints and 13 same-pair undirected collapses.
> The graph builder adds external reference nodes; these links and simplified parallel relations require source review.
> Execution: no Unity game import/build, Wine runtime or console gameplay was performed.
> Historical native-Unity guidance coexists with the current selected orbis-win experiment; ambiguous links remain marked.

# Graph Report - PS4 PORT  (2026-11-22)

## Corpus Check
- Corpus is ~24,820 words - fits in a single context window. You may not need a graph.

## Summary
- 521 nodes · 769 edges · 51 communities (19 shown, 32 thin omitted)
- Extraction: 98% EXTRACTED · 1% INFERRED · 0% AMBIGUOUS · INFERRED: 11 edges (avg confidence: 0.84)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- Przygotowanie danych Python
- Edytor i rdzen kursora
- Testy cyklu profilu
- Uslugi profilu
- Lokalne zasoby testowe
- Mostek wejscia Unity
- Cele i granice dowodow
- Jezyki systemowe
- Atrapy zapisu Unity
- Uruchomienie przez orbis-win
- Ochrona buildow i zapisow
- Adaptacja projektu i CJK
- Atrapy ladowania Unity
- Zaleznosci testow
- Zapis lokalny
- Fonty i loadery testowe
- Walidacja wejsc Wine
- Kontynuacja i audyt API
- Android JNI
- Porownanie kompilacji
- Porownanie backendow
- Kod budowania Unity
- Przestrzen nazw wejscia
- Blokady crona
- Granica WWW Unity
- Powiazania i braki zasobow
- Atrapy logowania
- Historyczna sciezka FPKG
- Projekt testow wejscia
- Projekt testow zasobow
- Operatory obiektow Unity
- Projekt testow lokalizacji
- Projekt testow kursora
- Projekt testow profilu
- Projekt testow zapisu
- Projekt kontroli API
- Projekt audytu danych
- Projekt audytu kompilacji

## God Nodes (most connected - your core abstractions)
1. `PortInput` - 25 edges
2. `DIContainerInfrastructure` - 17 edges
3. `KeyCode` - 16 edges
4. `PS4 PORT overview` - 16 edges
5. `Migration status and evidence matrix` - 16 edges
6. `SystemLanguage` - 15 edges
7. `TestRemoteStorage` - 15 edges
8. `Project handoff` - 15 edges
9. `Input` - 14 edges
10. `TestClock` - 13 edges

## Surprising Connections (you probably didn't know these)
- `PS4PortLab EpicPortLab save identity` --semantically_similar_to--> `Complete matching Wine prefix`  [INFERRED] [semantically similar]
  README.md → docs/ORBIS_WIN_RUN.md
- `Data audit: 59 tables and repaired live Asian localizations` --semantically_similar_to--> `Separate implementation, static, Unity, desktop, PS4 build and hardware evidence`  [INFERRED] [semantically similar]
  docs/MIGRATION_STATUS.md → AGENTS.md
- `Historical Unity backend blocker` --conceptually_related_to--> `Selected orbis-win experiment`  [AMBIGUOUS]
  README.md → docs/MIGRATION_STATUS.md
- `MousePosition` --calls--> `Vector3`  [INFERRED]
  PortOverlay/Assets/EpicPort/Runtime/PortInput.cs → Tests/InputBridgeTests/UnityInputStub.cs
- `MouseScrollDelta` --calls--> `Vector2`  [INFERRED]
  PortOverlay/Assets/EpicPort/Runtime/PortInput.cs → Tests/InputBridgeTests/UnityInputStub.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Experimental orbis-win input gate** — docs_orbis_win_run_windowslab_mono_player, docs_orbis_win_run_pinned_orbis_win_v0_0_9_runtime, docs_orbis_win_run_complete_matching_wine_prefix, docs_orbis_win_run_epic_application_profile, docs_orbis_win_run_prepare_orbiswin_validator [EXTRACTED 1.00]
- **Unexecuted game observation boundary** — readme_unity_6000_api_comparison, docs_handoff_openorbis_elf64_probe, docs_migration_status_unexecuted_game_milestones, docs_console_run_ps4_hardware_observation [EXTRACTED 1.00]

## Communities (51 total, 32 thin omitted)

### Community 0 - "Przygotowanie danych Python"
Cohesion: 0.06
Nodes (20): audit_runtime_links(), FontTests, FramingTests, payload(), ProviderAuditTests, audit(), scalar(), main() (+12 more)

### Community 1 - "Edytor i rdzen kursora"
Cohesion: 0.06
Nodes (21): PortBuild, Receipt, PointerState, Cancelled, Down, Held, Up, X (+13 more)

### Community 2 - "Testy cyklu profilu"
Cohesion: 0.06
Nodes (17): Assets.Scripts.Services.Infrastructure.Time, TimingServiceSkynestStrictImpl, BeaconConnectionMgr, ContentLoader, DebugLog, DIContainerConfig, Constants, DIContainerLogic (+9 more)

### Community 3 - "Uslugi profilu"
Cohesion: 0.09
Nodes (7): CoreStateMgr, DIContainerInfrastructure, AdService, Version, StoreVersion, SessionService, TestRemoteStorage

### Community 4 - "Lokalne zasoby testowe"
Cohesion: 0.07
Nodes (19): ABH.GameDatas, Rcs, AOT, Interfaces.GameClient, UnityEngine.Networking, AssetDataExtensions, ContentLoader, DebugLog (+11 more)

### Community 5 - "Mostek wejscia Unity"
Cohesion: 0.07
Nodes (20): PortInputDriver, GameObject, Input, KeyCode, Escape, F8, I, J (+12 more)

### Community 6 - "Cele i granice dowodow"
Cohesion: 0.17
Nodes (12): PS4 PORT project instructions, EpicPCv2.0.0-decomp; Unity 2021.3.6f1 baseline, Console environment and deployment remain unverified, Data audit: 59 tables and repaired live Asian localizations, OpenOrbis native compilation and linking passed; Unity backend absent, Pinned offline game model, Provisional 1080p sixty fps target, Selected orbis-win experiment (+4 more)

### Community 7 - "Jezyki systemowe"
Cohesion: 0.14
Nodes (14): SystemLanguage, Chinese, ChineseSimplified, ChineseTraditional, English, French, German, Italian (+6 more)

### Community 8 - "Atrapy zapisu Unity"
Cohesion: 0.15
Nodes (3): Application, persistentDataPath, PlayerPrefs

### Community 9 - "Uruchomienie przez orbis-win"
Cohesion: 0.31
Nodes (12): Compatibility route evidence boundary, Linux Wine preparation host, orbis-win compatibility route, WindowsLab x86_64 compatibility, Complete matching Wine prefix, Epic application profile, Orbis-win preparation blockers, Pinned orbis-win v0.0.9 runtime (+4 more)

### Community 10 - "Ochrona buildow i zapisow"
Cohesion: 0.18
Nodes (10): Console build and hardware procedure, Fresh Unity BuildReport receipt, PS4 hardware observation, Reported console environment, Host execution and download restrictions, Prepare-Port upgrade guards, Desktop save versus PS4 save data, Sixty four bit startup uncertainty (+2 more)

### Community 11 - "Adaptacja projektu i CJK"
Cohesion: 0.26
Nodes (11): Prepare-Port reproducible adaptation of Game from PortOverlay, Lossless live localization framing, Packaged Resources localizations, CJK localization selection, EpicPC offline reference, Localization framing repair, Shared pointer input, Prepare-Port (+3 more)

### Community 12 - "Atrapy ladowania Unity"
Cohesion: 0.20
Nodes (4): Object, GenericAssetProvider, GameObject, MonoBehaviour

### Community 15 - "Fonty i loadery testowe"
Cohesion: 0.25
Nodes (6): SkynestAssets, AssetInfo, UIFont, Application, Font, WaitForEndOfFrame

### Community 17 - "Kontynuacja i audyt API"
Cohesion: 0.29
Nodes (7): Project handoff, Managed plugin metadata audit, Private tooling package boundary, Profile lifecycle host tests, Three field metadata rollback, Profile save and resume adaptation, Unity 6000 API comparison

### Community 19 - "Porownanie kompilacji"
Cohesion: 0.29
Nodes (3): AuditResult, ErrorRow, Key

### Community 21 - "Porownanie backendow"
Cohesion: 0.29
Nodes (7): Backend route comparison, Homebrodot, Official Unity PlayStation module, ps4-kit, UnityOrbisBridge, OpenOrbis ELF64 probe, OpenOrbis native toolchain

### Community 26 - "Granica WWW Unity"
Cohesion: 0.40
Nodes (3): WWW, isDone, progress

### Community 27 - "Powiazania i braki zasobow"
Cohesion: 0.50
Nodes (4): CJK font resource links, Local asset and resource checks, Missing UpgradeChest_Large, Resource provider audit

## Ambiguous Edges - Review These
- `Historical Unity backend blocker` → `Selected orbis-win experiment`  [AMBIGUOUS]
  README.md · relation: conceptually_related_to
- `Selected orbis-win experiment` → `Historical M0: native Unity homebrew backend unresolved`  [AMBIGUOUS]
  docs/MIGRATION_STATUS.md · relation: conceptually_related_to

## Knowledge Gaps
- **71 isolated node(s):** `X`, `Y`, `Held`, `Down`, `Up` (+66 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 208 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **32 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `UnityEngine` connect `Zaleznosci testow` to `Testy cyklu profilu`, `Lokalne zasoby testowe`, `Mostek wejscia Unity`, `Atrapy zapisu Unity`, `Zapis lokalny`, `Fonty i loadery testowe`, `Kod budowania Unity`, `Przestrzen nazw wejscia`?**
  _High betweenness centrality (0.173) - this node is a cross-community bridge._
- **What connects `X`, `Y`, `Held` to the rest of the system?**
  _71 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Przygotowanie danych Python` be split into smaller, more focused modules?**
  _Cohesion score 0.06448412698412699 - nodes in this community are weakly interconnected._
- **Why does `PortInput` connect `Edytor i rdzen kursora` to `Przestrzen nazw wejscia`?**
  _High betweenness centrality (0.056) - this node is a cross-community bridge._
- **Should `Edytor i rdzen kursora` be split into smaller, more focused modules?**
  _Cohesion score 0.06485671191553545 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Historical Unity backend blocker` and `Selected orbis-win experiment`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **What is the exact relationship between `Selected orbis-win experiment` and `Historical M0: native Unity homebrew backend unresolved`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._