from __future__ import annotations

from dataclasses import dataclass, field
from enum import Enum
from typing import TYPE_CHECKING

from BaseClasses import Item, ItemClassification

from .data import BaseData, UnlockData
from .options import LogicDifficulty

if TYPE_CHECKING:
    from .world import ShogunShowdownWorld


class ShogunShowdownItem(Item):
    game = "Shogun Showdown"


@dataclass(frozen=True)
class ItemData(BaseData):
    """Base metadata for an Archipelago item."""

    count: int = field(default=1, kw_only=True)
    classification: ItemClassification | None = field(default=None, kw_only=True)


@dataclass(frozen=True)
class UnlockItemData(UnlockData, ItemData):
    """Metadata for an Archipelago item backed by a game UnlockID."""


@dataclass(frozen=True)
class WeightedItemData(ItemData):
    """Metadata for a repeatable filler item."""

    weight: int = 1


@dataclass(frozen=True)
class TilesetData(ItemData):
    """Metadata for a hero starting tileset."""

    tiles: tuple[Tile, Tile] | None = None


@dataclass(frozen=True)
class HeroKitData:
    """Archipelago kit unlocks (ability and starting tilesets) for a hero."""

    ability: HeroAbility
    main_tileset: TilesetData
    alt_tileset: TilesetData
    random_tileset: TilesetData


@dataclass(frozen=True)
class HeroInfo:
    """Combined vanilla unlock metadata and Archipelago kit for a hero."""

    unlock: UnlockItemData
    kit: HeroKitData


class Tile(Enum):
    """All unlockable player combat tiles."""

    KATANA = UnlockItemData("Katana", 2001, "t_katana")
    ARROW = UnlockItemData("Arrow", 2002, "t_arrow")
    SPEAR = UnlockItemData("Spear", 2003, "t_spear")
    SWIRL = UnlockItemData("Swirl", 2004, "t_swirl")
    CHARGE = UnlockItemData("Charge", 2005, "t_charge")
    BACK_CHARGE = UnlockItemData("Back Charge", 2006, "t_backCharge")
    SHADOW_DASH = UnlockItemData("Shadow Dash", 2007, "t_shadowDash")
    SHURIKEN = UnlockItemData("Shuriken", 2008, "t_shuriken")
    BO = UnlockItemData("Bo", 2009, "t_bo")
    LIGHTNING = UnlockItemData("Lightning", 2010, "t_lightning")
    CURSE = UnlockItemData("Curse", 2011, "t_curse")
    DRAGON_PUNCH = UnlockItemData("Dragon Punch", 2012, "t_dragon_punch")
    GRAPPLING_HOOK = UnlockItemData("Grappling Hook", 2013, "t_grapplingHook")
    TRAP = UnlockItemData("Trap", 2015, "t_trap")
    SMOKE_BOMB = UnlockItemData("Smoke Bomb", 2016, "t_smokeBomb")
    TURN_AROUND = UnlockItemData("Turn Around", 2017, "t_turnAround")
    EARTH_IMPALE = UnlockItemData("Earth Impale", 2018, "t_earthImaple")
    MIRROR = UnlockItemData("Mirror", 2019, "t_mirror")
    BACK_STRIKE = UnlockItemData("Back Strike", 2020, "t_backStrike")
    SHADOW_KAMA = UnlockItemData("Shadow Kama", 2021, "t_shadowKama")
    TETSUBO = UnlockItemData("Tetsubo", 2022, "t_tetsubo")
    KUNAI = UnlockItemData("Kunai", 2023, "t_kunai")
    BLADE_OF_PATIENCE = UnlockItemData("Blade of Patience", 2024, "t_bladeOfPatience")
    DASH = UnlockItemData("Dash", 2025, "t_dash")
    CROSSBOW = UnlockItemData("Crossbow", 2026, "t_crossbow")
    SWAP_TOSS = UnlockItemData("Swap Toss", 2027, "t_swapToss")
    ORIGIN_OF_SYMMETRY = UnlockItemData("Origin of Symmetry", 2028, "t_originOfSymmetry")
    TANEGASHIMA = UnlockItemData("Tanegashima", 2029, "t_tanegashima")
    SCAR_STRIKE = UnlockItemData("Scar Strike", 2030, "t_scarStrike")
    SIGNATURE_MOVE = UnlockItemData("Signature Move", 2031, "t_signatureMove")
    METEOR_HAMMER = UnlockItemData("Meteor Hammer", 2032, "t_meteorHammer")
    KI_PUSH = UnlockItemData("Ki Push", 2033, "t_kiPush")
    TWIN_TESSEN = UnlockItemData("Twin Tessen", 2034, "t_twinTessen")
    BACK_SHADOW_DASH = UnlockItemData("Back Shadow Dash", 2035, "t_backShadowDash")
    SAI = UnlockItemData("Sai", 2036, "t_sai")
    BLAZING_SUISEI = UnlockItemData("Blazing Suisei", 2037, "t_blazingSuisei")
    MON = UnlockItemData("Mon", 2038, "t_mon")
    HOOKBLADE = UnlockItemData("Hookblade", 2039, "t_hookblade")
    NAGIBOKU = UnlockItemData("Nagiboku", 2040, "t_nagiboku")
    CHAKRAM = UnlockItemData("Chakram", 2041, "t_chakram")
    BACK_SMOKE_BOMB = UnlockItemData("Back Smoke Bomb", 2042, "t_backsmokebomb")
    THORNS = UnlockItemData("Thorns", 2043, "t_thorns")


