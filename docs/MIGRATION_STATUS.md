# Angry Birds Epic PS4 port status

## 15 December 2026 — Setup 01.03 closes normally on the development console

Setup 01.02 completed with an existing Wine prefix, then crashed SceShellUI while
requesting home navigation. The shared launcher now requests application termination
through SystemService. The log for Setup 01.03 shows setup completion, process
termination and restored XMB focus. Fresh prefix extraction and Game 01.02 launch
remain unverified. See [installation](INSTALL.md) and
[console diagnosis](../Reports/setup-console-diagnosis.json).


## 24 November — One-PKG installed, launch failed, new icon prepared

Built `Artifacts/AngryBirdsEpic-PS4-OnePkg.pkg`: 2,143,354,880 bytes, SHA-256
`B65C54E522CFC9F8CB6E61E8A18B9982C9BD91286C642DC162AE03C0E61B8A9C`. The PKG includes 792
WindowsLab files and the embedded Orbis-Win v0.0.9 runtime. Static PKG digest and metadata
checks passed, and the FTP readback matched the SHA-256. GoldHEN added the package to Downloads.
After verification, the `ABEP00001` tile appeared and FTP confirmed the full `app.pkg`
(2,143,354,880 B), metadata and icon. The XMB launch returned `CE-30008-1` (“Cannot start the
application”). The eboot → bootstrap → runtime chain did not pass. The separate profile
`epic-port-bundled.profile` is in `/data/prospero-win/profiles/` and its hash matched over FTP.
Details: `Reports/one-pkg-console-staging.json`, `Reports/one-pkg-launch-attempt.json`.

This tile includes its runtime in the PKG and needs no separate Orbis-Win app for installation
or launch. It still requires the existing full Wine prefix
`/data/prospero-win/prefixes/epic-port-lab`, which the package does not include. It reuses the
existing game profile and saves without overwriting them. This is WindowsLab with an
experimental homebrew runtime, not a native Unity PS4 build. The user's new icon for the next
PKG was scaled to 512×512 RGB (`Artifacts/AngryBirdsEpic-PS4-AppIcon.png`, SHA-256
`4D54B46C21DDFA79596F8EDC9EC3462364609D644A276487621476CEA1EAD1B1`). The builder now uses it by
default. Fix the launch error first, then rebuild and retest. See also `docs/HANDOFF.md`.

## 24 November — fixes prepared for Lucky Coin prices and Elite availability

The user confirmed that the previous upload did not change prices and that some classes lacked
Elite offers. The pricing code targeted the wrong type of offer record. The new implementation
adds 5/50/500 Lucky Coin bundles to the soft-currency shop for 100/900/8000 gold. The purchase
and display use the same requirements. Elite visibility checks for the appropriate bird,
ownership of the base class and absence of the skin. It no longer depends on `unlock_skins` or a
sale. Two spurious duplicates incorrectly assigned to the white bird are hidden.

WindowsLab was built with the pinned Unity 2021.3.6f1 editor
(`Reports/build-WindowsLab-coin-store-fix.json`). Orbis-Win staging validation reported no
blockers. After the user confirmed the game was closed, 5 newer PS4 files were pulled, the save
was backed up, 3 game files were uploaded and the hashes were read back over FTP
(`Reports/ps4-coin-store-fix-verified.json`). Files deleted: 0. No new gameplay test followed
this update. This build uses WindowsLab through Orbis-Win, not the native Unity PS4 backend.

## 24 November — Lucky Coin and Elite shop update transferred to the Orbis-Win prefix

The port sets Lucky Coin pack prices to x5 = 100, x50 = 900, x500 = 8000. Elite skins appear in
the class shop once the corresponding class is purchased. They do not require `unlock_skins` or
a sale. Buying a skin still requires the base class and its price in Lucky Coins.

PreparationGuard passed 6/6. The Unity 2021.3.6f1 WindowsLab build reported built, ExitCode 0.
Validation of the x86_64 player covered 792 files with zero blockers. The FTP transfer sent 3
files with zero deletions and without force/delete/trust-size. Readback verified full SHA-256
hashes for the 8 differing files (3 build files and 5 current profile/registry/log files). The
profile and 8 save/registry files matched the pre-transfer copy. Archive:
`Artifacts/ps4-save-before-shop-changes.tar.gz`, SHA-256
`0a956534dccbd31c7cebe2c12779891bb864239c2e98f25633020a4ce9fc274e`.

The platform route remains experimental: WindowsLab through Orbis-Win, without a native PS4
backend. Implementation and compilation are confirmed. There was no live desktop test of the new
shop or gameplay observation on PS4. Prices and Elite purchases still require an in-game check.
Reports: `Reports/build-WindowsLab-shop-changes-elevated.json`,
`Reports/orbis-win-shop-changes-validation.json`, `Reports/ps4-shop-changes-verified.json`.
Overall status: `Reports/shop-changes-status.json`.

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

November 23: The user confirmed that the black screen issue was resolved after the film update.
The next step is to complete the first fight using the controller, including saving/loading
and resuming on PS4. The results of these steps are still pending; the goal has not yet been
achieved.

## Latest result – November 23, 2026

