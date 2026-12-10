from dataclasses import dataclass
from typing import Any, ClassVar, Self

from Options import Choice, DeathLink, DefaultOnToggle, OptionDict, OptionError, PerGameCommonOptions, Range, Toggle


class StartingHeroes(OptionDict):
    """
    The heroes that the player will start with, along with their starting tileset
    ('default', 'alternative', or 'random') and whether their hero ability starts unlocked.

    Example:
      Wanderer:
        tileset: default
        ability: false
    """

    display_name = "Starting Heroes"

    valid_keys = frozenset(
        [
            "wanderer",
            "ronin",
            "shadow",
            "jujitsuka",
            "chainmaster",
        ]
    )
    valid_keys_casefold = True
    valid_tilesets: ClassVar[frozenset[str]] = frozenset({"default", "alternative", "random"})
    valid_config_keys: ClassVar[frozenset[str]] = frozenset({"tileset", "ability"})

    default: ClassVar[dict[str, dict[str, str | bool]]] = {
        "wanderer": {"tileset": "default", "ability": True},
    }

    @classmethod
    def from_any(cls, data: dict[str, Any]) -> Self:
        if isinstance(data, dict):
            normalized: dict[str, Any] = {}
            for hero, config in data.items():
                key = hero.casefold() if isinstance(hero, str) else hero
                normalized[key] = (
                    {k.casefold() if isinstance(k, str) else k: v for k, v in config.items()}
                    if isinstance(config, dict)
                    else config
                )
            return cls(normalized)
        return super().from_any(data)

    def verify(self, world, player_name, plando_options):
        super().verify(world, player_name, plando_options)

        if not self.value:
            raise OptionError(f"{player_name}: You must select at least one starting hero.")

        for hero, config in self.value.items():
            if isinstance(config, str):
                tileset = config
                ability = False
            elif isinstance(config, dict):
                unknown_keys = set(config) - self.valid_config_keys
                if unknown_keys:
                    raise OptionError(
                        f"{player_name}: Unknown key(s) {sorted(unknown_keys)} for '{hero}'. "
                        f"Valid keys: {', '.join(sorted(self.valid_config_keys))}."
                    )
                tileset = config.get("tileset", "default")
                ability = config.get("ability", False)
            else:
                raise OptionError(
                    f"{player_name}: Invalid configuration for '{hero}'. "
                    "Expected a tileset string or a mapping with 'tileset' and optional 'ability'."
                )

            if not isinstance(tileset, str) or tileset.lower() not in self.valid_tilesets:
                raise OptionError(
                    f"{player_name}: Invalid tileset '{tileset}' for '{hero}'. "
                    f"Must be one of: {', '.join(sorted(self.valid_tilesets))}."
                )

            if not isinstance(ability, bool):
                raise OptionError(
                    f"{player_name}: Invalid 'ability' value '{ability}' for '{hero}'. Must be true or false."
                )


class StartingTiles(Range):
    """
    The number of starting unlocked tiles the player will have.
    """

    display_name = "Starting Tiles"

    range_start = 0
    range_end = 42

    # The default number of tiles you start with in vanilla
    default = 8


class StartingSkills(Range):
    """
    The number of starting skills the player will have.
    """

    display_name = "Starting Skills"

    range_start = 0
    range_end = 36

    # The default number of skills you start with in vanilla
    default = 17


class ProgressiveDays(Toggle):
    """
    Whether to make the Day item progressive.
    """

    display_name = "Progressive Days"

    # The default is to make the Day item progressive
    default = True


class LogicDifficulty(Choice):
    """
    Controls how many unlocked tiles and skills logic expects for harder Days and bosses.
    - relaxed: Expects generous tile/skill pools before harder Days.
    - normal: Balanced tile/skill progression per Day.
    - hard: Expects fewer tiles and skills per Day.
    - extreme: No tile/skill thresholds for harder Days (only hard locks like Progressive Day and heroes).
    """

    display_name = "Logic Difficulty"

    option_relaxed = 0
    option_normal = 1
    option_hard = 2
    option_extreme = 3

    default = option_normal


class IncludeAchievements(Toggle):
    """
    Whether to include achievements in the game as checks.
    """

    display_name = "Include Achievements"

    # The default is to exclude achievements
    default = False


class RegionSanity(Choice):
    """
    Whether to include visiting each island as a location check, and at what granularity.
    - disabled: No island visit checks.
    - islands: One check per island (13 locations).
    - islands_per_day: One check per island on each Day (85 locations).
    """

    display_name = "Region Sanity"

    option_disabled = 0
    option_islands = 1
    option_islands_per_day = 2

    default = option_disabled


class WaveSanity(Choice):
    """
    Whether to include clearing each combat wave room as a location check, and at what granularity.
    - disabled: No wave room checks.
    - waves: One check per wave room across all islands (25 locations).
    - waves_per_day: One check per wave room on each Day 1-7 (175 locations).
    """

    display_name = "Wave Sanity"

    option_disabled = 0
    option_waves = 1
    option_waves_per_day = 2

    default = option_disabled


