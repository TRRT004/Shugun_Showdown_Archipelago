from typing import TYPE_CHECKING

from BaseClasses import Location

if TYPE_CHECKING:
    from .world import ShogunShowdownWorld


class ShogunShowdownLocation(Location):
    game = "Shogun Showdown"


LOCATION_NAME_TO_ID: dict[str, int] = {
    # TODO: Add location IDs
}


def create_all_locations(world: "ShogunShowdownWorld") -> None:
    # TODO: Add locations to regions
    pass