**New hardware result:** `-job-worker-count 1` resolves the initial startup block; the user
confirmed the loading screen image and sound on PS4. The subsequent black screen is caused by
Wine rejecting the MP4 intro (WindowsVideoMedia 0xc00d36c4). Attempts to use single-threaded
graphics and disable the debugger were unsuccessful and reverted. The existing fallback to
ComicCutscene_01 has been extended to the decoder error; all 6/6 tests and a new full Unity build
have passed. The fix has not yet been deployed/tested on PS4; the process of securing console
saves before the update is ongoing. Details and current profile: latest section docs/HANDOFF.md.
The first fight with the controller and save/resume functionality remain unconfirmed on PS4.

Update: The video patch is now available on PS4. The new build and local validation have been
completed. Only three changed files have been uploaded, and their SHA-256 hashes, profile, and
links have been confirmed. The console save has been downloaded and archived, and user data
remains unchanged. The expected result of the new comic strip fallback test is pending.
Reports/ps4-video-fallback-verified.json contains the exact hashes and verification scope.

Transfer and full SHA-256 read from PS4 completed: 2606 files, 1,935,339,470 bytes, consistent
profile and link table; no files were deleted. Reports/ps4-epic-deployment.json,
ps4-full-prefix-readback.json, ps4-prefix-link-tables.json. Epic files have been privately
deployed. We are awaiting user confirmation of launch on TV; there has not yet been a PS4 game test,
controller-based combat test, or console save/restore test.

Wine 11.17 and the CPU library have been built; a fresh, properly initialized DXVK prefix and a
full player have passed local validation (792 player files matching hashes). A private transfer
via the upstream pw_prefix.py script is ongoing without force/delete; log
Reports/ps4-prefix-push.log. We still need to verify SHA-256 from the console and run Epic on
PS4. The exact command for resuming and verification conditions: docs/HANDOFF.md.

Rebuild after the intro fix also completed, this time the launcher status is "built". Report:
Reports/build-WindowsLab-intro-fix.json. The PC visual test confirmed the transition to combat
and the map; the user confirmed the sound and the completion of the first battle without any
blocking. The intro error has not reappeared, and the [Idle] animation warning remains. 10/10
launcher tests in PowerShell 7 and 5.1, 6/6 PreparationGuard, 3/3 intro transition tests. This
is not an Epic test on PS4; the Wine prefix is still in progress.

The full WindowsLab player was built: Unity 2021.3.6f1, 239 scenes, BuildReport Succeeded,
1,572,534,634 bytes. The incorrect freshness assessment of the report in the launcher (mixing
UTC and local time in PS7) was fixed, with 10/10 checks passing. The initial PC test revealed an
error in transitioning from the intro (black screen/NullReference). The Prepare-Port fix has 3/3
regressions; a rebuild and testing are required. Currently, there are 30 adaptations. A
successful first battle has not yet been observed.

The "orbis-win v0.0.9" runtime, with a full SHA-256 verification, has been submitted to PS4. The
user has confirmed the installation and launch of the launcher; the hardware log confirms marker
02.99 and launcher status: video=ok, pad=ok, apps=0. The Epic build has not yet been submitted
or launched on PS4. The Wine host is still being compiled in Docker. The complete current
handover, including build paths, logs, and archives, and a separate record: the latest entry
docs/HANDOFF.md. The reference and previous EpicPC profile are protected.

## Session update – November 23, 2026

The extended setup has been approved and is functioning: WMI is being read, FTP GoldHEN is
responding and accepting anonymous login. The orbis-win/GLDS10043 directories returned 550; no
transfers or installations were detected. The Docker Linux Engine is running after launching
Docker Desktop. Previous access restrictions are historical for this session. The actual import
of Unity 2021.3.6f1 is in progress (the first process was interrupted during tool refresh, the
second is using a cache). Build is unconfirmed; no desktop test, complete PS4 game installation,
or hardware observation. Accurate log paths and pinned Wine revisions: the latest entry is
docs/HANDOFF.md. Access results: Reports/approved-session-progress.json and
ftp-approved-inventory.json.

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

## Latest findings: private deployment and library compilation

The user confirmed a private installation on their own PS4; no public release. The actual log of
the user's earlier attempt was found:
Reports/UnityBuild-WindowsLab-38b3a58f45054ee3b372c995af0f8696.log (around 18:01 UTC). It
confirms start-up/import in Unity 2021.3.6f1 and package compilation errors: Unity Ads 3.7.5:
CS0619 ScreenOrientation.Landscape; Shader Graph 12.1.7: CS1061 Material.rawRenderQueue. This
corrects the historical statements that "import was never performed". The import did not
complete successfully and no player was produced.

Through Prepare-Port, the unused Ads and Shader Graph were removed from the Game manifest. In
the Assets code and assets, no references to their APIs and no shadergraph files were found;
GraphicsSettings uses the built-in pipeline. The lock keeps the versions of the remaining
packages and removes the unreachable render-pipelines.core and searcher. The engine and the
reference were not changed. Now 29 adapted files instead of 27. 6/6 PreparationGuard tests pass,
including dependency consistency, no version updates and protection against foreign edits to the
manifest. Report: unity-package-compatibility.json. No re-import was performed after this fix;
the tool session still lacks proper access to WMI/the licensing service. Do not delete the
licence.

