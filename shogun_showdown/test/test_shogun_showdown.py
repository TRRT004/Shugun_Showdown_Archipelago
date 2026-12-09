from typing import ClassVar

from test.bases import WorldTestBase

from ..items import HeroAbility
from ..locations import MetaShopLocation, RunMilestoneLocation, ShopUpgrades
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
