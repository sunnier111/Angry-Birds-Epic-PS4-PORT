# PS4 PORT — handoff

## 15 December 2026 — Setup 01.03 closes normally on the development console

Setup 01.02 completed with an existing Wine prefix, then crashed SceShellUI while
requesting home navigation. The shared launcher now requests application termination
through SystemService. The log for Setup 01.03 shows setup completion, process
termination and restored XMB focus. Fresh prefix extraction and Game 01.02 launch
remain unverified. See [installation](INSTALL.md) and
[console diagnosis](../Reports/setup-console-diagnosis.json).


## 24 November — private One-PKG installer installed, launch error still open

The private package `Artifacts/AngryBirdsEpic-PS4-OnePkg.pkg` (2,143,354,880 bytes, SHA-256
`B65C54E522CFC9F8CB6E61E8A18B9982C9BD91286C642DC162AE03C0E61B8A9C`) contains the WindowsLab
player (792 files) and the Orbis-Win v0.0.9 runtime. No separate Orbis-Win app or tile is
required. The XMB launcher is designed to start the bundled runtime, which launches the game
from `/app0/EpicPortLab`. The transfer to `/data/pkg/AngryBirdsEpic-PS4-OnePkg.pkg` completed.
Downloading the entire PKG back confirmed its SHA-256. GoldHEN added it to Downloads, and the
Angry Birds Epic tile appeared on the XMB after verification. FTP confirmed the full `app.pkg`
at the same size and the `ABEP00001` metadata. Launching from the XMB returned `CE-30008-1`
(“Cannot start the application”). Installation was observed, but the eboot/bootstrap did not
launch successfully. The auxiliary profile `epic-port-bundled.profile` is a separate file in
`/data/prospero-win/profiles/`. Its readback hash also matched. Reports:
`Reports/one-pkg-console-staging.json`, `Reports/one-pkg-launch-attempt.json`.

A clean console needs additional setup. This installation reused the existing full Wine prefix
`/data/prospero-win/prefixes/epic-port-lab`, including its user data and saves. The package is
not a native Unity PS4 build. Installation and the tile were observed on hardware, but the
application failed to start. The `sceSystemServiceLoadExec` bootstrap and the `Z:\\app0` path
remain unverified. The next PKG should use the user's icon
`Artifacts/AngryBirdsEpic-PS4-AppIcon.png` (512x512, SHA-256
`4D54B46C21DDFA79596F8EDC9EC3462364609D644A276487621476CEA1EAD1B1`), already the builder
default. Fix `CE-30008-1` first, then build a new package and repeat the hardware test.

## 24 November — coin and Elite offer fixes built, transfer awaiting game closure

The user reported that coin prices were still unchanged and some classes had no Elite offer. The
previous fix looked for `lucky_coin` bundles in `BuyableShopOfferBalancingData`. The data audit
found them in `PremiumShopOfferBalancingData`, where they use a mock payment catalog. The fix
therefore had no effect on the visible offers priced in game currency.

The fix adds three regular offers to `shop_global_premium_soft`. Lucky Coins x5/x50/x500 cost
100/900/8000 gold respectively. Purchases go through `ShopService.BuyShopOffer`, so the
displayed price and the currency charged come from the same offer. Elite visibility now uses the
appropriate `HaveBird`/`HaveClass` and `NotHaveClass` conditions independently of `unlock_skins`
or promotions. Two spurious duplicate Trickster offers are hidden.

The full Unity 2021.3.6f1 WindowsLab build passed
(`Reports/build-WindowsLab-coin-store-fix.json`). The user confirmed that Orbis-Win was closed.
A pull preserved 5 newer PS4 files. The pre-transfer backup is
`Artifacts/ps4-save-before-coin-store-fix-push.tar.gz` (SHA-256
`2f69a80071bc9da0e97a9b3011a3cad0441137378b2562696266056b6d65bf3d`). The push sent 3 game files
with no deletions, force or trust-size. FTP readback compared the hashes of the build, profile
and 8 user files (`Reports/ps4-coin-store-fix-verified.json`). The game was not launched after
this update. The prices and Elite availability on the PS4 screen still require a user test.

## 24 November — coin prices and Elite skin availability uploaded

Port preparation sets Lucky Coin prices according to the approved image: 5 → 100, 50 → 900, 500
→ 8000. Skin offers matching `skin_elite*` in `shop_global_classes` no longer require
`unlock_skins` or `HideUnlessOnSale`. Owning the corresponding class makes the offer visible.
The purchase still requires that class and Lucky Coins. `Tools/Prepare-Port.ps1` generates these
changes in the `Game` copy. The reference source was preserved.

The full WindowsLab build passed with the pinned Unity 2021.3.6f1 editor
(`Reports/build-WindowsLab-shop-changes-elevated.json`). The first attempt lacked WMI and
license access in the isolated environment. The second ran in the approved system context and
returned ExitCode 0. PreparationGuard passed 6/6.

Read-only FTP confirmed GoldHEN on port 2121. Before uploading, the current save and registry
files were downloaded and backed up to `Artifacts/ps4-save-before-shop-changes.tar.gz` (SHA-256
`0a956534dccbd31c7cebe2c12779891bb864239c2e98f25633020a4ce9fc274e`). Player validation covered
792 files with 0 blockers. The push to the experimental Orbis-Win prefix sent 3 files with 0
deletions, without `--force`, `--delete` or `--trust-size`. FTP readback verified the hashes of
all 8 differing files, the profile and 8 save/registry files
(`Reports/ps4-shop-changes-verified.json`). The manifest had no missing entries. Overall status:
`Reports/shop-changes-status.json`.

The Windows build was transferred to the Orbis-Win prefix. No native PS4 build was produced.
Neither this version's launch nor its shop was observed on PS4. There was no local access to the
console display or controller. The next Orbis-Win launch must confirm in-game prices and Elite
unlocking. After the push, 0 files awaited synchronization and `user.reg` had no new changes.

## 24 November — native-startup-bar uploaded and verified

The PS4 now has native-startup-bar, superseding selection-blue. The user confirmed that
Orbis-Win was closed before the update. A pull retrieved 5 changed files. The save and registry
backup is Artifacts/ps4-save-before-native-startup-bar.tar.gz, SHA256
bd0d4dee31514e82fd0a2957cdbe7d035837bf42c5814eafb5c010a4e461f6fa. Full player validation covered
792 files with zero blockers. The push sent 484 of 2611 files (1.05 GiB), with zero deletions
and without force/delete. Hash verification passed for all changed files, including
resources.assets.resS, the profile, the link table and 8 user/registry files
(Reports/ps4-native-startup-bar-verified.json). The save was unchanged.

