# Shogun Showdown Archipelago

An [Archipelago](https://archipelago.gg/) multiworld randomizer integration for **Shogun Showdown**, consisting of a **BepInEx 5 (Mono)** client mod and a `shogun_showdown.apworld` world definition.

> **Status:** Planning & architecture phase (pre-alpha). No playable release yet.

## Overview

- **Client Mod (`ShogunShowdown.Archipelago`):** C# (`.NET Standard 2.0`) BepInEx 5 plugin using `Archipelago.MultiClient.Net` and Harmony to isolate AP save files, gate unlocks behind multiworld items, and report boss/island/shop/quest/stamp checks.
- **APWorld (`shogun_showdown.apworld`):** Python Archipelago world defining progressive hero + special ability unlocks, combat tiles, skills, Day progression, logic rules, and configurable goals (Shogun clears or Red/Black Hero Stamps).

## Documentation

- [ARCHITECTURE.md](ARCHITECTURE.md) — High-level system overview and component responsibilities.
- [docs/architecture-and-design-plan.md](docs/architecture-and-design-plan.md) — Detailed technical design, game hook points, item/location mapping, and YAML options.

## Requirements (Planned)

- **Shogun Showdown** (Steam / PC, Unity `2021.3.43f1` Mono)
- **BepInEx 5.x (win_x64)**
- **Archipelago** (for generating/hosting multiworld seeds)

## License

This project is licensed under the MIT License — see [LICENSE](LICENSE) for details.
