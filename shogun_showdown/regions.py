from enum import Enum
from typing import TYPE_CHECKING

from BaseClasses import Region

if TYPE_CHECKING:
    from .world import ShogunShowdownWorld


class Regions(Enum):
    CAMP = "Camp"
    DAY1 = "Day 1"
    DAY2 = "Day 2"
    DAY3 = "Day 3"
    DAY4 = "Day 4"
    DAY5 = "Day 5"
    DAY6 = "Day 6"
    DAY7 = "Day 7"


def create_and_connect_regions(world: "ShogunShowdownWorld") -> None:
    created = [Region(region.value, world.player, world.multiworld) for region in Regions]
    world.multiworld.regions += created

    # Connect all regions to the camp region
    camp_region = next(region for region in created if region.name == Regions.CAMP.value)

    # Since archipelago assumes you can always return to the camp, we just connect the camp to all other regions.
    for region in created:
        if region.name == Regions.CAMP.value:
            continue
        camp_region.connect(region, f"{camp_region.name} -> {region.name}")
