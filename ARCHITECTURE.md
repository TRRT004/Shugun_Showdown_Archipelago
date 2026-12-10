# Architecture

This document describes the high-level architecture for **Shogun Showdown Archipelago**—a BepInEx 5 client mod and Archipelago world (`shogun_showdown`) integrating *Shogun Showdown* with the Archipelago multiworld randomizer framework.

For detailed design notes, item/location lists, and YAML options, see [docs/architecture-and-design-plan.md](docs/architecture-and-design-plan.md).

---

## 1. System Overview

```text
+-------------------------------------------------------+
|              Archipelago Multiworld Server            |
|                 (shogun_showdown)                     |
+---------------------------^---------------------------+
                            | WebSocket (ws:// / wss://)
                            v
+-------------------------------------------------------+
|        ShogunShowdown.Archipelago (BepInEx 5)         |
|  - ArchipelagoClient (MultiClient.Net + main-thread)  |
|  - ConnectionUI (Title Menu), ArchipelagoChatUI (F9) |
|  - Harmony Patches on Assembly-CSharp.dll             |
+---------------------------^---------------------------+
                            | Runtime Hooks
                            v
+-------------------------------------------------------+
|          Shogun Showdown (Unity 2021.3.43f1)          |
|  - Mono CLR v4.0.30319 / .NET Standard 2.1            |
|  - SaveDataManager, UnlocksManager, Shop, EventsMgr   |
+-------------------------------------------------------+
```

---

## 2. Repository Structure

```text
Shugun_Showdown_Archipelago/
├── ARCHITECTURE.md
├── README.md
├── docs/
│   ├── architecture-and-design-plan.md
│   ├── game-enums-reference.md
│   └── id-allocation.md
├── ShogunShowdown.Archipelago/        # C# BepInEx 5 plugin (netstandard2.1)
│   ├── Assets/                        # Embedded default Archipelago logo (ap_logo.png)
│   ├── Config/                        # BepInEx PluginConfig
│   ├── Core/                          # ArchipelagoClient, SlotData, ApSaveData, ApIds, SpriteLoader
│   ├── Gameplay/                      # ItemReceiver, ShopScoutCache, DeferredDeliveryManager, CheckTracker, GoalAndDeathLinkManager
│   ├── Patches/                       # Harmony patches (Saves, Unlocks/Quests, Heroes/Decks, Days, Shops, Skulls, Combat)
│   ├── UI/                            # ConnectionUI (F8), ArchipelagoChatUI (F9), DeliveryQueueHUD, NotificationBridge
│   └── Plugin.cs
└── shogun_showdown/                   # Python Archipelago world
    ├── __init__.py
    ├── data.py
    ├── items.py
    ├── locations.py
    ├── options.py
    ├── regions.py
    ├── rules.py
    ├── web_world.py
    └── world.py
```

---

## 3. Component Responsibilities

### A. BepInEx 5 Client Plugin (`ShogunShowdown.Archipelago`)
- **Runtime Target:** `.NET Standard 2.1`, loaded by **BepInEx 5 (Mono, x64)** via `winhttp.dll` / `doorstop_config.ini`.
- **Networking (`Core/ArchipelagoClient`):**
  - Uses `Archipelago.MultiClient.Net` (`6.7.1`) and the game's bundled `Newtonsoft.Json.dll`.
  - Marshals background WebSocket callbacks into a `ConcurrentQueue<Action>` drained in `Plugin.Update()` on Unity's main thread.
  - Persists `LastProcessedItemIndex` in `ApSaveData` (`AP_<seed>_<slot>_ApState.json`) to avoid duplicating consumable/currency/trap rewards on reconnect.
- **Save Isolation (`Patches/SaveIsolationPatches`):**
  - Patches `SaveDataManager.SaveDataFileName` and `SaveDataManager.RunSaveDataFileName` to use `AP_<seed>_<slot>_SaveData.dat` and `AP_<seed>_<slot>_RunSaveData.dat` while connected, leaving vanilla saves and `Options.dat` untouched.
  - Launches in vanilla mode, switches to the AP save profile on connect (skipping the tutorial on fresh AP saves and reloading `TitleScreen`), and restores vanilla saves on disconnect.
- **Unlock & Progression Gating (`Patches/UnlocksAndQuestsPatches`, `HeroAndDeckPatches`, `DaySelectionPatches`, `SkullMultiplierPatches`):**
  - Intercepts `UnlocksManager.Unlock(UnlockID)` so vanilla gameplay triggers report Archipelago location checks instead of unlocking locally, using `ItemReceiver.BypassUnlockGate` when granting received AP items.
  - Suppresses `Quest.SetSteamAchievementIfNotAlreadyObtained()` while connected (configurable via `AllowSteamAchievements`).
  - Gates hero availability, Main/Alt/Random starting decks, and `SpecialMove.IsEnabled` via `ApSaveData.UnlockedHeroDecks` / `UnlockedHeroAbilities`, with a safe `PickTilesForRandomDeck()` fallback when `< 2` tiles are unlocked.
  - Gates Ascension Days 2–7 behind `Progressive Day` when `ProgressiveDays` is enabled, and scales run-earned skulls by `SkullMultiplier`.
