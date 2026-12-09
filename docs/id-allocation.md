# Archipelago ID Allocation

Reference for all numeric IDs used across `shogun_showdown` (Python `apworld`) and `ShogunShowdown.Archipelago` (C# BepInEx mod).

Base offset: `SHOGUN_SHOWDOWN_NUMBER_BASE = 0` (defined in `shogun_showdown/world.py`).

---

## Item IDs (`item_name_to_id`)

| Range | Category | Status | Notes |
| --- | --- | --- | --- |
| `2001`–`2043` | **Combat Tiles** (`Tile`) | Defined in `items.py` | Mirrors `UnlockID.t_*` (42 tiles; `2014` unused in vanilla) |
| `3001`–`3005` | **Heroes (Vanilla)** (`Hero.unlock_id`) | Reference only | Mirrors `UnlockID.h_*` (`Wanderer`..`ChainMaster`); heroes unlock via their decks |
| `3101`–`3105` | **Hero Main Decks** (`Hero.*.main_tileset`) | Defined in `items.py` | Custom AP IDs (`Wanderer Main`..`ChainMaster Main`) |
| `3201`–`3205` | **Hero Alt Decks** (`Hero.*.alt_tileset`) | Defined in `items.py` | Custom AP IDs (`Wanderer Alt`..`ChainMaster Alt`) |
| `3301`–`3305` | **Hero Random Decks** (`Hero.*.random_tileset`) | Defined in `items.py` | Custom AP IDs (`Wanderer Random`..`ChainMaster Random`) |
| `3401`–`3405` | **Hero Abilities** (`HeroAbility`) | Defined in `items.py` | Custom AP IDs (`Swap`..`Swap Toss Special Move`) |
| `4101`–`4136` | **Skills** | Defined in `items.py` | Mirrors `UnlockID.s_*` (36 skills) |
| `5001` | **Progressive Day** | Defined in `items.py` | Custom AP ID (Ascension Days 2–7) |
| `5100`–`5199` | **Fillers** | Defined in `items.py` | Custom AP IDs (Skull, Coins, Consumables) |
| `5200`–`5299` | **Traps** | Defined in `items.py` | Custom AP IDs for traps (Skip a Turn, Take 1 Damage, etc.) |
| `5301`–`5343` | **In-Game Shop Slots** (`ShopSlot`) | Defined in `items.py` | Custom AP IDs for Moonlit Port, Warring, Guarding, Dancer, and Combo shop slots |

---

## Location IDs (`location_name_to_id`)

*(Archipelago keeps location IDs in a separate namespace from item IDs, but non-overlapping ranges keep debugging simple.)*

| Range | Category | Status | Notes |
| --- | --- | --- | --- |
| `1000`–`1400` | **Progression & Achievements** (`ProgressionLocation`, `Achievements`) | Defined in `locations.py` | Mirrors `UnlockID.q_*` |
| `6000`–`6052` | **Meta-Shop Checks** (`CampRoom`) | Defined in `locations.py` | Custom AP IDs for Skull shop slots |
| `6100`–`6115` | **In-Game Shop Slots** (`ShopUpgrades`) | Defined in `locations.py` | Custom AP IDs for Moonlit Port, Warring, Guarding, Dancer, and Combo shop slots |
| `6200`–`6209` | **Hero Tileset Unlocks** (`HeroTilesetLocation`) | Defined in `locations.py` | Custom AP IDs for Alt (3 stamps) and Random (Day 4) tileset unlocks |
| `6210`–`6212` | **Extra Island Clears** (`ProgressionLocation`) | Defined in `locations.py` | Custom AP IDs for `Clear Third/Fourth/Fifth Island` |
| `6213`–`6219` | **Boss Defeats** (`BossLocation`) | Defined in `locations.py` | Custom AP IDs for non-overlapping individual bosses (`Kowa`..`Rei`) |
| `6300`–`6312` | **Island Visits** (`IslandLocation`) | Defined in `locations.py` | Custom AP IDs for `Visit <Island>` (`region_sanity == islands`, 13 total) |
| `6313`–`6397` | **Per-Day Island Visits** (`ISLAND_DAY_LOCATIONS`) | Defined in `locations.py` | Custom AP IDs for `Visit <Island> on Day <N>` (`region_sanity == islands_per_day`, 85 total) |
| `6400`–`6449` | **Hero Stamps** (`STAMP_LOCATIONS`) | Defined in `locations.py` | Custom AP IDs for Red (`6400`–`6424`) and Black (`6425`–`6449`) hero stamps (`stamps_as_checks`) |
| `6500`–`6539` | **Hero Clears** (`HERO_CLEAR_LOCATIONS`, `HERO_DAY_CLEAR_LOCATIONS`) | Defined in `locations.py` | Custom AP IDs for per-hero (`6500`–`6504`) and per-hero-per-day (`6505`–`6539`) wins (`hero_clears_sanity`) |
| `6600`–`6620` | **Enemy Bestiary** (`EnemyLocation`) | Defined in `locations.py` | Custom AP IDs for first kill of 21 non-boss enemies (`enemy_sanity`) |
| `6700`–`6715` | **Consumables** (`ConsumableLocation`) | Defined in `locations.py` | Custom AP IDs for first-time consumable pickups (`6700`–`6707`) and uses (`6708`–`6715`) |
| `6800`–`6803` | **Run Milestones** (`RunMilestoneLocation`) | Defined in `locations.py` | Custom AP IDs for first-time run milestones (`First Tile Upgrade`..`First Hero Ability Use`) |
| `7000`–`7024` | **Wave Rooms** (`WAVE_LOCATIONS`) | Defined in `locations.py` | Custom AP IDs for `Clear <Island> Wave <N>` (`wave_sanity == waves`, 25 total) |
| `7025`–`7199` | **Per-Day Wave Rooms** (`WAVE_DAY_LOCATIONS`) | Defined in `locations.py` | Custom AP IDs for `Clear <Island> Wave <N> on Day <D>` (`wave_sanity == waves_per_day`, 175 total) |
