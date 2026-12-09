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
| `5100`–`5199` | **Fillers** | Defined in `items.py` | Custom AP IDs (1 Skull, 2 Skulls, 10 Skulls) |
| `5200`–`5299` | **Traps** | Planned | Custom AP IDs for traps |
| `5301`–`5343` | **In-Game Shop Slots** (`ShopSlot`) | Defined in `items.py` | Custom AP IDs for Moonlit Port, Warring, Guarding, Dancer, and Combo shop slots |

---

## Location IDs (`location_name_to_id`)

*(Archipelago keeps location IDs in a separate namespace from item IDs, but non-overlapping ranges keep debugging simple.)*

| Range | Category | Status | Notes |
| --- | --- | --- | --- |
| `1000`–`1400` | **Quests / Milestones / Shogun Days** | Planned | Mirrors `UnlockID.q_*` |
| `6000`–`6099` | **Meta-Shop Checks** (`CampRoom`) | Planned | Custom AP IDs for Skull shop slots |
| `6100`–`6199` | **Bosses / Islands / Hero Clears** | Planned | Custom AP IDs for `BossRoom.BossDied`, `IslandCleared`, per-hero clears |