Tools/Test-UnityAssemblyCompile.ps1 used the C# compiler shipped with Unity2021 and three
compiler responses written by the real import. Firstpass, Assembly-CSharp and
Assembly-CSharp-Editor: each exit 0. Only references to libraries belonging to the removed
packages were deleted from the copy of the responses, according to their asmdef; outputs and
references between the three compiled libraries were directed to a separate
Artifacts/UnityAssemblyCompile-*. The Unity cache was not swapped. Report:
Reports/unity-assembly-compile.json. This is a C# compilation with editor settings, not
import/asset serialization, a Windows Player, a game test or a PS4 build. Do not treat the DLL
as a game to run.

REA inspected the new DLL: IL-only, no 32-bit forcing. Main has 1560 P/Invoke declarations (1559
RCSSDK, 1 chimera), firstpass has 0. Do not confuse this with the earlier result of 0 for the 12
delivered plugin DLLs. P/Invoke reachability during offline gameplay was not exercised here.
Report: unity-compiled-native-boundaries.json.

Current environment checks: FTP 192.168.100.212:2121 rejected by host socket permissions; WSL
E_ACCESSDENIED; no Docker Desktop Linux Engine. The reference contains no ready-made EXE.
Standard PS4Standard refuses: no PS4Support, no standard SDK and no entry profile confirmed on
hardware. There is no deployment. The orbis-win author's source confirms the requirement of a
complete prefix on compatible Wine prepared on Linux: https://github.com/plastikman/orbis-win .
Downloading the exact instructions for v0.0.9 is still unavailable (host DNS / reader error). Do
not generate a guessed profile or prefix stubs. The next real step: a full Unity WindowsLab
build in an environment with a working licence, then the Wine host, prefix and private
deployment over the available console connection; a hardware test separately.

## Automatic continuation: project lock and WindowsLab

The user instructed that processes be checked and scripts executed independently, instead of
handing him further commands. Act autonomously within the available scope; report real
environment limitations without suggesting an unconfirmed failure of the computer or the
console.

Earlier, UnityLockfile did refuse the exclusive open, but a subsequent attempt at an exclusive
open succeeded. The previous owner was not determined. CIM, tasklist and Restart Manager did not
provide an owner list in this session; REA/Frida does not work because frida_binding.node is
missing. The file was not deleted and no existing process was stopped.

The launcher was fixed: the mere presence of UnityLockfile does not mean the editor is open. An
exclusive open serves as the check; an access error still blocks the start. Unity keeps its own
lock check at start-up. Two additional tests distinguish a busy file from an unused leftover and
check its behaviour. In total 7/7 launcher tests pass in Windows PowerShell 5.1. Report:
Reports/unity-lock-diagnosis.json and Reports/build-launcher-checks.json.

WindowsLab was re-run independently through Windows PowerShell 5.1. Report of this attempt:
Reports/build-WindowsLab-autonomous.json; Unity log
UnityBuild-WindowsLab-4eb6f75ff80a43deb74b6013d6de9f5f.log in Reports. The initial log again
indicates WMI errors and no licensing service channel. Do not equate starting a process or exit
0 with performing an import or build. The licence, the reference and the Unity installation in
the PS3 project were not changed.

The result of this attempt: Unity started, after 60 s it reported a licensing channel timeout,
and the fallback mechanism rejected the machine identification. It ended with exit 0, with no
import, no BuildReport confirmation and no EpicPortLab.exe. The launcher returned a failure; no
completed build was reported. The result is a limitation of the current execution session; it
does not confirm the absence of a valid licence in a normal user session. No desktop play test,
PS4 build or hardware observation was performed.


## Update: Unity 2021 found, WindowsLab attempt

The editor indicated by the user exists:
`C:\Users\brun1\Documents\ChatGPT\PS3 PORT-private\tools\Unity2021\2021.3.6f1\Editor\Unity.exe`.
File version: `2021.3.6f1_7da38d85baf6`; the WindowsStandaloneSupport module is present. The PS3
project and the editor installation were not changed. Build-Port.ps1 was fixed: it accepts the
exact version with an optional revision hash. A test with the real editor reproduced the refusal
before the fix; after the fix 5/5 launcher checks pass, without the tests starting Unity.

The real WindowsLab attempt started Unity but ended before import: WMI errors, licensing service
IPC timeout and rejection of the computer identifier by the fallback licensing mechanism. The
causes beyond session limitations were not confirmed. Do not delete or change the user's licence
on that basis. Unity returned exit 0, but the launcher did not consider the build successful: no
player and no fresh BuildReport confirmation. Report: Reports/build-WindowsLab.json; log
indicated in the report. Installation: Reports/unity-2021-installation-observed.json. No
import/compilation in Unity, no PC game test, no PS4 build and no PS4 observation was performed.

The user reminded about ponytail, graphify and REA. The ponytail and graphify instructions were
read from the locations he provided. Graphify query pointed to the launcher, PortBuild and
SourceCompileAudit; the graph is historical and does not prove the current state. The whole
graph was not rebuilt. REA statically read CoreModule from the indicated installation
(Reports/unity-2021-rea.json), without running the library.