class HeroAbility(Enum):
    """All unlockable hero abilities."""

    SWAP_SPECIAL_MOVE = ItemData("Swap Special Move", 3401)
    PUSH_SPECIAL_MOVE = ItemData("Push Special Move", 3402)
    PHASE_SPECIAL_MOVE = ItemData("Phase Special Move", 3403)
    THROW_SPECIAL_MOVE = ItemData("Throw Special Move", 3404)
    SWAP_TOSS_SPECIAL_MOVE = ItemData("Swap Toss Special Move", 3405)


class Hero(Enum):
    """Playable heroes with their unlock metadata, ability, and starting tilesets."""

    WANDERER = HeroInfo(
        UnlockItemData("Wanderer", 3001, "h_wanderer"),
        HeroKitData(
            HeroAbility.SWAP_SPECIAL_MOVE,
            TilesetData("Wanderer Main", 3101, (Tile.SWIRL, Tile.ARROW)),
            TilesetData("Wanderer Alt", 3201, (Tile.LIGHTNING, Tile.EARTH_IMPALE)),
            TilesetData("Wanderer Random", 3301),
        ),
    )
    RONIN = HeroInfo(
        UnlockItemData("Ronin", 3002, "h_ronin"),
        HeroKitData(
            HeroAbility.PUSH_SPECIAL_MOVE,
            TilesetData("Ronin Main", 3102, (Tile.SPEAR, Tile.SMOKE_BOMB)),
            TilesetData("Ronin Alt", 3202, (Tile.CROSSBOW, Tile.SWAP_TOSS)),
            TilesetData("Ronin Random", 3302),
        ),
    )
    SHADOW = HeroInfo(
        UnlockItemData("Shadow", 3003, "h_shadow"),
        HeroKitData(
            HeroAbility.PHASE_SPECIAL_MOVE,
            TilesetData("Shadow Main", 3103, (Tile.SWIRL, Tile.GRAPPLING_HOOK)),
            TilesetData("Shadow Alt", 3203, (Tile.SPEAR, Tile.MIRROR)),
            TilesetData("Shadow Random", 3303),
        ),
    )
    JUJITSUKA = HeroInfo(
        UnlockItemData("Jujitsuka", 3004, "h_jujitsuka"),
        HeroKitData(
            HeroAbility.THROW_SPECIAL_MOVE,
            TilesetData("Jujitsuka Main", 3104, (Tile.DRAGON_PUNCH, Tile.SCAR_STRIKE)),
            TilesetData("Jujitsuka Alt", 3204, (Tile.SAI, Tile.KI_PUSH)),
            TilesetData("Jujitsuka Random", 3304),
        ),
    )
    CHAIN_MASTER = HeroInfo(
        UnlockItemData("ChainMaster", 3005, "h_chainmaster"),
        HeroKitData(
            HeroAbility.SWAP_TOSS_SPECIAL_MOVE,
            TilesetData("ChainMaster Main", 3105, (Tile.METEOR_HAMMER, Tile.CHARGE)),
            TilesetData("ChainMaster Alt", 3205, (Tile.TWIN_TESSEN, Tile.HOOKBLADE)),
            TilesetData("ChainMaster Random", 3305),
        ),
    )


