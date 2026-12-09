from typing import ClassVar

from worlds.AutoWorld import WebWorld

from Options import OptionGroup

from .options import (
    FillerReleaseCooldown,
    GoalDayNumber,
    GoalHeroes,
    GoalType,
    IncludeAchievements,
    LogicDifficulty,
    ProgressiveDays,
    RandomizeShopUpgrades,
    SkullMultiplier,
    StampGoal,
    StampsAsChecks,
    StartingHeroes,
    StartingSkills,
    StartingTiles,
    TrapPercentage,
    TrapReleaseCooldown,
    TrapWeights,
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
                StampsAsChecks,
                SkullMultiplier,
            ],
        ),
        OptionGroup(
            "Traps & Filler",
            [TrapPercentage, TrapWeights, TrapReleaseCooldown, FillerReleaseCooldown],
            start_collapsed=True,
        ),
    ]
