from typing import TYPE_CHECKING

from BaseClasses import Item, ItemClassification

if TYPE_CHECKING:
    from .world import ShogunShowdownWorld


class ShogunShowdownItem(Item):
    game = "Shogun Showdown"


ITEM_NAME_TO_ID: dict[str, int] = {
    # TODO: Add item IDs
}


def get_random_filler_item_name(world: "ShogunShowdownWorld") -> str:
    # TODO: Return filler item name
    raise NotImplementedError


def create_item_with_correct_classification(world: "ShogunShowdownWorld", name: str) -> ShogunShowdownItem:
    return ShogunShowdownItem(name, ItemClassification.filler, ITEM_NAME_TO_ID[name], world.player)


def create_all_items(world: "ShogunShowdownWorld") -> None:
    # TODO: Populate world.multiworld.itempool
    pass