The next attempt in the user's normal PowerShell (with the licensing service available):

```powershell
Set-Location -LiteralPath 'C:\Users\brun1\Documents\ChatGPT\PS4 PORT'
.\Tools\Build-Port.ps1 -Target WindowsLab -UnityEditorPath 'C:\Users\brun1\Documents\ChatGPT\PS3 PORT-private\tools\Unity2021\2021.3.6f1\Editor\Unity.exe'
```

If the normal session also reports a licence, check its activation in Unity Hub. The tool
session error alone does not justify deleting an existing licence.
### Unity 2021 API static check

Reports/source-compile-audit-unity2021.json: reference 2 errors, Game 0 errors, 0 new errors.
This is a comparison of Roslyn/.NET 8 with the API of the indicated Unity 2021, without asset
import and without reproducing Unity's assembly/package boundaries. The first result (13
reference errors, 2 in Game) is kept in the report
source-compile-audit-unity2021-initial-probe.json. The two Game errors came from a missing
UNITY_5_5_OR_NEWER in the auditor, not from a needed NGUI change. The auditor was fixed and a
symbol list was added to the report; the game was not changed. This update replaces earlier
statements about no installed editor.

## Latest update – November 22, 2026, 16:49 UTC

The downloaded files are now present: the orbis-win v0.0.9 package and the Unity 2021.3.6f1
installer. Re-verification of the SHA-256 hashes of both files, as well as the Unity signature
(Valid), was successful. `Config/orbis-win.json`: runtimeDownloaded=true; compatibilityVerified
remains false. Attempting to start the installer in a tool session was blocked by a Windows
error: "Invalid DLL library relocation"; the cause is unknown. Report:
Reports/unity-2021-install.json. Unity was not installed. The user must run the installer in a
standard Windows session; the path and subsequent build command: docs/ORBIS_WIN_RUN.md. The
second Prepare-Port was completed successfully: 27 adaptations, 12 font prefabs, without changes
to references. WindowsLab control: blocked, no editor. The orbis-win validator accepts the
presence and hash of the runtime; the Windows Player, complete prefix, and profile are still
missing. Unity import/compilation, PC game testing, PS4 build, and hardware observation were not
performed. This update replaces the historical statements below regarding the missing files; it
does not replace the remaining limitations.


Update: November 22, 2026. **There is currently no playable version for PS4 or a PKG (packaged
game) available.**

User-selected test: WindowsLab by orbis-win on PS4, with Unity 2021.3.6f1. Added configuration
for the pinned runtime and local input validation (6 out of 6 synthetic tests passed).
Downloading the repository stopped DNS; the Windows Player, runtime installer, and complete
prefix are missing. Wine and installation were not performed. Details: `docs/ORBIS_WIN_RUN.md`.
The historical information about the standard Unity backend below does not indicate that this
test is currently active.

## Purpose and Source

The user indicated the following environment: "HEN 14.00, GoldHEN v2.4b18.14, coded by SiSTRo",
console `192.168.100.212`, FTP port `2121`. This information was provided by the user; the
firmware version and HEN on the device were not read. The connection attempt was terminated due
to network port permissions on the host session.

The only source for preserving the game is the local decompilation
`C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp` and the accompanying data. This is a modified
PC/offline version, not a clean mobile version. It requires Unity Editor version **2021.3.6f1
(7da38d85baf6)**. The engine version has not been changed. There is no license included for
distributing or decompiling the game. The work is local; the package contains only new tools,
adaptations, and reports, without any game files. Original authors: Rovio / Chimera
Entertainment. This project is not an official release.

## Results of the examination

| Area | Finding |
|---|---|
| Project source files | 28 882 files totaling 1 129 940 123 bytes |
| C# before adaptation | 1354 files |
| Scenes | 239 assets, 242 build settings entries, 3 repeats |
| Local metadata | 41 entries, all referenced files present |
| Asset bundles | 22 empty files and 1 file of 155 bytes. The PC baseline skips loading them in `GenericAssetProvider` and uses Resources. Provider coverage needs testing. |
| Balancing data | 54 game tables and 5 event tables totaling 15 227 records |
| Sample tables | 687 skills, 47 bird entries, 471 pig entries |
| Data schema | The supplied `ABHModelSerializer` read all 59 tables with no unresolved types |
| PC saves | `StorageUnityImpl` writes, flushes and replaces a temporary file per key under `persistentDataPath/prefs`. It uses invariant floats, reads legacy decimal commas and falls back to PlayerPrefs. The editor also uses a separate lab identity. PS4 saving is unimplemented. |
| Services | The baseline has null/offline implementations for purchases, ads, identity and remote saves, among others, and uses local assets |
| Native imports | Runtime declarations for `RCSSDK` and `chimera`, editor code for `FreeType`/`kernel32`. Declarations alone do not establish active calls. The paths require tracing. |
| Installed editor | Unity 6000.6.9f1 with Windows and WebGL modules |
| PS4 tools | OpenOrbis from the user's archive is unpacked and configured. clang/LLD 22 from the Unity installation passes the compile/link check. Unity PS4 support, the Sony SDK and a homebrew engine backend remain missing. |

