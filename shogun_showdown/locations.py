from __future__ import annotations

from collections.abc import Iterable, Iterator
from dataclasses import dataclass, field
from enum import Enum
from typing import TYPE_CHECKING

from BaseClasses import Location, LocationProgressType, Region

from .data import BaseData, UnlockData
from .options import GoalType, HeroClearsSanity, RegionSanity, StampsAsChecks, WaveSanity
from .regions import DAYS, Island, Regions, ShopRegion, day_island_name

if TYPE_CHECKING:
    from .world import ShogunShowdownWorld


class ShogunShowdownLocation(Location):
    game = "Shogun Showdown"


@dataclass(frozen=True)
class LocationData(BaseData):
    """Base metadata for an Archipelago location."""

    count: int = field(default=1, kw_only=True)
    start_index: int = field(default=1, kw_only=True)


@dataclass(frozen=True)
class UnlockLocationData(UnlockData, LocationData):
    """Metadata for an Archipelago unlock location."""


def iter_location_entries(loc: LocationData) -> Iterator[tuple[str, int]]:
    """Yield `(name, id)` pairs for a location, expanding `count > 1` into numbered slots."""
    if loc.count == 1:
        yield loc.name, loc.id
        return
    for offset in range(loc.count):
        yield f"{loc.name} {loc.start_index + offset}", loc.id + offset


def iter_unlock_location_entries(loc: UnlockLocationData) -> Iterator[tuple[str, int, str]]:
    """Yield `(name, id, unlock_id)` tuples for an unlock location, formatting `{}` with the slot index."""
    if loc.count == 1:
        yield loc.name, loc.id, loc.unlock_id
        return
    for offset in range(loc.count):
        index = loc.start_index + offset
        yield f"{loc.name} {index}", loc.id + offset, loc.unlock_id.format(index)


class ProgressionLocation(Enum):
    """Progression milestone locations (always active)."""

    FIRST_ISLAND_CLEARED = UnlockLocationData("Clear First Island", 1000, "q_first_island_cleared")
    DAIMYO_DEFEATED = UnlockLocationData("Defeat Daimyo", 1001, "q_daimyo_{}_defeated", count=3)
    SECOND_ISLAND_CLEARED = UnlockLocationData("Clear Second Island", 1004, "q_second_island_cleared")
    THIRD_ISLAND_CLEARED = LocationData("Clear Third Island", 6210)
    FOURTH_ISLAND_CLEARED = LocationData("Clear Fourth Island", 6211)
    FIFTH_ISLAND_CLEARED = LocationData("Clear Fifth Island", 6212)
    SHOGUN_DEFEATED = UnlockLocationData("Defeat Shogun", 1010, "q_shogun_defeated")
    SHOGUN_DAY_DEFEATED = UnlockLocationData(
        "Defeat Shogun Day", 1302, "q_shogun_day_{}_defeated", count=6, start_index=2
    )
    UNLOCK_EVERYTHING = UnlockLocationData("Unlock Everything", 1400, "q_unlock_everything")


class Achievements(Enum):
    """Optional feat and mastery achievement locations (enabled with include_achievements)."""

    # Quests / Feats
    TRIPLE_COMBO = UnlockLocationData("Triple Combo", 1101, "q_triple_combo")
    QUADRUPLE_COMBO = UnlockLocationData("Quadruple Combo", 1102, "q_quadruple_combo")
    QUINTUPLE_COMBO = UnlockLocationData("Quintuple Combo", 1103, "q_quintuple_combo")
    PUPPET_MASTER = UnlockLocationData("Puppet Master", 1114, "q_puppet_master")
    STINGY = UnlockLocationData("Stingy", 1015, "q_stingy")
    MAX_OUT_TILE = UnlockLocationData("Max Out Tile", 1016, "q_max_out_tile")
    BLITZ_DECK = UnlockLocationData("Blitz Deck", 1017, "q_blitz_deck")
    JUGGERNAUT_DECK = UnlockLocationData("Juggernaut Deck", 1018, "q_juggernaut_deck")
    SNIPER = UnlockLocationData("Sniper", 1019, "q_sniper")
    TRUSTY_WEAPONS = UnlockLocationData("Trusted Weapons", 1020, "q_trusty_weapons")
    COLOSSAL_ATTACK = UnlockLocationData("Colossal Attack", 1021, "q_colossal_attack")
    HONORABLE_DEATH = UnlockLocationData("Honorable Death", 1022, "q_honorable_death")
    FRUGAL_FIGHTER = UnlockLocationData("Frugal Fighter", 1023, "q_frugal_fighter")
    ONE_WAY_WARRIOR = UnlockLocationData("One-Way Warrior", 1024, "q_one_way_warrior")
    SHORT_PLAY = UnlockLocationData("Short Play", 1025, "q_short_play")
    NO_SKILLS = UnlockLocationData("No Skills", 1026, "q_no_skills")

    # Quests / Stamps & Mastery
    SWIFT_KILLER_HERO_STAMP = UnlockLocationData("Swift Killer Hero Stamp", 1201, "q_swift_killer_hero_stamp")
    STRATEGIST_HERO_STAMP = UnlockLocationData("Strategist Hero Stamp", 1202, "q_strategist_hero_stamp")
    COMBO_HERO_STAMP = UnlockLocationData("Combo Hero Stamp", 1203, "q_combo_hero_stamp")
    OBLITERATION_HERO_STAMP = UnlockLocationData("Obliteration Hero Stamp", 1204, "q_obliteration_hero_stamp")
    ALL_STAMPS_FOR_HERO = UnlockLocationData("All Stamps for Hero", 1205, "q_all_stamps_for_hero")
    WIN_WITH_ALL_HEROES = UnlockLocationData("Win with All Heroes", 1206, "q_win_with_all_heroes")
    TRUE_MASTERY = UnlockLocationData("True Mastery", 1207, "q_true_mastery")


