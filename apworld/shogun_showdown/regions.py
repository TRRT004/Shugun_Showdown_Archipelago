from typing import TYPE_CHECKING

from BaseClasses import Region

if TYPE_CHECKING:
    from .world import ShogunShowdownWorld


def create_and_connect_regions(world: "ShogunShowdownWorld") -> None:
    menu = Region("Menu", world.player, world.multiworld)
    world.multiworld.regions.append(menu)
    # TODO: Create and connect game regions
