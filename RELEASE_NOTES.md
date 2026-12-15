# Setup 01.03 / Game 01.02 (experimental)

Experimental homebrew build of the Angry Birds Epic PS4 port, published with the full port
source. The port runs the WindowsLab Mono player (Unity 2021.3.6f1) through the orbis-win
runtime; it is not a native Unity PS4 build.

## Packages

Both files are attached to this release.

| Package | Title ID | Version | Size | SHA-256 |
|---------|----------|---------|------|---------|
| `EpicPort-Setup.pkg` | `ABEP00002` | 01.03 | 471 924 736 B | `4514948037AAD0343746F5A149CA14FAC8B313E9ED8293DAA302B2FF8AD4B223` |
| `AngryBirdsEpic-PS4-Game.pkg` | `ABEP00001` | 01.02 | 2 143 879 168 B | `54CE7A86D55C95067FBDB1067B1E45C9DFD9A031BFFA0140E51FE81E8ABD1F5F` |

Two packages are required because the player plus the orbis-win runtime already fill a
2 GiB release asset; the setup package carries the Wine prefix instead.

## Install

1. Enable FTP on the PS4 (GoldHEN, port 2121) and copy both packages to `/data/pkg/`.
2. In **Settings -> Debug Settings -> Game -> Package Installer**, install `EpicPort-Setup.pkg`.
   Confirm version 01.03 in **Options -> Information**, start the tile once and wait for it
   to close.
3. Install `AngryBirdsEpic-PS4-Game.pkg`, confirm version 01.02, then start the game.

`Tools/Install-Port.ps1 -ConsoleHost <CONSOLE_IP>` performs the hash checks, uploads both
files and verifies their sizes on the console. The exact steps and troubleshooting table are
in [docs/INSTALL.md](https://github.com/sunnier111/Angry-Birds-Epic-PS4-PORT/blob/setup-01.03-game-01.02/docs/INSTALL.md).

## Verification

- Both packages pass `pkg_validate` (28/28 checks), and their extracted SFO and SELF magic
  bytes were checked.
- Setup 01.03 was installed and launched on the development console with an existing Wine
  prefix. It completed setup and returned to the XMB without the `CE-36329-3` shell crash
  seen with Setup 01.02.
- Fresh Wine prefix extraction and profile installation on first launch are unverified.
- Starting the game from the Game 01.02 tile is unverified; the only recorded tile launch
  returned `CE-30008-1` on an older package.
- Operation on consoles other than the development unit is unverified.

Install at your own risk, on your own console. Full records, including failures, are in
[Reports/](https://github.com/sunnier111/Angry-Birds-Epic-PS4-PORT/tree/setup-01.03-game-01.02/Reports).

## Credits

The decompilation this port was built from was published by **chuck6900**
(<https://github.com/chuck6900>) and comes from the **Angry Birds Epic Modding Hub**
Discord community: <https://discord.gg/angry-birds-epic-modding-hub-1224277794037698640>.