class MetaShopLocation(Enum):
    """All camp meta-shop unlock locations (non-default tiles and skills)."""

    # Tiles (34)
    BO = UnlockLocationData("Meta Shop: Bo", 6000, "t_bo")
    LIGHTNING = UnlockLocationData("Meta Shop: Lightning", 6001, "t_lightning")
    CURSE = UnlockLocationData("Meta Shop: Curse", 6002, "t_curse")
    DRAGON_PUNCH = UnlockLocationData("Meta Shop: Dragon Punch", 6003, "t_dragon_punch")
    GRAPPLING_HOOK = UnlockLocationData("Meta Shop: Grappling Hook", 6004, "t_grapplingHook")
    TRAP = UnlockLocationData("Meta Shop: Trap", 6005, "t_trap")
    SMOKE_BOMB = UnlockLocationData("Meta Shop: Smoke Bomb", 6006, "t_smokeBomb")
    TURN_AROUND = UnlockLocationData("Meta Shop: Turn Around", 6007, "t_turnAround")
    EARTH_IMPALE = UnlockLocationData("Meta Shop: Earth Impale", 6008, "t_earthImaple")
    MIRROR = UnlockLocationData("Meta Shop: Mirror", 6009, "t_mirror")
    BACK_STRIKE = UnlockLocationData("Meta Shop: Back Strike", 6010, "t_backStrike")
    SHADOW_KAMA = UnlockLocationData("Meta Shop: Shadow Kama", 6011, "t_shadowKama")
    TETSUBO = UnlockLocationData("Meta Shop: Tetsubo", 6012, "t_tetsubo")
    KUNAI = UnlockLocationData("Meta Shop: Kunai", 6013, "t_kunai")
    BLADE_OF_PATIENCE = UnlockLocationData("Meta Shop: Blade of Patience", 6014, "t_bladeOfPatience")
    DASH = UnlockLocationData("Meta Shop: Dash", 6015, "t_dash")
    CROSSBOW = UnlockLocationData("Meta Shop: Crossbow", 6016, "t_crossbow")
    SWAP_TOSS = UnlockLocationData("Meta Shop: Swap Toss", 6017, "t_swapToss")
    ORIGIN_OF_SYMMETRY = UnlockLocationData("Meta Shop: Origin of Symmetry", 6018, "t_originOfSymmetry")
    TANEGASHIMA = UnlockLocationData("Meta Shop: Tanegashima", 6019, "t_tanegashima")
    SCAR_STRIKE = UnlockLocationData("Meta Shop: Scar Strike", 6020, "t_scarStrike")
    SIGNATURE_MOVE = UnlockLocationData("Meta Shop: Signature Move", 6021, "t_signatureMove")
    METEOR_HAMMER = UnlockLocationData("Meta Shop: Meteor Hammer", 6022, "t_meteorHammer")
    KI_PUSH = UnlockLocationData("Meta Shop: Ki Push", 6023, "t_kiPush")
    TWIN_TESSEN = UnlockLocationData("Meta Shop: Twin Tessen", 6024, "t_twinTessen")
    BACK_SHADOW_DASH = UnlockLocationData("Meta Shop: Back Shadow Dash", 6025, "t_backShadowDash")
    SAI = UnlockLocationData("Meta Shop: Sai", 6026, "t_sai")
    BLAZING_SUISEI = UnlockLocationData("Meta Shop: Blazing Suisei", 6027, "t_blazingSuisei")
    MON = UnlockLocationData("Meta Shop: Mon", 6028, "t_mon")
    HOOKBLADE = UnlockLocationData("Meta Shop: Hookblade", 6029, "t_hookblade")
    NAGIBOKU = UnlockLocationData("Meta Shop: Nagiboku", 6030, "t_nagiboku")
    CHAKRAM = UnlockLocationData("Meta Shop: Chakram", 6031, "t_chakram")
    BACK_SMOKE_BOMB = UnlockLocationData("Meta Shop: Back Smoke Bomb", 6032, "t_backsmokebomb")
    THORNS = UnlockLocationData("Meta Shop: Thorns", 6033, "t_thorns")

    # Skills (19)
    COMBO_DEAL = UnlockLocationData("Meta Shop: Combo Deal", 6034, "s_combodeal")
    CURSING_MOVE = UnlockLocationData("Meta Shop: Cursing Move", 6035, "s_cursingmove")
    MONOMANCER = UnlockLocationData("Meta Shop: Monomancer", 6036, "s_monomancer")
    KARMA = UnlockLocationData("Meta Shop: Karma", 6037, "s_karma")
    CLOSE_COMBAT = UnlockLocationData("Meta Shop: Close Combat", 6038, "s_closecombat")
    CENTRAL_DOMINION = UnlockLocationData("Meta Shop: Central Dominion", 6039, "s_centraldominion")
    KOBUSHI_COMBO = UnlockLocationData("Meta Shop: Kobushi Combo", 6040, "s_kobushicombo")
    COMBO_BOON = UnlockLocationData("Meta Shop: Combo Boon", 6041, "s_comboboon")
    CHILLING_BLOOD = UnlockLocationData("Meta Shop: Chilling Blood", 6042, "s_chillingblood")
    IRON_SKIN = UnlockLocationData("Meta Shop: Iron Skin", 6043, "s_ironskin")
    CHIKARA_CRUSH = UnlockLocationData("Meta Shop: Chikara Crush", 6044, "s_chikaracrush")
    MAMUSHI_MOVE = UnlockLocationData("Meta Shop: Mamushi Move", 6045, "s_mamushimove")
    TWO_FACED_DANCER = UnlockLocationData("Meta Shop: Two-Faced Dancer", 6046, "s_twofaceddancer")
    CHILLING_COMBO = UnlockLocationData("Meta Shop: Chilling Combo", 6047, "s_chillingcombo")
    ODD_CURSE = UnlockLocationData("Meta Shop: Odd Curse", 6048, "s_oddcurse")
    OVERFLOW_GUARD = UnlockLocationData("Meta Shop: Overflow Guard", 6049, "s_overflowguard")
    ROGUE_RETAIL = UnlockLocationData("Meta Shop: Rogue Retail", 6050, "s_rogueretail")
    FENGHUANG_FEATHER = UnlockLocationData("Meta Shop: Fenghuang Feather", 6051, "s_fenghuangfeather")
    SEIRYU_SCALE = UnlockLocationData("Meta Shop: Seiryu Scale", 6052, "s_seiryuscale")


