# Architecture

This document describes the high-level architecture for **Shogun Showdown Archipelago**—a BepInEx 5 client mod and Archipelago world (`apworld`) integrating *Shogun Showdown* with the Archipelago multiworld randomizer framework.

For detailed design notes, item/location lists, and YAML options, see [docs/architecture-and-design-plan.md](docs/architecture-and-design-plan.md).

---

## 1. System Overview

```text
+-------------------------------------------------------+
|              Archipelago Multiworld Server            |
|                (shogun_showdown.apworld)              |
+---------------------------^---------------------------+
                            | WebSocket (ws:// / wss://)
                            v
+-------------------------------------------------------+
|        ShogunShowdown.Archipelago (BepInEx 5)         |
|  - ArchipelagoClient (MultiClient.Net + main-thread)  |
|  - ConnectionUI (F8 IMGUI overlay + notifications)    |
|  - Harmony Patches on Assembly-CSharp.dll             |
+---------------------------^---------------------------+
                            | Runtime Hooks
                            v
+-------------------------------------------------------+
|          Shogun Showdown (Unity 2021.3.43f1)          |
|  - Mono CLR v4.0.30319 / .NET Standard 2.0            |
|  - SaveDataManager, UnlocksManager, BossRoom, Quest   |
+-------------------------------------------------------+
```

---

## 2. Repository Structure (Planned)

```text
Shugun_Showdown_Archipelago/
├── ARCHITECTURE.md
├── docs/
│   └── architecture-and-design-plan.md
├── mod/                        # C# BepInEx 5 plugin (netstandard2.0)
│   └── ShogunShowdown.Archipelago/
└── apworld/                    # Python Archipelago world
    └── shogun_showdown/
```

---

## 3. Component Responsibilities

### A. BepInEx 5 Client Plugin (`ShogunShowdown.Archipelago`)
- **Runtime Target:** `.NET Standard 2.0`, loaded by **BepInEx 5 (Mono, x64)** via `winhttp.dll` / `doorstop_config.ini`.
- **Networking (`ArchipelagoClient`):**
  - Uses `Archipelago.MultiClient.Net` and the game's bundled `Newtonsoft.Json.dll`.
  - Marshals background WebSocket callbacks into a `ConcurrentQueue<Action>` drained in `Update()` on Unity's main thread.
  - Persists the highest processed `ReceivedItems` index in AP save data to avoid duplicating consumable/currency rewards on reconnect.
- **Save Isolation (`SaveIsolationPatch`):**
  - Patches `SaveDataManager.SaveDataFileName` and `SaveDataManager.RunSaveDataFileName` to use `AP_<seed>_<slot>_SaveData.dat` and `AP_<seed>_<slot>_RunSaveData.dat`, leaving vanilla saves and `Options.dat` untouched.
- **Unlock Gating (`UnlocksPatch`):**
  - Intercepts `UnlocksManager.Unlock(UnlockID)` (and shop/quest unlock triggers) so vanilla gameplay triggers report Archipelago location checks instead of unlocking locally.
  - Uses an internal bypass flag to grant `UnlocksID.UnlockID` items received from the Archipelago server.
  - Gates hero `SpecialMove` abilities via `SpecialMove.IsEnabled` for progressive hero + ability unlocks.
- **Check & Goal Hooks (`CheckHooks`):**
  - **Bosses & Islands:** `BossRoom.BossDied`, `EventsManager.Instance.IslandCleared`, and Shogun Day milestones (`q_shogun_defeated`, `q_shogun_day_2_defeated`..`7`).
  - **Meta-Shop:** `CampRoom` shop items (`UnlockTileShopItem`, `UnlockSkillShopItem`, `UnlockConsumableShopItem`).
  - **Quests & Achievements:** `Quest.QuestCompleted()` (1:1 with Steam achievements via `SetSteamAchievementIfNotAlreadyObtained()`).
  - **Hero Stamps:** `ProgressionEnums.HeroStampRank` (`regular` = red stamps, `ultimate` = black stamps).
- **UI & Notifications (`ConnectionUI`):**
  - Toggleable `OnGUI` overlay (`F8`) for Host/Port, Slot Name, Password, and connection status.
  - In-game notifications via `EventsManager.Instance.PushNotification`.

### B. Archipelago World (`shogun_showdown.apworld`)
- **Items:**
  - Configurable `starting_hero` (with 1 ability item for their `SpecialMove`) and 2-stage progressive unlocks for the remaining 4 heroes (hero first, then `SpecialMove`).
  - Combat tiles (`t_*`), skills (`s_*`), optional progressive Day unlocks, and filler/traps (Skulls, coins).
- **Locations & Logic:**
  - Bosses, island clears, Day 1–7 Shogun clears, meta-shop checks, and optional quests/achievements.
  - Logic requires at least 1–2 `MainDeck` basic tiles for a hero to be considered playable, plus progressive Day / unlock thresholds for higher-Day checks.
- **Goals & Options:**
  - `goal`: `shogun_day_1`, `shogun_day_3`, `shogun_day_7`, `all_heroes_shogun`, `red_stamps`, or `black_stamps` (with `stamps_required` for stamp goals).
  - Additional YAML options: `starting_hero`, `progressive_days`, `meta_shop_checks`, `include_quest_checks`, and `death_link`.
