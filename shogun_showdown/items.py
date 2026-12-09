from __future__ import annotations

from dataclasses import dataclass, field
from enum import Enum
from typing import TYPE_CHECKING

from BaseClasses import Item, ItemClassification

if TYPE_CHECKING:
    from .world import ShogunShowdownWorld


class ShogunShowdownItem(Item):
    game = "Shogun Showdown"


@dataclass(frozen=True)
class ItemData:
    """Base metadata for an Archipelago item."""

    name: str
    id: int
    count: int = field(default=1, kw_only=True)
    classification: ItemClassification | None = field(default=None, kw_only=True)


@dataclass(frozen=True)
class UnlockData(ItemData):
    """Metadata for an item backed by a game UnlockID."""

    unlock_id: str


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

    unlock: UnlockData
    kit: HeroKitData


class Tile(Enum):
    """All unlockable player combat tiles."""

    KATANA = UnlockData("Katana", 2001, "t_katana")
    ARROW = UnlockData("Arrow", 2002, "t_arrow")
    SPEAR = UnlockData("Spear", 2003, "t_spear")
    SWIRL = UnlockData("Swirl", 2004, "t_swirl")
    CHARGE = UnlockData("Charge", 2005, "t_charge")
    BACK_CHARGE = UnlockData("Back Charge", 2006, "t_backCharge")
    SHADOW_DASH = UnlockData("Shadow Dash", 2007, "t_shadowDash")
    SHURIKEN = UnlockData("Shuriken", 2008, "t_shuriken")
    BO = UnlockData("Bo", 2009, "t_bo")
    LIGHTNING = UnlockData("Lightning", 2010, "t_lightning")
    CURSE = UnlockData("Curse", 2011, "t_curse")
    DRAGON_PUNCH = UnlockData("Dragon Punch", 2012, "t_dragon_punch")
    GRAPPLING_HOOK = UnlockData("Grappling Hook", 2013, "t_grapplingHook")
    TRAP = UnlockData("Trap", 2015, "t_trap")
    SMOKE_BOMB = UnlockData("Smoke Bomb", 2016, "t_smokeBomb")
    TURN_AROUND = UnlockData("Turn Around", 2017, "t_turnAround")
    EARTH_IMPALE = UnlockData("Earth Impale", 2018, "t_earthImaple")
    MIRROR = UnlockData("Mirror", 2019, "t_mirror")
    BACK_STRIKE = UnlockData("Back Strike", 2020, "t_backStrike")
    SHADOW_KAMA = UnlockData("Shadow Kama", 2021, "t_shadowKama")
    TETSUBO = UnlockData("Tetsubo", 2022, "t_tetsubo")
    KUNAI = UnlockData("Kunai", 2023, "t_kunai")
    BLADE_OF_PATIENCE = UnlockData("Blade of Patience", 2024, "t_bladeOfPatience")
    DASH = UnlockData("Dash", 2025, "t_dash")
    CROSSBOW = UnlockData("Crossbow", 2026, "t_crossbow")
    SWAP_TOSS = UnlockData("Swap Toss", 2027, "t_swapToss")
    ORIGIN_OF_SYMMETRY = UnlockData("Origin of Symmetry", 2028, "t_originOfSymmetry")
    TANEGASHIMA = UnlockData("Tanegashima", 2029, "t_tanegashima")
    SCAR_STRIKE = UnlockData("Scar Strike", 2030, "t_scarStrike")
    SIGNATURE_MOVE = UnlockData("Signature Move", 2031, "t_signatureMove")
    METEOR_HAMMER = UnlockData("Meteor Hammer", 2032, "t_meteorHammer")
    KI_PUSH = UnlockData("Ki Push", 2033, "t_kiPush")
    TWIN_TESSEN = UnlockData("Twin Tessen", 2034, "t_twinTessen")
    BACK_SHADOW_DASH = UnlockData("Back Shadow Dash", 2035, "t_backShadowDash")
    SAI = UnlockData("Sai", 2036, "t_sai")
    BLAZING_SUISEI = UnlockData("Blazing Suisei", 2037, "t_blazingSuisei")
    MON = UnlockData("Mon", 2038, "t_mon")
    HOOKBLADE = UnlockData("Hookblade", 2039, "t_hookblade")
    NAGIBOKU = UnlockData("Nagiboku", 2040, "t_nagiboku")
    CHAKRAM = UnlockData("Chakram", 2041, "t_chakram")
    BACK_SMOKE_BOMB = UnlockData("Back Smoke Bomb", 2042, "t_backsmokebomb")
    THORNS = UnlockData("Thorns", 2043, "t_thorns")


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
        UnlockData("Wanderer", 3001, "h_wanderer"),
        HeroKitData(
            HeroAbility.SWAP_SPECIAL_MOVE,
            TilesetData("Wanderer Main", 3101, (Tile.SWIRL, Tile.ARROW)),
            TilesetData("Wanderer Alt", 3201, (Tile.LIGHTNING, Tile.EARTH_IMPALE)),
            TilesetData("Wanderer Random", 3301),
        ),
    )
    RONIN = HeroInfo(
        UnlockData("Ronin", 3002, "h_ronin"),
        HeroKitData(
            HeroAbility.PUSH_SPECIAL_MOVE,
            TilesetData("Ronin Main", 3102, (Tile.SPEAR, Tile.SMOKE_BOMB)),
            TilesetData("Ronin Alt", 3202, (Tile.CROSSBOW, Tile.SWAP_TOSS)),
            TilesetData("Ronin Random", 3302),
        ),
    )
    SHADOW = HeroInfo(
        UnlockData("Shadow", 3003, "h_shadow"),
        HeroKitData(
            HeroAbility.PHASE_SPECIAL_MOVE,
            TilesetData("Shadow Main", 3103, (Tile.SWIRL, Tile.GRAPPLING_HOOK)),
            TilesetData("Shadow Alt", 3203, (Tile.SPEAR, Tile.MIRROR)),
            TilesetData("Shadow Random", 3303),
        ),
    )
    JUJITSUKA = HeroInfo(
        UnlockData("Jujitsuka", 3004, "h_jujitsuka"),
        HeroKitData(
            HeroAbility.THROW_SPECIAL_MOVE,
            TilesetData("Jujitsuka Main", 3104, (Tile.DRAGON_PUNCH, Tile.SCAR_STRIKE)),
            TilesetData("Jujitsuka Alt", 3204, (Tile.SAI, Tile.KI_PUSH)),
            TilesetData("Jujitsuka Random", 3304),
        ),
    )
    CHAIN_MASTER = HeroInfo(
        UnlockData("ChainMaster", 3005, "h_chainmaster"),
        HeroKitData(
            HeroAbility.SWAP_TOSS_SPECIAL_MOVE,
            TilesetData("ChainMaster Main", 3105, (Tile.METEOR_HAMMER, Tile.CHARGE)),
            TilesetData("ChainMaster Alt", 3205, (Tile.TWIN_TESSEN, Tile.HOOKBLADE)),
            TilesetData("ChainMaster Random", 3305),
        ),
    )


