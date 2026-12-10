from typing import ClassVar

from BaseClasses import LocationProgressType
from test.bases import WorldTestBase

from ..items import HeroAbility
from ..locations import (
    Achievements,
    BossLocation,
    EnemyLocation,
    HeroTilesetLocation,
    MetaShopLocation,
    ProgressionLocation,
    RunMilestoneLocation,
    ShopUpgrades,
)
from ..regions import Island, Regions, day_island_name


class ShogunShowdownTestBase(WorldTestBase):
    game = "Shogun Showdown"


class TestDefaultWorld(ShogunShowdownTestBase):
    def test_meta_shop_sphere_tiers(self) -> None:
        """First 3 Meta Shop slots are reachable on Day 1; higher tiers require deeper progression."""
        # With only the default starting hero, Day 1 Bamboo Grove is reachable, Day 2+ is not.
        for loc in (MetaShopLocation.BO, MetaShopLocation.LIGHTNING, MetaShopLocation.CURSE):
            self.assertTrue(
                self.can_reach_location(loc.value.name),
                f"Expected {loc.value.name} to be reachable in Sphere 1",
            )

        for loc in (
            MetaShopLocation.TETSUBO,
            MetaShopLocation.CROSSBOW,
            MetaShopLocation.FENGHUANG_FEATHER,
            MetaShopLocation.SEIRYU_SCALE,
        ):
            self.assertFalse(
                self.can_reach_location(loc.value.name),
                f"Expected {loc.value.name} to be gated behind later Days",
            )

        # Reaching Day 7 Crimson Shrine unlocks the final 99-skull tier.
        self.collect_all_but([])
        self.assertTrue(self.can_reach_region(day_island_name(Regions.DAY7, Island.CRIMSON_SHRINE)))
        self.assertTrue(self.can_reach_location(MetaShopLocation.FENGHUANG_FEATHER.value.name))
        self.assertTrue(self.can_reach_location(MetaShopLocation.SEIRYU_SCALE.value.name))

    def test_shop_upgrade_sphere_tiers(self) -> None:
        """Early Skill Slot upgrades are reachable on Day 1; Service and Moonlit Port Skill Slot 2 require Day 2."""
        for loc in (
            ShopUpgrades.WARRING_SHOP_SKILL_SLOT,
            ShopUpgrades.GUARDING_SHOP_SKILL_SLOT,
            ShopUpgrades.DANCER_SHOP_SKILL_SLOT,
            ShopUpgrades.COMBO_SHOP_SKILL_SLOT,
        ):
            self.assertTrue(self.can_reach_location(loc.value.name))

        for name in (
            ShopUpgrades.WARRING_SHOP_SERVICE_SLOT.value.name,
            ShopUpgrades.MOONLIT_PORT_SHOP_SERVICE_SLOT.value.name,
            "Moonlit Port Shop Skill Slot 2",
        ):
            self.assertFalse(self.can_reach_location(name))


class TestDay7ChallengePreset(ShogunShowdownTestBase):
    options: ClassVar[dict[str, object]] = {
        "goal_type": "beat_corrupted_soul",
        "goal_heroes": 1,
        "progressive_days": True,
        "logic_difficulty": "normal",
        "randomize_shop_upgrades": True,
        "region_sanity": "islands",
        "enemy_sanity": True,
    }


class TestRestrictedStartRules(ShogunShowdownTestBase):
    options: ClassVar[dict[str, object]] = {
        "starting_heroes": {"wanderer": {"tileset": "default", "ability": False}},
        "starting_tiles": 0,
    }

    def test_first_hero_ability_and_warrior_gamble_rules(self) -> None:
        """First Hero Ability Use requires a playable hero's own ability; Warrior Gamble requires a tile."""
        ability_loc = RunMilestoneLocation.FIRST_HERO_ABILITY_USE.value.name
        gamble_loc = RunMilestoneLocation.FIRST_WARRIOR_GAMBLE.value.name

        self.assertFalse(self.can_reach_location(ability_loc))
        self.assertFalse(self.can_reach_location(gamble_loc))

        # Receiving an unplayable hero's ability must not satisfy First Hero Ability Use.
        self.collect_by_name(HeroAbility.PUSH_SPECIAL_MOVE.value.name)
        self.assertFalse(self.can_reach_location(ability_loc))

        # Receiving Wanderer's ability (playable) and any tile unlocks them.
        self.collect_by_name([HeroAbility.SWAP_SPECIAL_MOVE.value.name, "Bo"])
        self.assertTrue(self.can_reach_location(ability_loc))
        self.assertTrue(self.can_reach_location(gamble_loc))


