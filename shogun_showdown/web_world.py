from typing import ClassVar

from BaseClasses import Tutorial
from Options import OptionGroup
from worlds.AutoWorld import WebWorld

from .options import (
    EnemySanity,
    FillerReleaseCooldown,
    GoalDayNumber,
    GoalHeroes,
    GoalType,
    HeroClearsSanity,
    IncludeAchievements,
    LogicDifficulty,
    ProgressiveDays,
    RandomizeShopUpgrades,
    RegionSanity,
    SkullMultiplier,
    StampGoal,
    StampsAsChecks,
    StartingHeroes,
    StartingSkills,
    StartingTiles,
    TrapPercentage,
    TrapReleaseCooldown,
    TrapWeights,
    WaveSanity,
)


class ShogunShowdownWebWorld(WebWorld):
    """WebHost metadata for Shogun Showdown."""

    theme = "stone"
    tutorials: ClassVar[list[Tutorial]] = [
        Tutorial(
            tutorial_name="Multiworld Setup Guide",
            description="A guide to setting up Shogun Showdown for Archipelago.",
            language="English",
            file_name="setup_en.md",
            link="setup/en",
            authors=["trrt004"],
        )
    ]
    option_groups: ClassVar[list[OptionGroup]] = [
        OptionGroup("Goal Options", [GoalType, GoalDayNumber, GoalHeroes, StampGoal]),
        OptionGroup("Starting Loadout", [StartingHeroes, StartingTiles, StartingSkills]),
        OptionGroup(
            "Progression & Checks",
            [
                ProgressiveDays,
                LogicDifficulty,
                RandomizeShopUpgrades,
                IncludeAchievements,
                RegionSanity,
                WaveSanity,
                StampsAsChecks,
                HeroClearsSanity,
                EnemySanity,
                SkullMultiplier,
            ],
        ),
        OptionGroup(
            "Traps & Filler",
            [TrapPercentage, TrapWeights, TrapReleaseCooldown, FillerReleaseCooldown],
            start_collapsed=True,
        ),
    ]
    options_presets: ClassVar[dict[str, dict[str, object]]] = {
        "Day 1 Casual": {
            "goal_type": "beat_the_shogun",
            "goal_day": 1,
            "goal_heroes": 1,
            "logic_difficulty": "normal",
            "trap_percentage": 0,
        },
        "Day 7 Challenge": {
            "goal_type": "beat_corrupted_soul",
            "goal_heroes": 1,
            "progressive_days": True,
            "logic_difficulty": "normal",
            "randomize_shop_upgrades": True,
            "region_sanity": "islands",
            "enemy_sanity": True,
        },
    }