The PlayStation Edition screen appears at exactly 1920x1080 only when the game process starts.
The approved design was retained, with the printed LOADING text and spinner removed from the
background. The bar is a separate UI element built from the original NGUI geometry and atlases:
GenericProgressBar_Body, EnchantmentBar_Fill and the progress indicator. StartupProgressState
tracks completed stages and scenes without FakeProgress or a timer. The weights estimate the
share of work rather than elapsed time or bytes. Synchronous loading can leave the bar
stationary until the next frame. It reaches 100% only once the game has initialized and the
native startup screen closes. The overlay then stays off, and later loading screens keep their
original appearance. Reports/loading-screen-design.md contains the preview, provenance and
prompt.

This upload also includes earlier pending fixes. The selected bird turns turquoise immediately.
Character outlines appear only during action selection. Hints use the native font without a
panel. Shop focus is isolated from the map, offers are revealed horizontally, and confirmation
is blocked during shop animations. Outline masks are restricted to the object bounds. Buffers,
lists and indices are reused. Informational logs omit stack traces while errors and warnings
retain their diagnostics. job-worker-count 1 was retained. No new PS4 FPS measurement
establishes whether stuttering was eliminated.

Checks covered 33 focus/crop/startup cases, 19 controller cases, 7 lifecycle cases using the
real ConsoleLoadingVisual with test boundaries, 6 PreparationGuard cases and 10 build launcher
cases. The Unity2021 D3D11 GPU audit rendered the original bar sprites at 25%/75% in 1920x1080
and counted 9436/29079 blue pixels (startup-bar-render-audit.json). The full Unity2021.3.6f1
build passed (build-WindowsLab-native-startup-bar.json). The final GPU audit returned exit 0
after it was restricted to the explicit -epic-startup-audit command. The normal Build menu does
not switch editor scenes. The original ContentLoader scene matched the reference after the
audit. Full check: 28882 files, 34 planned adaptations, 12 fonts, 0 unexpected changes
(Reports/native-startup-bar-reference-check.log).

No live PC boot or gameplay test and no PS4 hardware observation took place for this build. The
new bar was checked by GPU audit and code tests. The previous version's PC test confirmed the
font without a background before a physical Escape keypress interrupted it. This workflow did
not use CUA and no capture is active. Process 2752 was closed, lab progress was saved in
Artifacts/pc-native-startup-bar-tested-save, and the earlier isolated save was restored. The
original EpicPC profile and reference were preserved. Work is private. The inherited Idle
warning and lack of remote PS4 video/controller access remain.

Keep the earlier failed attempts on record. The first audit looked for the bar under the wrong
root, the second used Null graphics, and the third encountered an empty Sprites/Default export
in the reference. All three failed and none was uploaded. The reports
build-WindowsLab-native-startup-bar-first-failed.json, -null-graphics-failed.json and
-exported-shader-failed.json and their logs were retained. The final audit uses real D3D11 and a
working UI shader.


## 24 November — startup bar and Full HD screen under verification

The latest request was to replace the printed LOADING text and spinner with the original working
bar. Only game startup should use the PlayStation screen. Later loading screens should retain
their original appearance. Imagegen cleaned the image without redesigning the logo. The asset
pipeline prepared it at exactly 1920x1080. Private asset:
PortOverlay/Assets/EpicPort/Resources/EpicConsole/PlayStationStartup1080.png. The earlier
approved image was preserved. The importer uses NPOT=None, with no mipmaps or compression. The
Unity audit confirmed 1920x1080.

ConsoleLoadingVisual.DrawStartup completes once. ConsoleControls subsequently leaves the native
loading screens free of the overlay. StartupProgressState uses completed
ClientInfo.LoadingTracking keys (without timing values) and the fraction of scenes loaded. It
uses neither FakeProgress nor elapsed time. Stage weights estimate the share of work rather than
bytes or time remaining. Progress never goes backwards and reaches 100% only after
initialization and dismissal of the original startup screen. Later loads do not restart the
model. Prepare-Port adds SceneLoadingMgr.PortStartupSceneProgress (34 adaptations).

NativeLoadingSprite uses the exact OnFill geometry, UV coordinates and colors of the native
GenericProgressBar_Body, EnchantmentBar_Fill and GenericProgressBar_ProgressIndicator. The bar
is a separate UI element above the background. Its fill is clipped to progress and its marker
moves. The first Unity audit found that the search started under the wrong root: the bar is a
sibling of m_contentLoaderUI. Both the code and the audit now search from their common parent.
First failure: Reports/UnityBuild-WindowsLab-6d2e57b787d149f9bec5f1b0e8f97549.log.

Tests covered 33 focus/crop/startup, 19 control flow and 6 PreparationGuard cases. Reports:
Reports/startup-bar-*. The full build and GPU audit at 25%/75% are being rerun
(Reports/build-WindowsLab-native-startup-bar.json). The audit produces PNG previews
Reports/startup-bar-25.png and -75.png and startup-bar-render-audit.json. Wait for a successful
audit before uploading. The new changes have not been transferred. The PS4 still has
selection-blue. Previous test process 2752 was closed. This attempt used no CUA and has no
active screen capture. The lab save from before all attempts remains in
Artifacts/pc-save-before-shop-polish.


## 24 November — update in preparation, not yet on PS4

The console still has selection-blue, the last verified transfer. The shop-polish build was
created but a physical Escape keypress interrupted its PC test. It was not uploaded. The current
work also isolates shop focus from the map, reveals offers horizontally, blocks confirmation
during animations and immediately updates the selected bird's color. Failing and passing tests:
Reports/shop-polish-red.log, Reports/shop-polish-green.log.

Outlines now appear only during action selection (m_BirdTurnStarted with no queued action, input
lock or auto-battle). Hints use AngryBirds-Regular from the reference instead of GUI.Box.
Outline masks cover only the object bounds. Lists, the command buffer and mesh indices are
reused. Informational logs omit stack traces while errors retain them. Hardware FPS was not
measured, so elimination of all stutter remains unverified. There are 33 source adaptations. The
reference and original EpicPC profile were preserved.