class ShopUpgrades(Enum):
    """All camp shop upgrade unlock locations."""

    MOONLIT_PORT_SHOP_SKILL_SLOT = LocationData("Moonlit Port Shop Skill Slot", 6100, count=2)
    MOONLIT_PORT_SHOP_CONSUMABLE_SLOT = LocationData("Moonlit Port Shop Consumable Slot", 6102)
    MOONLIT_PORT_SHOP_SERVICE_SLOT = LocationData("Moonlit Port Shop Service Slot", 6103)
    WARRING_SHOP_SKILL_SLOT = LocationData("Warring Shop Skill Slot", 6104)
    WARRING_SHOP_CONSUMABLE_SLOT = LocationData("Warring Shop Consumable Slot", 6105)
    WARRING_SHOP_SERVICE_SLOT = LocationData("Warring Shop Service Slot", 6106)
    GUARDING_SHOP_SKILL_SLOT = LocationData("Guarding Shop Skill Slot", 6107)
    GUARDING_SHOP_CONSUMABLE_SLOT = LocationData("Guarding Shop Consumable Slot", 6108)
    GUARDING_SHOP_SERVICE_SLOT = LocationData("Guarding Shop Service Slot", 6109)
    DANCER_SHOP_SKILL_SLOT = LocationData("Dancer Shop Skill Slot", 6110)
    DANCER_SHOP_CONSUMABLE_SLOT = LocationData("Dancer Shop Consumable Slot", 6111)
    DANCER_SHOP_SERVICE_SLOT = LocationData("Dancer Shop Service Slot", 6112)
    COMBO_SHOP_SKILL_SLOT = LocationData("Combo Shop Skill Slot", 6113)
    COMBO_SHOP_CONSUMABLE_SLOT = LocationData("Combo Shop Consumable Slot", 6114)
    COMBO_SHOP_SERVICE_SLOT = LocationData("Combo Shop Service Slot", 6115)


class HeroTilesetLocation(Enum):
    """All vanilla hero tileset unlock locations (Alt at 3 stamps, Random at Day 4)."""

    WANDERER_ALT_TILESET = LocationData("Wanderer Alt Tileset Unlock", 6200)
    WANDERER_RANDOM_TILESET = LocationData("Wanderer Random Tileset Unlock", 6201)
    RONIN_ALT_TILESET = LocationData("Ronin Alt Tileset Unlock", 6202)
    RONIN_RANDOM_TILESET = LocationData("Ronin Random Tileset Unlock", 6203)
    SHADOW_ALT_TILESET = LocationData("Shadow Alt Tileset Unlock", 6204)
    SHADOW_RANDOM_TILESET = LocationData("Shadow Random Tileset Unlock", 6205)
    JUJITSUKA_ALT_TILESET = LocationData("Jujitsuka Alt Tileset Unlock", 6206)
    JUJITSUKA_RANDOM_TILESET = LocationData("Jujitsuka Random Tileset Unlock", 6207)
    CHAIN_MASTER_ALT_TILESET = LocationData("ChainMaster Alt Tileset Unlock", 6208)
    CHAIN_MASTER_RANDOM_TILESET = LocationData("ChainMaster Random Tileset Unlock", 6209)


class BossLocation(Enum):
    """Individual boss defeat locations (excluding bosses already covered 1:1 by ProgressionLocation)."""

    KOWA = LocationData("Defeat Kowa", 6213)
    BARU = LocationData("Defeat Baru", 6214)
    IWAO = LocationData("Defeat Iwao", 6215)
    THE_TWINS = LocationData("Defeat The Twins", 6216)
    FUMIKO = LocationData("Defeat Fumiko", 6217)
    SATO = LocationData("Defeat Sato", 6218)
    REI = LocationData("Defeat Rei", 6219)


