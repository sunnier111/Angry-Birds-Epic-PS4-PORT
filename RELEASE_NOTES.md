# v0.1.0 — Single-PKG PS4 build (experimental)

Experimental homebrew build of the Angry Birds Epic PS4 port, published together with the
full port source.

- Single package `AngryBirdsEpic-PS4-OnePkg-29.pkg` (2 143 879 168 bytes,
  SHA-256 `B728C664BC695426701D52EDA0D1A8B6EBD8B2EA87A7799B9D790E2A8C9F5377`)
  for a PS4 running GoldHEN. Title ID `ABEP00001`.
- Chain: OpenOrbis launcher `eboot.bin` → `sceSystemServiceLoadExec` → embedded orbis-win
  runtime → WindowsLab Mono player (Unity 2021.3.6f1).
- Requires an existing Wine prefix at `/data/prospero-win/prefixes/epic-port-lab` on the
  console; the package does not create it and does not overwrite the player profile.
- Includes focus navigation with outlines, level-info overlay, elixir selection, elite
  skins, Lucky Coin packs and class switching.

Not a native Unity PS4 build. Gameplay parity is not claimed: this build has been
installed and launched on one PS4, desktop behaviour has been checked for the navigation
and shop features, and some newer features are still unconfirmed on hardware. Install at
your own risk, on your own console.

The decompilation used for this port comes from the Angry Birds Epic Modding Hub Discord
community: <https://discord.gg/angry-birds-epic-modding-hub-1224277794037698640>