The user saw the imagegen design and approved it: “Yes, implement this design.” The approved
private image is PortOverlay/Assets/EpicPort/Resources/EpicConsole/PlayStationLoading.png.
Original tool output:
C:/Users/brun1/.codex/generated_images/01a20581-b57e-7c32-80d3-393700287ab7/exec-0dbd7b7b-d3c5-4a40-b0ba-3c4e64b5180a.png.
ConsoleLoadingVisual shows it only during loading and startup. The image and font are excluded
from the repository. The screen has not yet been uploaded. Build in progress:
Reports/build-WindowsLab-console-performance.json.

PC lab test: the pre-test save is in Artifacts/pc-save-before-shop-polish. The earlier test
processes 22176 and 4860 were closed. Before ending the test, archive the current lab save,
restore the pre-test copy and reset node_repl to remove the yellow border. The original EpicPC
profile was untouched. In Sky, update window = state.window after each get_window_state so input
targets the current window state. The user was told that pressing the physical Escape key stops
automation.

After a successful PC test, confirm again that Orbis-Win is closed before pulling and backing up
the current save, staging, validating, pushing and reading back the hashes. The earlier
confirmation applied to a previous transfer. The user has tested the console since then.


## 24 November — selection graphics and the nest: selection-blue

The user confirmed that Orbis-Win was closed and again requested the fixes and upload. Changes
include the alternative level atlas from the attached Hotspots_01.png (512x512 RGBA, SHA256
5b34e26b984b49183d5963d9688c4b9dedcde93d5f95e4e442469fa36c30d4f0), restoration of each
renderer's previous property block when selection changes, alpha outlines around character
silhouettes and blue outlines around buttons and nest objects. The yellow rectangles and small
arrows are gone. Button masks use the NGUI geometry and UVs, including rounded edges and
nine-sliced sprites. The attached atlas is private and excluded by .gitignore.

CharacterControllerCamp and active CampProp objects can now be selected. X invokes the original
OnTouchClicked handler. CampProp.PortCanSelect respects the game's click lock and requires
initialization and a model. Confirmation dialogs exclude nest objects. Collision, visibility and
tutorial filters still apply.

The user's screenshots showed vertically flipped outlines in the first selection-art player.
That build was never uploaded. The fix projects the mask into screen space without flipping the
render target when drawing directly in the GUI. Only CharacterAssetController contributes to the
outline, excluding the health bar. On PC the user confirmed, “Yes, they line up.” The agent
observed matching blue outlines around the nest entry, options and nest shop buttons, entry to
the nest with X and the selected level's atlas. Report:
Reports/pc-selection-blue-verification.json. Image: Reports/selection-blue-button.png. Test
process PID15356 was closed and node_repl capture reset. Lab progress was preserved in
Artifacts/pc-selection-blue-tested-save and the preceding isolated PC save restored. The
original EpicPC profile was untouched.

The full Unity 2021.3.6f1 build passed (Reports/build-WindowsLab-selection-blue.json). Test
results: controls 14/14, including 4 new nest cases, selection 17/17, comic/video 11/11,
PreparationGuard 6/6. The flow tests use a controlled rendering boundary and do not test
shaders. Visual alignment was checked separately in the PC player. There are 32 source
adaptations in total. Controls documentation: docs/CONTROLLER.md.

The pre-update pull retrieved 5 changed files out of 2611 on the console. Current save and
registry archive: Artifacts/ps4-save-before-selection-blue.tar.gz, SHA256
ed1c750e0e1edd5f7352e60d4ca841747340e7b431689c82740926400a089807. Validation of the full local
player covered 792 files with zero blockers (Reports/orbis-win-selection-blue-validation.json).

The push sent 484 of 2611 files (1.04 GiB), with 0 deletions. SHA-256 readback passed for every
changed file, including resources.assets.resS, the profile and the symlink table. The 8
user/registry files were also read back and matched the pre-update copy. The save was unchanged.
Report: Reports/ps4-selection-blue-verified.json. The new manifest matches all 792 files in the
validated build. This version supersedes controller-polish. Reference check: 28882 files, 32
planned adaptations, 12 fonts, 0 unexpected changes (Reports/reference-integrity.json).

No new PS4 hardware observation was made. The runtime and remote video/controller channel were
unchanged. The inherited Idle warning remains. The next hardware test covers outline alignment,
birds and objects in the nest, a full battle, saving and restart. The successful upload and PC
test do not verify these on hardware.


## 24 November — controller fixes and L2 details uploaded

Latest build: Reports/build-WindowsLab-controller-polish.json, Unity 2021.3.6f1, exit 0.
Confirmation dialogs now take priority over comics and videos. A button fires once without
remaining pressed. Opening a popup no longer clicks the background, and losing the turn clears
any pending action. Cancel is selected by default. Manual target selection remains stable. L2
opens or closes the existing details for the highlighted character. Circle closes those details
first. The profile includes l2=h and retains job-worker-count 1. Instructions:
docs/CONTROLLER.md.

Checks passed for focus (17/17), control flow in the real class with controlled Unity boundaries
(10/10), input (14/14), comics/video (11/11), local assets (10/10) and PreparationGuard (6/6).
The PC test opened bird and enemy details, confirmed X was blocked, closed the details with
Circle and observed a subsequent accepted attack (Reports/pc-controller-polish-smoke.json). This
attempt did not finish a full battle. Back did not open the popup during the initial tutorial,
so popup behavior was checked only in control-class tests. The previous isolated PC save was
restored and the new test archived. The specific test process was closed and node_repl reset to
remove the border.

PS4: the pull found 0/2611 changes. The users directory and registry were backed up to
Artifacts/ps4-save-before-controller-polish.tar.gz. Validation covered 792 files with no
blockers. The push sent 3/2611 files with 0 deletions and without force/delete. The profile also
matched on readback. Reports/ps4-controller-polish-verified.json confirms hashes for changed
files, the profile, the link table and all 8 user/registry files. The save was unchanged. This
update supersedes console-final.

No new PS4 hardware observation was made. Remote launch, video and controller access were still
unavailable. Do not ask the user to watch the TV while away. The inherited Idle animation
warning remains. A text audit of 161 default animations found no missing name but does not
resolve the runtime warning.


## 24 November — attempt at an unattended remote test

The user was away and asked for the PS4 to be operated remotely. The hardware test did not
start. The installed Sony PS Remote Play 9.5.0.08040 had an entry for PS4-856, but the
connection failed and local discovery fell back to internet search. UDP 987 unicast discovery
received no response from either Windows or the container. The firewall, PSN and firmware were
unchanged.

