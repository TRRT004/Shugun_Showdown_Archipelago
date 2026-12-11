# Shogun Showdown Archipelago

An [Archipelago](https://archipelago.gg/) multiworld randomizer integration for **Shogun Showdown**, consisting of a **BepInEx 5 (Mono)** client mod (`ShogunShowdown.Archipelago`) and a Python Archipelago world (`shogun_showdown`).

> **Status:** Alpha — both `shogun_showdown` (apworld) and `ShogunShowdown.Archipelago` (BepInEx 5 plugin) are implemented and building cleanly; ready for in-game multiworld playtesting.

## Overview

- **Client Mod (`ShogunShowdown.Archipelago`):** C# (`.NET Standard 2.1`) BepInEx 5 plugin using `Archipelago.MultiClient.Net` and Harmony to:
  - Isolate per-seed/per-slot AP saves (`AP_<seed>_<slot>_SaveData.dat`, `_RunSaveData.dat`, and `_ApState.json`) in `Application.persistentDataPath` while keeping vanilla saves and `Options.dat` untouched (safe across host/port changes in async runs; old profiles are kept indefinitely at ~tens of KB each).
  - Gate tiles, skills, hero starting decks (Main/Alt/Random), hero `SpecialMove` abilities, Ascension Days (`Progressive Day`), and in-game shop slots behind multiworld items.
  - Scout Meta-Shop and In-Game Shop Upgrade checks with colored item names, recipient info, and custom PNG sprite support (falling back to the embedded Archipelago logo).
  - Provide a native **Archipelago** option in the Title Screen starting menu (cloned from Settings), an `F9` graphic Archipelago chat/activity feed (with `!hint` / chat input), and an explicit **AP Delivery Queue HUD** showing upcoming traps and rewards with exact turn countdowns.
  - Deliver run-scoped fillers and traps via a turn-cooldown queue during active combat, report all progression/sanity checks, evaluate all 4 goal types, and support DeathLink.
- **APWorld (`shogun_showdown`):** Python Archipelago world defining hero starting tileset & ability unlocks, 42 combat tiles, 36 skills, progressive Day progression, in-game shop slot upgrades, weighted fillers & 5 trap types, optional sanity pools (`region_sanity`, `wave_sanity`, `stamps_as_checks`, `hero_clears_sanity`, `enemy_sanity`, `include_achievements`), logic difficulty presets, and configurable goals.

## Build & Usage

1. Copy `ShogunShowdown.Archipelago/.env.example` to `ShogunShowdown.Archipelago/.env` and set `SHOGUN_SHOWDOWN_DIR` to your Shogun Showdown install path (or place `Assembly-CSharp.dll` and `Newtonsoft.Json.dll` in `ShogunShowdown.Archipelago/libs/`).
2. Build and auto-deploy to `BepInEx/plugins/ShogunShowdown.Archipelago`:
   ```powershell
   dotnet build ShogunShowdown.Archipelago\ShogunShowdown.Archipelago.csproj -c Debug
   ```
3. Launch *Shogun Showdown*:
   - Select **Archipelago** from the starting menu to connect to your server (switches cleanly to the AP save profile).
   - Press **`F9`** to expand/collapse the graphic Archipelago chat & activity feed.
   - *(Optional)* Drop custom `.png` icons into `BepInEx/plugins/ShogunShowdown.Archipelago/sprites/` (`<game>/<item>.png`, `<item>.png`, `<classification>.png`, or `<game>/default.png`) to override the default Archipelago shop icon.

## Documentation

- [ARCHITECTURE.md](ARCHITECTURE.md) — High-level system overview, repository layout, and component responsibilities.
- [docs/architecture-and-design-plan.md](docs/architecture-and-design-plan.md) — Detailed technical design, game hook points, item/location mapping, and YAML options.
- [docs/id-allocation.md](docs/id-allocation.md) — Numeric item and location ID allocation shared between `shogun_showdown` and `ShogunShowdown.Archipelago`.
- [docs/game-enums-reference.md](docs/game-enums-reference.md) — Extracted *Shogun Showdown* enums and `UnlocksID` mappings from `Assembly-CSharp.dll`.

## Requirements

- **Shogun Showdown** (Steam / PC, Unity `2021.3.43f1` Mono)
- **BepInEx 5.x (win_x64)**
- **.NET SDK** (to build `ShogunShowdown.Archipelago` targeting `netstandard2.1`)
- **Archipelago** (for generating/hosting multiworld seeds with `shogun_showdown`)

## Credits & Third-Party Licenses

- **Shogun Showdown** by [Roboatino](https://roboatino.com/) / [Goblinz Publishing](https://goblinzstudio.com/) — requires a legitimate copy of the game; no copyrighted game assemblies or assets are included in this repository or its releases.
- **Archipelago** ([archipelago.gg](https://archipelago.gg/), MIT License) — multiworld randomizer framework and Archipelago logo asset.
- **Archipelago.MultiClient.Net** (MIT License) — .NET Archipelago client library bundled with the plugin release.
- **BepInEx 5** (LGPL-2.1 License) & **Harmony** (MIT License) — Unity/Mono modding framework and runtime patching library.
- **Transparency:** Parts of this codebase and documentation were written with AI coding assistance and are reviewed, tested, and maintained by the repository owner.

## Release Process

1. Bump the version in `ShogunShowdown.Archipelago/ShogunShowdown.Archipelago.csproj` (`<Version>`) and `shogun_showdown/archipelago.json` (`world_version`).
2. Run `.\scripts\package_release.ps1` to build and package `dist/shogun_showdown.apworld` and `dist/ShogunShowdown.Archipelago-v<version>.zip`.
3. Commit, tag (`v<version>`), push, and create the GitHub release—always appending an **AI Usage Disclosure** to the release notes (either noting AI assistance or stating that no AI was used):
   > **AI Usage Disclosure:** Parts of this update were written with AI coding assistance and reviewed and tested by the repository owner.
   *(or if no AI was used: `**AI Usage Disclosure:** No AI coding assistance was used in this update.`)*

## License

This project is licensed under the MIT License — see [LICENSE](LICENSE) for details.
