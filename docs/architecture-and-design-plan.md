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
   - Uses `Archipelago.MultiClient.Net` (`6.7.1`) for WebSocket communication and reuses the game's existing `Newtonsoft.Json.dll` in `Managed/`.
   - Uses Harmony (`0Harmony` bundled with BepInEx) to isolate saves, intercept unlocks, gate progression, scout shops, and report checks.

2. **`shogun_showdown` (Python Archipelago World)**
   - Defines the item pool, location table, progression logic, YAML options, and victory conditions for the Archipelago generator/server.

---

## 3. BepInEx Plugin Design (`ShogunShowdown.Archipelago`)

### A. `ArchipelagoClient` (Session & Thread Marshaling)
- Manages `ArchipelagoSession` (`TryConnectAndLogin`, disconnect/reconnect, sending `LocationChecks`, `SendGoalComplete`, `SendChatMessage`, `ScoutLocations`, and `DeathLinkService`).
- `Archipelago.MultiClient.Net` invokes item/message/DeathLink callbacks on background threads; incoming actions are queued into a `ConcurrentQueue<Action>` and drained on Unity's main thread inside `Plugin.Update()`.
- Tracks `LastProcessedItemIndex` in `ApSaveData` (`AP_<seed>_<slot>_ApState.json`) so permanent unlocks and consumable/currency/trap rewards are not duplicated on reconnect.

### B. `SaveIsolationPatches` (Save File Separation)
- Hooks `SaveDataManager.SaveDataFileName` and `SaveDataManager.RunSaveDataFileName` getters (which normally return `"SaveData.dat"` and `"RunSaveData.dat"`).
- Redirects them to per-seed/per-slot filenames (`AP_<seed>_<slot>_SaveData.dat` and `AP_<seed>_<slot>_RunSaveData.dat`) while connected, leaving vanilla saves and `Options.dat` untouched.
- Launches in vanilla mode, switches to the AP save profile on connect (suppressing `Globals.ForcePlayTutorial` on fresh AP saves and reloading `TitleScreen`), and restores vanilla saves on disconnect.

### C. `UnlocksAndQuestsPatches`, `HeroAndDeckPatches`, `DaySelectionPatches`, `SkullMultiplierPatches`
- **Outgoing (Checks):** Harmony prefix on `UnlocksManager.Unlock(UnlockID id)` reports mapped progression/achievement checks and blocks vanilla local unlocks for randomized tiles, skills, heroes, and progressive Day unlocks.
- **Incoming (Items):** `ItemReceiver` uses `BypassUnlockGate` when granting `UnlockID.t_*` / `s_*` / `h_*` items from the server so `UnlocksSaveData` updates cleanly.
- **Heroes, Decks & Abilities:** `HeroAndDeckPatches` gates `Hero.Unlocked`, `IsDeckUnlocked`, `AltDeckUnlocked`, `RandomDeckUnlocked`, `SpecialMove.IsEnabled`, and `StartingDeckSelection`, and includes a `PickTilesForRandomDeck()` fallback when `< 2` tiles are unlocked.
- **Progressive Days & Skull Multiplier:** `DaySelectionPatches` caps selectable Ascension Days to `1 + ProgressiveDaysReceived` when `ProgressiveDays` is enabled; `SkullMultiplierPatches` scales run-earned skulls by `SlotData.SkullMultiplier`.
- **Steam Achievements:** `Quest.SetSteamAchievementIfNotAlreadyObtained()` is suppressed while connected unless `AllowSteamAchievements` is enabled in BepInEx config.

