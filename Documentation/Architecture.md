# Architecture

## Guiding principle
The domain assembly owns campaign state and game rules. Godot scenes consume domain state and render it. Animation must never decide combat outcomes.

## Planned layers
- **Domain**: factions, territories, armies, turns, reinforcements, combat, victory conditions.
- **Application**: use cases and campaign orchestration.
- **Godot**: scenes, map interaction, UI, sound, sprite animation, save/load adapters.

## First vertical slice
1. Load a small curated campaign map.
2. Select a territory and inspect owner/garrison/terrain.
3. Select an adjacent enemy territory and initiate an attack.
4. Resolve dice combat in the domain layer.
5. Present the result in a battle scene; update territory ownership and troop counts.