class GoalType(Choice):
    """
    The goal type for the game.
    """

    display_name = "Goal Type"

    option_beat_the_shogun = 0
    option_beat_corrupted_soul = 1
    option_red_stamps = 2
    option_black_stamps = 3

    # Choice options must define an explicit default value.
    default = option_beat_the_shogun

    @classmethod
    def get_option_name(cls, value: int) -> str:
        if value == cls.option_beat_corrupted_soul:
            return "Beat ???"
        return super().get_option_name(value)


class StampGoal(OptionDict):
    """
    Configures stamp-based goals ('red_stamps' or 'black_stamps'):
    - mode: 'single_hero' (up to 5 stamps on any single hero) or 'total' (up to 25 stamps across all heroes).
    - count: Number of stamps required (1-5 for 'single_hero', 1-25 for 'total').
    """

    display_name = "Stamp Goal"

    valid_keys = frozenset(["mode", "count"])
    valid_keys_casefold = True
    valid_modes: ClassVar[frozenset[str]] = frozenset({"single_hero", "total"})

    default: ClassVar[dict[str, str | int]] = {
        "mode": "total",
        "count": 5,
    }

    @classmethod
    def from_any(cls, data: dict[str, Any]) -> Self:
        if isinstance(data, dict):
            return cls({k.casefold() if isinstance(k, str) else k: v for k, v in data.items()})
        return super().from_any(data)

    def verify(self, world, player_name, plando_options):
        super().verify(world, player_name, plando_options)

        mode = self.value.get("mode", "total")
        if not isinstance(mode, str) or mode.lower() not in self.valid_modes:
            raise OptionError(
                f"{player_name}: Invalid stamp_goal mode '{mode}'. "
                f"Must be one of: {', '.join(sorted(self.valid_modes))}."
            )

        count = self.value.get("count", 5)
        if not isinstance(count, int) or isinstance(count, bool):
            raise OptionError(f"{player_name}: Invalid stamp_goal count '{count}'. Must be an integer.")

        max_count = 5 if mode.lower() == "single_hero" else 25
        if not (1 <= count <= max_count):
            raise OptionError(
                f"{player_name}: stamp_goal count ({count}) must be between 1 and {max_count} "
                f"when mode is '{mode.lower()}'."
            )


class GoalDayNumber(Range):
    """
    The day on which the goal is achieved (used for 'beat_the_shogun' goal).
    Days 7 is omitted sicne its covered by the 'beat_corrupted_soul' goal.
    """

    display_name = "Goal Day"

    range_start = 1
    range_end = 6

    # The default day to beat the Shogun in vanilla
    default = 1


class GoalHeroes(Range):
    """
    The number heroes on which the goal is achieved (used for 'beat_the_shogun' and 'beat_corrupted_soul' goals).
    """

    display_name = "Goal Heroes"

    range_start = 1
    range_end = 5

    # The default hero to beat the Shogun in vanilla
    default = 1


class StampsAsChecks(Choice):
    """
    Whether to treat hero stamps as checks in the game (when a `stamp` goal isn't used), and at what granularity.
    - disabled: No stamp checks.
    - red: One check per regular (red) stamp per hero (25 locations).
    - red_and_black: One check per regular (red) and ultimate (black) stamp per hero (50 locations).
    """

    display_name = "Stamps as Checks"

    option_disabled = 0
    option_red = 1
    option_red_and_black = 2

    default = option_disabled


class HeroClearsSanity(Choice):
    """
    Whether to include winning runs with each hero as location checks, and at what granularity.
    - disabled: No per-hero clear checks.
    - per_hero: One check for winning with each hero (5 locations).
    - per_hero_per_day: One check for winning with each hero on each Day 1-7 (35 locations).
    """

    display_name = "Hero Clears Sanity"

    option_disabled = 0
    option_per_hero = 1
    option_per_hero_per_day = 2

    default = option_disabled


class EnemySanity(Toggle):
    """
    Whether to include the first kill of each non-boss enemy type (21 enemies) as location checks.
    """

    display_name = "Enemy Sanity"

    default = False


class RandomizeShopUpgrades(Toggle):
    """
    Whether to randomize shop upgrades in the game.
    """

    display_name = "Randomize Shop Upgrades"

    # The default is to randomize shop upgrades
    default = True


class SkullMultiplier(Range):
    """
    The skull multiplier for the game, which affects the number of skulls gained to progress faster in the meta shop.
    """

    display_name = "Skull Multiplier"

    range_start = 1
    range_end = 10

    # The default skull multiplier is 1
    default = 1


class FillerReleaseCooldown(Range):
    """
    The number of turns to wait before a filler release can occur again.
    """

    display_name = "Filler Release Cooldown"

    range_start = 1
    range_end = 10

    # The default filler release cooldown is 1 turns
    default = 1