class TestLocationProgressTypes(ShogunShowdownTestBase):
    options: ClassVar[dict[str, object]] = {
        "progressive_days": True,
        "stamps_as_checks": "red_and_black",
        "enemy_sanity": True,
        "include_achievements": True,
    }

    def test_default_priority_and_excluded_locations(self) -> None:
        """Priority, excluded, and progressive-day-gated Random Tileset types match the apworld rules."""
        self.assertEqual(
            self.multiworld.get_location(MetaShopLocation.BO.value.name, self.player).progress_type,
            LocationProgressType.PRIORITY,
        )
        self.assertEqual(
            self.multiworld.get_location(BossLocation.KOWA.value.name, self.player).progress_type,
            LocationProgressType.PRIORITY,
        )
        self.assertEqual(
            self.multiworld.get_location(ProgressionLocation.UNLOCK_EVERYTHING.value.name, self.player).progress_type,
            LocationProgressType.EXCLUDED,
        )
        self.assertEqual(
            self.multiworld.get_location(BossLocation.SATO.value.name, self.player).progress_type,
            LocationProgressType.EXCLUDED,
        )
        self.assertEqual(
            self.multiworld.get_location(EnemyLocation.CORRUPTED_PROGENY.value.name, self.player).progress_type,
            LocationProgressType.EXCLUDED,
        )
        self.assertEqual(
            self.multiworld.get_location("Wanderer - Total Obliteration (Black Stamp)", self.player).progress_type,
            LocationProgressType.EXCLUDED,
        )
        self.assertEqual(
            self.multiworld.get_location("Wanderer - Swift Killer (Black Stamp)", self.player).progress_type,
            LocationProgressType.DEFAULT,
        )
        self.assertEqual(
            self.multiworld.get_location(
                HeroTilesetLocation.WANDERER_RANDOM_TILESET.value.name, self.player
            ).progress_type,
            LocationProgressType.DEFAULT,
        )
        for default_ach in (
            Achievements.QUINTUPLE_COMBO,
            Achievements.BLITZ_DECK,
            Achievements.ONE_WAY_WARRIOR,
        ):
            self.assertEqual(
                self.multiworld.get_location(default_ach.value.name, self.player).progress_type,
                LocationProgressType.DEFAULT,
            )
        for excluded_ach in (
            Achievements.ALL_STAMPS_FOR_HERO,
            Achievements.WIN_WITH_ALL_HEROES,
            Achievements.TRUE_MASTERY,
        ):
            self.assertEqual(
                self.multiworld.get_location(excluded_ach.value.name, self.player).progress_type,
                LocationProgressType.EXCLUDED,
            )


class TestNonProgressiveDaysLocationTypes(ShogunShowdownTestBase):
    options: ClassVar[dict[str, object]] = {
        "progressive_days": False,
        "starting_tiles": 0,
        "starting_skills": 0,
        "randomize_shop_upgrades": False,
        "max_undo_charges": 2,
        "starting_undo_charges": 0,
    }

    def test_random_tilesets_excluded_without_progressive_days(self) -> None:
        """Random tileset unlocks are excluded when progressive_days is disabled, and always-on feats provide filler headroom."""
        for loc in (
            HeroTilesetLocation.WANDERER_RANDOM_TILESET,
            HeroTilesetLocation.CHAIN_MASTER_RANDOM_TILESET,
        ):
            self.assertEqual(
                self.multiworld.get_location(loc.value.name, self.player).progress_type,
                LocationProgressType.EXCLUDED,
            )

        location_names = {loc.name for loc in self.multiworld.get_locations(self.player)}
        self.assertIn(Achievements.TRIPLE_COMBO.value.name, location_names)
        self.assertIn(Achievements.HONORABLE_DEATH.value.name, location_names)
        self.assertNotIn(Achievements.QUINTUPLE_COMBO.value.name, location_names)
        self.assertNotIn(Achievements.BLITZ_DECK.value.name, location_names)

        excluded_count = sum(
            1
            for loc in self.multiworld.get_locations(self.player)
            if loc.progress_type == LocationProgressType.EXCLUDED
        )
        filler_count = sum(
            1
            for item in self.multiworld.itempool
            if item.player == self.player and not item.advancement and not item.useful
        )
        self.assertGreaterEqual(filler_count, excluded_count)
