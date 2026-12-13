# Installing the port on a PS4

Step-by-step for the release package `AngryBirdsEpic-PS4-OnePkg-29.pkg` (title ID
`ABEP00001`). Read the whole page once: the package needs two things that are **not**
inside it — a Wine prefix and the profile file — and it will not start without them.

Fast path: `.\Tools\Install-Port.ps1 -ConsoleHost <CONSOLE_IP>` performs steps 1–3 below
(hash check, PKG upload, profile upload) and verifies both files on the console. Steps 4–6
are on the console itself and in this document.

This is a homebrew deployment on a console you own. Nothing here is a Sony-sanctioned
install path, and no step has been verified on more than the one console used for
development.

## 0. What you need

| Item | Detail |
|------|--------|
| Console | PS4 with HEN/GoldHEN running (development console used HEN 14.00 + GoldHEN v2.4b18.14) |
| Package | `AngryBirdsEpic-PS4-OnePkg-29.pkg`, 2 143 879 168 bytes, SHA-256 `B728C664BC695426701D52EDA0D1A8B6EBD8B2EA87A7799B9D790E2A8C9F5377` |
| Free space on `/data` | at least 2.2 GB for the package, plus the installed copy under `/user/app` |
| FTP access | GoldHEN FTP server enabled, port **2121** |
| Wine prefix | `/data/prospero-win/prefixes/epic-port-lab` must already exist and be complete |
| Profile file | `epic-port-bundled.profile` copied to `/data/prospero-win/profiles/` |
| A PC on the same network | for the FTP transfer (curl, FileZilla, or any FTP client) |

### About the two prerequisites

The package embeds the Windows player, the orbis-win runtime and the launcher, but it
does **not** contain a Wine prefix or your saves. It reuses the prefix that a working
orbis-win deployment of this game created:

```
/data/prospero-win/prefixes/epic-port-lab
```

That prefix is built with the orbis-win (prospero-win) tooling — full procedure in
**[PREFIX.md](PREFIX.md)** — and it holds the game's own profile/save data.
Installing or reinstalling the PKG does not overwrite it, which is exactly why your
existing progress survives an update. If you have no such prefix, this package cannot
start: create the prefix with the orbis-win tooling first.

The profile file is small and comes with this repository:
`Artifacts/epic-port-bundled.profile`. It tells the runtime which executable to start,
which prefix to use, the 1920x1080 desktop and the keyboard-to-pad map used by the port.

## 1. Verify the package before you send it

On the PC, in the folder with the downloaded PKG:

```powershell
Get-FileHash .\AngryBirdsEpic-PS4-OnePkg-29.pkg -Algorithm SHA256
```

The digest must read `B728C664BC695426701D52EDA0D1A8B6EBD8B2EA87A7799B9D790E2A8C9F5377`.
If it does not, stop — the file is damaged or not the release.

## 2. Put the package on the console

Start GoldHEN's FTP server, note the console IP, then upload to `/data/pkg/`:

```bash
curl --ftp-create-dirs -T AngryBirdsEpic-PS4-OnePkg-29.pkg \
  ftp://<CONSOLE_IP>:2121/data/pkg/
```

GoldHEN's FTP server accepts anonymous logins; if your configuration asks for a user, use
any name with an empty password. A 2 GB upload takes a while — do not interrupt it and do
not use `--trust-size`-style shortcuts that skip verification.

Read the file back to prove the transfer was complete:

```bash
curl -s -o /dev/null -w "%{size_download}\n" \
  ftp://<CONSOLE_IP>:2121/data/pkg/AngryBirdsEpic-PS4-OnePkg-29.pkg
```

The size must be `2143879168`. If you want the full check, download the file again and
compare the SHA-256 locally; that is what the development run did.

## 3. Put the profile in place

Upload the bundled profile next to the existing ones:

```bash
curl --ftp-create-dirs -T Artifacts/epic-port-bundled.profile \
  ftp://<CONSOLE_IP>:2121/data/prospero-win/profiles/
```

The result must be `/data/prospero-win/profiles/epic-port-bundled.profile`. Check its size
matches the local file. Do not touch other files in that directory — one of them is the
profile your saves were written with.

## 4. Install the package

On the console:

1. Open **Settings → Debug Settings → Game → Package Installer**.
2. The package you placed in `/data/pkg` appears in the list.
3. Select it and confirm the install.
4. Wait for the notification to finish. A tile named **Angry Birds Epic** appears on the
   XMB.

Evidence that the install worked, if you want to check over FTP:

```
/user/app/ABEP00001/app.pkg          (2,143,879,168 bytes)
/user/app/ABEP00001/app.json
/user/appmeta/ABEP00001/icon0.png
```

## 5. First launch

Start the tile from the XMB. Expect, in order: the launcher starts, the embedded
orbis-win runtime comes up, the WindowsLab player opens at 1920x1080 and the game's own
loading screen appears.

Controls: the d-pad moves the focus outline between birds, pigs, buttons, chests and
elixirs; **X** confirms; **L2** held shows the game's level-info parchment; **Options**
backs out. There is no mouse cursor — navigation is focus based.

Entering the game for the first time writes into the existing prefix. If you want a clean
test separate from your normal progress, copy the prefix aside first (over FTP) and put it
back afterwards.

## 6. If it does not start

| Symptom | What it usually means |
|---------|----------------------|
| `CE-30008-1` on launch | The launcher could not hand over to the runtime. Check that the PKG is the current one (magic bytes of `eboot.bin` are `4F 15 3D 1D`) and that the profile exists at `/data/prospero-win/profiles/epic-port-bundled.profile`. |
| Stuck on the loading screen | The runtime started but the prefix or profile does not match. In the development history this was a profile mismatch — compare your profile with `Artifacts/epic-port-bundled.profile`. |
| Black screen, no error | The runtime opened a window but graphics did not initialise. Confirm the profile still says `graphics = dxvk` and `desktop = 1920x1080`. |
| Package installer does not list the file | The file is not in `/data/pkg`, the transfer is incomplete, or the name lost its `.pkg` extension. |

Logs, over FTP:

```
/data/prospero-win/logs/session-N.log                    runtime log, newest N
/data/prospero-win/prefixes/epic-port-lab/drive_c/users/prospero/AppData/LocalLow/PS4PortLab/EpicPortLab/Player.log
```

The kernel log is on TCP port 3232 (`nc <CONSOLE_IP> 3232`); it helps when the console
shows an error code before any runtime screen appears.

## 7. What is verified and what is not

- Installed and launched on one PS4 with GoldHEN: yes.
- Focus navigation, shop, elixirs and the level-info overlay: verified on the desktop
  WindowsLab player; several newer features are still unconfirmed on hardware.
- Frame rate and memory on base hardware: not measured.
- No claim of gameplay parity with the original game.

Exact records, including the failures, are in `Reports/`.
