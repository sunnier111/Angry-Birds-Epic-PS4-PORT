# Material assessment: Unity PS4 to FPKG

Verification status: 19 November 2026. No new build or engine change was performed.

## What could be confirmed

| Material | Evidence | Limits of applicability |
|---|---|---|
| [PSXHax, page 3](https://www.psxhax.com/threads/how-to-compile-and-build-with-unity-for-ps4-fpkg-by-retrogamer74.5188/page-3) | The direct read failed; the browser blocked the domain by security policy | The comments on page 3 were not assessed and they are not assumed to be identical to the original instructions |
| [RetroGamer74's original guide](https://github.com/RetroGamer74/HowToBuildWithUnityPS4FakePKG) | The author describes Unity 2017.2.0p2, a matching Unity PS4 module and a separate PS4 SDK, and then creating a package | It confirms the historical Unity-to-FPKG route; it does not prove compatibility with Unity 2021.3.6f1 |
| [PSX-Place: Unity 2021.3+](https://www.psx-place.com/threads/setting-up-unity-2021-3-lts-or-higher-for-ps4-homebrew-dev-need-guidance.51099/) | The available page contains the author's question from 18 September 2026 about an environment for a newer Unity | The content read contains no answer with a working configuration or with numbers of a compatible SDK/module |
| [Official Unity description for PlayStation](https://unity.com/solutions/playstation) | Unity describes access to the platform add-on/build modules and building the package format | It does not publish a specific module and SDK pair for this project here |

## Conclusion for PS4 PORT

The preferred route remains the Unity-based one: **2021.3.6f1 with a matching PS4
module and an SDK supported by that module → a real game build → a separately verified
packaging stage onto the user's console**. That is a plan to be verified, not a working
pipeline. No confirmed 2021.3.6f1 configuration was found in these materials.

There is no basis for rolling the project back to 2017 or for copying the publishing
settings of the old guide to version 2021 without a test. Rebuilding the game on another
engine is a separate variant; these links do not justify starting such a rebuild.

OpenOrbis, which already passes a native compilation/linking test, does not provide
a Unity module. Packaging an existing program alone also does not compile the
scenes, scripts or the engine runtime.

## Order of further work

1. Identify a compatible editor/PS4 module/SDK set and its requirements in the documentation
   supplied with the module. There is currently no local module and no such SDK.
2. Import and compile a copy of the project in the pinned Unity version; keep the log.
3. Perform a PS4 build and only then check packaging on its real files.
4. Verify start-up, input and saving on the console; the linker test does not replace this step.

No components or attachments were downloaded from the guide. The SDK, Publishing Tools,
Unity version, game data and console settings were not changed.
