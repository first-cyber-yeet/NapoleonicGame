# Mission 1 — playable regional campaign prototype

Open `mission-1.html` in Firefox, Chrome, or Edge. Keep `mission-1.js`, `map-data.js`, and `scenario-1800.js` in the same folder. Map geometry and political ownership are deliberately separate files.

## Included in this slice
- Campaign start date displayed as 1 January 1800.
- Europe, North Africa, and Near East campaign board.
- 42 hand-authored hex territories, including separate Altbayern, Franken, and Schwaben.
- Fourteen selectable starting factions with separate ownership colours.
- Troop garrisons and faction strength overview.
- Risk-style turn loop, minimum-three reinforcements, deployment, adjacency-based attacks, dice comparison, defender wins ties, capture and advance.
- Mountain/highland defensive bonus.
- Simple AI: each surviving AI faction reinforces and attempts one opportunistic attack per round.
- Fortification between adjacent friendly regions.
- Configurable left-click and right-click actions, attack confirmation, visible action buttons.
- Local save/load and locally persisted mouse options where browser storage is available.
- 75% territory victory condition.

## Controls
Default:
- Left-click your region to select it.
- Left-click an adjacent enemy region to prepare an attack.
- Right-click a region to open its context menu.
- Use the inspector buttons as mouse-independent alternatives.
- Open **Optionen** to change the left/right click actions.

## Important scope and accuracy notes
This is a playable rules/UI slice, not yet the final Godot campaign build.
The hex board is an original schematic layout. Its territories and adjacency graph are hand-authored gameplay data; it is not a georeferenced map, a polygon import of Natural Earth Admin-1, or a historically verified 1800 border dataset. The 1800 political affiliations are a deliberately simplified scenario. The faction and territory list is not yet complete.
The AI is intentionally basic. It does not yet model diplomacy, supply, naval operations, strategic planning, or historical events.
The local save stores the campaign's ownership, garrisons, player faction, and turn. It is not a versioned cross-release save format.

## Next production tasks
1. Replace the schematic hex board with a custom authored regional map derived from appropriately licensed geographic source data.
2. Expand and validate the region catalogue for Europe, North Africa, and the Near East.
3. Research and document the 1 January 1800 ownership of each region, especially the Holy Roman Empire and Ottoman regencies.
4. Port the playable interactions into the Godot .NET application.
5. Add AI tests, scenario validation, versioned saves, unit sprites and battle presentation.
