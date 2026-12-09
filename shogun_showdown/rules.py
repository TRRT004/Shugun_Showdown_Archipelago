from __future__ import annotations

import math
from typing import TYPE_CHECKING

from BaseClasses import CollectionState
from worlds.generic.Rules import add_rule, set_rule

from .items import HERO_BY_KEY, PROGRESSIVE_DAY, Hero, Tile
from .locations import (
    HERO_CLEAR_LOCATIONS,
    HERO_DAY_CLEAR_LOCATIONS,
    STAMP_LOCATIONS,
    Achievements,
    EnemyLocation,
    HeroTilesetLocation,
    MetaShopLocation,
    ProgressionLocation,
    RunMilestoneLocation,
    ShopUpgrades,
    iter_location_entries,
)
from .options import GoalType, HeroClearsSanity, LogicDifficulty, StampsAsChecks
from .regions import DAYS, Island, Regions, day_island_name

if TYPE_CHECKING:
    from .world import ShogunShowdownWorld

# (min_tiles, min_skills) per Day 2..7 indexed by (day_number - 2);
# scaled to 42 total tiles vs. 36 total skills (~3:2 tile-to-skill step ratio).
_DAY_THRESHOLDS: dict[int, tuple[tuple[int, int], ...]] = {
    LogicDifficulty.option_relaxed: ((12, 8), (15, 10), (18, 13), (21, 16), (24, 19), (28, 22)),
    LogicDifficulty.option_normal: ((9, 6), (12, 8), (15, 10), (18, 12), (21, 14), (24, 16)),
    LogicDifficulty.option_hard: ((5, 3), (7, 4), (9, 5), (11, 7), (13, 8), (15, 10)),
}

# (min_tiles, min_skills) to progress past Whispering Caves / Hibiku Wastelands into Day 1 Moonlit Port.
_DAY1_MOONLIT_PORT_THRESHOLDS: dict[int, tuple[int, int]] = {
    LogicDifficulty.option_relaxed: (10, 7),
    LogicDifficulty.option_normal: (9, 5),
    LogicDifficulty.option_hard: (4, 2),
}

_HERO_TILESET_LOC_TO_HERO: dict[HeroTilesetLocation, Hero] = {
    HeroTilesetLocation.WANDERER_ALT_TILESET: Hero.WANDERER,
    HeroTilesetLocation.WANDERER_RANDOM_TILESET: Hero.WANDERER,
    HeroTilesetLocation.RONIN_ALT_TILESET: Hero.RONIN,
    HeroTilesetLocation.RONIN_RANDOM_TILESET: Hero.RONIN,
    HeroTilesetLocation.SHADOW_ALT_TILESET: Hero.SHADOW,
    HeroTilesetLocation.SHADOW_RANDOM_TILESET: Hero.SHADOW,
    HeroTilesetLocation.JUJITSUKA_ALT_TILESET: Hero.JUJITSUKA,
    HeroTilesetLocation.JUJITSUKA_RANDOM_TILESET: Hero.JUJITSUKA,
    HeroTilesetLocation.CHAIN_MASTER_ALT_TILESET: Hero.CHAIN_MASTER,
    HeroTilesetLocation.CHAIN_MASTER_RANDOM_TILESET: Hero.CHAIN_MASTER,
}


_META_SHOP_BASE_ID = 6000
# Thresholds match vanilla GameParams.UnlocksMetacurrencyPrice(index):
# <3 (1 skull), <8 (3), <12 (6), <16 (10), <20 (15), <30 (20), <40 (25), <51 (30), >=51 (99).
_META_SHOP_TIER_REGIONS: tuple[tuple[int, str], ...] = (
    (3, day_island_name(Regions.DAY1, Island.BAMBOO_GROVE)),
    (8, day_island_name(Regions.DAY1, Island.MOONLIT_PORT)),
    (12, day_island_name(Regions.DAY1, Island.SHOGUN_CASTLE)),
    (16, Regions.DAY2.value),
    (20, Regions.DAY3.value),
    (30, Regions.DAY4.value),
    (40, Regions.DAY5.value),
    (51, Regions.DAY6.value),
)
_META_SHOP_FINAL_REGION = day_island_name(Regions.DAY7, Island.CRIMSON_SHRINE)