class IslandLocation(Enum):
    """Per-island visit locations (enabled when region_sanity == islands)."""

    BAMBOO_GROVE = LocationData("Visit Bamboo Grove", 6300)
    WHISPERING_CAVES = LocationData("Visit Whispering Caves", 6301)
    HIBIKU_WASTELANDS = LocationData("Visit Hibiku Wastelands", 6302)
    MOONLIT_PORT = LocationData("Visit Moonlit Port", 6303)
    SPIRIT_GATEWAY = LocationData("Visit Spirit Gateway", 6304)
    FORSAKEN_GROUNDS = LocationData("Visit Forsaken Grounds", 6305)
    HOT_SPRINGS = LocationData("Visit Hot Springs", 6306)
    THEATRE_OF_ILLUSIONS = LocationData("Visit Theatre of Illusions", 6307)
    HIDEYOSHI_KEEP = LocationData("Visit Hideyoshi's Keep", 6308)
    NOBUNAGA_FORTRESS = LocationData("Visit Nobunaga's Fortress", 6309)
    IEYASU_GARDEN = LocationData("Visit Ieyasu's Garden", 6310)
    SHOGUN_CASTLE = LocationData("Visit The Shogun's Castle", 6311)
    CRIMSON_SHRINE = LocationData("Visit Crimson Shrine", 6312)


def _build_island_day_locations() -> dict[tuple[Regions, Island], LocationData]:
    """Build per-day island visit locations (enabled when region_sanity == islands_per_day)."""
    locations: dict[tuple[Regions, Island], LocationData] = {}
    next_id = 6313
    for day in DAYS:
        for island in Island:
            if island == Island.CRIMSON_SHRINE and day != Regions.DAY7:
                continue
            locations[(day, island)] = LocationData(f"Visit {island.value} on {day.value}", next_id)
            next_id += 1
    return locations


ISLAND_DAY_LOCATIONS: dict[tuple[Regions, Island], LocationData] = _build_island_day_locations()

HERO_NAMES: tuple[str, ...] = ("Wanderer", "Ronin", "Shadow", "Jujitsuka", "ChainMaster")
STAMP_NAMES: tuple[str, ...] = (
    "Shogun Slayer",
    "Total Obliteration",
    "Swift Killer",
    "Combo Master",
    "Strategist",
)
STAMP_RANKS: tuple[str, ...] = ("Red", "Black")


def _build_stamp_locations() -> dict[tuple[str, str, str], LocationData]:
    """Build per-hero stamp locations (Red = 6400..6424, Black = 6425..6449)."""
    locations: dict[tuple[str, str, str], LocationData] = {}
    next_id = 6400
    for rank in STAMP_RANKS:
        for hero in HERO_NAMES:
            for stamp in STAMP_NAMES:
                locations[(rank, hero, stamp)] = LocationData(f"{hero} - {stamp} ({rank} Stamp)", next_id)
                next_id += 1
    return locations


STAMP_LOCATIONS: dict[tuple[str, str, str], LocationData] = _build_stamp_locations()


def _build_hero_clear_locations() -> dict[str, LocationData]:
    """Build per-hero win locations (`hero_clears_sanity == per_hero`, 6500..6504)."""
    return {hero: LocationData(f"Win with {hero}", 6500 + idx) for idx, hero in enumerate(HERO_NAMES)}


def _build_hero_day_clear_locations() -> dict[tuple[str, Regions], LocationData]:
    """Build per-hero per-day win locations (`hero_clears_sanity == per_hero_per_day`, 6505..6539)."""
    locations: dict[tuple[str, Regions], LocationData] = {}
    next_id = 6505
    for hero in HERO_NAMES:
        for day in DAYS:
            locations[(hero, day)] = LocationData(f"Win with {hero} on {day.value}", next_id)
            next_id += 1
    return locations


HERO_CLEAR_LOCATIONS: dict[str, LocationData] = _build_hero_clear_locations()
HERO_DAY_CLEAR_LOCATIONS: dict[tuple[str, Regions], LocationData] = _build_hero_day_clear_locations()


class EnemyLocation(Enum):
    """First-kill locations for all 21 non-boss enemy types (`enemy_sanity`)."""

    ARCHER = LocationData("Defeat Archer", 6600)
    CHARGER = LocationData("Defeat Charger", 6601)
    GRAPPLER = LocationData("Defeat Grappler", 6602)
    SHINOBI = LocationData("Defeat Shinobi", 6603)
    GUARDIAN = LocationData("Defeat Guardian", 6604)
    SHADOW_DASHER = LocationData("Defeat Shadow Dasher", 6605)
    YARI_MASTER = LocationData("Defeat Yari Master", 6606)
    SUMMONER = LocationData("Defeat Summoner", 6607)
    TWIN_TACHI = LocationData("Defeat Twin Tachi", 6608)
    ASHIGARU = LocationData("Defeat Ashigaru", 6609)
    SHOGUN_SUMMONER = LocationData("Defeat Shogun Summoner", 6610)
    SHIELDER = LocationData("Defeat Shielder", 6611)
    SNIPER = LocationData("Defeat Sniper", 6612)
    BARRICADE = LocationData("Defeat Barricade", 6613)
    STRIDER = LocationData("Defeat Strider", 6614)
    BLIGHT_CHARGER = LocationData("Defeat Blight Charger", 6615)
    WARDEN = LocationData("Defeat Warden", 6616)
    KABUKAI = LocationData("Defeat Kabukai", 6617)
    THORNS = LocationData("Defeat Thorns", 6618)
    SWAPPER = LocationData("Defeat Swapper", 6619)
    CORRUPTED_PROGENY = LocationData("Defeat Corrupted Progeny", 6620)