class Skill(Enum):
    """All unlockable skills."""

    BACKSTABBER = UnlockItemData("Backstabber", 4101, "s_backstabber")
    DYNAMIC_BOOST = UnlockItemData("Dynamic Boost", 4102, "s_dynamicboost")
    SNIPER = UnlockItemData("Sniper", 4103, "s_sniper")
    MINDFULNESS = UnlockItemData("Mindfulness", 4104, "s_mindfulness")
    COMBO_COIN = UnlockItemData("Combo Coin", 4105, "s_combocoin")
    COMBO_RECHARGE = UnlockItemData("Combo Recharge", 4106, "s_comborecharge")
    TRIPLE_COMBO_HEAL = UnlockItemData("Triple Combo Heal", 4107, "s_triplecomboheal")
    COMBO_CURSE = UnlockItemData("Combo Curse", 4108, "s_combocurse")
    HEALTHY = UnlockItemData("Healthy", 4109, "s_healthy")
    BIG_POCKETS = UnlockItemData("Big Pockets", 4110, "s_bigpockets")
    FORTRESS = UnlockItemData("Fortress", 4111, "s_fortress")
    UNFRIENDLY_FIRE = UnlockItemData("Unfriendly Fire", 4112, "s_unfriendlyfire")
    REACTIVE_SHIELD = UnlockItemData("Reactive Shield", 4113, "s_reactiveshield")
    SHIELD_RETENTION = UnlockItemData("Shield Retention", 4114, "s_shieldretention")
    TWO_WAY_MOVE = UnlockItemData("Two-Way Move", 4115, "s_twowaymove")
    QUICK_RECOVERY = UnlockItemData("Quick Recovery", 4116, "s_quickrecovery")
    DAMAGING_MOVE = UnlockItemData("Damaging Move", 4117, "s_damagingmove")
    COMBO_DEAL = UnlockItemData("Combo Deal", 4118, "s_combodeal")
    CURSING_MOVE = UnlockItemData("Cursing Move", 4119, "s_cursingmove")
    MONOMANCER = UnlockItemData("Monomancer", 4120, "s_monomancer")
    KARMA = UnlockItemData("Karma", 4121, "s_karma")
    CLOSE_COMBAT = UnlockItemData("Close Combat", 4122, "s_closecombat")
    CENTRAL_DOMINION = UnlockItemData("Central Dominion", 4123, "s_centraldominion")
    KOBUSHI_COMBO = UnlockItemData("Kobushi Combo", 4124, "s_kobushicombo")
    COMBO_BOON = UnlockItemData("Combo Boon", 4125, "s_comboboon")
    CHILLING_BLOOD = UnlockItemData("Chilling Blood", 4126, "s_chillingblood")
    IRON_SKIN = UnlockItemData("Iron Skin", 4127, "s_ironskin")
    CHIKARA_CRUSH = UnlockItemData("Chikara Crush", 4128, "s_chikaracrush")
    MAMUSHI_MOVE = UnlockItemData("Mamushi Move", 4129, "s_mamushimove")
    TWO_FACED_DANCER = UnlockItemData("Two-Faced Dancer", 4130, "s_twofaceddancer")
    CHILLING_COMBO = UnlockItemData("Chilling Combo", 4131, "s_chillingcombo")
    ODD_CURSE = UnlockItemData("Odd Curse", 4132, "s_oddcurse")
    OVERFLOW_GUARD = UnlockItemData("Overflow Guard", 4133, "s_overflowguard")
    ROGUE_RETAIL = UnlockItemData("Rogue Retail", 4134, "s_rogueretail")
    FENGHUANG_FEATHER = UnlockItemData("Fenghuang Feather", 4135, "s_fenghuangfeather")
    SEIRYU_SCALE = UnlockItemData("Seiryu Scale", 4136, "s_seiryuscale")


