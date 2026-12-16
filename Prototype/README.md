# Napoleonic Conquest — browser alpha

## Download and start the test game

The browser alpha is packaged automatically by GitHub Actions:

1. Open the [Build browser alpha workflow](https://github.com/first-cyber-yeet/NapoleonicGame/actions/workflows/build-alpha.yml).
2. Open the latest successful run.
3. Download the artifact **napoleonic-conquest-browser-alpha**.
4. Extract napoleonic-conquest-alpha.zip and open mission-1.html in Firefox, Chrome or Edge.

Alternatively, download the repository ZIP and open mission-1.html from its Prototype folder.

## What you can test

- 43 hand-authored schematic regions for Europe, North Africa and the Near East.
- 20 selectable factions, including France, Great Britain, Austria, Prussia, Bavaria, Russia and the Ottoman Empire.
- Reinforcements, deployment, adjacency-based attacks, dice combat, captures and troop movement.
- Mountain/highland defensive bonus, simple AI turns, fortification and 75% territory victory.
- Configurable left/right mouse actions, local save/load, battle log and faction overview.

## Controls

- Left-click your region to select it.
- With one of your regions selected, left-click an adjacent enemy region to prepare an attack.
- Right-click a region for its context menu.
- Mouse wheel zooms; middle mouse button pans.
- Use the inspector buttons as alternatives to mouse gestures.

## Accuracy and scope

This is an early browser alpha for testing the turn loop and basic combat. It is not a finished game and does not use the 2,083 Natural Earth polygons as its live campaign map. The 43-hex board is schematic; borders and the 1 January 1800 ownership scenario are simplified. The historical research checklist is in Data/Scenarios/1800-01-01-RESEARCH.md.

The Godot application still needs the production map renderer, scenario integration and runtime QA. See Data/Maps/game-region-policy.json for the region curation policy. The audit tool proposes candidate merges but never applies them automatically.