FTP worked and TCP 9295 responded, which alone did not establish a working session. The final
TCP check found 9020 and 9090 closed. The installed runtime has script=0. Its macros require a
separate build and a running application. A small one-off helper for reporting launch-function
availability was built from the open Scene-Collective/ps4-payload-sdk pinned to
fd4f7299d1da5f5601c164a02b6d6d019ac8630a. It applies no patches and changes no permissions. The
helper was never sent: TCP 9090 refused the connection before sendall. There is no evidence that
the helper reached the console or that a native probe ran. The code and binaries exist only in
the ignored Artifacts/ps4-remote-probe directory. Attempt report:
Reports/ps4-autonomous-access-attempt.json.

The new game build remains privately installed with verified hashes
(Reports/ps4-console-final-verified.json). Saves were unchanged. There was no confirmed remote
channel for launching the game, viewing its output and controlling it. Do not ask the user to
watch the TV while away. A working remote channel is needed first. PC tests and transfers do not
establish a PS4 test. After these attempts, node_repl capture was reset to remove the yellow
border.

## 24 November — final build uploaded and checked

The user confirmed that Orbis-Win was closed and requested the transfer. The pull returned exit
0 with 0 changed files out of 2611. The save and registry were backed up to
Artifacts/ps4-save-before-console-final.tar.gz, SHA-256
27fc94cac132ba2356fe47cf0d4fc5e32ee8abd08bb43054e85e587a18d91648. Full player validation covered
792 files with 0 blockers (Reports/orbis-win-console-final-validation.json).

The push sent 3 of 2611 files, with 0 deletions and without force/delete
(Reports/ps4-console-final-push.log). PS4 readback passed
(Reports/ps4-console-final-verified.json), covering SHA-256 for Assembly-CSharp.dll, .pdb,
boot.config and the profile, as well as 8 user/registry files and the link table. The
post-transfer manifest matches every file in the validated final build. The console now has the
tutorial chili fix and the fix that unblocks the comic after the exit popup is canceled. The
update changed no user saves.

Controls: select with the stick/D-pad. Press X on a bird, select a target, then press X. Circle
cancels or goes back. Triangle uses chili on the highlighted bird. X advances the comic. R1
skips the comic or toggles scene speed. The profile retains -job-worker-count 1. The new
controls and final fixes still require observation on PS4. A full battle with these controls,
saving and restarting, offline play and pause/resume remain unverified on hardware. The transfer
alone establishes no gameplay result.

## 24 November update — final build ready

FTP access, WMI and require_escalated approval were checked again and worked. The previous final
build had been blocked by an approval limit rather than a finding that the action was dangerous.
That limit had cleared.

The positive chili test passed on PC. Reports/PC-console-chili-fixed.log contains User activated
rage skill: bird_red_cinematic and [EpicConsole] Chili action accepted. Screenshot:
Reports/console-controls-chili.png. The test game was closed and node_repl reset to end capture.
The winning lab profile was restored and the chili test archived in
Artifacts/pc-console-chili-fixed-save.

The fix also restores X/R1 after canceling the exit popup in a comic. The failing regression is
in Reports/cutscene-console-exit-red.log. All 11/11 cases passed after the fix
(Reports/cutscene-console-exit-green.log). The final full Unity 2021.3.6f1 build passed
(Reports/build-WindowsLab-console-controls.json). All 31/31 current adaptations were checked
against the reference and manifest hashes.

The latest chili and popup cancellation fixes are not yet on PS4. Awaiting user confirmation
that Orbis-Win is still closed. Then pull the current files, make a fresh save/manifest archive,
stage the full build while preserving users/.reg, validate it, do a normal push without
force/delete and read back the hashes of changed files and saves. The console still has the
first controller version with the overly restrictive chili condition
(Reports/ps4-console-controls-verified.json).

## Console controls — work continued on 23 November

The user was away and requested unattended bug fixes and stick selection of characters and
levels in place of the cursor. They closed Orbis-Win before the update. In the new -epic-console
mode, the left stick or D-pad selects objects. X selects a bird and then a target. Circle
cancels. R1 speeds up scenes or skips a comic, and X advances the comic. Triangle uses chili on
the highlighted bird. The reference source and EpicPC save were preserved.

A false change notification for immutable offline data caused a restart popup every time the map
opened. The regression failed before the fix and all 10/10 LocalAssetsTests passed afterward.
The null UniqueSpecialShopOffers seen in the PS4 log was also fixed. On PC, the keyboard
equivalents of the controller profile were used to complete a standard SouthBeach_01 battle,
defend, attack, cancel, collect a 3-star reward, return to the map and select another level with
directional input that moved the camera. Evidence: Reports/PC-console-controls-chili.log and
console-controls-map.png.

The first update of this version is already on PS4: 3 changed files, the profile and 0
deletions. SHA-256 readback passed for the new files, profile, 8 user files and link table
(Reports/ps4-console-controls-verified.json). Save archive:
Artifacts/ps4-save-before-console-controls.tar.gz (SHA 27fc94ca...d91648). An additional chili
test found that PortCanAct was too restrictive. The tutorial blocks a normal drag but must allow
chili. The fix was built in Unity and the positive PC test is being rerun. This latest fix has
not yet been sent to PS4. The current player in Game/Builds/WindowsLab is newer than the console
copy. Do not mark the chili test passed until the log shows Chili action accepted after Space.

The target profile Artifacts/epic-port-lab-console.profile, SHA
6fcf089bf4dbf87a476f8e07ebaee5d0e1e53effb3ff3d1915d34a1d96fe50bb, passed the pinned upstream
parser, including stick/Enter/Tab/Space mappings. Full build:
Reports/build-WindowsLab-console-controls.json. Tests cover 14 focus, 14 bridge, 8 storage and
currently 10 cutscene cases. Reference integrity: 28882 files, 31 planned adaptations and 0
unplanned changes. After the chili fix, all 31/31 current source and adaptation hashes were also
compared with the manifest.

Close the PC game using the exact PID from Reports/pc-console-test.pid. After each preview, run
node_repl js_reset to remove the yellow border. The winning PC test save is in
Artifacts/pc-console-controls-first-win. A fresh chili test is in progress. The user will
observe the final PS4 result on the TV. The new controls, saving/loading, offline play and
pause/resume on PS4 still require hardware confirmation. The known SmoothMoves Idle startup
animation error remains in the log. Console mode hides only the Unity development console
window. Errors are still written to the log file.

## Latest test — controller input blocked in the comic