PROGRESSIVE_DAY = ItemData(
    "Progressive Day", 5001, count=6, classification=ItemClassification.progression_deprioritized
)

UNDO_MOVE = ItemData("Undo Move", 5401, count=0, classification=ItemClassification.useful)


class ShopUpgrade(Enum):
    """All shop upgrades."""

    MOONLIT_PORT_SHOP_SKILL_SLOT = ItemData("Moonlit Port Shop Skill Slot", 5301, count=2)
    MOONLIT_PORT_SHOP_CONSUMABLE_SLOT = ItemData("Moonlit Port Shop Consumable Slot", 5303)
    MOONLIT_PORT_SHOP_SERVICE_SLOT = ItemData("Moonlit Port Shop Service Slot", 5304)
    WARRING_SHOP_SKILL_SLOT = ItemData("Warring Shop Skill Slot", 5305)
    WARRING_SHOP_CONSUMABLE_SLOT = ItemData("Warring Shop Consumable Slot", 5306)
    WARRING_SHOP_SERVICE_SLOT = ItemData("Warring Shop Service Slot", 5307)
    GUARDING_SHOP_SKILL_SLOT = ItemData("Guarding Shop Skill Slot", 5308)
    GUARDING_SHOP_CONSUMABLE_SLOT = ItemData("Guarding Shop Consumable Slot", 5309)
    GUARDING_SHOP_SERVICE_SLOT = ItemData("Guarding Shop Service Slot", 5310)
    DANCER_SHOP_SKILL_SLOT = ItemData("Dancer Shop Skill Slot", 5311)
    DANCER_SHOP_CONSUMABLE_SLOT = ItemData("Dancer Shop Consumable Slot", 5312)
    DANCER_SHOP_SERVICE_SLOT = ItemData("Dancer Shop Service Slot", 5313)
    COMBO_SHOP_SKILL_SLOT = ItemData("Combo Shop Skill Slot", 5314)
    COMBO_SHOP_CONSUMABLE_SLOT = ItemData("Combo Shop Consumable Slot", 5315)
    COMBO_SHOP_SERVICE_SLOT = ItemData("Combo Shop Service Slot", 5316)


class FillerItem(Enum):
    """All filler items."""

    SKULL = WeightedItemData("1 Skull", 5100, 5)
    SKULLS = WeightedItemData("2 Skulls", 5101, 3)
    SKULL_BUNDLE = WeightedItemData("10 Skulls", 5102, 1)
    COINS = WeightedItemData("5 Coins", 5103, 10)
    BAG_OF_COINS = WeightedItemData("10 Coins", 5104, 7)
    EDAMAME = WeightedItemData("1 Edamame", 5105, 1)
    COOL_UP = WeightedItemData("1 Cool Up", 5106, 3)
    MASS_ICE = WeightedItemData("1 Mass Ice", 5107, 2)
    SHIELD = WeightedItemData("1 Shield", 5108, 2)
    MASS_CURSE = WeightedItemData("1 Mass Curse", 5109, 2)
    MASS_POISON = WeightedItemData("1 Mass Poison", 5110, 3)
    DICE = WeightedItemData("1 D6", 5111, 1)
    RAIN_OF_MIRRORS = WeightedItemData("1 Rain of Mirrors", 5112, 2)


class TrapItem(Enum):
    """All trap items."""

    SKIP_TURN_TRAP = WeightedItemData("Skip a Turn", 5201)
    DAMAGE_TRAP = WeightedItemData("Take 1 Damage", 5202)
    CURSE_TRAP = WeightedItemData("Get Cursed", 5203)
    LOSE_CONSUMABLE_TRAP = WeightedItemData("Lose a Consumable", 5204)
    SPAWN_CHARGER_TRAP = WeightedItemData("Spawn a Charger", 5205)