class ConsumableLocation(Enum):
    """Always-active first-time consumable pickup and use locations."""

    PICKUP_EDAMAME = LocationData("Pick Up Edamame", 6700)
    PICKUP_COOL_UP = LocationData("Pick Up Cool Up", 6701)
    PICKUP_SHIELD = LocationData("Pick Up Shield", 6702)
    PICKUP_D6 = LocationData("Pick Up D6", 6703)
    PICKUP_MASS_CURSE = LocationData("Pick Up Mass Curse", 6704)
    PICKUP_MASS_ICE = LocationData("Pick Up Mass Ice", 6705)
    PICKUP_MASS_POISON = LocationData("Pick Up Mass Poison", 6706)
    PICKUP_RAIN_OF_MIRRORS = LocationData("Pick Up Rain of Mirrors", 6707)
    USE_EDAMAME = LocationData("Use Edamame", 6708)
    USE_COOL_UP = LocationData("Use Cool Up", 6709)
    USE_SHIELD = LocationData("Use Shield", 6710)
    USE_D6 = LocationData("Use D6", 6711)
    USE_MASS_CURSE = LocationData("Use Mass Curse", 6712)
    USE_MASS_ICE = LocationData("Use Mass Ice", 6713)
    USE_MASS_POISON = LocationData("Use Mass Poison", 6714)
    USE_RAIN_OF_MIRRORS = LocationData("Use Rain of Mirrors", 6715)


class RunMilestoneLocation(Enum):
    """Always-active first-time run and camp milestone locations."""

    FIRST_TILE_UPGRADE = LocationData("First Tile Upgrade", 6800)
    FIRST_SHOP_PURCHASE = LocationData("First Shop Purchase", 6801)
    FIRST_WARRIOR_GAMBLE = LocationData("First Warrior Gamble", 6802)
    FIRST_HERO_ABILITY_USE = LocationData("First Hero Ability Use", 6803)


ISLAND_WAVE_COUNTS: dict[Island, int] = {
    Island.BAMBOO_GROVE: 2,
    Island.WHISPERING_CAVES: 2,
    Island.HIBIKU_WASTELANDS: 2,
    Island.MOONLIT_PORT: 3,
    Island.SPIRIT_GATEWAY: 3,
    Island.FORSAKEN_GROUNDS: 3,
    Island.HOT_SPRINGS: 3,
    Island.THEATRE_OF_ILLUSIONS: 3,
    Island.HIDEYOSHI_KEEP: 1,
    Island.NOBUNAGA_FORTRESS: 1,
    Island.IEYASU_GARDEN: 1,
    Island.SHOGUN_CASTLE: 1,
}


def _build_wave_locations() -> dict[tuple[Island, int], LocationData]:
    """Build per-wave-room locations (`wave_sanity == waves`, 7000..7024)."""
    locations: dict[tuple[Island, int], LocationData] = {}
    next_id = 7000
    for island, wave_count in ISLAND_WAVE_COUNTS.items():
        for wave in range(1, wave_count + 1):
            locations[(island, wave)] = LocationData(f"Clear {island.value} Wave {wave}", next_id)
            next_id += 1
    return locations


def _build_wave_day_locations() -> dict[tuple[Regions, Island, int], LocationData]:
    """Build per-day wave-room locations (`wave_sanity == waves_per_day`, 7025..7199)."""
    locations: dict[tuple[Regions, Island, int], LocationData] = {}
    next_id = 7025
    for day in DAYS:
        for island, wave_count in ISLAND_WAVE_COUNTS.items():
            for wave in range(1, wave_count + 1):
                locations[(day, island, wave)] = LocationData(
                    f"Clear {island.value} Wave {wave} on {day.value}", next_id
                )
                next_id += 1
    return locations


WAVE_LOCATIONS: dict[tuple[Island, int], LocationData] = _build_wave_locations()
WAVE_DAY_LOCATIONS: dict[tuple[Regions, Island, int], LocationData] = _build_wave_day_locations()


LOCATION_NAME_TO_ID: dict[str, int] = {
    name: loc_id
    for group in (
        ProgressionLocation,
        Achievements,
        MetaShopLocation,
        ShopUpgrades,
        HeroTilesetLocation,
        BossLocation,
        IslandLocation,
        EnemyLocation,
        ConsumableLocation,
        RunMilestoneLocation,
    )
    for loc in group
    for name, loc_id in iter_location_entries(loc.value)
}
LOCATION_NAME_TO_ID.update(
    {
        name: loc_id
        for collection in (
            ISLAND_DAY_LOCATIONS.values(),
            STAMP_LOCATIONS.values(),
            HERO_CLEAR_LOCATIONS.values(),
            HERO_DAY_CLEAR_LOCATIONS.values(),
            WAVE_LOCATIONS.values(),
            WAVE_DAY_LOCATIONS.values(),
        )
        for loc in collection
        for name, loc_id in iter_location_entries(loc)
    }
)


def _enum_location_names(enum_cls: type[Enum]) -> set[str]:
    return {name for loc in enum_cls for name, _ in iter_location_entries(loc.value)}


def _collection_location_names(*collections: Iterable[LocationData]) -> set[str]:
    return {name for collection in collections for loc in collection for name, _ in iter_location_entries(loc)}


