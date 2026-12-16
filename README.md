# Napoleonic Conquest

A turn-based grand-strategy game set in the Napoleonic era, built with Godot 4.8 .NET and C#.

## Locked campaign direction

- Start date: **1 January 1800**
- Map extent: **Europe, North Africa, and the Near East**
- Political factions represent the historical start date.
- Playable regions are based on modern or recognisable regional geography, with custom game groupings where useful (for example Altbayern, Franken, and Schwaben).
- Historical politics and modern region geometry are separate datasets.

## Playable prototype

A standalone browser campaign slice is available in [`Prototype/mission-1.html`](Prototype/mission-1.html). See [`Prototype/README.md`](Prototype/README.md) for controls and limitations. It includes a schematic 43-region board, 19 factions, Risk-style combat, a basic AI round, adjustable mouse actions, and local save/load. This is a prototype, not yet the final geographic map or Godot application UI.

## Current foundation

The repository contains:
- A native Godot .NET project and first main-menu scene.
- An engine-independent domain library.
- Deterministic Risk-style dice combat.
- A campaign state model for ownership, garrisons, reinforcements, faction turns, adjacency validation, attacks and captures.
- Unit tests for combat and campaign rules.

The native Godot application still contains only its starter menu; the playable rules/UI slice currently runs in the standalone browser prototype. The Godot map UI, production geographic data, fully researched 1800 scenario, advanced AI, and integrated unit/battle presentation remain open.

## Geographic data and licensing

The planned base geometry source is Natural Earth 1:10m vector data. Natural Earth states that its vector and raster data are public domain and may be modified and used commercially. The project will create its own game-specific regional layer, political ownership scenario, names, adjacency graph, balancing and visual style.

We do not claim exclusive ownership of the underlying Natural Earth public-domain geometry. See [Map & Campaign Specification](Documentation/MapAndCampaignSpecification.md) for the data model and provenance policy.

## Requirements

- Godot 4.8 .NET edition
- .NET 10 SDK

Open `project.godot` with the Godot .NET editor. The Godot application project is `NapoleonicConquest.csproj`; the full solution is `NapoleonicConquest.sln`.

## Architecture

- `src/Napoleonic.Domain`: engine-independent campaign state and rules
- `src/Napoleonic.Godot`: Godot application scripts and scenes
- `Tests/Napoleonic.Domain.Tests`: automated domain tests

## Project documentation

- [Architecture](Documentation/Architecture.md)
- [Agent Rules](Documentation/AgentRules.md)
- [Map & Campaign Specification](Documentation/MapAndCampaignSpecification.md)
- [Historical Scenario Notes — 1 January 1800](Documentation/HistoricalScenario-1800-01-01.md)
- [Portable Map and Scenario Data](Data/README.md)
- [Unit Asset Library](Assets/README.md)
- [Backlog](Tasks/Backlog.md)
- [Section 1 QA Report](Documentation/QAReports/SECTION-1-DOMAIN.md)
- [Mission 1 Browser QA Report](Documentation/QAReports/MISSION-1-BROWSER.md)