### D. `ShopScoutCache`, `SpriteLoader` & `ShopPatches`
- **Scouting:** Scouts all Meta-Shop (`6000–6052`) and In-Game Shop Upgrade (`6100–6115`) checks on connect.
- **Custom Sprites:** `SpriteLoader` resolves custom `.png` icons from `<PluginDir>/sprites/` (`<game>/<item>.png` → `<item>.png` → `<classification>.png` → `<game>/default.png`) and falls back to the embedded official Archipelago logo (`Assets/ap_logo.png`).
- **Meta-Shop & In-Game Shop Upgrades:** `ShopPatches` gates Meta-Shop `CanBeSold` on `!PurchasedMetaShopChecks.Contains(locId)` (so receiving a tile/skill from AP doesn't hide its shop check), renders scouted names/descriptions/sprites on `ShopItemUI`, and drives in-game shop slot counts from `UnlockedShopSlots` when `RandomizeShopUpgrades` is enabled.

### E. `CheckTracker`, `WarriorGamblePatches` & `GoalAndDeathLinkManager`
- **Check Hooks:** Subscribes to `EventsManager.Instance` (`EnterRoom`, `EndOfCombat`, `IslandCleared`, `BossDied`, `EnemyDied`, `PickupPickedUp`, `PotionUsed`, `TileUpgraded`, `ShopItemBought`, `HeroPerformedSpecialMove`, `HeroStampObtained`, `GameOver`) plus `WarriorGambleUpgrade.Upgrade` (and guards `WarriorGambleUpgrade.CanUpgradeTile` when `< 2` unlocked tiles exist).
- **Goals & DeathLink:** Evaluates all 4 `GoalType` modes (`beat_the_shogun`, `beat_corrupted_soul`, `red_stamps`, `black_stamps`) and wires `DeathLinkService` without echo loops.

### F. UI & Notifications (`ConnectionUI`, `ArchipelagoChatUI`, `DeliveryQueueHUD`, `NotificationBridge`)
- **`ConnectionUI` & `TitleScreenMenuPatches`:** Clones the Title Screen Settings (`OpenOptionsMenuItem`) button into a native **Archipelago** starting menu option that opens a centered connection panel for Host/Port, Slot Name, Password, Connect/Disconnect, and Back.
- **`ArchipelagoChatUI` (`F9`):** Graphic activity & chat feed (auto-fading when collapsed, scrollable with rich-text player/item/location colors, local `/resync`, `/status`, `/goal`, `/help` commands, and server chat/`!hint` input when expanded).
- **`DeliveryQueueHUD`:** Explicit graphic HUD panel visible during combat (and optionally in Camp) showing the next queued trap, next queued reward, and exact turns remaining until each triggers.
- **`NotificationBridge`:** Forwards key AP item/goal notifications to `EventsManager.Instance.PushNotification`.

### G. `DeferredDeliveryManager` (Filler & Trap Queue)
- **Immediate vs. Deferred Items:**
  - **Meta-fillers (Skulls):** Applied immediately on receipt (bypassing `SkullMultiplier`).
  - **Run-scoped fillers (Coins, Consumables) & Traps:** Persisted in `ApSaveData.PendingRunFillers` / `PendingRunTraps` so reconnects never duplicate items.
- **Gradual Mid-Run Release:**
  - Released on `BeginningOfCombatTurn` inside active `CombatRoom` encounters according to `FillerReleaseCooldown` and `TrapReleaseCooldown` (never in Camp, shops, menus, or cleared rooms).
  - **Consumables:** Spawned onto an unoccupied grid cell via `PickupFactory.Instance.InstantiatePickup(...)`.
  - **Traps (`5201–5205`):** `Skip a Turn`, `Take 1 Damage`, `Get Cursed`, `Lose a Consumable`, and `Spawn a Charger`.
  - **Run End Policy:** Leftover queued **traps** are cleared on player death (`GameOver(false)`) to prevent death spirals, while queued positive **run fillers** remain persisted for subsequent runs.

---

## 4. Archipelago World Design (`shogun_showdown`)

### A. Item Pool
- **Hero Starting Kits (`3101–3305`) & Abilities (`3401–3405`):**
  - Each of the 5 heroes (`Wanderer`, `Ronin`, `Shadow`, `Jujitsuka`, `ChainMaster`) has Main, Alt, and Random starting deck items plus a separate `HeroAbility` item for their `SpecialMove`.
  - `starting_heroes` precollects the chosen starting tileset(s) and optional ability.
- **Combat Tiles (42 items, `2001–2043`):** `t_katana` through `t_thorns`.
- **Skills (36 items, `4101–4136`):** `s_backstabber` through `s_seiryuscale`.
- **Progressive Day (`5001`, ×6):** Gates Ascension Days 2–7 when `progressive_days` is enabled.
- **In-Game Shop Upgrades (16 items, `5301–5316`):** Skill, Consumable, and Service slots across Moonlit Port, Warring, Guarding, Dancer, and Combo shops when `randomize_shop_upgrades` is enabled.
- **Fillers (`5100–5112`) & Traps (`5201–5205`):** Skull bundles, Coins, Consumables, and the 5 trap types.

### B. Locations & Progression Logic
- **Always Active:** Progression milestones (`1000–1400`, `6210–6212`), Bosses (`6213–6219`), Meta-Shop (`6000–6052`), Hero Tileset unlocks (`6200–6209`), Consumable pickups/uses (`6700–6715`), Run Milestones (`6800–6803`), and 12 natural combat/stamp feats (`1101–1102`, `1114`, `1015–1016`, `1019`, `1021–1022`, `1201–1204`).
- **Option-Gated:** `include_achievements` (11 challenge/mastery achievements in `1103`, `1017–1018`, `1020`, `1023–1026`, `1205–1207`), `randomize_shop_upgrades` (`6100–6115`), `region_sanity` (`6300–6397`), `wave_sanity` (`7000–7199`), `stamps_as_checks` (`6400–6449`), `hero_clears_sanity` (`6500–6539`), and `enemy_sanity` (`6600–6620`).
- **Default Location Progress Types:** Main-path progression/boss milestones and the first 3 Meta-Shop items default to `PRIORITY`; ultra-late/grindy checks (`Unlock Everything`, `Defeat Shogun Day 6`, `Total Obliteration` Black Stamps, `Sato`/`Rei`/`Kabukai`/`Warden`/`Corrupted Progeny`, mastery achievements, and `Random Tileset Unlock` when `progressive_days` is off) default to `EXCLUDED`.
- **Logic Rules:** Higher-Day entrances require `Progressive Day` counts and `logic_difficulty` tile/skill thresholds (`relaxed`, `normal`, `hard`, or `extreme`).

### C. Key YAML Options (`shogun_showdown/options.py`)
- `starting_heroes` (dict): maps hero names (`wanderer`, `ronin`, `shadow`, `jujitsuka`, `chainmaster`) to `{tileset: default | alternative | random, ability: true | false}` (or a tileset string). Default: `{wanderer: {tileset: default, ability: true}}`.
- `starting_tiles` (range `0`–`42`, default `8`) & `starting_skills` (range `0`–`36`, default `17`).
- `progressive_days` (toggle, default `true`).
- `logic_difficulty` (`relaxed`, `normal`, `hard`, `extreme`; default `normal`).
- `death_link` (toggle, default `false`).
- `include_achievements` (toggle, default `false`).
- `region_sanity` (`disabled`, `islands`, `islands_per_day`; default `disabled`).
- `wave_sanity` (`disabled`, `waves`, `waves_per_day`; default `disabled`).
- `goal_type` (`beat_the_shogun`, `beat_corrupted_soul`, `red_stamps`, `black_stamps`; default `beat_the_shogun`), `goal_day` (`1`–`6`, default `1`), `goal_heroes` (`1`–`5`, default `1`), and `stamp_goal` (`{mode: single_hero | total, count: N}`, default `{mode: total, count: 5}`).
- `stamps_as_checks` (`disabled`, `red`, `red_and_black`; default `disabled`).
- `hero_clears_sanity` (`disabled`, `per_hero`, `per_hero_per_day`; default `disabled`).
- `enemy_sanity` (toggle, default `false`).
- `randomize_shop_upgrades` (toggle, default `true`).
- `skull_multiplier` (range `1`–`10`, default `1`).
- `filler_release_cooldown` (range `1`–`10`, default `1`), `trap_release_cooldown` (range `1`–`10`, default `3`), `trap_percentage` (range `0`–`10`, default `3`), and `trap_weights` (dict across `Skip a Turn`, `Take 1 Damage`, `Get Cursed`, `Lose a Consumable`, `Spawn a Charger`).