LOCATION_NAME_GROUPS: dict[str, set[str]] = {
    "Progression": _enum_location_names(ProgressionLocation),
    "Achievements": _enum_location_names(Achievements),
    "Meta Shop": _enum_location_names(MetaShopLocation),
    "Meta Shop Tiles": {loc.value.name for loc in MetaShopLocation if loc.value.id < 6034},
    "Meta Shop Skills": {loc.value.name for loc in MetaShopLocation if loc.value.id >= 6034},
    "Shop Upgrades": _enum_location_names(ShopUpgrades),
    "Hero Tilesets": _enum_location_names(HeroTilesetLocation),
    "Bosses": _enum_location_names(BossLocation),
    "Islands": _enum_location_names(IslandLocation) | _collection_location_names(ISLAND_DAY_LOCATIONS.values()),
    "Waves": _collection_location_names(WAVE_LOCATIONS.values(), WAVE_DAY_LOCATIONS.values()),
    "Stamps": _collection_location_names(STAMP_LOCATIONS.values()),
    "Red Stamps": {loc.name for (rank, _, _), loc in STAMP_LOCATIONS.items() if rank == "Red"},
    "Black Stamps": {loc.name for (rank, _, _), loc in STAMP_LOCATIONS.items() if rank == "Black"},
    "Hero Clears": _collection_location_names(HERO_CLEAR_LOCATIONS.values(), HERO_DAY_CLEAR_LOCATIONS.values()),
    "Enemies": _enum_location_names(EnemyLocation),
    "Consumables": _enum_location_names(ConsumableLocation),
    "Run Milestones": _enum_location_names(RunMilestoneLocation),
}


_ALWAYS_ON_ACHIEVEMENTS: frozenset[Achievements] = frozenset(
    {
        Achievements.TRIPLE_COMBO,
        Achievements.QUADRUPLE_COMBO,
        Achievements.PUPPET_MASTER,
        Achievements.STINGY,
        Achievements.MAX_OUT_TILE,
        Achievements.SNIPER,
        Achievements.COLOSSAL_ATTACK,
        Achievements.HONORABLE_DEATH,
        Achievements.SWIFT_KILLER_HERO_STAMP,
        Achievements.STRATEGIST_HERO_STAMP,
        Achievements.COMBO_HERO_STAMP,
        Achievements.OBLITERATION_HERO_STAMP,
    }
)

_DEFAULT_PRIORITY_LOCATIONS: frozenset[str] = frozenset(
    {
        "Meta Shop: Bo",
        "Meta Shop: Lightning",
        "Meta Shop: Curse",
        "Clear First Island",
        "Clear Second Island",
        "Clear Third Island",
        "Clear Fourth Island",
        "Clear Fifth Island",
        "Defeat Daimyo 1",
        "Defeat Daimyo 2",
        "Defeat Daimyo 3",
        "Defeat Shogun",
        "Defeat Shogun Day 2",
        "Defeat Kowa",
        "Defeat Baru",
        "Defeat Iwao",
        "Defeat The Twins",
        "Defeat Fumiko",
    }
)

_DEFAULT_EXCLUDED_LOCATIONS: frozenset[str] = frozenset(
    {
        "Unlock Everything",
        "Defeat Shogun Day 6",
        *(f"{hero} - Total Obliteration (Black Stamp)" for hero in HERO_NAMES),
        "Defeat Corrupted Progeny",
        "Defeat Kabukai",
        "Defeat Warden",
        "Defeat Sato",
        "Defeat Rei",
        Achievements.ALL_STAMPS_FOR_HERO.value.name,
        Achievements.WIN_WITH_ALL_HEROES.value.name,
        Achievements.TRUE_MASTERY.value.name,
    }
)

_RANDOM_TILESET_LOCATIONS: frozenset[str] = frozenset(
    loc.value.name for loc in HeroTilesetLocation if "RANDOM" in loc.name
)


def _add_location(world: ShogunShowdownWorld, region: Region, name: str, loc_id: int) -> None:
    """Create a location, apply default progress classification, and attach it to its parent region."""
    location = ShogunShowdownLocation(world.player, name, loc_id, region)
    if name in _DEFAULT_EXCLUDED_LOCATIONS or (
        not world.options.progressive_days.value and name in _RANDOM_TILESET_LOCATIONS
    ):
        location.progress_type = LocationProgressType.EXCLUDED
    elif name in _DEFAULT_PRIORITY_LOCATIONS:
        location.progress_type = LocationProgressType.PRIORITY
    region.locations.append(location)


def _goal_excluded_progression_names(world: ShogunShowdownWorld) -> set[str]:
    """Return progression location names that coincide with the active goal."""
    goal_type = world.options.goal_type.value
    if goal_type == GoalType.option_beat_the_shogun:
        day = world.options.goal_day.value
        return {"Defeat Shogun"} if day == 1 else {f"Defeat Shogun Day {day}"}
    if goal_type == GoalType.option_beat_corrupted_soul:
        return {"Defeat Shogun Day 7"}
    return set()


_PROGRESSION_REGION_MAP: dict[str, str] = {
    "Clear First Island": day_island_name(Regions.DAY1, Island.BAMBOO_GROVE),
    "Defeat Daimyo 1": day_island_name(Regions.DAY1, Island.HIDEYOSHI_KEEP),
    "Defeat Daimyo 2": day_island_name(Regions.DAY1, Island.NOBUNAGA_FORTRESS),
    "Defeat Daimyo 3": day_island_name(Regions.DAY1, Island.IEYASU_GARDEN),
    "Clear Second Island": day_island_name(Regions.DAY1, Island.WHISPERING_CAVES),
    "Clear Third Island": day_island_name(Regions.DAY1, Island.MOONLIT_PORT),
    "Clear Fourth Island": day_island_name(Regions.DAY1, Island.SPIRIT_GATEWAY),
    "Clear Fifth Island": day_island_name(Regions.DAY1, Island.HOT_SPRINGS),
    "Defeat Shogun": day_island_name(Regions.DAY1, Island.SHOGUN_CASTLE),
    "Defeat Shogun Day 2": day_island_name(Regions.DAY2, Island.SHOGUN_CASTLE),
    "Defeat Shogun Day 3": day_island_name(Regions.DAY3, Island.SHOGUN_CASTLE),
    "Defeat Shogun Day 4": day_island_name(Regions.DAY4, Island.SHOGUN_CASTLE),
    "Defeat Shogun Day 5": day_island_name(Regions.DAY5, Island.SHOGUN_CASTLE),
    "Defeat Shogun Day 6": day_island_name(Regions.DAY6, Island.SHOGUN_CASTLE),
    "Defeat Shogun Day 7": day_island_name(Regions.DAY7, Island.CRIMSON_SHRINE),
    "Unlock Everything": day_island_name(Regions.DAY7, Island.CRIMSON_SHRINE),
}