## Validated skill mapping

The values were read using reflection from the DLLs provided with this version, without copying
them from memory.

| Value | `SkillTargetTypes` | `SkillEffectTypes` |
|---|---|---|
| 0 | No entry | None |
| 1 | Attack | Blessing |
| 2 | Support | Curse |
| 3 | Passive | Passive |
| 4 | Environmental | Environmental |
| 5 | SetPassive | SetPassive |
| 6 | SetHit | SetHit |

The user's description of a binary hash list remains a note. No separate list file was found or
identified for verification. No single-byte lengths were assumed: ProtoBuf uses varints. The
description “20 bytes of MD5” needs checking against a sample. MD5 has 16 bytes, and 32
hexadecimal characters can be represented as a length of 0x20. No parser was implemented from
unconfirmed lengths.

## Localization audit and repair on 22 November

All 11 `Assets/Resources/Loca` files loaded successfully with 5603 entries each. The seven valid
live files have 5662 entries each. Before repair, four live files in the original decompilation
raised `OverflowException` when read with the supplied serializer on .NET 8:

- `live_Chinese__Simplified_.bytes`
- `live_Chinese__Traditional_.bytes`
- `live_Japanese.bytes`
- `live_Korean.bytes`

The older Resources files cover different texts and were not substituted automatically. The
audit identified invalid UTF-8 string and ProtoBuf submessage lengths. Only framing was repaired
in the `Game` copy, preserving every key, the order and the original text bytes. Each of the
four files contains all 5662 entries.

| Language | Text lengths repaired | Entry lengths repaired |
|---|---:|---:|
| Simplified Chinese | 1311 | 1311 |
| Traditional Chinese | 1311 | 1311 |
| Japanese | 1311 | 1311 |
| Korean | 1294 | 1294 |

`Prepare-Port` calls `Tools/Repair-LocalizationFraming.py`. It requires unambiguous keys from
the corresponding English live localization, rejects missing or duplicate anchors and invalid
UTF-8, and refuses to overwrite unrelated edits. It validates all four targets before writing
and replaces each file atomically. An independent read with the original `ABHModelSerializer`
confirmed 5662 entries each and matching hashes for keys and texts recovered from the source.
All 22 localizations now pass the audit. The 59 balancing tables and 18 other files remain
identical. Five repair tests and 15 input tests pass.

The original decompilation and its malformed files were preserved. The pre-repair report is
`Reports/data-audit-before-framing-repair.json`. Results and evidence of content preservation
are in `localization-repair.json`, `localization-crosscheck.json` and
`localization-regression.json`. These data have not yet been tested in a running Unity player or
on the console. The files `*LocaBalancingData` and `dev_German` are outside this localization
test.

## Adaptation matrix

| System | Reference files | Change | Evidence |
|---|---|---|---|
| Input | TouchInputHandler, UICamera and 8 direct mouse readers | Shared sample for position, hold, press, release and zoom | Implemented, core tests and static compilation comparison completed. Game not run. |
| Back navigation | AndroidBackButtonMgr | Uses the existing BackButton registry, with drag cancellation taking priority | Implemented, UI test pending |
| Gesture interruption | CharacterControllerBattleGround, ConsumableBattleButtonController, RageMeterController | Canceled gestures use the existing miss/cleanup path without selecting a target. NGUI emits no click/drop. | Implemented, combat scene untested |
| Cursor core | New PointerState, PortInput, PortInputDriver | Dead zone, position clamping, timing independent of timeScale and rearming after neutral input | 15 core tests passed |
| Controller disconnect | PortInput | Checks connection each frame during input, cancels the gesture and blocks confirmation when reconnecting with the button held | 12 tests of the real bridge with controlled Unity inputs, no physical controller |
| Build | New PortBuild | Windows lab with a separate save directory, scene deduplication and controlled PS4 development build for the standard Unity route | New C# passed the API check. No Unity build performed. |
| Baseline errors | BattleResultWon, NGUITools, SalesManagerService | Removed SerializeField from an event, corrected the Profiler namespace and used the existing GetTimestamp instead of nonexistent DateTime.TotalSeconds() | Diagnostic comparison eliminated 12 errors. Game untested. |
| Data and balance | Original DLLs and bytes files | Read-only tool to deserialize, count and calculate SHA-256 | Checks on all 59 actual tables passed |
| PC saving and reset | StorageUnityImpl, LocalSaveFiles, ProjectSettings | Write a temporary file, flush and replace. Culture-independent numbers, reset of a nonempty directory without recursive deletion, isolated editor profile. | 8/8 tests of the actual implementation on .NET 8, no Unity/PS4 test |
| Profile and pause/resume | ProfileStringSerializedImpl, AppResumeService | Update metadata before serialization, restore three fields after a failed save, save locally before pause/sync, retry on resume, take one snapshot and release the cron lock | 17/17 checks with actual serializers and files, 15 failures on the reference code. Console pause untested. |
| Local asset pipeline | AssetsServiceLocalImpl, AssetInfoExtensions | Propagate metadata errors, complete empty batches, initialize the interface and continue offline, correct local paths/URIs | 10/10 tests of the actual provider/cache/loader with controlled Unity boundaries. No scenes. |
| Language selection | ABHLocaService | Stop forcing English for CJK. Use Unity's Chinese language values and UI culture outside Android. | Actual service and loaders passed 22/22 checks, including all 11 live files with 5662 entries each |
| CJK fonts | FontInitializer, Prepare-FontResources.py | Preserve references during language changes. Generate 12 Resources variants from lite prefabs and full TTFs. | 4/4 generator and scene binding tests, no Unity import or rendering |
| PS4 mapping | No hardware profile | Require a profile for a standard PS4 build. Default mapping is provisional for PC. | DualShock unverified |
| PS4 saves/user | StorageUnityImpl / platform services | No console implementation | Pending |
| Homebrew backend | Unity + GoldHEN environment | Engine route unresolved | Architectural blocker |