class Skill(Enum):
    """All unlockable skills."""

    BACKSTABBER = UnlockData("Backstabber", 4101, "s_backstabber")
    DYNAMIC_BOOST = UnlockData("Dynamic Boost", 4102, "s_dynamicboost")
    SNIPER = UnlockData("Sniper", 4103, "s_sniper")
    MINDFULNESS = UnlockData("Mindfulness", 4104, "s_mindfulness")
    COMBO_COIN = UnlockData("Combo Coin", 4105, "s_combocoin")
    COMBO_RECHARGE = UnlockData("Combo Recharge", 4106, "s_comborecharge")
    TRIPLE_COMBO_HEAL = UnlockData("Triple Combo Heal", 4107, "s_triplecomboheal")
    COMBO_CURSE = UnlockData("Combo Curse", 4108, "s_combocurse")
    HEALTHY = UnlockData("Healthy", 4109, "s_healthy")
    BIG_POCKETS = UnlockData("Big Pockets", 4110, "s_bigpockets")
    FORTRESS = UnlockData("Fortress", 4111, "s_fortress")
    UNFRIENDLY_FIRE = UnlockData("Unfriendly Fire", 4112, "s_unfriendlyfire")
    REACTIVE_SHIELD = UnlockData("Reactive Shield", 4113, "s_reactiveshield")
    SHIELD_RETENTION = UnlockData("Shield Retention", 4114, "s_shieldretention")
    TWO_WAY_MOVE = UnlockData("Two-Way Move", 4115, "s_twowaymove")
    QUICK_RECOVERY = UnlockData("Quick Recovery", 4116, "s_quickrecovery")
    DAMAGING_MOVE = UnlockData("Damaging Move", 4117, "s_damagingmove")
    COMBO_DEAL = UnlockData("Combo Deal", 4118, "s_combodeal")
    CURSING_MOVE = UnlockData("Cursing Move", 4119, "s_cursingmove")
    MONOMANCER = UnlockData("Monomancer", 4120, "s_monomancer")
    KARMA = UnlockData("Karma", 4121, "s_karma")
    CLOSE_COMBAT = UnlockData("Close Combat", 4122, "s_closecombat")
    CENTRAL_DOMINION = UnlockData("Central Dominion", 4123, "s_centraldominion")
    KOBUSHI_COMBO = UnlockData("Kobushi Combo", 4124, "s_kobushicombo")
    COMBO_BOON = UnlockData("Combo Boon", 4125, "s_comboboon")
    CHILLING_BLOOD = UnlockData("Chilling Blood", 4126, "s_chillingblood")
    IRON_SKIN = UnlockData("Iron Skin", 4127, "s_ironskin")
    CHIKARA_CRUSH = UnlockData("Chikara Crush", 4128, "s_chikaracrush")
    MAMUSHI_MOVE = UnlockData("Mamushi Move", 4129, "s_mamushimove")
    TWO_FACED_DANCER = UnlockData("Two-Faced Dancer", 4130, "s_twofaceddancer")
    CHILLING_COMBO = UnlockData("Chilling Combo", 4131, "s_chillingcombo")
    ODD_CURSE = UnlockData("Odd Curse", 4132, "s_oddcurse")
    OVERFLOW_GUARD = UnlockData("Overflow Guard", 4133, "s_overflowguard")
    ROGUE_RETAIL = UnlockData("Rogue Retail", 4134, "s_rogueretail")
    FENGHUANG_FEATHER = UnlockData("Fenghuang Feather", 4135, "s_fenghuangfeather")
    SEIRYU_SCALE = UnlockData("Seiryu Scale", 4136, "s_seiryuscale")


PROGRESSIVE_DAY = ItemData(
    "Progressive Day", 5001, count=6, classification=ItemClassification.progression_deprioritized
)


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
        if tileset_data.tiles:
            for tile in tileset_data.tiles:
                add_precollected(tile.value.name)

        if ability_unlocked:
            add_precollected(kit.ability.value.name)

    remaining_tiles = [tile.value.name for tile in Tile if tile.value.name not in precollected_set]
    extra_tile_count = min(
        len(remaining_tiles),
        max(0, world.options.starting_tiles.value - len(precollected_set & {t.value.name for t in Tile})),
    )
    for tile_name in world.random.sample(remaining_tiles, extra_tile_count):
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
    if item_name in HERO_SET_TILES:
        classification = (classification & ~ItemClassification.useful) | ItemClassification.progression

    return ShogunShowdownItem(
        name=item_name,
        player=world.player,
        code=world.item_name_to_id[item_name],
        classification=classification,
    )