_BOSS_REGION_MAP: dict[BossLocation, str] = {
    BossLocation.KOWA: day_island_name(Regions.DAY1, Island.WHISPERING_CAVES),
    BossLocation.BARU: day_island_name(Regions.DAY1, Island.HIBIKU_WASTELANDS),
    BossLocation.IWAO: day_island_name(Regions.DAY1, Island.SPIRIT_GATEWAY),
    BossLocation.THE_TWINS: day_island_name(Regions.DAY1, Island.HOT_SPRINGS),
    BossLocation.FUMIKO: day_island_name(Regions.DAY1, Island.HOT_SPRINGS),
    BossLocation.SATO: day_island_name(Regions.DAY1, Island.THEATRE_OF_ILLUSIONS),
    BossLocation.REI: day_island_name(Regions.DAY1, Island.FORSAKEN_GROUNDS),
}

_ENEMY_REGION_MAP: dict[EnemyLocation, str] = {
    EnemyLocation.ASHIGARU: day_island_name(Regions.DAY1, Island.BAMBOO_GROVE),
    EnemyLocation.TWIN_TACHI: day_island_name(Regions.DAY1, Island.BAMBOO_GROVE),
    EnemyLocation.CHARGER: day_island_name(Regions.DAY1, Island.BAMBOO_GROVE),
    EnemyLocation.YARI_MASTER: day_island_name(Regions.DAY1, Island.WHISPERING_CAVES),
    EnemyLocation.SNIPER: day_island_name(Regions.DAY1, Island.HIBIKU_WASTELANDS),
    EnemyLocation.BARRICADE: day_island_name(Regions.DAY1, Island.HIBIKU_WASTELANDS),
    EnemyLocation.GUARDIAN: day_island_name(Regions.DAY1, Island.MOONLIT_PORT),
    EnemyLocation.ARCHER: day_island_name(Regions.DAY1, Island.MOONLIT_PORT),
    EnemyLocation.GRAPPLER: day_island_name(Regions.DAY1, Island.SPIRIT_GATEWAY),
    EnemyLocation.SHINOBI: day_island_name(Regions.DAY1, Island.SPIRIT_GATEWAY),
    EnemyLocation.SUMMONER: day_island_name(Regions.DAY1, Island.SPIRIT_GATEWAY),
    EnemyLocation.SHIELDER: day_island_name(Regions.DAY1, Island.HOT_SPRINGS),
    EnemyLocation.WARDEN: day_island_name(Regions.DAY1, Island.FORSAKEN_GROUNDS),
    EnemyLocation.STRIDER: day_island_name(Regions.DAY1, Island.FORSAKEN_GROUNDS),
    EnemyLocation.BLIGHT_CHARGER: day_island_name(Regions.DAY1, Island.FORSAKEN_GROUNDS),
    EnemyLocation.KABUKAI: day_island_name(Regions.DAY1, Island.THEATRE_OF_ILLUSIONS),
    EnemyLocation.SHADOW_DASHER: day_island_name(Regions.DAY1, Island.HIDEYOSHI_KEEP),
    EnemyLocation.SWAPPER: day_island_name(Regions.DAY1, Island.IEYASU_GARDEN),
    EnemyLocation.SHOGUN_SUMMONER: day_island_name(Regions.DAY1, Island.SHOGUN_CASTLE),
    EnemyLocation.THORNS: day_island_name(Regions.DAY1, Island.BAMBOO_GROVE),
    EnemyLocation.CORRUPTED_PROGENY: day_island_name(Regions.DAY7, Island.BAMBOO_GROVE),
}

_ACHIEVEMENT_MID_RUN: frozenset[Achievements] = frozenset(
    {
        Achievements.QUADRUPLE_COMBO,
        Achievements.QUINTUPLE_COMBO,
        Achievements.STINGY,
        Achievements.MAX_OUT_TILE,
        Achievements.COLOSSAL_ATTACK,
    }
)

_ACHIEVEMENT_SHOGUN_CLEAR: frozenset[Achievements] = frozenset(
    {
        Achievements.BLITZ_DECK,
        Achievements.JUGGERNAUT_DECK,
        Achievements.TRUSTY_WEAPONS,
        Achievements.FRUGAL_FIGHTER,
        Achievements.ONE_WAY_WARRIOR,
        Achievements.SHORT_PLAY,
        Achievements.NO_SKILLS,
        Achievements.SWIFT_KILLER_HERO_STAMP,
        Achievements.STRATEGIST_HERO_STAMP,
        Achievements.COMBO_HERO_STAMP,
        Achievements.OBLITERATION_HERO_STAMP,
        Achievements.ALL_STAMPS_FOR_HERO,
        Achievements.WIN_WITH_ALL_HEROES,
    }
)