## Tests performed and their limits

1. `dotnet run --project Tests/PointerTests`: **15/15** checks. Covers press, hold, single
   release, focus loss, focus return with the button held, cancellation, drift, diagonal speed,
   30/60 fps and screen bounds.
2. `Tests/UnityApiCompile`: the new runtime and editor files compile without errors or warnings
   against the installed Unity 6000 APIs. The `UNITY_PS4` branch was also checked. **This did
   not compile the game or build a PS4 player.**
3. `Tools/SourceCompileAudit`: the baseline produces **52** error diagnostics with Unity 6000
   APIs. The adaptation produces **40**, with no new errors relative to baseline. The remaining
   diagnostics comprise 36 obsolete Unity 6000 API errors and 4 PhysicMaterial/PhysicsMaterial
   differences. They do not establish incompatibility with Unity 2021. No engine migration was
   made to clear them.
4. `Tools/EpicDataAudit`: after repair, 59/59 tables and 22/22 localizations loaded, exit code
   0. For the four repaired files, SHA-256 comparison against an independent read using the
   original serializer confirmed matching texts.
5. `Tools/Invoke-Preflight`: the native tools are detected after adding OpenOrbis. The homebrew
   route remains **BLOCKED** by one active dependency, the Unity backend. Missing components for
   the standard Unity route are recorded separately in `UnityToolchainBlockers`.
6. `Tools/Test-Console`: host permissions blocked socket access. No FTP banner, login, file
   listing, transfer or installation.
7. `Tools/Verify-Reference` compares SHA-256 for every file in the copy against the input and
   the manifest of 27 planned adaptations. **28 882 files compared, 27 planned changes, 0
   unplanned changes. Verification passed.** It also checks the 12 new font prefabs and their
   metadata. Result: `Reports/reference-integrity.json`. Repeating preparation leaves the
   manifest and repair report unchanged. All hashes for the 27 adaptations, overlay and font
   variants matched (`Reports/prepare-idempotence.json`).
8. `Tools/Test-OpenOrbis`: **compilation and linking passed**. C++17 with `orbis/Pad.h`, libc++,
   libc and CRT produced an ELF64 x86-64 binary using clang/LLD 22.0.0git. Linked import:
   `libkernel.so`. The final run produced no errors or warnings. The first attempt found no
   nanosleep declaration in strict C++17 mode. Adding `_POSIX_C_SOURCE=200809L` exposed the
   POSIX API in the musl headers. The SDK headers and libraries were preserved. The sample was
   not run and no PKG was created.
9. `Tests/LocalizationFraming/test_repair.py`: **5/5**. Covers recovery of multibyte lengths,
   repeatability, rejection of malformed input and protection of edits. Also checks the 11
   actual live files: the 7 valid files remain identical and the 4 repaired files retain all
   keys and valid UTF-8.
10. `Tests/StorageTests`: **8/8**. An encoding failure and refusal to replace a locked file both
    preserve the previous save. Other cases cover switching pl-PL/en-US, legacy decimal commas,
    PlayerPrefs fallback, path protection and reset. The same tests produced 5 failures before
    the change. They use actual game source, the original interface from the DLL and test
    doubles for the Unity path and PlayerPrefs.
11. `Tests/InputBridgeTests`: **12/12**. Reproduced an incorrect normal release when
    disconnecting before the next poll. The actual `PortInput` runs with controlled Unity
    inputs. Cases also cover connection with confirm held, pause/resume and cancellation
    priority.
12. `Tests/LocalAssetsTests`: **10/10**. The same suite produces 6 errors against the reference.
    It combines the actual provider, LocalAssets, SkynestMetaDataCache, AssetInfoExtensions and
    original DLL models. The tests control the Unity scheduler, logs and asset index persistence
    and use synthetic files in a temporary directory. They do not run game scenes.
13. `Tests/LocalizationFlowTests`: **22/22**. The actual ABHLocaService, both loaders,
    LocaHelper, compression and serializer/model DLLs read all 11 live languages with 5662
    entries each. The texts are compared against the corresponding files. Cases cover system
    selection, Chinese variants/regions and font changes. The reference code produces **13
    failures** with the same repaired data. This test is separate from the audit of the original
    malformed frames. The tests control Unity Resources, WWW, language, scheduler and font
    objects. Two unused-field warnings come from the reference ABHLocaService.
