from typing import ClassVar

from worlds.AutoWorld import WebWorld

from Options import OptionGroup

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
