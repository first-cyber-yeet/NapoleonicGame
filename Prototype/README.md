# Napoleonic Conquest — Browser Campaign Alpha

## Start
Extract the package and open `mission-1.html` in Firefox, Chrome or Edge. Keep `mission-1.html`, `mission-1.js`, `map-data.js`, and `scenario-1800.js` together. No server or installation is required.

## New campaign setup
The title menu now has separate actions for New Campaign, Continue, Options, and Commands & Controls. New Campaign opens a setup screen where you select your player faction and enable/disable AI opponents. The selected faction is locked when the campaign starts.

## Campaign controls
- **Reinforcement pool:** shown persistently in the top bar and in the Region Inspector. Each player turn grants at least 3 reinforcements, or one per three owned regions (rounded down), whichever is higher.
- **Deploy:** select one of your own regions, enter a quantity in the deploy field, and click `Truppen einsetzen`. The amount is deducted from the pool and added to that region's garrison. You cannot deploy more than the remaining pool.
- **Attack:** select an owned region and click an adjacent enemy region, or use `Angriff vorbereiten`. The attack dialog shows dice and terrain modifier. Defender wins ties.
- **Fortify:** select an owned region and click `Truppen verlegen`. Half of the movable force (rounded down) moves to the weakest friendly adjacent region; the source always retains at least one battalion.
- **End turn:** enabled AI factions receive reinforcements and make one opportunistic attack each.
- **Map:** left-click selects/attacks; right-click opens context menu by default; wheel zooms; middle mouse drag pans.
- **Save/load:** local browser storage; saves include faction selection, enabled opponents, garrisons, ownership, turn and unused reinforcement pool.

## Options and keyboard
Options include UI click-tone volume, three visual quality presets, region-name and troop-count visibility, attack confirmation, left/right mouse actions, and editable keyboard shortcuts. Defaults: S cycle through owned regions, A prepare attack, D deploy the entered quantity, F fortify, Enter end turn, Escape save and return to menu. The volume control affects short interface tones only; there is no music or battle soundtrack in this alpha.

## Scope and limitations
This is a 43-region schematic campaign board with 20 factions, not the final geographical campaign map. The 2,083 Natural Earth Admin-1 polygons remain a separate source/QA layer and are not yet the playable campaign regions. The 1800 scenario is simplified and not fully historically verified. The native Godot application still has a polygon QA viewer rather than this complete campaign UI. Manual browser QA and Godot runtime QA are still required.