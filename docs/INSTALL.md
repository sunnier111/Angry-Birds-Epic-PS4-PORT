# Installing the port on a PS4

Step-by-step for the two port packages. Both are installed through the console's package
installer, and the setup app has to be started once before the game.

| Package | Title ID | Version | Size | SHA-256 |
|---------|----------|---------|------|---------|
| `EpicPort-Setup.pkg` | `ABEP00002` | 01.03 | 471 924 736 B | `4514948037AAD0343746F5A149CA14FAC8B313E9ED8293DAA302B2FF8AD4B223` |
| `AngryBirdsEpic-PS4-Game.pkg` | `ABEP00001` | 01.02 | 2 143 879 168 B | `54CE7A86D55C95067FBDB1067B1E45C9DFD9A031BFFA0140E51FE81E8ABD1F5F` |

Why two: the game player alone is 1.47 GiB and the orbis-win runtime is another 0.5 GiB, so
a package that also carried the Wine prefix would be 2.4 GiB — more than a release asset can
hold. The setup package carries the prefix (363 MB of files) and installs it for the game.

This is a homebrew deployment on a console you own. Nothing here is a Sony-sanctioned
install path, and no step has been verified on more than the one console used for
development.

Both packages are attached to the [release](https://github.com/sunnier111/Angry-Birds-Epic-PS4-PORT/releases/tag/setup-01.03-game-01.02). Alternatively, build them locally using the [build instructions](../README.md#build). The release notes track the launcher, validation and hardware test scope.

## 0. What you need

| Item | Detail |
|------|--------|
| Console | PS4 with HEN/GoldHEN running (development console used HEN 14.00 + GoldHEN v2.4b18.14) |
| Packages | both files in the table above |
| Free space on `/data` | about 3 GB for the two packages, plus the installed copies under `/user/app` |
| FTP access | GoldHEN FTP server enabled, port **2121** — used only to get the files onto the console |
| A PC on the same network | for the FTP transfer (curl, FileZilla, or any FTP client) |

No Wine prefix has to be created first, and no profile has to be copied by hand. Both come
out of the setup package.

## 1. Verify both packages before you send them

```powershell
Get-FileHash .\EpicPort-Setup.pkg -Algorithm SHA256
Get-FileHash .\AngryBirdsEpic-PS4-Game.pkg -Algorithm SHA256
```

The digests must match the table at the top. If one does not, stop — the file is damaged or
not the release.

## 2. Put both packages on the console

Start GoldHEN's FTP server, note the console IP, then upload to `/data/pkg/`:

```bash
curl --ftp-create-dirs -T EpicPort-Setup.pkg \
  ftp://<CONSOLE_IP>:2121/data/pkg/
curl --ftp-create-dirs -T AngryBirdsEpic-PS4-Game.pkg \
  ftp://<CONSOLE_IP>:2121/data/pkg/
```

GoldHEN's FTP server accepts anonymous logins; if your configuration asks for a user, use
any name with an empty password. Do not interrupt a transfer.

With this repository checked out, one command does the hash checks, the uploads and the size
checks for you:

```powershell
.\Tools\Install-Port.ps1 -ConsoleHost <CONSOLE_IP>
```

## 3. Install and run the setup app

On the console:

1. Open **Settings → Debug Settings → Game → Package Installer**.
2. Select **Epic Port Setup** and confirm the install.
3. On the XMB tile, select **Options → Information** and confirm version **01.03**.
4. Start **Epic Port Setup**. A first run is designed to unpack 1 815 files into
   `/data/prospero-win/prefixes/epic-port-lab`, writes
   `/data/prospero-win/profiles/epic-port-bundled.profile`, and asks SystemService to close the application. Closing automatically is expected. On the development PS4, Setup 01.03 completed and closed with an existing Wine prefix.
5. If the tile shows an error instead, look for the `[ABEP]` lines in the kernel log (TCP
   port 3232) before trying again.

On subsequent runs the launcher preserves an existing prefix and updates the installed runtime profile only if its bytes differ. It removes incomplete staging before retrying an interrupted extraction.

## 4. Install and start the game

1. Back in **Package Installer**, select **Angry Birds Epic** and confirm the install.
2. Select **Options → Information** on the XMB tile and confirm version **01.02**.
3. Start **Angry Birds Epic**.

Expect, in order: the launcher starts, the embedded orbis-win runtime comes up, the
WindowsLab player opens at 1920x1080 and the game's own loading screen appears.

Controls: the d-pad moves the focus outline between birds, pigs, buttons, chests and
elixirs; **X** confirms; **L2** held shows the game's level-info parchment; **Options**
backs out. There is no mouse cursor — navigation is focus based.

## 5. If it does not start

| Symptom | What it usually means |
|---------|----------------------|
| `CE-34878-0` on the setup tile (before build 31) | The launcher completed setup and then exited through a syscall the kernel rejected. |
| `CE-36329-3` after Setup 01.02 logged `setup complete` | On the test console, the request to navigate home triggered a foreground-user exception in SceShellUI (`0x80960009`). Setup 01.03 requests application termination through SystemService. The replacement path closed normally after setup completion on the development console. |
| `CE-36329-3` on the setup tile (builds that dropped `sce_module/`) | The klog shows `exception: 0xa0020102 (PRX_SCE_MODULE_LOAD_ERROR)` and `Lack of a .prx file in /app0/sce_module is detected`; the `copyin: eboot.bin has nonsleeping lock` line above it belongs to the same crash dump and is not a separate fault. Fixed: the current package ships all 17 `sce_module/*.prx` files. |
| `CE-30008-1` on launch | The launcher could not hand over to the runtime. Check that the game package is the current one (magic bytes of `eboot.bin` are `4F 15 3D 1D`) and that the setup app was run at least once. |
| Game starts, black window, no game | Check the runtime log and verify that setup created the prefix and installed the profile. |
| Stuck on the loading screen | Check the runtime and player logs for the last completed startup step. |
| Black screen, no error | Check the runtime and player logs for graphics errors. Confirm the profile still says `graphics = dxvk` and `desktop = 1920x1080`. |
| Package installer does not list a file | The file is not in `/data/pkg`, the transfer is incomplete, or the name lost its `.pkg` extension. |
| Setup app ends immediately and the game still fails | Look for `[ABEP] prefix unpack failed, the next launch retries` in the kernel log: the copy was interrupted, start the setup tile again. |

Logs, over FTP:

```
/data/prospero-win/logs/session-N.log                    runtime log, newest N
/data/prospero-win/prefixes/epic-port-lab/drive_c/users/prospero/AppData/LocalLow/PS4PortLab/EpicPortLab/Player.log
```

The kernel log is on TCP port 3232 (`nc <CONSOLE_IP> 3232`); it helps when the console
shows an error code before any runtime screen appears.

## 6. What is verified and what is not

- Both packages built and digest-validated: yes (`Reports/one-pkg-game-build.json`,
  `Reports/setup-pkg-build.json`).
- Setup 01.03 was installed and launched. The console log confirmed setup completion and a normal return to the XMB with an existing Wine prefix.
- Game running from its tile: **not verified.** The only recorded tile start returned
  `CE-30008-1` (`Reports/one-pkg-launch-attempt.json`). The orbis-win runtime app itself
  has been observed running and reading the game pad, which is a different thing.
- Fresh Wine prefix extraction and profile installation on first launch are unverified. The confirmed hardware test reused an existing prefix and a matching profile.
- Focus navigation, shop, elixirs and the level-info overlay: verified on the desktop
  WindowsLab player; several newer features are still unconfirmed on hardware.
- Frame rate and memory on base hardware: not measured.
- No claim of gameplay parity with the original game.

If you prefer the older deployment (push a Wine prefix yourself over FTP and skip the setup
app), that procedure is in [PREFIX.md](PREFIX.md).

Exact records, including the failures, are in `Reports/`.
