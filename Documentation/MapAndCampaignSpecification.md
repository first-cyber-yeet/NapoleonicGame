# Map & Campaign Specification — Development Section 1

## Locked design decisions
- Campaign start date: **1800-01-01**.
- Playable extent: **Europe, North Africa, and the Near East**.
- Political factions represent the historical situation at the start date.
- Playable regions use modern or recognisable regional geography where useful (for example Altbayern, Franken, and Schwaben remain separate regions).
- The borders and region selection are a gameplay abstraction, not a claim that modern administrative borders existed in 1800.

## Geographic data and rights
The project will not copy a proprietary historical map image. The preferred geographic base is Natural Earth vector data, whose published terms place its vector and raster data in the public domain, including commercial reuse and modification. Its Admin-1 layer contains more than 4,500 modern internal administrative divisions.

Natural Earth is a geographic source, not a historical political map. We will use it as a geometric reference, then create our own game-specific region layer:
1. Select and combine modern administrative polygons into playable macro-regions.
2. Draw and edit our own region boundaries where modern divisions do not fit the game (e.g. Altbayern, Franken, Schwaben).
3. Store the campaign's 1800 political owner separately from modern geography.
4. Maintain stable internal IDs, adjacency, terrain, map labels, and historical notes.
5. Keep source provenance and transformation notes for every imported geometry.

The authored game layer, faction mapping, balancing, labels, UI and art direction will be maintained in this repository. Natural Earth source geometry remains public domain; we do not claim exclusive ownership over that underlying public-domain material.

Do not use Eurostat/GISCO administrative boundary downloads as the default source for a commercial release without separate permission: the published GISCO terms shown for these data prohibit commercial use unless a separate licence is arranged.

## Data model
Every playable region needs:
- stable ID and display name
- geometry reference (GeoJSON or equivalent)
- modern parent/administrative source, if applicable
- 1800 starting faction ID
- terrain type and defensive modifier
- neighbour IDs (symmetric graph; sea routes explicitly tagged)
- capital/important settlement markers where appropriate
- provenance, source version, and confidence note

Political ownership must never be inferred from modern borders. The 1800 faction setup is a separate scenario file.

## First map scope
The map viewport includes Europe, North Africa and the Near East. It is not limited to today's EU. Include the Ottoman domains and North African polities as distinct political actors where supported by the 1800 scenario research. The Holy Roman Empire remains in existence on the start date; German states must not be collapsed into a single Germany.

The first content pass should use a manageable playable subset, then expand toward the available Admin-1 coverage. The 4,500+ source polygons are a source pool, not a requirement to make every polygon a playable territory.

## Risk-like campaign rules
- One turn at a time; active faction owns the command phase.
- Minimum 3 reinforcements per turn, otherwise one battalion per three owned regions (rounded down).
- Reinforcements are manually deployed to owned regions.
- Attack only an adjacent enemy region; source must retain at least one battalion.
- Attacker rolls up to 3 dice; defender rolls up to 2; compare highest first; defender wins ties.
- Terrain/faction bonuses are explicit integer modifiers and are applied before comparison.
- A region changes owner only when its garrison reaches zero.
- On capture, the surviving attacking force advances while one battalion remains in the source region.
- The initial rules engine is deterministic from supplied dice, so UI animation cannot alter the outcome.
- AI turns, diplomacy, supply, naval warfare and historical events are separate later tasks.

## Mouse and UI interaction contract
- Left click: select a region; a second left click on an adjacent enemy region opens attack confirmation.
- Right click: context action on the selected region (default: open region action menu; when a friendly adjacent target is clicked, offer fortify/move).
- The controls must be configurable in Options. Do not hard-code left/right mouse semantics into the domain layer.
- Show a persistent legend: left-click selection, right-click context menu, current phase, selected region, owner, garrison, terrain, and available reinforcements.
- Attack confirmation must show dice counts, modifiers, and the fact that the defender wins ties.
- Provide an accessibility alternative for every mouse action via visible UI buttons and keyboard navigation.
- Store input bindings in a settings resource and restore safe defaults on reset.

## Validation gates
- Domain rules have unit tests.
- Region IDs are unique; owners exist; every adjacency points to an existing region and is symmetric.
- Geometry is valid and does not produce empty polygons.
- Map data has explicit provenance and licensing notes.
- No visual animation is allowed to mutate campaign state.
