# Graph Report - PS4 PORT  (2026-11-26)

## Corpus Check
- cluster-only mode — file stats not available

## Summary
- 976 nodes · 1518 edges · 91 communities (45 shown, 46 thin omitted)
- Extraction: 96% EXTRACTED · 4% INFERRED · 0% AMBIGUOUS · INFERRED: 61 edges (avg confidence: 0.85)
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
- Test-Guard.ps1
- Status portu Angry Birds Epic na PS4
- Epic przez orbis-win — wybrana próba
- Unity PS4 to FPKG route assessment
- Test-Launcher.ps1
- InputBridgeTests.csproj
- LocalAssetsTests.csproj
- LocalizationFlowTests.csproj
- ProfileLifecycleTests.csproj
- StorageTests.csproj
- UnityApiCompile.csproj
- Build-StandaloneLauncherPkg.ps1
- EpicDataAudit.csproj
- SourceCompileAudit.csproj
- Q: Where are Lucky Coin package prices and Elite skin unlock
- Fetch-OrbisPrerequisites.ps1
- Prepare-Port.ps1
- Reports/patch-manifest.json (~30-34 planned adaptations, sou
- PS4 Remote Play attempts (Saved PS4-856, TCP 9090 refused, d
- Tools/EpicDataAudit (balancing/shop data audit tools)
- Tools/Prepare-OrbisWin.py (stage/validate player via pw_pref
- Historical Unity backend blocker
- Build-Port.ps1
- Get-OpenOrbisTools.ps1
- Read-UnityBuildFailure.ps1
- Test-Console.ps1
- Test-OpenOrbis.ps1
- Test-UnityAssemblyCompile.ps1
- Verify-Reference.ps1

## God Nodes (most connected - your core abstractions)
1. `ConsoleControls` - 34 edges
2. `PortInput` - 27 edges
3. `MonoBehaviour` - 26 edges
4. `UnityEngine` - 21 edges
5. `ConsoleSelectionVisual` - 20 edges
6. `EpicPort.Input` - 19 edges
7. `DIContainerInfrastructure` - 17 edges
8. `Rect` - 16 edges
9. `Vector3` - 16 edges
10. `KeyCode` - 15 edges

## Surprising Connections (you probably didn't know these)
- `PortInputDriver` --inherits--> `MonoBehaviour`  [EXTRACTED]
  PortOverlay/Assets/EpicPort/Runtime/PortInputDriver.cs → Tests/ConsoleControlFlowTests/HostBoundary.cs
- `ConsoleSelectionVisual` --references--> `Texture2D`  [EXTRACTED]
  PortOverlay/Assets/EpicPort/Runtime/ConsoleSelectionVisual.cs → Tests/ConsoleControlFlowTests/HostBoundary.cs
- `ConsoleSelectionVisual` --references--> `Transform`  [EXTRACTED]
  PortOverlay/Assets/EpicPort/Runtime/ConsoleSelectionVisual.cs → Tests/ConsoleControlFlowTests/HostBoundary.cs
- `NativeLoadingSprite` --references--> `Vector2`  [EXTRACTED]
  PortOverlay/Assets/EpicPort/Runtime/NativeLoadingSprite.cs → Tests/ConsoleControlFlowTests/HostBoundary.cs
- `MouseScrollDelta` --calls--> `Vector2`  [INFERRED]
  PortOverlay/Assets/EpicPort/Runtime/PortInput.cs → Tests/ConsoleControlFlowTests/HostBoundary.cs

## Import Cycles
- None detected.

## Communities (91 total, 46 thin omitted)

### Community 0 - ".setUp()"
Cohesion: 0.06
Nodes (8): ConsoleControls, Target, ConsoleFocusState, Actor, Selected, ConsoleTarget, PortInputDriver, LayerMask

### Community 1 - "chbglib_text"
Cohesion: 0.06
Nodes (20): audit_runtime_links(), FontTests, FramingTests, payload(), ProviderAuditTests, audit(), scalar(), main() (+12 more)

### Community 2 - "NativeLoadingSprite"
Cohesion: 0.06
Nodes (14): PortBuild, Receipt, ConsoleOutlineRegion, ConsoleSelectionVisual, SavedTexture, PortInput, BackPressed, CancelledThisFrame (+6 more)

### Community 3 - "Constants"
Cohesion: 0.06
Nodes (32): StartupLoadingAudit, Receipt, ConsoleLoadingVisual, NativeLoadingSprite, StartupProgressState, Finished, Value, Rect (+24 more)

### Community 4 - "Version"
Cohesion: 0.06
Nodes (23): PortInputDriver, GameObject, Input, KeyCode, Escape, F8, I, J (+15 more)

### Community 5 - "Attribute"
Cohesion: 0.07
Nodes (19): ABH.GameDatas, Rcs, AOT, Interfaces.GameClient, UnityEngine.Networking, AssetDataExtensions, ContentLoader, DebugLog (+11 more)

### Community 6 - "ConsoleSelectionVisual"
Cohesion: 0.09
Nodes (28): Backend route comparison, Compatibility route evidence boundary, Homebrodot, Linux Wine preparation host, Official Unity PlayStation module, orbis-win compatibility route, ps4-kit, UnityOrbisBridge (+20 more)

### Community 7 - "Profile"
Cohesion: 0.10
Nodes (14): UnityEngine.Video, ABH.Shared.BalancingData, Prime31, Placeholder, Placeholder, BarRegistry, DebugLog, GenericUIBoundary (+6 more)

### Community 8 - "ContentLoader"
Cohesion: 0.11
Nodes (12): CampProp, CharacterControllerBattleGround, CharacterControllerCamp, ConfirmationPopupController, HotSpotWorldMapViewBase, Model, RageMeterController, ShopOfferBlindBase (+4 more)

### Community 10 - "Backend route comparison"
Cohesion: 0.11
Nodes (20): Console endpoint 192.168.100.212:2121 (GoldHEN FTP; WMI 192.168.100.212); FTPDirectories /data, /data/prospero-win, /data/pkg, /user/app, Docker container epic-wine-lab (ubuntu, 6 GB memory, /workspace bind, gcc/mingw toolchain), DXVK 2.6.2 downloaded into container (SHA-256 17761876556afd55736cb895d184f5a1c55d43350f1b1e3b129f8d28706d7992), EpicPCv2.0.0-decomp reference (offline-modified PC decompilation, pinned to Unity 2021.3.6f1), Port of Angry Birds Epic to PS4 via orbis-win experimental runtime, Graphify skill (project queries), orbis-win v0.0.9 runtime, experimental profile epic-port-lab, deployed via pw_prefix.py push; uses existing /data/prospero-win prefix and /data/prospero-win/logs, Ponytail skill (full mode active this session) (+12 more)

### Community 11 - "DIContainerInfrastructure"
Cohesion: 0.14
Nodes (6): CoreStateMgr, DIContainerInfrastructure, AdService, Version, StoreVersion, SessionService

### Community 12 - "ConsoleControls"
Cohesion: 0.11
Nodes (7): BackBoundary, CoreBoundary, DIContainerInfrastructure, LocaBoundary, OverlayBoundary, PlayerBoundary, TutorialBoundary

### Community 14 - "Console endpoint 192.168.100.212:2121 (GoldHEN FTP; WMI 192."
Cohesion: 0.13
Nodes (10): Assets.Scripts.Services.Infrastructure.Time, BeaconConnectionMgr, ContentLoader, TimingServiceSkynestOnlyImpl, Application, Mathf, Object, RuntimePlatform (+2 more)

### Community 16 - "BackBoundary"
Cohesion: 0.16
Nodes (11): DIContainerInfrastructure, DragController, ConsoleLoadingVisual, PortInput, ScreenElements, Tutorial, UIPanel, Debug (+3 more)

### Community 17 - "Actor"
Cohesion: 0.16
Nodes (11): Input, KeyCode, DownArrow, Escape, H, LeftArrow, Return, RightArrow (+3 more)

### Community 18 - "ConsoleControls.CenterSelection()"
Cohesion: 0.16
Nodes (3): build_runtime_arguments(), is_runtime_argument(), main()

### Community 19 - "Input"
Cohesion: 0.14
Nodes (4): ClientInfo, Application, persistentDataPath, PlayerPrefs

### Community 20 - "main()"
Cohesion: 0.16
Nodes (7): Font, GUI, GUISkin, GUIStyle, Mathf, TextAnchor, MiddleCenter

### Community 21 - "Dictionary"
Cohesion: 0.15
Nodes (7): ConsoleSelectionVisual, NGUITools, Camera, Color, black, white, GUIStyleState

### Community 22 - "Mathf.Max()"
Cohesion: 0.14
Nodes (6): Object, ContentLoader, UIInputTrigger, BoxCollider, GameObject, MonoBehaviour

### Community 23 - "SystemLanguage"
Cohesion: 0.14
Nodes (14): SystemLanguage, Chinese, ChineseSimplified, ChineseTraditional, English, French, German, Italian (+6 more)

### Community 25 - "PreparationTests"
Cohesion: 0.18
Nodes (7): SkynestAssets, AssetInfo, UIFont, Application, Font, Object, WaitForEndOfFrame

### Community 27 - "Object"
Cohesion: 0.29
Nodes (3): ComicCutsceneStateMgr, VideoCutsceneStateMgr, Program

### Community 29 - "MonoBehaviour.StartCoroutine()"
Cohesion: 0.20
Nodes (4): CronJob, Animation, this[], AnimationClip

### Community 30 - "VideoCutsceneStateMgr"
Cohesion: 0.20
Nodes (6): GameObject, SendMessageOptions, DontRequireReceiver, Transform, Transform, parent

### Community 31 - "VideoAspectRatio"
Cohesion: 0.24
Nodes (5): Object, GenericAssetProvider, GameObject, Resources, TextAsset

### Community 32 - "CONTROLLER.md"
Cohesion: 0.20
Nodes (10): PS4 PORT — kontynuacja (HANDOFF), CE-30008-1 (błąd uruchomienia z XMB), ConsoleLoadingVisual — nadrukowane ekrany ŁADOWANIE/start, Profil epic-port-bundled.profile, Native startup bar — ekran PlayStation Edition (1920x1080), NativeLoadingSprite — geometria OnFill/UV of native GenericProgressBar_Body / EnchantmentBar_Fill, One-PKG — EpicPort-PS4-OnePkg.pkg (WindowsLab + Orbis-Win v0.0.9), SceneLoadingMgr.PortStartupSceneProgress (+2 more)

### Community 34 - "microsoft_codeanalysis"
Cohesion: 0.24
Nodes (4): MousePosition, UIScrollView, Vector3, zero

### Community 35 - "ItemData"
Cohesion: 0.22
Nodes (7): UICamera, Hit, Bounds, max, min, Collider, name

### Community 36 - "ConsoleControlFlowTests.csproj"
Cohesion: 0.22
Nodes (3): DebugLog, LoadingBoundary, ScreenBoundary

### Community 37 - "Aktualny cel: build, prywatna instalacja i test na PS4 (buil"
Cohesion: 0.22
Nodes (5): VideoAspectRatio, FitInside, VideoPlayer, VideoRenderMode, CameraNearPlane

### Community 39 - "query_20261122_170527_a52802fc_czy_dwa_błędy_starego_api_ngu"
Cohesion: 0.25
Nodes (7): ConsoleControlFlowTests, ConsoleControlsTests, Tryb Epic Console — profil Orbis-Win (-epic-console), Atlas Hotspots_01 (alternatywny atlas poziomów), Selection-blue — grafika zaznaczenia i gniazda (czerwony/niebieski obrys postaci), Sterowanie konsolowe Epic, Zakres sprawdzenia

### Community 41 - "Answer"
Cohesion: 0.29
Nodes (3): AuditResult, ErrorRow, Key

### Community 42 - "WWW"
Cohesion: 0.25
Nodes (7): PointerState, Cancelled, Down, Held, Up, X, Y

### Community 43 - "AssetInfo"
Cohesion: 0.32
Nodes (7): IInventoryItemGameData, ItemData, InventoryItemBoundary, ItemData, ItemBoundary, DIContainerLogic, InventoryBoundary

### Community 45 - "Separate implementation, static, Unity, desktop, PS4 build a"
Cohesion: 0.33
Nodes (5): Aktualny cel: build, prywatna instalacja i test na PS4 (build WindowsLab, prefiks Wine, push via FTP, obserwacja sprzętowa), Answer, Outcome, Q: Kontynuuj cel: build, prywatna instalacja i test na PS4., Source Nodes

### Community 46 - "DebugLog"
Cohesion: 0.33
Nodes (5): ConsoleTargetKind, Actor, Control, Level, Target

### Community 47 - "Test-Guard.ps1"
Cohesion: 0.40
Nodes (4): Core, Loader, ShopWindowStateMgr, DIContainerInfrastructure

### Community 48 - "Status portu Angry Birds Epic na PS4"
Cohesion: 0.40
Nodes (5): Answer, Outcome, Q: Co blokuje WindowsLab po wskazaniu Unity 2021.3.6f1?, Source Nodes, WindowsLab zablokowany po wskazaniu Unity 2021.3.6f1 (timeout IPC licencji, odrzucenie maszyny; wymaga ekranu, brak zatwierdzenia)

### Community 49 - "Epic przez orbis-win — wybrana próba"
Cohesion: 0.40
Nodes (4): Answer, Outcome, Q: Czy dwa błędy starego API NGUI wymagają zmiany gry w Unity 2021?, Source Nodes

### Community 50 - "Unity PS4 to FPKG route assessment"
Cohesion: 0.40
Nodes (5): Answer, Outcome, Q: Czy projekt miał rzeczywisty import Unity i co blokowało jego kompilację?, Rzeczywisty import Unity 2021.3.6f1 — błędy Ads3.7.5 / ShaderGraph12.1.7, poprawa poprzez Prepare-Port, Source Nodes

### Community 51 - "Test-Launcher.ps1"
Cohesion: 0.40
Nodes (5): Answer, Outcome, Q: no to rób dalej, Source Nodes, Brak walidacji całej kopii playera — brak brakującego UnityPlayer.dll / Assembly-CSharp.dll; poprawiona w 9/9 przypadków

### Community 52 - "InputBridgeTests.csproj"
Cohesion: 0.40
Nodes (3): WWW, isDone, progress

### Community 59 - "Build-StandaloneLauncherPkg.ps1"
Cohesion: 0.67
Nodes (3): Status portu Angry Birds Epic na PS4, EpicPortLab / PS4PortLab — profile i zapisy labu, M0 — potwierdzenie ścieżki silnika Unity na PS4 (brak backendu PS4)

### Community 60 - "EpicDataAudit.csproj"
Cohesion: 0.67
Nodes (3): Epic przez orbis-win — wybrana próba, Complete matching Wine prefix — prefiks Wine zgodny z runtime orbis-win, Prepare-OrbisWin / Prepare-OrbisWin.py (weryfikator playera)

## Knowledge Gaps
- **145 isolated node(s):** `Actor`, `Selected`, `AdService`, `StoreVersion`, `IPhonePlayer` (+140 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 398 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **46 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Work-memory lessons

**Known dead ends** — questions that led nowhere; don't re-derive.
- "Where are Lucky Coin package prices and Elite skin unlock rules implemented?"

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `UnityEngine` connect `GameObject` to `Constants`, `Version`, `Attribute`, `Answer`, `Profile`, `Console endpoint 192.168.100.212:2121 (GoldHEN FTP; WMI 192.`, `Placeholder`, `BackBoundary`, `Input`, `chimera_library_components_services`, `PreparationTests`?**
  _High betweenness centrality (0.247) - this node is a cross-community bridge._
- **What connects `Actor`, `Selected`, `AdService` to the rest of the system?**
  _145 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `.setUp()` be split into smaller, more focused modules?**
  _Cohesion score 0.056338028169014086 - nodes in this community are weakly interconnected._
- **Why does `EpicPort.Input` connect `GameObject` to `Constants`, `Version`, `Answer`, `DebugLog`, `Placeholder`, `BackBoundary`?**
  _High betweenness centrality (0.065) - this node is a cross-community bridge._
- **Should `chbglib_text` be split into smaller, more focused modules?**
  _Cohesion score 0.06298076923076923 - nodes in this community are weakly interconnected._
- **Why does `ConsoleControls` connect `.setUp()` to `main()`, `NativeLoadingSprite`, `ConsoleControlFlowTests.csproj`, `GameObject`?**
  _High betweenness centrality (0.045) - this node is a cross-community bridge._
- **Should `NativeLoadingSprite` be split into smaller, more focused modules?**
  _Cohesion score 0.06168831168831169 - nodes in this community are weakly interconnected._