def _shop_region_name(loc: ShopUpgrades) -> str:
    if loc.name.startswith("MOONLIT_PORT_"):
        return ShopRegion.MOONLIT_PORT_SHOP.value
    if loc.name.startswith("WARRING_"):
        return ShopRegion.WARRING_SHOP.value
    if loc.name.startswith("GUARDING_"):
        return ShopRegion.GUARDING_SHOP.value
    if loc.name.startswith("DANCER_"):
        return ShopRegion.DANCER_SHOP.value
    return ShopRegion.COMBO_SHOP.value


def create_all_locations(world: ShogunShowdownWorld) -> None:
    """Create all active locations in the world and attach them to their regions."""
    camp = world.get_region(Regions.CAMP.value)
    day1 = world.get_region(Regions.DAY1.value)
    day1_bamboo = world.get_region(day_island_name(Regions.DAY1, Island.BAMBOO_GROVE))
    day1_castle = world.get_region(day_island_name(Regions.DAY1, Island.SHOGUN_CASTLE))
    day4_castle = world.get_region(day_island_name(Regions.DAY4, Island.SHOGUN_CASTLE))
    day7_shrine = world.get_region(day_island_name(Regions.DAY7, Island.CRIMSON_SHRINE))

    excluded_progression = _goal_excluded_progression_names(world)
    for loc in ProgressionLocation:
        for name, loc_id in iter_location_entries(loc.value):
            if name in excluded_progression:
                continue
            _add_location(world, world.get_region(_PROGRESSION_REGION_MAP[name]), name, loc_id)

    for loc in MetaShopLocation:
        _add_location(world, camp, loc.value.name, loc.value.id)

    if world.options.randomize_shop_upgrades.value > 0:
        for loc in ShopUpgrades:
            shop_region = world.get_region(_shop_region_name(loc))
            for name, loc_id in iter_location_entries(loc.value):
                _add_location(world, shop_region, name, loc_id)

    for loc in HeroTilesetLocation:
        region = day4_castle if "RANDOM" in loc.name else day1_castle
        _add_location(world, region, loc.value.name, loc.value.id)

    for loc in BossLocation:
        _add_location(world, world.get_region(_BOSS_REGION_MAP[loc]), loc.value.name, loc.value.id)

    for loc in ConsumableLocation:
        _add_location(world, day1_bamboo, loc.value.name, loc.value.id)

    for loc in RunMilestoneLocation:
        _add_location(world, day1_bamboo, loc.value.name, loc.value.id)

    include_hard_achievements = world.options.include_achievements.value > 0
    day1_moonlit = world.get_region(day_island_name(Regions.DAY1, Island.MOONLIT_PORT))
    for loc in Achievements:
        if not include_hard_achievements and loc not in _ALWAYS_ON_ACHIEVEMENTS:
            continue
        if loc == Achievements.TRUE_MASTERY:
            region = day7_shrine
        elif loc in _ACHIEVEMENT_SHOGUN_CLEAR:
            region = day1_castle
        elif loc in _ACHIEVEMENT_MID_RUN:
            region = day1_moonlit
        else:
            region = day1
        _add_location(world, region, loc.value.name, loc.value.id)

    if world.options.region_sanity.value == RegionSanity.option_islands:
        for loc in IslandLocation:
            island = Island[loc.name]
            region = (
                day7_shrine
                if island == Island.CRIMSON_SHRINE
                else world.get_region(day_island_name(Regions.DAY1, island))
            )
            _add_location(world, region, loc.value.name, loc.value.id)
    elif world.options.region_sanity.value == RegionSanity.option_islands_per_day:
        for (day, island), loc in ISLAND_DAY_LOCATIONS.items():
            _add_location(world, world.get_region(day_island_name(day, island)), loc.name, loc.id)

    if world.options.wave_sanity.value == WaveSanity.option_waves:
        for (island, _wave), loc in WAVE_LOCATIONS.items():
            _add_location(world, world.get_region(day_island_name(Regions.DAY1, island)), loc.name, loc.id)
    elif world.options.wave_sanity.value == WaveSanity.option_waves_per_day:
        for (day, island, _wave), loc in WAVE_DAY_LOCATIONS.items():
            _add_location(world, world.get_region(day_island_name(day, island)), loc.name, loc.id)

    if world.options.stamps_as_checks.value != StampsAsChecks.option_disabled:
        include_black = world.options.stamps_as_checks.value == StampsAsChecks.option_red_and_black
        for (rank, _hero, _stamp), loc in STAMP_LOCATIONS.items():
            if rank == "Black" and not include_black:
                continue
            _add_location(world, day7_shrine if rank == "Black" else day1_castle, loc.name, loc.id)

    if world.options.hero_clears_sanity.value == HeroClearsSanity.option_per_hero:
        for loc in HERO_CLEAR_LOCATIONS.values():
            _add_location(world, day1_castle, loc.name, loc.id)
    elif world.options.hero_clears_sanity.value == HeroClearsSanity.option_per_hero_per_day:
        for (_hero, day), loc in HERO_DAY_CLEAR_LOCATIONS.items():
            target_island = Island.CRIMSON_SHRINE if day == Regions.DAY7 else Island.SHOGUN_CASTLE
            _add_location(world, world.get_region(day_island_name(day, target_island)), loc.name, loc.id)

    if world.options.enemy_sanity.value > 0:
        for loc in EnemyLocation:
            _add_location(world, world.get_region(_ENEMY_REGION_MAP[loc]), loc.value.name, loc.value.id)
