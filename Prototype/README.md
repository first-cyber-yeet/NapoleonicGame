# Mission 1 — playable regional campaign prototype

Open `mission-1.html` in Firefox, Chrome, or Edge. Keep `mission-1.js`, `map-data.js`, and `scenario-1800.js` in the same folder. Map geometry and political ownership are deliberately separate files.

## Included in this slice
- Campaign start date displayed as 1 January 1800.
- Europe, North Africa, and Near East campaign board.
- 43 hand-authored hex territories, including separate Altbayern, Franken, and Schwaben.
- Fourteen selectable starting factions with separate ownership colours.
- Troop garrisons and faction strength overview.
- Risk-style turn loop, minimum-three reinforcements, deployment, adjacency-based attacks, dice comparison, defender wins ties, capture and advance.
- Mountain/highland defensive bonus.
- Simple AI, fortification, configurable mouse actions, local save/load and 75% territory victory condition.

## New: Natural Earth polygon QA viewer
The imported geometry is now available as a separate geographic preview; it does not replace the playable hex prototype yet.

1. Download the `natural-earth-polygon-map` artifact from the [latest polygon workflow](https://github.com/first-cyber-yeet/NapoleonicGame/actions/workflows/build-polygon-map.yml).
2. Create a `build` folder in the repository root and extract `europe-north-africa-near-east.geojson` and `polygon-map-summary.json` into it.
3. Start a local server from the repository root: `python -m http.server 8000`.
4. Open `http://localhost:8000/Prototype/polygon-map.html`.

The preview draws Natural Earth Admin-1 polygons with a Lambert azimuthal equal-area display projection. Click a polygon to inspect its source attributes. It is a geometry QA view only: no 1800 ownership, game-region merges, sea adjacency, or combat state is connected.

## Controls for the playable hex prototype
- Left-click your region to select it.
- Left-click an adjacent enemy region to prepare an attack.
- Right-click a region to open its context menu.
- Use the inspector buttons as mouse-independent alternatives.
- Open **Optionen** to change the left/right click actions.

## Important scope and accuracy notes
The Natural Earth import is a modern geometric base, not a historically accurate 1800 map. The current scoped build contains 2,083 polygons from 70 countries and 5,317 shared-border adjacency links. Nineteen polygons have no land neighbor; most are island groups or disconnected territories and need sea-lane rules or documented exceptions.

The playable 43-hex board remains an original schematic rules/UI slice. It is not the final polygon map. Political affiliations on 1 January 1800 remain separate scenario data and require historical review. The Godot application still does not contain a playable polygon campaign.

## Next production tasks
1. Curate the 2,083 source polygons into a practical game-region count.
2. Resolve missing microstates, special territories and edge cases.
3. Source/author valid child polygons for Altbayern, Franken and Schwaben.
4. Map historical ownership on 1 January 1800 independently of modern borders.
5. Port the polygon map and campaign interactions into Godot .NET.
6. Add sea routes, AI tests, versioned saves, selectable units and animated battles.