14. `Tests/FontResources/test_prepare.py`: **4/4**, no skips on this host. Checks repeatability
    of 12 variants, source preservation, edit protection, complete font data and the actual
    scene and keys used by GenericAssetProvider.
15. `Tests/ProfileLifecycleTests`: **17/17**. The original profile and resume code produces **15
    failures** with the same prepared storage. The tests use the actual manager, serializers,
    DLL models and temporary files. They control clocks, cron, sessions, remote service
    scheduling and the Unity path. Cases cover saving/loading new metadata, save rejection or
    exception, corrupt or empty profiles, cron remaining available after serialization or
    scheduling failure, request deduplication, saving before pause sync and retry after file
    unlock. Two MD5CryptoServiceProvider warnings are inherited in the .NET 8 probe. Actual
    suspend/resume and PS4 saving were not tested.
16. `Tests/PreparationGuard/Test-Guard.ps1`: **4/4** on a temporary subset of the reference.
    Runs the actual Prepare-Port and checks repeatability, updating an exactly identified
    earlier adaptation, rejecting and preserving an unrelated edit, and rejecting a stale hash
    after a reference change.
17. `Tests/ResourceProviders/test_audit.py`: **2/2**. Synthetic YAML declarations test key
    order, case sensitivity, memory links, exclusions, invalid paths and explicit duplicate
    reporting. The full audit of the actual copy found 79 providers, 2150 resolved declarations,
    1 missing asset and 0 duplicate keys. It does not check Unity import, types or dependencies.

## Profile and resume state

The baseline SaveProfile wrote the payload before updating the time and activity. The adaptation
serializes after those changes. A rejected write or exception restores LastSaveTimestamp,
ActivityIndicator and ClientVersion. The parser tag interface exposes only a setter, so rollback
of all fields is unverified. Null and empty payloads do not overwrite the file.
LoadCurrentProfile rejects null after deserialization.

AppResumeService saves locally before pause synchronization, logs a rejection or exception and
retries a failed save on resume. It serializes the profile snapshot once before registering the
cron lock. A scheduling exception clears the state, and an in-flight request prevents
overlapping requests. The activity algorithm was preserved. PS4 save data was not integrated.
Synthetic profiles were written to a dedicated temporary directory without using the existing
user profile.

## Static coverage of Resources providers

`Reports/resource-providers.json` checks GenericAssetProvider declarations in scenes and prefabs
using the actual PC rules, including IBundles for fonts. Files resolve for 2150 of 2151
declarations. The exception is UpgradeChest_Large in the Root scene's
BundlePrefabsAssetProvider, key
`Prefabs/1_WorldMap/1_Interface/BundlePrefabs/UpgradeChest_Large`. No file of that name occurs
anywhere in the reference. The 30 other chest prefabs found were not substituted. The absence of
a direct C# reference does not rule out a dynamic lookup from data. Reachability requires a game
run. The audit includes potentially unused objects and does not establish full dependency
coverage or import readiness.

## Restoring language and font selection

Even after the data repair, the PC baseline's CleanupLanguageName bypass still replaced CJK
languages with English. The bypass was removed in Game. Unity's distinct
ChineseSimplified/ChineseTraditional values select their respective files. Outside Android,
legacy Chinese uses CurrentUICulture, including TW/Hant/HK/MO. JNI remains confined to the
Android branch outside the editor. Actual language values returned by PS4 were not tested.

FontInitializer now clears active replacements while retaining the source set references.
ContentLoader has five sets sharing seven base fonts. In FromBundle mode the original provider
looks for prefabs through Resources/IBundles. The 12 missing variants were generated under those
exact keys using the supplied TTFs with includeFontData=1. Scenes, original lite prefabs, fonts
and provider behavior were preserved.

`Reports/font-resources.json` documents the sources, variants, GUIDs and SHA-256 hashes.
`font-resource-links.json` records static bindings to the actual scene. The variants exist only
in Game. The tools and package contain no prefabs, TTFs or localization texts. Glyph coverage,
shaping, Unity import, UI readability and font memory still require engine and hardware tests.

## Offline saving and loading — further work on 22 November

Each save writes a complete temporary file in the same directory. After flushing, `File.Replace`
replaces the existing file. There is no fallback that deletes the preceding save. Atomicity and
durability on the console filesystem require verification after integration with PS4 save data.
This change applies to local PC storage. It does not mount a save or select a PS4 user.

`Game/ProjectSettings/ProjectSettings.asset` uses `PS4PortLab/EpicPortLab`, including for future
editor Play Mode sessions. The existing user profile was neither read nor migrated. Isolation in
a running Unity session still needs verification.

The provider returns error 2 for missing metadata entries and passes it to the caller. An empty
batch and offline `ReloadBalancingIfneeded` complete the callback. That continuation is used by
`ContentLoader.CheckforRestartApp` and the event results path in `BattleResultWon`. Those
screens require in-game testing. File checks, MD5 and deletion use the actual local path,
decoding file URIs with `Uri.LocalPath`. Removed the `file:///` truncation that lost the leading
POSIX slash and the fixed `/private` prefix for deletion. Access to `/app0` on the console was
not tested.