def _meta_shop_required_region(loc: MetaShopLocation) -> str:
    """Return the progression region required for a Meta Shop slot based on its vanilla price tier."""
    index = loc.value.id - _META_SHOP_BASE_ID
    for upper_bound, region_name in _META_SHOP_TIER_REGIONS:
        if index < upper_bound:
            return region_name
    return _META_SHOP_FINAL_REGION


def _shop_upgrade_required_region(name: str) -> str | None:
    """Return the progression region required for a Shop Upgrade based on its vanilla skull cost tier."""
    if name.endswith("Service Slot") or name == "Moonlit Port Shop Skill Slot 2":
        return Regions.DAY2.value
    if name.endswith("Consumable Slot"):
        return (
            day_island_name(Regions.DAY1, Island.SHOGUN_CASTLE)
            if name.startswith("Moonlit Port")
            else day_island_name(Regions.DAY1, Island.MOONLIT_PORT)
        )
    return None


def _has_playable_hero(state: CollectionState, player: int, hero: Hero) -> bool:
    """Return True when at least one starting tileset for `hero` is unlocked."""
    kit = hero.value.kit
    return state.has_any((kit.main_tileset.name, kit.alt_tileset.name, kit.random_tileset.name), player)


def _playable_hero_count(state: CollectionState, player: int) -> int:
    """Return the number of distinct playable heroes."""
    return sum(1 for hero in Hero if _has_playable_hero(state, player, hero))


def _set_entrance_rules(world: ShogunShowdownWorld) -> None:
    player = world.player
    progressive_days = world.options.progressive_days.value > 0
    difficulty = world.options.logic_difficulty.value
    thresholds = _DAY_THRESHOLDS.get(difficulty)

    for day_number, day in enumerate(DAYS, start=1):
        if day_number == 1:
            continue
        entrance = world.get_entrance(f"{Regions.CAMP.value} -> {day.value}")
        if progressive_days:
            req_days = day_number - 1
            add_rule(entrance, lambda state, n=req_days: state.has(PROGRESSIVE_DAY.name, player, n))
        if thresholds is not None:
            req_tiles, req_skills = thresholds[day_number - 2]
            add_rule(
                entrance,
                lambda state, t=req_tiles, s=req_skills: (
                    state.has_group("Tiles", player, t) and state.has_group("Skills", player, s)
                ),
            )

    moonlit_threshold = _DAY1_MOONLIT_PORT_THRESHOLDS.get(difficulty)
    if moonlit_threshold is not None:
        req_tiles, req_skills = moonlit_threshold
        day1_moonlit = day_island_name(Regions.DAY1, Island.MOONLIT_PORT)
        for src_island in (Island.WHISPERING_CAVES, Island.HIBIKU_WASTELANDS):
            entrance = world.get_entrance(f"{day_island_name(Regions.DAY1, src_island)} -> {day1_moonlit}")
            add_rule(
                entrance,
                lambda state, t=req_tiles, s=req_skills: (
                    state.has_group("Tiles", player, t) and state.has_group("Skills", player, s)
                ),
            )