The user confirmed that the comic appears but cannot be advanced with the controller. The first
PS4 battle has not passed. Player.log in Reports/ps4-comic-input-block.log confirms that
ComicCutscene_01 finished loading. At 19:48 UTC on 23 November, only a trial input profile was
deployed: mode=keyboard, left stick=mouse (800 px/s), X=left mouse button,
Circle/Options=Escape. Other settings, including -job-worker-count 1, were retained. The pinned
upstream parser passed with mapping assertions. The profile was read back from PS4 and compared
byte for byte. SHA-256: 07d1cbfc77c55e8ee5db8378f604a0b0b6d5a2c7c53e0239c9610de5dcc02480.
Report: Reports/ps4-mouse-profile-verified.json. The previous profile was retained in
Artifacts/ps4-profile-before-mouse.profile (SHA fded91dd...46d8c). Game and saves were
unchanged. The user was asked to close and reopen Orbis-Win, move the cursor and click to
advance. The result is pending. Parser validation does not establish that the controls work on
the console. The local container library still has the previous job-one profile. Once the trial
passes, reconcile the profiles before the next push. Pull changed saves before any full push.

## Follow-up after the fix was confirmed

On 23 November the user confirmed “fixed, keep going” after deployment of the video fallback to
ComicCutscene_01. The fix is on PS4 and the profile still includes `-job-worker-count 1`. A full
first battle using only the controller is under test. The user was asked for the result.
Saving/restarting and pause/resume through the PS menu must follow. Confirmation of the fix does
not establish that the whole battle or saving passed. New session logs were preserved in
Reports/HardwareTrials/video-fallback-confirmed (early startup snapshot). No PC screen capture
is active. Reset the preview after each test to remove the yellow border as requested.

## Latest progress — 23 November 2026, first player and PS4 runtime

### Hardware follow-up — worker=1 works, intro codec fix in progress

**Final update on this fix: the video change is deployed and the user's retest is pending.**
Build Reports/build-WindowsLab-video-fallback.json passed, as did 6/6 VideoCutsceneTests and 6/6
PreparationGuard checks. The save pull ultimately returned exit 0
(Reports/ps4-prefix-pull-before-video-fix-final.log, 7 changed files out of 2610). The
.pw-exec-refused file was not empty: 69 bytes, owner=1, mode=0600, RETR=550. The earlier
hypotheses about MLSD and an empty file were wrong. The author's source confirms that the
runtime removes this temporary process-launch refusal report at startup. The file was preserved,
permissions were not changed and no read was forced. The wrapper Artifacts/sync-epic-prefix.py
excludes only this marker at the root of this prefix and preserves upstream behavior elsewhere.
Two assertions check the scope of the exclusion and preservation of user.reg. The earlier
goldhen-*-sync.py diagnostic attempts were removed. Their failure logs remain in Reports. Use
only sync-epic-prefix.py.

Save and registry archive: Artifacts/ps4-save-before-video-fallback.tar.gz, SHA-256
2c7119a555181659b9a7a3e9107666bef079a014776d48c6b0e3f76dbdfa7dca. The new player was copied into
the existing prefix and the local profile set to job-one. Full local validation covered 792
files with no blockers (Reports/orbis-win-video-fallback-validation.json). The upstream push
returned exit 0 (Reports/ps4-video-fallback-push.log), with 3 changed files and 0 deletions.
Reports/ps4-video-fallback-verified.json records successful SHA-256 readback of the new
Assembly-CSharp.dll, .pdb and boot.config, the profile and link table. Comparing manifests
confirmed preservation of all user data. Large unchanged assets retain their previously verified
SHA-256 hashes. Verify-Reference also passed after the fix: 28 882 files, 30 planned adaptations
and 0 unplanned changes. The reference and original EpicPC profile were preserved.

The user was asked to restart, check whether the comic appears after loading and try advancing
with the controller. The game may now be restarted. The earlier confirmation of closure no
longer describes the current process state. After the response, collect new logs in a separate
trial directory, choosing sessions by the time= header (ring 0..7). If the comic and controls
work, test a full first battle with the controller, saving, reopening and pause/resume.

These observations supersede the older entries below that describe a failure to start:
- The original configuration and `-force-gfx-direct` both stopped after Mono reload, with 0
  frames. Disabling `player-connection-debug` also had no effect (Debug=0 in the log). The
  original boot configuration was restored exactly, SHA-256
  d1ff3e1135a343d7994b373722e3541c4d2d1f09657bd20164111863466a90a0.
- **`-job-worker-count 1` allowed the game to start on PS4.** The user confirmed the loading
  screen and audio, followed by a black screen. All other settings are original. The console
  profile hash is fded91dded6392872bc5023014af0c000ed86c2e1d5f93b0a2b17b3cede46d8c. Local
  candidate: Artifacts/epic-port-lab-job-one.profile. Keep this parameter.
- Logs: Reports/HardwareTrials/job-one/Player.log and session-*.log. The black screen has a
  specific cause: WindowsVideoMedia 0xc00d36c4, Unsupported bytestream type on
  live_videoclipintro.mp4. The file was present, previously read back from the console and
  verified by SHA-256.
- The original VideoCutscene_01 scene sets m_FallbackSceneTitle=ComicCutscene_01. Prepare-Port
  extends the existing fallback to VideoPlayer.errorReceived, stops the failed video, allows
  only one transition and ends the waiting coroutine without skipping the comic. Normal video
  completion is preserved. Tests/VideoCutsceneTests: 6/6, including two new regressions that
  initially failed. New full build: Reports/build-WindowsLab-video-fallback.json, Status=built,
  239 scenes, 1 572 535 321 bytes. The old build was preserved in
  Artifacts/WindowsLab-before-video-fallback. The fix has not yet been tested on hardware.
- **The user confirmed Orbis-Win is closed. Keep it closed until the update.** Before copying
  the new player, pull console changes and saves to /opt/epic-library. The regular upstream pull
  failed on what was then thought to be an empty .pw-exec-refused file: RETR returns 550. MLSD
  listing works, ruling out the earlier listing hypothesis. Pull in progress via
  Artifacts/goldhen-empty-aware-sync.py, log
  Reports/ps4-prefix-pull-before-video-fix-empty-aware.log. This uses the same upstream logic
  with empty-file handling only when SIZE=0. It does not skip nonempty or inaccessible files.
  Assertions check four controlled cases before connecting. Artifacts/goldhen-prefix-sync.py was
  an unnecessary LIST adapter attempt and should not be used.
- After a successful pull, keep the manifest and downloaded save, copy the new player into the
  existing prefix without deleting user data or prefs, set the local profile to job-one, run
  full local validation and push upstream without force/delete. Verify SHA-256 for changed files
  and the profile. The unchanged, previously verified 1.8 GiB need not be downloaded again. Do
  not overwrite console progress with an empty prefix.
