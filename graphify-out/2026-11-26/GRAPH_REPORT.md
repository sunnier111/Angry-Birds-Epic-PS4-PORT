# Graph Report - PS4 PORT  (2026-11-25)

## Corpus Check
- 47 files · ~124,275 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 953 nodes · 1529 edges · 81 communities (40 shown, 41 thin omitted)
- Extraction: 95% EXTRACTED · 5% INFERRED · 0% AMBIGUOUS · INFERRED: 73 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- .setUp()
- chbglib_text
- NativeLoadingSprite
- Constants
- Version
- Attribute
- ConsoleSelectionVisual
- Profile
- ContentLoader
- Hit
- Backend route comparison
- DIContainerInfrastructure
- ConsoleControls
- GameObject
- Console endpoint 192.168.100.212:2121 (GoldHEN FTP; WMI 192.
- Placeholder
- BackBoundary
- Actor
- ConsoleControls.CenterSelection()
- Input
- main()
- Dictionary
- Mathf.Max()
- SystemLanguage
- chimera_library_components_services
- PreparationTests
- Animation.Play()
- Object
- PS4 PORT — kontynuacja (HANDOFF)
- MonoBehaviour.StartCoroutine()
- VideoCutsceneStateMgr
- VideoAspectRatio
- CONTROLLER.md
- IDisposable
- microsoft_codeanalysis
- ItemData
- ConsoleControlFlowTests.csproj
- Aktualny cel: build, prywatna instalacja i test na PS4 (buil
- Answer
- query_20261122_170527_a52802fc_czy_dwa_błędy_starego_api_ngu
- Answer
- Answer
- WWW
- AssetInfo
- LoadingBoundary
- Separate implementation, static, Unity, desktop, PS4 build a
- DebugLog
- Status portu Angry Birds Epic na PS4
- Epic przez orbis-win — wybrana próba
- Unity PS4 to FPKG route assessment
- InputBridgeTests.csproj
- LocalAssetsTests.csproj
- LocalizationFlowTests.csproj
- ProfileLifecycleTests.csproj
- StorageTests.csproj
- UnityApiCompile.csproj
- DebugLog
- EpicDataAudit.csproj
- SourceCompileAudit.csproj
- Q: Czy dwa błędy starego API NGUI wymagają zmiany gry w Unit
- Q: Where are Lucky Coin package prices and Elite skin unlock
- Reports/patch-manifest.json (~30-34 planned adaptations, sou
- PS4 Remote Play attempts (Saved PS4-856, TCP 9090 refused, d
- Tools/EpicDataAudit (balancing/shop data audit tools)
- Tools/Prepare-OrbisWin.py (stage/validate player via pw_pref
- Pinned Wine source commit 490f6d5dcbb2a5047345b8af88d114bbca

## God Nodes (most connected - your core abstractions)
1. `ConsoleControls` - 33 edges
2. `MonoBehaviour` - 29 edges
3. `PortInput` - 27 edges
4. `UnityEngine` - 22 edges
5. `ConsoleSelectionVisual` - 21 edges
6. `EpicPort.Input` - 19 edges
7. `Vector3` - 18 edges
8. `DIContainerInfrastructure` - 17 edges
9. `Rect` - 16 edges
10. `KeyCode` - 15 edges

## Surprising Connections (you probably didn't know these)
- `Build-Port launcher` --implements--> `Fresh Unity BuildReport receipt`  [EXTRACTED]
  README.md → docs/CONSOLE_RUN.md
- `Build-Port launcher` --implements--> `Build output preservation`  [EXTRACTED]
  README.md → docs/CONSOLE_RUN.md
- `Console build and hardware procedure` --references--> `Missing UpgradeChest_Large`  [EXTRACTED]
  docs/CONSOLE_RUN.md → README.md
- `Backend route comparison` --references--> `OpenOrbis native toolchain`  [EXTRACTED]
  docs/BACKEND_OPTIONS.md → README.md
- `ConsoleControls` --references--> `CharacterControllerBattleGround`  [EXTRACTED]
  PortOverlay/Assets/EpicPort/Runtime/ConsoleControls.cs → Tests/ConsoleControlFlowTests/HostBoundary.cs

## Import Cycles
- None detected.

## Communities (81 total, 41 thin omitted)

### Community 0 - ".setUp()"
Cohesion: 0.06
Nodes (20): audit_runtime_links(), FontTests, FramingTests, payload(), ProviderAuditTests, audit(), scalar(), main() (+12 more)

### Community 1 - "chbglib_text"
Cohesion: 0.05
Nodes (14): UnityEngine, EpicPort.Storage, EpicPort.Editor, ABH.Shared.Models, EpicPort.Input, ConsoleOutlineRegion, LocalSaveFiles, PointerState (+6 more)

### Community 2 - "NativeLoadingSprite"
Cohesion: 0.06
Nodes (31): StartupLoadingAudit, Receipt, ConsoleLoadingVisual, NativeLoadingSprite, StartupProgressState, Finished, Value, Rect (+23 more)

### Community 3 - "Constants"
Cohesion: 0.06
Nodes (16): Assets.Scripts.Services.Infrastructure.Time, TimingServiceSkynestStrictImpl, BeaconConnectionMgr, ContentLoader, DIContainerConfig, Constants, DIContainerLogic, FaultProxy (+8 more)

### Community 4 - "Version"
Cohesion: 0.07
Nodes (8): CoreStateMgr, DIContainerInfrastructure, AdService, Version, StoreVersion, SessionService, TestRemoteStorage, WaitUntil

### Community 5 - "Attribute"
Cohesion: 0.06
Nodes (23): PortInputDriver, GameObject, Input, KeyCode, Escape, F8, I, J (+15 more)

### Community 6 - "ConsoleSelectionVisual"
Cohesion: 0.08
Nodes (10): ConsoleSelectionVisual, SavedTexture, MouseScrollDelta, ConsoleSelectionVisual, Color, black, white, Transform (+2 more)

### Community 7 - "Profile"
Cohesion: 0.09
Nodes (10): PortBuild, Receipt, PortInput, BackPressed, CancelledThisFrame, ConsoleNavigation, ControllerActive, Profile (+2 more)

### Community 8 - "ContentLoader"
Cohesion: 0.07
Nodes (19): ABH.GameDatas, Rcs, AOT, Interfaces.GameClient, UnityEngine.Networking, AssetDataExtensions, ContentLoader, DebugLog (+11 more)

### Community 9 - "Hit"
Cohesion: 0.12
Nodes (16): Target, CampProp, CharacterControllerBattleGround, CharacterControllerCamp, HotSpotWorldMapViewBase, Model, NGUITools, ShopOfferBlindBase (+8 more)

### Community 10 - "Backend route comparison"
Cohesion: 0.09
Nodes (28): Backend route comparison, Compatibility route evidence boundary, Homebrodot, Linux Wine preparation host, Official Unity PlayStation module, orbis-win compatibility route, ps4-kit, UnityOrbisBridge (+20 more)

### Community 11 - "DIContainerInfrastructure"
Cohesion: 0.10
Nodes (18): ConfirmationPopupController, Core, DIContainerInfrastructure, DragController, ConsoleLoadingVisual, PortInput, Loader, ScreenElements (+10 more)

### Community 12 - "ConsoleControls"
Cohesion: 0.20
Nodes (3): ConsoleControls, ComicCutsceneStateMgr, RageMeterController

### Community 13 - "GameObject"
Cohesion: 0.09
Nodes (12): GameObject, Object, SendMessageOptions, DontRequireReceiver, ContentLoader, ContentLoader, UIInputTrigger, BoxCollider (+4 more)

### Community 14 - "Console endpoint 192.168.100.212:2121 (GoldHEN FTP; WMI 192."
Cohesion: 0.11
Nodes (20): Console endpoint 192.168.100.212:2121 (GoldHEN FTP; WMI 192.168.100.212); FTPDirectories /data, /data/prospero-win, /data/pkg, /user/app, Docker container epic-wine-lab (ubuntu, 6 GB memory, /workspace bind, gcc/mingw toolchain), DXVK 2.6.2 downloaded into container (SHA-256 17761876556afd55736cb895d184f5a1c55d43350f1b1e3b129f8d28706d7992), EpicPCv2.0.0-decomp reference (offline-modified PC decompilation, pinned to Unity 2021.3.6f1), Port of Angry Birds Epic to PS4 via orbis-win experimental runtime, Graphify skill (project queries), orbis-win v0.0.9 runtime, experimental profile epic-port-lab, deployed via pw_prefix.py push; uses existing /data/prospero-win prefix and /data/prospero-win/logs, Ponytail skill (full mode active this session) (+12 more)

### Community 15 - "Placeholder"
Cohesion: 0.11
Nodes (13): UnityEngine.Video, ABH.Shared.BalancingData, Prime31, Placeholder, Placeholder, BarRegistry, GenericUIBoundary, EtceteraAndroidManager (+5 more)

### Community 16 - "BackBoundary"
Cohesion: 0.12
Nodes (7): BackBoundary, CoreBoundary, DIContainerInfrastructure, LocaBoundary, OverlayBoundary, PlayerBoundary, TutorialBoundary

### Community 17 - "Actor"
Cohesion: 0.17
Nodes (9): ConsoleFocusState, Actor, Selected, ConsoleTarget, ConsoleTargetKind, Actor, Control, Level (+1 more)

### Community 18 - "ConsoleControls.CenterSelection()"
Cohesion: 0.17
Nodes (7): MousePosition, UIScrollView, Bounds, max, min, Vector3, zero

### Community 19 - "Input"
Cohesion: 0.16
Nodes (11): Input, KeyCode, DownArrow, Escape, H, LeftArrow, Return, RightArrow (+3 more)

### Community 20 - "main()"
Cohesion: 0.16
Nodes (3): build_runtime_arguments(), is_runtime_argument(), main()

### Community 21 - "Dictionary"
Cohesion: 0.14
Nodes (4): ClientInfo, Application, persistentDataPath, PlayerPrefs

### Community 22 - "Mathf.Max()"
Cohesion: 0.20
Nodes (8): Font, GUI, GUISkin, GUIStyle, GUIStyleState, Mathf, TextAnchor, MiddleCenter

### Community 23 - "SystemLanguage"
Cohesion: 0.14
Nodes (14): SystemLanguage, Chinese, ChineseSimplified, ChineseTraditional, English, French, German, Italian (+6 more)

### Community 24 - "chimera_library_components_services"
Cohesion: 0.18
Nodes (7): SkynestAssets, AssetInfo, UIFont, Application, Font, Object, WaitForEndOfFrame

### Community 26 - "Animation.Play()"
Cohesion: 0.20
Nodes (4): CronJob, Animation, this[], AnimationClip

### Community 27 - "Object"
Cohesion: 0.24
Nodes (5): Object, GenericAssetProvider, GameObject, Resources, TextAsset

### Community 28 - "PS4 PORT — kontynuacja (HANDOFF)"
Cohesion: 0.20
Nodes (10): PS4 PORT — kontynuacja (HANDOFF), CE-30008-1 (błąd uruchomienia z XMB), ConsoleLoadingVisual — nadrukowane ekrany ŁADOWANIE/start, Profil epic-port-bundled.profile, Native startup bar — ekran PlayStation Edition (1920x1080), NativeLoadingSprite — geometria OnFill/UV of native GenericProgressBar_Body / EnchantmentBar_Fill, One-PKG — EpicPort-PS4-OnePkg.pkg (WindowsLab + Orbis-Win v0.0.9), SceneLoadingMgr.PortStartupSceneProgress (+2 more)

### Community 31 - "VideoAspectRatio"
Cohesion: 0.22
Nodes (5): VideoAspectRatio, FitInside, VideoPlayer, VideoRenderMode, CameraNearPlane

### Community 32 - "CONTROLLER.md"
Cohesion: 0.25
Nodes (7): ConsoleControlFlowTests, ConsoleControlsTests, Tryb Epic Console — profil Orbis-Win (-epic-console), Atlas Hotspots_01 (alternatywny atlas poziomów), Selection-blue — grafika zaznaczenia i gniazda (czerwony/niebieski obrys postaci), Sterowanie konsolowe Epic, Zakres sprawdzenia

### Community 34 - "microsoft_codeanalysis"
Cohesion: 0.29
Nodes (3): AuditResult, ErrorRow, Key

### Community 35 - "ItemData"
Cohesion: 0.32
Nodes (7): IInventoryItemGameData, ItemData, InventoryItemBoundary, ItemData, ItemBoundary, DIContainerLogic, InventoryBoundary

### Community 37 - "Aktualny cel: build, prywatna instalacja i test na PS4 (buil"
Cohesion: 0.33
Nodes (5): Aktualny cel: build, prywatna instalacja i test na PS4 (build WindowsLab, prefiks Wine, push via FTP, obserwacja sprzętowa), Answer, Outcome, Q: Kontynuuj cel: build, prywatna instalacja i test na PS4., Source Nodes

### Community 38 - "Answer"
Cohesion: 0.40
Nodes (5): Answer, Outcome, Q: Co blokuje WindowsLab po wskazaniu Unity 2021.3.6f1?, Source Nodes, WindowsLab zablokowany po wskazaniu Unity 2021.3.6f1 (timeout IPC licencji, odrzucenie maszyny; wymaga ekranu, brak zatwierdzenia)

### Community 39 - "query_20261122_170527_a52802fc_czy_dwa_błędy_starego_api_ngu"
Cohesion: 0.40
Nodes (4): Answer, Outcome, Q: Czy dwa błędy starego API NGUI wymagają zmiany gry w Unity 2021?, Source Nodes

### Community 40 - "Answer"
Cohesion: 0.40
Nodes (5): Answer, Outcome, Q: Czy projekt miał rzeczywisty import Unity i co blokowało jego kompilację?, Rzeczywisty import Unity 2021.3.6f1 — błędy Ads3.7.5 / ShaderGraph12.1.7, poprawa poprzez Prepare-Port, Source Nodes

### Community 41 - "Answer"
Cohesion: 0.40
Nodes (5): Answer, Outcome, Q: no to rób dalej, Source Nodes, Brak walidacji całej kopii playera — brak brakującego UnityPlayer.dll / Assembly-CSharp.dll; poprawiona w 9/9 przypadków

### Community 42 - "WWW"
Cohesion: 0.40
Nodes (3): WWW, isDone, progress

### Community 48 - "Status portu Angry Birds Epic na PS4"
Cohesion: 0.67
Nodes (3): Status portu Angry Birds Epic na PS4, EpicPortLab / PS4PortLab — profile i zapisy labu, M0 — potwierdzenie ścieżki silnika Unity na PS4 (brak backendu PS4)

### Community 49 - "Epic przez orbis-win — wybrana próba"
Cohesion: 0.67
Nodes (3): Epic przez orbis-win — wybrana próba, Complete matching Wine prefix — prefiks Wine zgodny z runtime orbis-win, Prepare-OrbisWin / Prepare-OrbisWin.py (weryfikator playera)

## Knowledge Gaps
- **147 isolated node(s):** `IPhonePlayer`, `WindowsPlayer`, `isDone`, `progress`, `AdService` (+142 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 384 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **41 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `UnityEngine` connect `Community 1` to `Community 2`, `Community 3`, `Community 5`, `Community 8`, `Community 11`, `Community 15`, `Community 21`, `Community 24`?**
  _High betweenness centrality (0.257) - this node is a cross-community bridge._
- **What connects `IPhonePlayer`, `WindowsPlayer`, `isDone` to the rest of the system?**
  _147 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Community 0` be split into smaller, more focused modules?**
  _Cohesion score 0.06298076923076923 - nodes in this community are weakly interconnected._
- **Why does `EpicPort.Input` connect `Community 1` to `Community 2`, `Community 11`, `Community 5`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **Should `Community 1` be split into smaller, more focused modules?**
  _Cohesion score 0.05143191116306254 - nodes in this community are weakly interconnected._
- **Why does `ConsoleControls` connect `Community 12` to `Community 1`, `Community 2`, `Community 6`, `Community 7`, `Community 9`, `Community 11`, `Community 17`, `Community 18`, `Community 22`, `Community 30`?**
  _High betweenness centrality (0.034) - this node is a cross-community bridge._
- **Should `Community 2` be split into smaller, more focused modules?**
  _Cohesion score 0.057912457912457915 - nodes in this community are weakly interconnected._