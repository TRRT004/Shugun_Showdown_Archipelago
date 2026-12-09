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


class Island(Enum):
    BAMBOO_GROVE = "Bamboo Grove"
    WHISPERING_CAVES = "Whispering Caves"
    HIBIKU_WASTELANDS = "Hibiku Wastelands"
    MOONLIT_PORT = "Moonlit Port"
    SPIRIT_GATEWAY = "Spirit Gateway"
    FORSAKEN_GROUNDS = "Forsaken Grounds"
    HOT_SPRINGS = "Hot Springs"
    THEATRE_OF_ILLUSIONS = "Theatre of Illusions"
    HIDEYOSHI_KEEP = "Hideyoshi's Keep"
    NOBUNAGA_FORTRESS = "Nobunaga's Fortress"
    IEYASU_GARDEN = "Ieyasu's Garden"
    SHOGUN_CASTLE = "The Shogun's Castle"
    CRIMSON_SHRINE = "Crimson Shrine"


class ShopRegion(Enum):
    MOONLIT_PORT_SHOP = "Moonlit Port Shop"
    WARRING_SHOP = "Warring Shop"
    GUARDING_SHOP = "Guarding Shop"
    DANCER_SHOP = "Dancer Shop"
    COMBO_SHOP = "Combo Shop"


DAYS: tuple[Regions, ...] = (
    Regions.DAY1,
    Regions.DAY2,
    Regions.DAY3,
    Regions.DAY4,
    Regions.DAY5,
    Regions.DAY6,
    Regions.DAY7,
)

ISLAND_EDGES: tuple[tuple[Island, Island], ...] = (
    (Island.BAMBOO_GROVE, Island.WHISPERING_CAVES),
    (Island.BAMBOO_GROVE, Island.HIBIKU_WASTELANDS),
    (Island.WHISPERING_CAVES, Island.MOONLIT_PORT),
    (Island.HIBIKU_WASTELANDS, Island.MOONLIT_PORT),
    (Island.MOONLIT_PORT, Island.SPIRIT_GATEWAY),
    (Island.MOONLIT_PORT, Island.FORSAKEN_GROUNDS),
    (Island.SPIRIT_GATEWAY, Island.HOT_SPRINGS),
    (Island.FORSAKEN_GROUNDS, Island.THEATRE_OF_ILLUSIONS),
    (Island.HOT_SPRINGS, Island.HIDEYOSHI_KEEP),
    (Island.HOT_SPRINGS, Island.NOBUNAGA_FORTRESS),
    (Island.THEATRE_OF_ILLUSIONS, Island.NOBUNAGA_FORTRESS),
    (Island.THEATRE_OF_ILLUSIONS, Island.IEYASU_GARDEN),
    (Island.HIDEYOSHI_KEEP, Island.SHOGUN_CASTLE),
    (Island.NOBUNAGA_FORTRESS, Island.SHOGUN_CASTLE),
    (Island.IEYASU_GARDEN, Island.SHOGUN_CASTLE),
)


def day_island_name(day: Regions, island: Island) -> str:
    """Return the Archipelago region name for an island within a specific Day."""
    return f"{day.value} - {island.value}"


def create_and_connect_regions(world: "ShogunShowdownWorld") -> None:
    camp = Region(Regions.CAMP.value, world.player, world.multiworld)
    all_regions: list[Region] = [camp]
    base_islands = tuple(island for island in Island if island != Island.CRIMSON_SHRINE)
    islands_by_day: dict[Regions, dict[Island, Region]] = {}

    for day in DAYS:
        day_region = Region(day.value, world.player, world.multiworld)
        all_regions.append(day_region)
        camp.connect(day_region, f"{camp.name} -> {day_region.name}")

        day_islands = {
            island: Region(day_island_name(day, island), world.player, world.multiworld) for island in base_islands
        }
        islands_by_day[day] = day_islands
        all_regions.extend(day_islands.values())

        day_region.connect(
            day_islands[Island.BAMBOO_GROVE],
            f"{day_region.name} -> {day_islands[Island.BAMBOO_GROVE].name}",
        )
        for src, dst in ISLAND_EDGES:
            day_islands[src].connect(day_islands[dst], f"{day_islands[src].name} -> {day_islands[dst].name}")

    crimson_shrine = Region(day_island_name(Regions.DAY7, Island.CRIMSON_SHRINE), world.player, world.multiworld)
    day7_shogun_castle = islands_by_day[Regions.DAY7][Island.SHOGUN_CASTLE]
    day7_shogun_castle.connect(crimson_shrine, f"{day7_shogun_castle.name} -> {crimson_shrine.name}")
    all_regions.append(crimson_shrine)

    shop_regions = {shop: Region(shop.value, world.player, world.multiworld) for shop in ShopRegion}
    all_regions.extend(shop_regions.values())
    for day in DAYS:
        day_bamboo_grove = islands_by_day[day][Island.BAMBOO_GROVE]
        day_moonlit_port = islands_by_day[day][Island.MOONLIT_PORT]
        for shop, shop_region in shop_regions.items():
            source = day_moonlit_port if shop == ShopRegion.MOONLIT_PORT_SHOP else day_bamboo_grove
            source.connect(shop_region, f"{source.name} -> {shop_region.name}")

    world.multiworld.regions.extend(all_regions)