- The runtime logs rotate through **session-0..7.log**. Choose the latest by `time=` in the
  header, not by the largest file number. Save the logs in a separate trial directory before
  restarting again. No-debug logs: Reports/HardwareTrials/no-debug. The “PS5” renderer name in
  the log is a runtime label and does not identify the console.

The goal remains open. After the update, confirm the comic and the start of gameplay, a full
first battle with the controller, saving/loading and resume on PS4. The user has observed video
and sound on PS4, but not the battle itself.

**Latest status: Epic files deployed and verified, awaiting PS4 launch.** The upstream push
returned exit 0: 2606/2606 files, 1 935 339 470 bytes, no --force/--delete/--trust-size and 0
deletions. Full readback returned exit 0 (Reports/ps4-full-prefix-readback.json), status
all-manifest-files-and-profile-sha256-verified. SHA-256 matched for all 2606 manifest files and
the profile (82d497bb7dd0661cc15dea40d25c6d9bdd252070d2894fb54dd2ae306bad8d08). Both paths in
the single link table were verified (Reports/ps4-prefix-link-tables.json).
Reports/ps4-epic-deployment.json describes the result. Before the game started, the console logs
contained session-0.log and session-1.log. The user was asked to close and reopen Orbis-Win,
select Angry Birds Epic - private port lab, and confirm video and sound or report an error. No
reply or observation of Epic running on PS4 had yet been received. Next: collect new logs, test
the first battle with the controller, save/load and resume. The verified transfer does not
supply these observations.

Wine and transfer update (23 November): Wine 11.17 was built and run, and wowprospero.dll was
ready. Reports/host-wine-build.json records commits, the build stamp and the DLL SHA-256.
Running Artifacts/prepare-epic-prefix.sh performed wineboot and prepared the prospero user,
registry, both ntdll architectures, DXVK x64, the full player and profile. The script returned
exit 0. Reports/orbis-win-complete-prefix-validation.json recorded no blockers, x86_64 and
matches for all 792 selected player files. This was local validation. Gameplay on PS4 was not
tested.

**In progress: upstream push** from the epic-wine-lab container, /opt/prospero-win:
pw_prefix.py push epic-port-lab --library /opt/epic-library
--host 192.168.100.212 --port 2121
--cpu-dll /opt/prospero-win/.deps/wine-host/build/dlls/wowprospero/x86_64-windows/wowprospero.dll
Log: Reports/ps4-prefix-push.log. No --force, --delete or --trust-size. The prefix contains about 1.9 GiB/2605 files. Progress is written to /opt/epic-library/.pw/epic-port-lab.json. Do not start a parallel push. If interrupted, check the active process and log first. The same upstream push can resume once the previous one stops, with its protections in place.

**Only after the push returns exit 0**, run in the same container:
python3 /workspace/Artifacts/verify-console-prefix.py
The script checks the entire prefix manifest against the 792 selected player files, reads all manifest files back over FTP and compares SHA-256 hashes and the profile. Report: Reports/ps4-full-prefix-readback.json. Syntax was checked. Actual verification by readback is still pending. Wait for transfer and verification before asking the user to start Epic. Then have the user observe the TV: reopen the launcher, select Epic and check offline video and audio, the first battle using the controller, saving/loading and resume. Retrieve the new logs from /data/prospero-win/logs. The runtime is installed, but Epic has not yet been observed on PS4.

Verify-Reference repeated after the fix: 28 882 files, 30 planned adaptations and 0 unplanned
changes. Reports/reference-integrity.json.

Intro fix update: `Reports/build-WindowsLab-intro-fix.json` reports Status=built, BuildReport
Succeeded, 239 scenes and 1 572 534 673 bytes. The launcher correctly recognized the result. All
10/10 checks passed in PowerShell 7 and 5.1, alongside 6/6 PreparationGuard and 3/3
VideoCutsceneTests. In the second test, using a fresh lab profile, the game progressed from the
intro to Battleground_BirdCamp_01 and WorldMap_Generated without the previous NullReference or
scene load refusal. The user confirmed audio and completion of the first battle. The [Idle]
animation warning remains. Report: Reports/windows-intro-fix-observation.json, with a matching
playtest log name. User input was detected in the window. Do not attribute those actions to the
agent, whose drag attempt was rejected. The preview was reset and the border removed. The user
may still be playing the PC game. Do not close it unnecessarily. The PS4 prefix must be fresh,
without copying the PC test profile.

The host Wine build is still running in the container. Once it succeeds, run
Artifacts/prepare-epic-prefix.sh. Syntax passed. Execution and assertions require the finished
Wine build. The script creates an isolated profile as prospero, adds DXVK x64 and the complete
current player, then runs the parser and validator. Preparing the script does not establish a
working prefix or deployment.

- **Access**: approved elevated execution works for WMI, FTP, Unity and Docker. Earlier
  statements that escalation was disabled no longer apply.
- **Unity**: the first full WindowsLab build passed with Unity 2021.3.6f1: 239 scenes,
  BuildReport Succeeded, 1 572 534 634 bytes. This Windows player does not verify gameplay
  through Wine on PS4. The original launcher rejected a fresh report because DateTime.Kind
  differed between UTC from JSON in PS7 and a locally parsed string. Build-Port normalizes both
  dates to UTC. A regression reproduced the error. All 10/10 launcher checks now pass. The
  original erroneous report was retained. Revalidation: Reports/windows-player-verified.json.
- **PS4 runtime**: the v0.0.9 package was uploaded to /data/pkg and its full SHA-256 verified by
  readback. The user confirmed installation and saw the open launcher on TV. FTP confirmed
  /user/app/GLDS10043 and /data/prospero-win/logs. The log Reports/ps4-runtime-session-0.log
  contains GLDS10043-02.99-profile-parser-fix and launcher video=ok pad=ok, apps=0. Only the
  runtime was tested. Epic had not yet been transferred or run.
- **PC test**: the first launch showed an intro frame followed by a black screen. Log
  Reports/WindowsLab-playtest.log shows that clicking before the intro is ready causes the
  battle scene load to be refused. A subsequent Leave reads a null story name and throws
  NullReferenceException. Prepare-Port now adapts VideoCutsceneStateMgr to check readiness
  before skipping, allow one Leave and handle an empty identifier. Three regressions exercise
  the actual cutscene code with controlled Unity/service boundaries. Previously all 3 failed.
  Now 3/3 pass. Video playback itself was not tested. There are now 30 adaptations. Rebuild in
  progress: Reports/build-WindowsLab-intro-fix.json.
