from __future__ import annotations

from dataclasses import dataclass


@dataclass(frozen=True)
class BaseData:
    """Base metadata for an Archipelago item or location."""

    name: str
    id: int


@dataclass(frozen=True)
class UnlockData(BaseData):
    """Metadata backed by a game UnlockID."""

    unlock_id: str