ITEMS_BY_NAME: dict[str, ItemData] = {
    **{item.value.name: item.value for item in Tile},
    **{hero.value.kit.ability.value.name: hero.value.kit.ability.value for hero in Hero},
    **{hero.value.kit.main_tileset.name: hero.value.kit.main_tileset for hero in Hero},
    **{hero.value.kit.alt_tileset.name: hero.value.kit.alt_tileset for hero in Hero},
    **{hero.value.kit.random_tileset.name: hero.value.kit.random_tileset for hero in Hero},
    **{item.value.name: item.value for item in ShopUpgrade},
    **{item.value.name: item.value for item in Skill},
    **{item.value.name: item.value for item in FillerItem},
    **{item.value.name: item.value for item in TrapItem},
    PROGRESSIVE_DAY.name: PROGRESSIVE_DAY,
    UNDO_MOVE.name: UNDO_MOVE,
}

ITEM_NAME_TO_ID: dict[str, int] = {name: data.id for name, data in ITEMS_BY_NAME.items()}

HERO_BY_KEY: dict[str, Hero] = {hero.value.unlock.name.lower(): hero for hero in Hero}

HERO_SET_TILES = {
    tile.value.name
    for hero in Hero
    for tile in (hero.value.kit.main_tileset.tiles or ())
    + (hero.value.kit.alt_tileset.tiles or ())
    + (hero.value.kit.random_tileset.tiles or ())
}
HERO_ABILITY_NAMES: frozenset[str] = frozenset(ability.value.name for ability in HeroAbility)
TILE_NAMES: frozenset[str] = frozenset(tile.value.name for tile in Tile)
SKILL_NAMES: frozenset[str] = frozenset(skill.value.name for skill in Skill)
FILLER_ITEM_DATA: frozenset[ItemData] = frozenset(item.value for item in FillerItem)
TRAP_ITEM_DATA: frozenset[ItemData] = frozenset(item.value for item in TrapItem)

ITEM_NAME_GROUPS: dict[str, set[str]] = {
    "Tiles": {tile.value.name for tile in Tile},
    "Skills": {skill.value.name for skill in Skill},
    "Hero Abilities": {ability.value.name for ability in HeroAbility},
    "Tilesets": {
        tileset.name
        for hero in Hero
        for tileset in (
            hero.value.kit.main_tileset,
            hero.value.kit.alt_tileset,
            hero.value.kit.random_tileset,
        )
    },
    "Shop Upgrades": {upgrade.value.name for upgrade in ShopUpgrade},
    "Filler": {item.value.name for item in FillerItem},
    "Traps": {item.value.name for item in TrapItem},
}


def get_random_filler_item_name(world: ShogunShowdownWorld) -> str:
    """Get a random filler item name from the world settings."""
    items = list(FillerItem)
    weights = [item.value.weight for item in items]
    return world.random.choices(items, weights=weights)[0].value.name


def _collect_starting_items(world: ShogunShowdownWorld) -> set[str]:
    """Select and precollect starting hero kits, tiles, and skills."""
    precollected: list[str] = []
    precollected_set: set[str] = set()

    def add_precollected(name: str) -> None:
        if name not in precollected_set:
            precollected_set.add(name)
            precollected.append(name)

    for hero_key, config in world.options.starting_heroes.value.items():
        hero = HERO_BY_KEY[hero_key.lower()]
        if isinstance(config, str):
            tileset_choice = config.lower()
            ability_unlocked = False
        else:
            tileset_choice = str(config.get("tileset", "default")).lower()
            ability_unlocked = bool(config.get("ability", False))

        kit = hero.value.kit
        tileset_data = {
            "default": kit.main_tileset,
            "alternative": kit.alt_tileset,
            "random": kit.random_tileset,
        }[tileset_choice]
        add_precollected(tileset_data.name)

        if ability_unlocked:
            add_precollected(kit.ability.value.name)

    all_tiles = [tile.value.name for tile in Tile]
    tile_count = min(len(all_tiles), world.options.starting_tiles.value)
    for tile_name in world.random.sample(all_tiles, tile_count):
        add_precollected(tile_name)

    all_skills = [skill.value.name for skill in Skill]
    skill_count = min(len(all_skills), world.options.starting_skills.value)
    for skill_name in world.random.sample(all_skills, skill_count):
        add_precollected(skill_name)

    for name in precollected:
        world.multiworld.push_precollected(world.create_item(name))

    return precollected_set