- **Data preservation**: the old player was moved to Artifacts/WindowsLab-before-intro-fix and
  its receipt kept in Artifacts. Only the lab's own PS4PortLab/EpicPortLab save from the failed
  test was moved to Artifacts/WindowsLab-first-failed-save. The existing EpicPC profile was
  untouched. Verification of 28 882 files for the first build found 29 planned changes and 0
  unplanned changes. Repeat verification after the intro fix.
- **Wine**: Docker `epic-wine-lab`, /opt/prospero-win, exact commits below. Host Wine is still
  building. The make job count was increased from -j2 to -j4 by gracefully interrupting only the
  identified make process and resuming without cleaning sources or objects. Final steps:
  Artifacts/finish-host-wine.sh. Missing optional host libraries, including OpenGL, are listed
  in configure.log. Wine graphics are unverified. DXVK 2.6.2 x64 was prepared for Epic. The
  candidate profile passed the actual pinned upstream parser
  (Reports/orbis-win-pinned-profile.json). The prefix is not ready yet.
- **Observation and UI**: the user will confirm the PS4 test on the TV. They also agreed to
  brief control of the Epic PC window. Reset node_repl after each preview test. The user
  confirmed that this removes the yellow border.

The goal remains open. Retest the intro and first battle on PC, finish the compatible prefix,
upload the complete game using the upstream tool while preserving symlinks and saves, then test
Epic on PS4 with the user observing. The reference and engine are unchanged.

## Current session — 23 November 2026, access approved

This entry supersedes the older statements below about unavailable escalation.
`require_escalated` works in this session. WMI reported Windows 11 Home 10.0.26200. Console FTP
replied `220 GoldHEN FTP server v2.2` and accepted anonymous login. Listing the orbis-win and
GLDS10043 directories returned 550. No transfer or installation took place. This establishes
neither firmware version nor game compatibility. Docker Desktop started in the background and
the Linux Engine responded. Container `epic-wine-lab` is preparing dependencies for a compatible
host Wine build.

The first approved build began actual import and compilation but was interrupted when the tool
environment refreshed. After confirming that no Unity process remained, the build resumed with
its cache intact. Import is in progress
(`Reports/UnityBuild-WindowsLab-203f73337c364f41a788642b22c9ab65.log`). Check the process, lock
and result before starting another instance. Expected launcher report:
`Reports/build-WindowsLab-approved-retry.json`. Build success and gameplay are still
unconfirmed. Current status: `Reports/approved-session-progress.json`,
`Reports/ftp-approved-inventory.json`.

The instructions and BUILD-MANIFEST for the exact orbis-win v0.0.9 release were downloaded into
private Artifacts. The manifest identifies prospero-win
`2e7f5a52641047a7079cacdc0dd7a6d514e6a3fc`, whose WINE_COMMIT is
`490f6d5dcbb2a5047345b8af88d114bbcaad69a8`. The tool source is in the ignored
Toolchains/prospero-win-release directory. A candidate profile was prepared in Artifacts. It
still needs to pass the real parser and the full prefix is not yet available. The reference,
licenses, existing saves and console files were unchanged.

## Active user goal — build, install and test on PS4

The goal remains open until all of the following are evidenced:
1. A full build of Angry Birds Epic from the pinned reference that runs on PS4 through the
   selected route. DLLs alone, a PC player, a runtime PKG or a native sample do not meet the
   goal.
2. Private installation of this build on the user's PS4, with confirmation of the transferred
   files' identity and the installation result.
3. Observation on the target PS4: offline launch, video and audio, a complete first battle using
   the controller, saving/reloading and resume. Keep the logs and result.

The agent performs the available steps toward this goal. Static checks do not close it, and
hardware operation requires observation. Current state: BLOCKED, incomplete.
Reports/private-ps4-release-status.json records the Unity licensing/WMI issue in this session,
WSL E_ACCESSDENIED, unavailable Docker Linux Engine and denied FTP socket access. No Windows
Player or complete Wine prefix is available. The native Unity PS4 backend is absent. Further
execution requires working Unity licensing, a compatible Wine host and network access to the
console. Respect permission limits, avoid repeating blocked attempts under identical conditions
and do not claim background work after the active session ends. The reference and existing saves
are protected.

Also read `AGENTS.md` and `docs/MIGRATION_STATUS.md`. As of 22 November 2026, there is no
working PS4 game and no finished Windows player. The user wants a private installation on their
own PS4 and asks the agent to execute available checks and scripts directly. Do not hand
commands back to the user when the agent can run them. Do not promise work beyond available
permissions.

## Project constraints

- Sole reference: `C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp`, read-only.
- Engine: Unity 2021.3.6f1. No engine upgrades or other game versions.
- Adapt Game through `Tools/Prepare-Port.ps1` and `PortOverlay/`.
- Do not publish game files, SDKs, keys or builds. No game distribution license has been
  provided.
- Keep PS4PortLab/EpicPortLab lab saves separate from the user's EpicPC profile.
- Report implementation, static checks, Unity import/compilation, PC gameplay tests, PS4 build
  and hardware observation separately. A hello-world program cannot stand in for the game.
- Four original localization tables had invalid field lengths. Prepare-Port repairs their
  framing while preserving the texts, yielding 5662 entries each. It does not substitute the
  5603-entry Resources tables.

## Tools and selected route

- Editor found at
  `C:\Users\brun1\Documents\ChatGPT\PS3 PORT-private\tools\Unity2021\2021.3.6f1\Editor\Unity.exe`,
  version `2021.3.6f1_7da38d85baf6`, with WindowsStandaloneSupport installed. The installation
  and PS3 project were left intact.
- The user selected WindowsLab (Mono, x86_64), followed by an orbis-win experiment on PS4. This
  is not a native Unity PS4 export. Epic compatibility is unconfirmed.
- The orbis-win v0.0.9/02.99 runtime was downloaded into Toolchains/orbis-win-runtime. Its hash
  matches Config/orbis-win.json. The PKG installer has not run on the console.
- A complete prefix from a compatible Wine build on working Linux and a profile verified with
  the author's parser are required. Do not create an empty prefix or guess the profile.
- Native route: Unity PS4Support and the standard SDK are missing. OpenOrbis is available
  locally and basic C++ was previously compiled, but it does not provide a Unity backend.
- Console address and reported environment: Config/target.json. Firmware/HEN unverified.

## Latest findings and fixes

