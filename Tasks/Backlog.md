# Backlog

## Section 1 — playable regional campaign slice
- [x] TASK-010: Lock the campaign date, extent, region model and map licensing policy.
- [x] TASK-011: Implement engine-independent campaign state, garrisons, deployment, turns and attack/capture rules.
- [ ] TASK-012: Build the curated Europe–North Africa–Near East game-region layer from the Natural Earth geometry base.
- [x] TASK-012A: Import pinned Natural Earth v5.1.1 polygons with an explicit 70-country geographic scope, clipping, stable IDs, land adjacency and a generated GeoJSON artifact (2,083 polygons validated).
- [x] TASK-012B: Add geometry/adjacency validation, isolate-region audit, and a projected SVG QA viewer using Lambert azimuthal equal-area.
- [ ] TASK-012C: Resolve missing microstates and disputed/coastal edge cases; create source-backed Bavarian splits and curated gameplay merges; validate final region catalogue.
- [ ] TASK-013: Author and historically validate the 1800 faction ownership scenario separately from modern region geometry.
- [ ] TASK-014: Build the production Godot regional map view with pan, zoom, hover and selected-region styling.
- [ ] TASK-015: Build production Godot region inspector, faction overview, reinforcement panel and attack confirmation.
- [ ] TASK-016: Add configurable mouse bindings and keyboard alternatives to the Godot application.
- [ ] TASK-017: Connect the Godot map interactions to campaign domain state.
- [ ] TASK-018: Implement tested AI turns and campaign victory conditions in the domain layer.
- [ ] TASK-019: Implement versioned save/load and scenario validation.
- [x] TASK-020: Add standalone browser playable slice with regional selection, Risk-style combat, reinforcements, basic AI, options and local save/load.
- [x] TASK-021: Add Node syntax validation for the browser prototype to GitHub Actions.

## Existing foundation
- [x] TASK-001A: Configure Godot 4.8 .NET / .NET 10 and compile in GitHub Actions.
- [ ] TASK-001B: Open the project in the Godot .NET editor and launch the main scene.
- [x] TASK-002: Add deterministic domain tests for Risk-style dice combat.
- [x] TASK-004A: Create the first Godot main-menu scene.

## Later — units and battle presentation
- [x] TASK-030: Establish a data-driven unit asset catalogue and first placeholder sprite atlas (historical uniform refinement remains open).
- [ ] TASK-031: Add selectable unit stacks and visual selection states.
- [ ] TASK-032: Add historical battlefield scenes and automatic combat animations (formation, musket volley, reload, bayonet charge, cavalry, artillery).
- [ ] TASK-033: Add audio, campaign polish, accessibility and performance testing.

## Later — strategic systems
- [ ] TASK-040: Diplomacy and alliances.
- [ ] TASK-041: Supply and attrition.
- [ ] TASK-042: Naval movement and sea control.
- [ ] TASK-043: Historical events and scenario progression.
