# Backlog

## Section 1 — playable regional campaign slice

- [x] TASK-010: Lock campaign date, extent, region model and map licensing policy.
- [x] TASK-011: Implement engine-independent campaign state, garrisons, deployment, turns and attack/capture rules.
- [ ] TASK-012: Build the curated Europe–North Africa–Near East game-region layer. The modern source inventory and GIS review pipeline are complete; strategic curation remains open.
- [x] TASK-012A: Import pinned Natural Earth v5.1.1 polygons for the explicit 71-country geographic scope, clipping, stable IDs and land adjacency (2,131 source polygons in the current baseline).
- [x] TASK-012B: Add geometry/adjacency validation, isolate-region audit and projected SVG QA viewer using Lambert azimuthal equal-area.
- [ ] TASK-012C: Resolve source-backed Bavarian splits, missing microstates, disputed/coastal edge cases and historically justified gameplay merges. No production geometry is approved yet.
- [x] TASK-012D: Add geodesic area, neighbor-count, geometry-part, extent-edge and overlap review; publish human-review-only merge candidates and country roll-ups.
- [ ] TASK-013: Author and historically validate the 1800 faction authority/controller scenario separately from modern region geometry.
- [x] TASK-014A: Add a native Godot polygon-map QA viewer with Lambert equal-area projection, hover/selection, inspector, zoom and pan.
- [ ] TASK-014: Refine the Godot regional map into the production campaign map after curated strategic regions and political ownership are available.
- [ ] TASK-015: Build production Godot region inspector, faction overview, reinforcement panel and attack confirmation.
- [ ] TASK-016: Add configurable mouse bindings and keyboard alternatives to the Godot application.
- [ ] TASK-017: Connect Godot map interactions to campaign domain state.
- [ ] TASK-018: Implement tested AI turns and campaign victory conditions in the domain layer.
- [ ] TASK-019: Implement versioned save/load and scenario validation.
- [x] TASK-020: Add standalone browser playable slice with regional selection, Risk-style combat, reinforcements, basic AI, options and local save/load.
- [x] TASK-021: Add Node syntax validation for the browser prototype to GitHub Actions.
- [x] TASK-022: Package the browser alpha as a downloadable GitHub Actions artifact.

## M1 — active delegated GIS work

- [ ] M1-KIMI-01: Verify official BKG VG250 WFS metadata, layer schema, source identifiers, dataset version, CRS and licence.
- [ ] M1-KIMI-02: Implement reproducible, pinned import of the seven Bavarian Regierungsbezirke.
- [ ] M1-KIMI-03: Derive Altbayern, Franken and Schwaben with complete provenance and stable game-region IDs.
- [ ] M1-KIMI-04: Validate geometry validity, overlaps, gaps, parent/child union difference and deterministic output.
- [ ] M1-KIMI-05: Integrate importer/tests into GIS CI and submit a pull request for Game Director review.
- [ ] M1-DIRECTOR-01: Build the historically researched strategic-region catalogue for Europe, North Africa and the Near East. First researched Central Europe tranche (153 candidate concepts) is published in `Data/Maps/historical-region-catalogue.json`; further regional tranches and geometry/control review remain open.
- [ ] M1-DIRECTOR-02: Resolve historical identities, missing coverage and merge/split decisions before any further production curation. Key open issue: distinguish geographic labels Franken/Schwaben from the fragmented 1800 political territories.
- [ ] M1-DIRECTOR-03: Continue researched regional catalogues for France/Low Countries, Iberia, Scandinavia, North Africa and the Levant; Italy/eastern Adriatic second tranche (22 candidates) and France/Low Countries/Rhineland third tranche (25 candidates) and Iberian fourth tranche (25 candidates) and Scandinavian/Baltic fifth tranche (15 candidates) and North Africa/Egypt sixth tranche (13 candidates) are drafted; cite dated sources and keep political control separate.

Active implementation instructions: [Kimi Code — Next Active Assignment](KIMI-NEXT.md). Game Director research: [GAME-DIRECTOR-NEXT.md](GAME-DIRECTOR-NEXT.md). General agent rules: [AGENTS.md](../AGENTS.md).

## Visual design and battle presentation — Claude work area

- [ ] ART-001: Establish production art direction, palette tokens, resolution, pixel grid and asset conventions.
- [ ] ART-002: Create a sourced 1800 faction visual identity sheet for all 20 scenario factions.
- [ ] ART-003: Build detailed infantry/officer/weapon/bayonet/flag assets for the first two opposing factions.
- [ ] ART-004: Create cavalry, artillery, command, equipment and army representation assets.
- [ ] ART-005: Create modular battlefield terrain, props, smoke, dust and impact effects.
- [ ] ART-006: Implement event-driven Godot battle presentation and the infantry volley/reload vertical slice.
- [ ] ART-007: Add artillery and cavalry presentation sequences.
- [ ] ART-008: Create reusable campaign/battle UI kit and style the main menu without removing the map QA screen.
- [ ] ART-009: Add asset manifest validation, contact sheets, scene checks and visual QA report.

Active implementation instructions: [Claude — Visual Design & Battle Animations](CLAUDE-NEXT.md). Art direction: [Art Direction — Battle Visuals](../Documentation/ArtDirection-BattleVisuals.md).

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