1. Build-Port.ps1 now handles the revision hash in the version number and works with
   PowerShell5.1. A held project lock blocks launch. An unused lock file is preserved and does
   not block launch. All 7/7 launcher checks passed. No process was killed and no lock file was
   removed.
2. Actual log from the user's attempt:
   `Reports/UnityBuild-WindowsLab-38b3a58f45054ee3b372c995af0f8696.log`. Unity 2021 started
   import and package compilation and reported errors in Ads3.7.5 (ScreenOrientation.Landscape)
   and ShaderGraph12.1.7 (Material.rawRenderQueue). The earlier claim that import was never
   attempted was incomplete. Import did not finish successfully.
3. Prepare-Port removes only the unused Ads and ShaderGraph packages. The lock file also drops
   unreachable render-pipelines.core and searcher dependencies. Other versions and the engine
   were preserved. A usage scan covered 3059 files and found zero API references and zero
   shadergraph files. There are now 29 adaptations, including the manifest and lock, and 12
   derived font prefabs. PreparationGuard passed 6/6, including dependency handling and
   protection of unrelated package edits.
4. `Tools/Test-UnityAssemblyCompile.ps1` ran the Unity2021 C# compiler with response files from
   a real import. Firstpass, main and editor: 3/3 returned exit 0. The copies of the rsp files
   excluded 9 library references to removed packages per assembly, according to asmdef. Outputs
   went to separate Artifacts outside the Unity cache. This compiled code with editor settings,
   without importing or serializing assets or building a player.
5. REA: compiled firstpass and main are IL-only and do not require 32-bit execution. Main has
   1560 P/Invoke declarations (1559 RCSSDK, 1 chimera). Firstpass has zero. The earlier zero
   count covered 12 supplied plugin DLLs. Calls to these imports during offline gameplay are
   unconfirmed. No native library stubs were added.
6. Flat SourceCompileAudit with API2021: 2 errors in the reference, 0 in Game and 0 new. Added
   the missing UNITY_5_5_OR_NEWER and recorded the symbols. This is still not a Unity build.

## Current execution blockers

- An unattended Unity launch encounters a licensing IPC timeout and WMI errors. The fallback
  rejects the machine identity. Exit 0 alone does not establish success.
  `Reports/build-WindowsLab-autonomous.json` records no player or BuildReport confirmation. Do
  not delete the license or infer from this session that the host license is invalid.
- WSL retry: E_ACCESSDENIED. Docker Desktop Linux Engine was unavailable.
- FTP retry: the host denied socket access. This does not establish a console failure.
- The reference contains no ready-made Windows EXE. No prefix, deployment or hardware test.
- CIM/tasklist/RestartManager are also unavailable on the host. REA/Frida lacks
  frida_binding.node. Static REA works. Do not retry under identical conditions.
- No subsequent Unity import or gameplay test was performed after package removal.

## Next execution step

Build WindowsLab in an environment with working licensing and WMI, then test PC gameplay with a
separate save. Next, prepare a full compatible Wine prefix and profile, deploy privately over
available FTP, and test video, audio, controller input, saving and resume on the target PS4. A
release cannot be claimed without access to these environments. Keep the engine and game project
intact while addressing the blocker.

## Reports

- unity-package-compatibility.json, preparation-guard-tests.json, patch-manifest.json
- unity-assembly-compile.json, unity-compiled-native-boundaries.json
- source-compile-audit-unity2021.json, build-launcher-checks.json
- build-WindowsLab-autonomous.json, build-PS4Standard-latest.json
- console-probe.json, reference-integrity.json: 28 882 files, 29 planned adaptations, zero
  unplanned changes, Verified=true
- Earlier gameplay/service tests and their exact limitations: docs/MIGRATION_STATUS.md.

The user requested ponytail, graphify and REA. Ponytail is active: keep changes to the minimum
needed. Graphify query/memory ran. The historical graph is marked .needs_update and does not
establish current behavior. The skill instructions were read earlier in the session.
## Continuation — 22 November 2026, 19:36 UTC

Test-Console was rerun. Host socket permissions blocked FTP, which does not establish a PS4
failure. Get-CimInstance Win32_OperatingSystem returned CIM access denied. Two escalation
requests returned `aborted by user`. Neither elevated execution nor results outside the sandbox
were obtained. WindowsLab InspectOnly passed. The actual Build-Port attempt with pinned Unity
2021.3.6f1 ended after a licensing IPC timeout, WMI errors and fallback rejection of machine
identification. Exit 0 without a player or success receipt is not a successful build. The
license was neither deleted nor changed. Prepare-OrbisWin confirmed the runtime hash but lacked
the complete player, prefix and profile. No new implementation, completed Unity
import/compilation, PC test, PS4 build, installation or PS4 observation. The reference and saves
were unchanged. Results: Reports/session-access-continuation.json,
Reports/build-WindowsLab-continuation.json, Reports/orbis-win-continuation.json.
## Diagnostics fix and reconnection — 22 November 2026

Build-Port now calls Read-UnityBuildFailure.ps1. WMI errors, licensing IPC timeout and rejection
of the machine identity are explicit blockers even with exit 0. All 9/9 launcher tests passed.
This improves reporting, not host access. Loss of the environment interrupted the Unity attempt
recorded in UnityBuild-WindowsLab-870aa8618ae44915bae9b2fb69dca314.log. There was no final
report or player. After reconnection, CIM still denied access and host socket permissions
blocked FTP. The new session policy automatically rejected sandbox approval and rules. No
identical escalation or build was retried. WMI was not reset, licenses were not deleted and the
reference and saves were preserved. No completed import, PC test, PS4 build, installation or PS4
observation. Exact status: Reports/access-repair-status.json.
## Full player copy check — 22 November 2026

Prepare-OrbisWin now checks every file of the selected WindowsLab build against the copy in the
prefix: presence, size and SHA-256. Previously only the EXE was compared. Three regressions
reproduced acceptance of a missing UnityPlayer.dll, an old Assembly-CSharp.dll and a missing
additional asset. After the fix 9/9 synthetic tests pass. Real validation remains blocked: no
player, prefix and profile. The runtime has a matching pinned hash; no installation was
performed. The author's main instructions, available through search, confirm the need for a
complete prefix. The exact v0.0.9 parser and the Wine revision were not obtained; no guessed
profile was generated. No Unity import, PC test, PS4 build or hardware observation. Reference,
saves and console unchanged. Reports: Reports/orbis-win-payload-change.json,
Reports/orbis-win-checks.json, Reports/orbis-win-full-player-validation.json.