class TrapPercentage(Range):
    """
    The number of traps that will be present as percentage of total items in the item pool.
    """

    display_name = "Trap Percentage"

    range_start = 0
    range_end = 10

    # The default trap percentage is 3
    default = 3


class TrapReleaseCooldown(Range):
    """
    The number of turns to wait before a trap release can occur again.
    """

    display_name = "Trap Release Cooldown"

    range_start = 1
    range_end = 10

    # The default trap release cooldown is 3 turns
    default = 3


class TrapWeights(OptionDict):
    """
    Configures the weights for each trap type in the game.
    """

    display_name = "Trap Weights"

    valid_keys = frozenset(["Skip a Turn", "Take 1 Damage", "Get Cursed", "Lose a Consumable", "Spawn a Charger"])

    default: ClassVar[dict[str, int]] = {
        "Skip a Turn": 1,
        "Take 1 Damage": 1,
        "Get Cursed": 1,
        "Lose a Consumable": 1,
        "Spawn a Charger": 1,
    }

    @classmethod
    def from_any(cls, data: dict[str, Any]) -> Self:
        if isinstance(data, dict):
            canonical = {k.casefold(): k for k in cls.valid_keys}
            return cls({canonical.get(k.casefold(), k) if isinstance(k, str) else k: v for k, v in data.items()})
        return super().from_any(data)

    def verify(self, world, player_name, plando_options):
        super().verify(world, player_name, plando_options)

        for trap_type in self.valid_keys:
            weight = self.value.get(trap_type, 1)
            if not isinstance(weight, int) or isinstance(weight, bool) or weight < 0:
                raise OptionError(
                    f"{player_name}: Invalid weight '{weight}' for trap type '{trap_type}'."
                    f"Must be a non-negative integer."
                )

        if not any(weight > 0 for weight in self.value.values()):
            raise OptionError(f"{player_name}: At least one trap type must have a weight greater than 0.")


class SkipPostVictoryCutscenes(Toggle):
    """
    Skip post-victory Diorama and Credits scenes and return straight to Camp.
    """

    display_name = "Skip Post-Victory Cutscenes"


class ShowBossHp(DefaultOnToggle):
    """
    Display numeric HP / MaxHP on boss health bars during boss fights.
    """

    display_name = "Show Boss HP"


class ShowCorruptedSoulHp(Toggle):
    """
    Keep the boss health bar visible during the Corrupted Soul boss fight.
    """

    display_name = "Show Corrupted Soul Health Bar"


class FreeRandomDeckReroll(DefaultOnToggle):
    """
    Allow rerolling a hero's Random starting deck in Camp for 0 Skulls.
    """

    display_name = "Free Random Deck Reroll"


class RevealMap(DefaultOnToggle):
    """
    Remove fog of war on the overworld map so all islands and locations are visible immediately.
    """

    display_name = "Reveal Map"


class MaxUndoCharges(Range):
    """
    Maximum number of Undo charges allowed per run (0 disables Undo).
    The item pool receives (max_undo_charges - starting_undo_charges) Undo Move items.
    """

    display_name = "Max Undo Charges"
    range_start = 0
    range_end = 2
    default = 0


class StartingUndoCharges(Range):
    """
    Number of per-run Undo charges the player starts with from Turn 1.
    """

    display_name = "Starting Undo Charges"
    range_start = 0
    range_end = 2
    default = 0


@dataclass
class ShogunShowdownOptions(PerGameCommonOptions):
    starting_heroes: StartingHeroes
    starting_tiles: StartingTiles
    starting_skills: StartingSkills
    progressive_days: ProgressiveDays
    logic_difficulty: LogicDifficulty
    death_link: DeathLink
    include_achievements: IncludeAchievements
    region_sanity: RegionSanity
    wave_sanity: WaveSanity
    goal_type: GoalType
    goal_day: GoalDayNumber
    goal_heroes: GoalHeroes
    stamp_goal: StampGoal
    stamps_as_checks: StampsAsChecks
    hero_clears_sanity: HeroClearsSanity
    enemy_sanity: EnemySanity
    trap_release_cooldown: TrapReleaseCooldown
    trap_percentage: TrapPercentage
    trap_weights: TrapWeights
    filler_release_cooldown: FillerReleaseCooldown
    skull_multiplier: SkullMultiplier
    randomize_shop_upgrades: RandomizeShopUpgrades
    skip_post_victory_cutscenes: SkipPostVictoryCutscenes
    show_boss_hp: ShowBossHp
    show_corrupted_soul_hp: ShowCorruptedSoulHp
    free_random_deck_reroll: FreeRandomDeckReroll
    reveal_map: RevealMap
    max_undo_charges: MaxUndoCharges
    starting_undo_charges: StartingUndoCharges