def create_all_items(world: ShogunShowdownWorld) -> None:
    """Create all items in the world."""
    precollected = _collect_starting_items(world)
    itempool: list[Item] = []

    itempool.extend(
        world.create_item(tile.value.name)
        for tile in Tile
        if tile.value.name not in precollected
        for _ in range(tile.value.count)
    )
    if world.options.randomize_shop_upgrades.value > 0:
        itempool.extend(
            world.create_item(shop_upgrade.value.name)
            for shop_upgrade in ShopUpgrade
            for _ in range(shop_upgrade.value.count)
        )
    itempool.extend(
        world.create_item(skill.value.name)
        for skill in Skill
        if skill.value.name not in precollected
        for _ in range(skill.value.count)
    )
    if world.options.progressive_days.value > 0:
        itempool.extend(world.create_item(PROGRESSIVE_DAY.name) for _ in range(PROGRESSIVE_DAY.count))

    undo_item_count = max(
        0,
        world.options.max_undo_charges.value - world.options.starting_undo_charges.value,
    )
    if undo_item_count > 0:
        itempool.extend(world.create_item(UNDO_MOVE.name) for _ in range(undo_item_count))

    itempool.extend(
        world.create_item(name)
        for hero in Hero
        for name in (
            hero.value.kit.ability.value.name,
            hero.value.kit.main_tileset.name,
            hero.value.kit.alt_tileset.name,
            hero.value.kit.random_tileset.name,
        )
        if name not in precollected
    )

    unfilled_locations = len(world.multiworld.get_unfilled_locations(world.player))
    if len(itempool) > unfilled_locations:
        raise ValueError(
            f"Too many items ({len(itempool)}) for available locations ({unfilled_locations}) in player {world.player}."
        )

    if world.options.trap_percentage.value > 0:
        max_traps = unfilled_locations - len(itempool)
        trap_count = min(
            int(unfilled_locations * world.options.trap_percentage.value / 100),
            max_traps,
        )
        trap_items = [trap.value.name for trap in TrapItem]
        weights_by_key = {k.lower(): v for k, v in world.options.trap_weights.value.items()}
        trap_weights = [weights_by_key.get(trap.lower(), 1) for trap in trap_items]
        itempool.extend(
            world.create_item(world.random.choices(trap_items, weights=trap_weights)[0]) for _ in range(trap_count)
        )

    world.multiworld.itempool += itempool

    # Add filler items to the item pool based on the world settings
    for _ in range(unfilled_locations - len(itempool)):
        world.multiworld.itempool.append(world.create_item(get_random_filler_item_name(world)))


def _default_classification(item_data: ItemData) -> ItemClassification:
    if isinstance(item_data, TilesetData):
        return ItemClassification.progression
    if item_data in FILLER_ITEM_DATA:
        return ItemClassification.filler
    if item_data in TRAP_ITEM_DATA:
        return ItemClassification.trap
    return ItemClassification.useful


def create_item_with_correct_classification(world: ShogunShowdownWorld, item_name: str) -> ShogunShowdownItem:
    """Create an item with its explicit override or category default, plus rule/option overrides."""
    item_data = ITEMS_BY_NAME.get(item_name)
    if item_data is None:
        raise ValueError(f"Item name '{item_name}' not found in ITEMS_BY_NAME mapping.")

    classification = (
        item_data.classification if item_data.classification is not None else _default_classification(item_data)
    )
    is_thorns_progression = (
        item_name == Tile.THORNS.value.name and world.options.enemy_sanity.value > 0
    )
    if (
        item_name in HERO_ABILITY_NAMES
        or is_thorns_progression
        or (
            (item_name in TILE_NAMES or item_name in SKILL_NAMES)
            and world.options.logic_difficulty.value != LogicDifficulty.option_extreme
        )
    ):
        classification = (classification & ~ItemClassification.useful) | ItemClassification.progression_deprioritized

    return ShogunShowdownItem(
        name=item_name,
        player=world.player,
        code=world.item_name_to_id[item_name],
        classification=classification,
    )