- **Shop Scouting & Custom Sprites (`Gameplay/ShopScoutCache`, `Core/SpriteLoader`, `Patches/ShopPatches`):**
  - Scouts Camp Meta-Shop (`6000–6052`) and In-Game Shop Upgrade (`6100–6115`) checks via `ScoutLocationsAsync`.
  - Displays colored AP item names, recipient info, and custom PNG icons from `sprites/` (falling back to embedded `ap_logo.png`).
  - Gates Meta-Shop `CanBeSold` by `PurchasedMetaShopChecks` so receiving a tile/skill from AP does not hide its check, and drives in-game shop slot counts from `UnlockedShopSlots` when `RandomizeShopUpgrades` is enabled.
- **Deferred Filler/Trap Queue (`Gameplay/DeferredDeliveryManager`, `UI/DeliveryQueueHUD`):**
  - Enqueues run-scoped Coins, Consumables, and Traps (`Skip a Turn`, `Take 1 Damage`, `Get Cursed`, `Lose a Consumable`, `Spawn a Charger`), releasing them on `BeginningOfCombatTurn` in active `CombatRoom` encounters according to `FillerReleaseCooldown` and `TrapReleaseCooldown`.
  - Clears leftover queued traps on death to prevent death spirals while preserving queued positive fillers for the next run.
  - Displays an explicit **AP Delivery Queue HUD** showing the next trap, next reward, and exact turns remaining.
- **Check, Goal & DeathLink Hooks (`Gameplay/CheckTracker`, `Patches/WarriorGamblePatches`, `Gameplay/GoalAndDeathLinkManager`):**
  - Reports Progression milestones, Bosses, Hero Tileset milestones, Consumable pickups/uses, Run Milestones (with a `WarriorGambleUpgrade.DifferentFromOriginalAttack` guard for `< 2` unlocked tiles), and all option-gated sanity checks (`IncludeAchievements`, `RegionSanity`, `WaveSanity`, `StampsAsChecks`, `HeroClearsSanity`, `EnemySanity`).
  - Evaluates all 4 `GoalType` modes (`beat_the_shogun`, `beat_corrupted_soul`, `red_stamps`, `black_stamps`) and handles `DeathLink` send/receive without echo loops.
- **UI & Notifications (`Patches/TitleScreenMenuPatches`, `UI/ConnectionUI`, `UI/ArchipelagoChatUI`, `UI/NotificationBridge`):**
  - Native **Archipelago** option injected into the Title Screen starting menu (cloned from Settings) opening the centered `ConnectionUI` panel for Host/Port, Slot Name, Password, and Connect/Disconnect.
  - `F9` graphic Archipelago chat & activity feed (auto-fading when collapsed, scrollable with rich-text item/player/location colors and chat/`!hint` input when expanded).
  - In-game toast forwarding via `EventsManager.Instance.PushNotification`.

### B. Archipelago World (`shogun_showdown`)
- **Items:**
  - Starting hero kit(s) (`starting_heroes` with `default`/`alternative`/`random` tileset and optional `ability`), plus unlockable Main/Alt/Random tilesets and `HeroAbility` items for all 5 heroes.
  - 42 combat tiles (`t_*`), 36 skills (`s_*`), optional `Progressive Day` (`×6`), 16 in-game `ShopUpgrade` slot items (`5301–5316`), weighted fillers (Skulls, Coins, Consumables), and 5 weighted trap types (`Skip a Turn`, `Take 1 Damage`, `Get Cursed`, `Lose a Consumable`, `Spawn a Charger`).
- **Locations & Logic:**
  - Progression milestones, Bosses, Meta-Shop (`6000–6052`), In-Game Shop Upgrades (`6100–6115`), Hero Tileset unlocks, Consumable pickups/uses, Run Milestones, and optional `include_achievements`, `region_sanity`, `wave_sanity`, `stamps_as_checks`, `hero_clears_sanity`, and `enemy_sanity`.
  - `logic_difficulty` (`relaxed`, `normal`, `hard`, `extreme`) controls tile/skill thresholds per Day.
- **Goals & Options:**
  - `goal_type`: `beat_the_shogun` (`goal_day`, `goal_heroes`), `beat_corrupted_soul` (`goal_heroes`), `red_stamps`, or `black_stamps` (`stamp_goal` `{mode, count}`).
  - Full YAML options defined in [shogun_showdown/options.py](shogun_showdown/options.py).