def _set_location_rules(world: ShogunShowdownWorld) -> None:
    player = world.player

    for loc in MetaShopLocation:
        required_region = _meta_shop_required_region(loc)
        set_rule(
            world.get_location(loc.value.name),
            lambda state, r=required_region: state.can_reach_region(r, player),
        )

    if world.options.randomize_shop_upgrades.value > 0:
        for loc in ShopUpgrades:
            for name, _ in iter_location_entries(loc.value):
                required_region = _shop_upgrade_required_region(name)
                if required_region is not None:
                    set_rule(
                        world.get_location(name),
                        lambda state, r=required_region: state.can_reach_region(r, player),
                    )

    for loc, hero in _HERO_TILESET_LOC_TO_HERO.items():
        set_rule(
            world.get_location(loc.value.name),
            lambda state, h=hero: _has_playable_hero(state, player, h),
        )

    set_rule(
        world.get_location(RunMilestoneLocation.FIRST_HERO_ABILITY_USE.value.name),
        lambda state: any(
            _has_playable_hero(state, player, h) and state.has(h.value.kit.ability.value.name, player) for h in Hero
        ),
    )

    if world.options.logic_difficulty.value != LogicDifficulty.option_extreme:
        set_rule(
            world.get_location(RunMilestoneLocation.FIRST_WARRIOR_GAMBLE.value.name),
            lambda state: state.has_group("Tiles", player, 1),
        )

    progressive_days = world.options.progressive_days.value > 0
    set_rule(
        world.get_location(ProgressionLocation.UNLOCK_EVERYTHING.value.name),
        lambda state: (
            _playable_hero_count(state, player) >= len(Hero)
            and (not progressive_days or state.has(PROGRESSIVE_DAY.name, player, PROGRESSIVE_DAY.count))
        ),
    )

    if world.options.include_achievements.value > 0:
        for ach in (Achievements.WIN_WITH_ALL_HEROES, Achievements.TRUE_MASTERY):
            set_rule(
                world.get_location(ach.value.name),
                lambda state: _playable_hero_count(state, player) >= len(Hero),
            )

    if world.options.enemy_sanity.value > 0:
        set_rule(
            world.get_location(EnemyLocation.THORNS.value.name),
            lambda state: state.has(Tile.THORNS.value.name, player),
        )

    if world.options.stamps_as_checks.value != StampsAsChecks.option_disabled:
        include_black = world.options.stamps_as_checks.value == StampsAsChecks.option_red_and_black
        for (rank, hero_name, _stamp), loc in STAMP_LOCATIONS.items():
            if rank == "Black" and not include_black:
                continue
            hero = HERO_BY_KEY[hero_name.lower()]
            set_rule(
                world.get_location(loc.name),
                lambda state, h=hero: _has_playable_hero(state, player, h),
            )

    if world.options.hero_clears_sanity.value == HeroClearsSanity.option_per_hero:
        for hero_name, loc in HERO_CLEAR_LOCATIONS.items():
            hero = HERO_BY_KEY[hero_name.lower()]
            set_rule(
                world.get_location(loc.name),
                lambda state, h=hero: _has_playable_hero(state, player, h),
            )
    elif world.options.hero_clears_sanity.value == HeroClearsSanity.option_per_hero_per_day:
        for (hero_name, _day), loc in HERO_DAY_CLEAR_LOCATIONS.items():
            hero = HERO_BY_KEY[hero_name.lower()]
            set_rule(
                world.get_location(loc.name),
                lambda state, h=hero: _has_playable_hero(state, player, h),
            )


def _set_completion_condition(world: ShogunShowdownWorld) -> None:
    player = world.player
    goal_type = world.options.goal_type.value

    if goal_type == GoalType.option_beat_the_shogun:
        goal_day = DAYS[world.options.goal_day.value - 1]
        target_region = day_island_name(goal_day, Island.SHOGUN_CASTLE)
        req_heroes = world.options.goal_heroes.value
    elif goal_type == GoalType.option_beat_corrupted_soul:
        target_region = day_island_name(Regions.DAY7, Island.CRIMSON_SHRINE)
        req_heroes = world.options.goal_heroes.value
    else:
        stamp_cfg = world.options.stamp_goal.value
        mode = str(stamp_cfg.get("mode", "total")).lower()
        count = int(stamp_cfg.get("count", 5))
        req_heroes = 1 if mode == "single_hero" else math.ceil(count / 5)
        target_region = (
            day_island_name(Regions.DAY7, Island.CRIMSON_SHRINE)
            if goal_type == GoalType.option_black_stamps
            else day_island_name(Regions.DAY1, Island.SHOGUN_CASTLE)
        )

    world.multiworld.completion_condition[player] = lambda state, r=target_region, h=req_heroes: (
        state.can_reach_region(r, player) and _playable_hero_count(state, player) >= h
    )


def set_all_rules(world: ShogunShowdownWorld) -> None:
    """Set entrance rules, location rules, and completion condition for the world."""
    _set_entrance_rules(world)
    _set_location_rules(world)
    _set_completion_condition(world)
