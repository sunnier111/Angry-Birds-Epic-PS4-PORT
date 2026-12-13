# Installing the port on a PS4

Step-by-step for the single-file release package
`AngryBirdsEpic-PS4-OnePkg-30.pkg` (title ID `ABEP00001`).

This package is self-contained: it carries the Windows player, the orbis-win runtime, a
complete Wine prefix and the runtime profile. Installing it is the only thing you have to
do — on its first launch it writes the prefix and the profile to the places orbis-win
reads them from, then hands over to the game.

This is a homebrew deployment on a console you own. Nothing here is a Sony-sanctioned
install path, and no step has been verified on more than the one console used for
development.

## 0. What you need

| Item | Detail |
|------|--------|
| Console | PS4 with HEN/GoldHEN running (development console used HEN 14.00 + GoldHEN v2.4b18.14) |
| Package | `AngryBirdsEpic-PS4-OnePkg-30.pkg`, 2 574 712 832 bytes, SHA-256 `AB5E80DECFED17EAF593563C12466C4B47FC7A83831673A5DC0650FBE26369B6` |
| Free space on `/data` | at least 2.6 GB for the package, plus the installed copy under `/user/app` |
| FTP access | GoldHEN FTP server enabled, port **2121** — used only to get the file onto the console |
| A PC on the same network | for the FTP transfer (curl, FileZilla, or any FTP client) |

No Wine prefix has to be created first, and no profile has to be copied by hand. Both come
out of the package on first launch.

## 1. Verify the package before you send it

On the PC, in the folder with the downloaded PKG:

```powershell
Get-FileHash .\AngryBirdsEpic-PS4-OnePkg-30.pkg -Algorithm SHA256
```

The digest must read `AB5E80DECFED17EAF593563C12466C4B47FC7A83831673A5DC0650FBE26369B6`.
If it does not, stop — the file is damaged or not the release.

## 2. Put the package on the console

Start GoldHEN's FTP server, note the console IP, then upload to `/data/pkg/`:

```bash
curl --ftp-create-dirs -T AngryBirdsEpic-PS4-OnePkg-30.pkg \
  ftp://<CONSOLE_IP>:2121/data/pkg/
```

GoldHEN's FTP server accepts anonymous logins; if your configuration asks for a user, use
any name with an empty password. A 2.5 GB upload takes a while — do not interrupt it.

Read the file back to prove the transfer was complete:

```bash
curl -s -o /dev/null -w "%{size_download}\n" \
  ftp://<CONSOLE_IP>:2121/data/pkg/AngryBirdsEpic-PS4-OnePkg-30.pkg
```

The size must be `2574712832`.

With this repository checked out, one command does the hash check, the upload and the
size check for you:

```powershell
.\Tools\Install-Port.ps1 -ConsoleHost <CONSOLE_IP> -PackagePath Artifacts\AngryBirdsEpic-PS4-OnePkg-30.pkg
```

## 3. Install the package

On the console:

1. Open **Settings → Debug Settings → Game → Package Installer**.
2. The package you placed in `/data/pkg` appears in the list.
3. Select it and confirm the install.
4. Wait for the notification to finish. A tile named **Angry Birds Epic** appears on the
   XMB.

Evidence that the install worked, if you want to check over FTP:

```
/user/app/ABEP00001/app.pkg
/user/app/ABEP00001/app.json
/user/appmeta/ABEP00001/icon0.png
```

## 4. First launch

Start the tile from the XMB. The first start is slow and that is expected:

1. The launcher unpacks the bundled Wine prefix into
   `/data/prospero-win/prefixes/epic-port-lab` (1 815 files, about 350 MB) and writes
   `/data/prospero-win/profiles/epic-port-bundled.profile`.
2. It writes the marker `.abep-bundled` into the prefix and starts the orbis-win runtime.
3. The WindowsLab player opens at 1920x1080 and the game's own loading screen appears.

Later starts skip step 1 and go straight to the game. Installing or reinstalling the
package does not touch an existing prefix, so your progress survives an update.

Controls: the d-pad moves the focus outline between birds, pigs, buttons, chests and
elixirs; **X** confirms; **L2** held shows the game's level-info parchment; **Options**
backs out. There is no mouse cursor — navigation is focus based.

## 5. If it does not start

| Symptom | What it usually means |
|---------|----------------------|
| `CE-30008-1` on launch | The launcher could not hand over to the runtime. Check that the PKG is the current one (magic bytes of `eboot.bin` are `4F 15 3D 1D`) and that `/data/prospero-win/profiles/epic-port-bundled.profile` exists. |
| Stuck on the loading screen | The runtime started but the prefix or profile does not match the player. |
| Black screen, no error | The runtime opened a window but graphics did not initialise. Confirm the profile still says `graphics = dxvk` and `desktop = 1920x1080`. |
| Package installer does not list the file | The file is not in `/data/pkg`, the transfer is incomplete, or the name lost its `.pkg` extension. |
| Second launch still slow, or the first launch ends | Look for the `[ABEP]` lines in the kernel log. `prefix unpack failed, the next launch retries` means the copy was interrupted — start the tile again. |

Logs, over FTP:

```
/data/prospero-win/logs/session-N.log                    runtime log, newest N
/data/prospero-win/prefixes/epic-port-lab/drive_c/users/prospero/AppData/LocalLow/PS4PortLab/EpicPortLab/Player.log
```

The kernel log is on TCP port 3232 (`nc <CONSOLE_IP> 3232`); it helps when the console
shows an error code before any runtime screen appears.

## 6. What is verified and what is not

- Package built, digest-validated and structurally complete: yes (`Reports/one-pkg-30-status.json`).
- Install through the package installer, XMB tile, and the game running from the tile:
  verified on hardware with the earlier 2.1 GB package, which used the same launcher and
  the same `Z:\app0` player path.
- **The bundled prefix and profile unpack on first launch is new and has not been run on a
  console.** Until it is, expect the possibility described in the table above.
- Focus navigation, shop, elixirs and the level-info overlay: verified on the desktop
  WindowsLab player; several newer features are still unconfirmed on hardware.
- Frame rate and memory on base hardware: not measured.
- No claim of gameplay parity with the original game.

If you prefer the older two-step deployment (push a Wine prefix yourself, then install a
package that does not carry one), that procedure is in [PREFIX.md](PREFIX.md).

Exact records, including the failures, are in `Reports/`.
