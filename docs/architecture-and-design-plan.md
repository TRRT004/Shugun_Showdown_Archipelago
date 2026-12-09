# Shogun Showdown Archipelago — Architecture & Design Plan

## 1. Environment & Feasibility

- **Game Engine:** Unity `2021.3.43f1` (Mono backend via `MonoBleedingEdge`)
- **CLR / Runtime:** CLR `v4.0.30319` with `netstandard.dll`, `Newtonsoft.Json.dll`, `System.Net.Http.dll`, and `System.IO.Compression.dll` in `ShogunShowdown_Data/Managed/`
- **Assembly:** `Assembly-CSharp.dll` (811 KB, 927 types, 7,415 methods) is unobfuscated and uses clean singletons, interfaces, and event hooks.
- **Mod Loader:** **BepInEx 5 (Mono)**

---

## 2. High-Level System Architecture

The integration consists of two components:

1. **`ShogunShowdown.Archipelago` (C# / BepInEx 5 Plugin)**
   - Targets `.NET Standard 2.1` (compatible with Unity `2021.3.43f1` Mono).
   - Uses `Archipelago.MultiClient.Net` for WebSocket communication and reuses the game's existing `Newtonsoft.Json.dll` in `Managed/`.
   - Uses Harmony (`0Harmony` bundled with BepInEx) to isolate saves, intercept unlocks, and report checks.

2. **`shogun_showdown.apworld` (Python)**
   - Defines the item pool, location table, progression logic, YAML options, and victory conditions for the Archipelago generator/server.

---

## 3. BepInEx Plugin Design (`ShogunShowdown.Archipelago`)

### A. `ArchipelagoClient` (Session & Thread Marshaling)
- Manages `ArchipelagoSession` (`TryConnectAndLogin`, disconnect/reconnect, sending `LocationChecks`, sending `StatusUpdate.Goal`).
- `Archipelago.MultiClient.Net` invokes item/message callbacks on background threads; incoming actions are queued into a `ConcurrentQueue<Action>` and drained on Unity's main thread inside `Update()`.
- Tracks the last processed `ReceivedItems` index in the Archipelago save data so permanent unlocks and consumable/filler rewards (such as Skulls) are not duplicated on reconnect.

### B. `SaveIsolationPatch` (Save File Separation)
- Hooks `SaveDataManager.SaveDataFileName` and `SaveDataManager.RunSaveDataFileName` (which normally return `"SaveData.dat"` and `"RunSaveData.dat"`).
- Redirects them to per-seed/per-slot filenames (e.g., `AP_<seed>_<slot>_SaveData.dat` and `AP_<seed>_<slot>_RunSaveData.dat`), leaving vanilla saves and `Options.dat` untouched.

### C. `UnlocksPatch` (Gating & Granting `UnlocksID.UnlockID`)
- **Outgoing (Checks):** Harmony prefix on `UnlocksManager.Unlock(UnlockID id)` (and `Quest.QuestCompleted` / `UnlockTileShopItem.Buy` / `UnlockSkillShopItem.Buy` / `UnlockConsumableShopItem.Buy`):
  - When triggered by normal gameplay, cancels the vanilla unlock and sends the corresponding Archipelago location check instead.
- **Incoming (Items):** Uses an internal bypass flag when `ArchipelagoClient` receives an item from the server, calling `UnlocksManager.Unlock(id)` directly so the game's native `UnlocksSaveData` updates and persists cleanly.

### D. `CheckHooks` (Bosses, Islands, Days & Quests)
- **Bosses & Islands:** Hook `BossRoom.BossDied` (inspecting `Boss.EnemyEnum` and `Globals.Day`), `EventsManager.Instance.IslandCleared`, and Shogun defeat milestones (`q_shogun_defeated`, `q_shogun_day_2_defeated` .. `q_shogun_day_7_defeated`).
- **Meta-Shop (`CampRoom`):** Repurpose `UnlockTileShopItem` / `UnlockSkillShopItem` / `UnlockConsumableShopItem` slots as Archipelago shop checks bought with Skulls (`Globals.KillCount`).
- **Quests / Achievements (`Quest.QuestCompleted`):** In Shogun Showdown, Steam achievements map 1:1 to `Quest` objects (`Quest.SetSteamAchievementIfNotAlreadyObtained()` uses `unlockID.ToString()`). Hooking `Quest.QuestCompleted()` covers both in-game quests and Steam achievements (and `Quest.SetSteamAchievementIfNotAlreadyObtained()` can optionally be suppressed during AP runs if desired).

### E. `ConnectionUI` & Notifications
- Minimal IMGUI (`OnGUI`) or toggleable overlay (e.g., `F8`) for Host/Port, Slot Name, Password, Connect/Disconnect, and connection status.
- **In-game Notifications:** Can reuse `EventsManager.Instance.PushNotification` (used natively by `Quest.QuestCompleted`) or `UnlockBanner` / a lightweight HUD log for sending and receiving multiworld items.

### F. Deferred Filler & Trap Delivery Queue
- **Immediate vs. Deferred Items:**
  - **Meta-fillers (Skulls):** Applied immediately on receipt (including in `CampRoom`), since Skulls are spent in the camp meta-shop.
  - **Run-scoped fillers & traps (e.g., coins, heals, consumables, traps):** If received while in `CampRoom` or outside active runs, they are acknowledged in `ReceivedItems` immediately (to prevent duplication on reconnect) and stored in a persisted pending queue in Archipelago save data.
- **Gradual Mid-Run Release:**
  - Queued items are **not** dumped all at once when a run starts. Instead, they trickle out during active combat on turn/wave/room milestones (never in camp, shops, or menus) with an **escalating release probability** the longer an item remains queued, and spacing/per-room caps to avoid unfair bursts.
  - **Level Drop Delivery (Coins & Consumables):** Released coins and explicit consumable fillers (`PotionEnum`) spawn as pickups onto a valid empty tile in the current level (before room-clear transitions) so native pickup/slot-swapping rules apply cleanly.
  - **Run End & Visibility:** Define explicit run-end behavior (e.g., capping or clearing leftover traps on death to prevent death spirals, while optionally carrying positive run fillers) and show a lightweight HUD/toast indicator when a queued item triggers.

---

## 4. Archipelago World Design (`shogun_showdown.apworld`)

### A. Item Pool (Mapped to `UnlocksID.UnlockID`)
- **Heroes & Special Abilities (Progressive Unlocks):**
  - The chosen `starting_hero` (default `wanderer`) starts unlocked, with 1 item unlocking their `SpecialMove`.
  - The remaining 4 heroes (`Wanderer`, `Ronin`, `Shadow`, `Jujitsuka`, `ChainMaster` minus the starting hero) are **2-stage progressive items** (e.g., `Progressive Ronin` ×2):
    - **1st copy:** Unlocks the hero (`h_wanderer`, `h_ronin`, `h_shadow`, `h_jujitsuka`, `h_chainmaster`).
    - **2nd copy:** Enables that hero's `SpecialMove` (`SwapSpecialMove`, `PushSpecialMove`, `PhaseSpecialMove`, `ThrowSpecialMove`, `SwapTossSpecialMove`) via `SpecialMove.IsEnabled`.
  - *Prerequisite / Logic option:* Require at least 1 (or both) of a hero's `MainDeck` basic tiles (e.g., `Spear` / `SmokeBomb` for Ronin) in `apworld` logic before that hero is considered playable for hero-specific checks.
- **Combat Tiles (42 items):** `t_katana` through `t_thorns`.
  - *Design note:* If starter `MainDeck` tiles are randomized in the pool, `apworld` logic should require at least 1–2 of a hero's `MainDeck` tiles (or pre-unlock them) before that hero is considered playable.
- **Skills (36 items):** `s_backstabber` through `s_seiryuscale`.
- **Progressive Day Unlocks (optional, 6 items):** Gates Ascension Days 2–7 (`q_shogun_defeated` .. `q_shogun_day_6_defeated`) so higher Days unlock via multiworld progression rather than solely local clears.
- **Filler / Traps:** Skull bundles (`Globals.KillCount`) for meta-shop checks, starting run coins, or optional trap items.

### B. Locations & Progression Logic
- **Locations:**
  - Island & Daimyo clears (`q_first_island_cleared`, `q_daimyo_1_defeated`..`3`, `q_second_island_cleared`).
  - Specific boss defeats (`BossRoom.BossDied`).
  - Shogun clears per Day (`Day 1`..`Day 7`, optionally per-hero).
  - Meta-shop purchases in `CampRoom` (e.g., `Shop Check 1..N`).
  - Optional quest/stamp checks (`q_triple_combo`, `q_sniper`, `q_win_with_all_heroes`, etc.).
- **Logic Rules:**
  - Higher-Day checks require the corresponding `Progressive Day` count and a minimum threshold of unlocked tiles/skills/heroes so seeds do not expect Day 6–7 clears with an empty pool.

### C. Key YAML Options
- `starting_hero`: `wanderer` (default), `ronin`, `shadow`, `jujitsuka`, `chainmaster`, or `random`.
- `goal`: `shogun_day_1`, `shogun_day_3`, `shogun_day_7`, `all_heroes_shogun`, `red_stamps`, or `black_stamps`.
- `stamps_required`: integer `N` (only used when `goal` is `red_stamps` (`HeroStampRank.regular`) or `black_stamps` (`HeroStampRank.ultimate`)).
- `progressive_days`: `true` / `false`.
- `meta_shop_checks`: count of skull-shop checks (e.g., `0`–`40`).
- `include_quest_checks`: `true` / `false` (recommended `false` by default to avoid RNG-heavy feats).
- `death_link`: `true` / `false` (hooks hero death in `GameOverScreen` / `CombatSceneManager`).