`Reports/offline-startup-audit.json` records the static trace of active services. The offline
profile selects the normal serializer and the baseline sets the balance decryption flag to
false. No `chimera` or RCS stubs were added. REA inspection of the component library
(`managed-storage-boundaries.json`) showed IL-only code, no 32-bit requirement and no P/Invoke.
This does not cover compatibility of the remaining DLLs or the engine. Further inspection of all
12 supplied DLLs found zero P/Invoke declarations in their metadata
(`Reports/plugin-native-boundaries.json`). Native imports still exist in the C# source. API, AOT
and PS4 backend compatibility remain unverified. A direct HEAD request to the official Unity
2021.3.6f1 installer failed at DNS resolution. Nothing was downloaded or installed.

## Supplied OpenOrbis archive

`C:\Users\brun1\Downloads\toolchain-llvm-18.tar.gz` is 158 688 666 bytes, SHA-256
`3C7CD5BB593CA74FA1C13FD59F3938DC0FC07985167F7275063019E63ABE4526`. The archive has 2882
entries, 2595 regular files and 296 694 477 bytes of extracted data. It contained no links or
paths outside the destination.

The SDK is in `Toolchains/OpenOrbis-llvm18/OpenOrbis/PS4Toolchain`. `Config/toolchain.json`
records the SDK and compiler locations. The global environment variables, Unity installation and
game source were preserved.

The archive includes headers, target libraries, CRT, a linker script, examples and the host
tools create-fself/create-gp4/LibOrbisPkg. It contains neither clang/LLD binaries nor a Unity
export module. The libc++ headers contain `_LIBCPP_VERSION=11000`. The “llvm-18” filename alone
does not establish the tool versions. No archive commit or release number was established from a
release checksum.

`libkernel_unity.so` and `libmonosgen.so` are import libraries/stubs. Their `.text` sections are
52 and 9102 bytes respectively and contain repeated stub code (`jmp -2` loops). They provide no
Unity/Mono engine implementation or missing backend. Neither file was executed.

Evidence: `Reports/toolchain-install.json`, `Reports/native-toolchain-check.json`. The first
failure was preserved in `Reports/native-toolchain-initial-failure.json`. The SDK and resulting
ELF are excluded from the repository and tool package.

No Unity 2021 import/compilation, PC gameplay, PS4 build, PKG installation, console test,
memory/GPU/CPU profiling or certification was performed. There is no basis for a completion
percentage for the whole port. The working target of 1080p/60 fps on a base PS4 requires
measurement.

## Blocker and next step

Added `Tools/Build-Port.ps1` with InspectOnly mode and separate WindowsLab and PS4Standard
targets. It protects existing outputs and open projects, checks the pinned editor and module,
records rejection reasons and requires a fresh BuildReport receipt. All 4/4 negative launcher
tests passed on a temporary settings copy. Inspection of the actual project still refuses launch
because the editor, SDK and input profile are missing. Unity was not started. `CONSOLE_RUN.md`
contains local instructions and the hardware observation procedure. No packaging, transfer or
installation took place.

After reviewing the user's additional links, the preferred route retains Unity and follows Unity
PS4 → build → packaging. [Assessment of the sources](UNITY_FPKG_ROUTE.md) distinguishes the historical
2017.2.0p2 guide from the unconfirmed 2021.3+ configuration. No migration to an older Unity
version or another engine has begun.

**M0: confirm the engine route on PS4 homebrew.** Unity requires a platform backend. Neither
GoldHEN nor an FTP address supplies one. OpenOrbis provides a native clang/lld toolchain without
a Unity export module for this project. In the absence of an actual Unity backend/runtime,
moving the Unity, NGUI and SmoothMoves dependencies to another engine/runtime requires separate
planning. Scope and cost have not been established.

If the user has lawful access to a compatible Unity PS4 installation, identify its location,
version and launch procedure for the target console, then build and test on hardware. Otherwise,
first test a minimal project for the chosen open runtime on PS4, then convert one scene and one
complete battle. A native hello-world alone does not port the game.

After resolving M0, rebuild the baseline in the correct editor, check offline startup and
repaired localizations in the game, play the first battle with the controller and implement
saving and resume. Profile the full run afterward.

## External sources

- User-supplied [AB-Epic-Deserializer](https://github.com/igtbap/AB-Epic-Deserializer). The web
  reader refused access to the repository and Git could not resolve the domain in the session
  environment. No program from this address or executables linked on Google Drive were run.
  Analysis requires a ZIP or local copy supplied in this conversation.
- [OpenOrbis — README](https://github.com/OpenOrbis/OpenOrbis-PS4-Toolchain) describes the
  toolchain's role and the clang/lld and `OO_PS4_TOOLCHAIN` requirements.
- [Unity 2021.3 — platform
  development](https://docs.unity3d.com/2021.3/Documentation/Manual/PlatformSpecific.html)
  describes closed-platform support through the appropriate platform/module configuration.
- [GoldHEN](https://github.com/GoldHEN/GoldHEN) is the homebrew environment project.
  Compatibility between the user-reported version and console firmware was not verified.

Machine-readable reports and SHA-256 hashes are in `Reports/`. Game data remains in the working
copy. The tool package contains no original libraries, scenes, textures or localization texts.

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

