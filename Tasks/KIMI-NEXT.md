# Kimi Code — Next Active Assignment

**Priority:** M1 / Strategic Map Foundation  
**Status:** Ready for implementation  
**Base branch:** `main`  
**Working branch:** `agent/m1-bavaria-gis`  
**Main project:** [NapoleonicGame](https://github.com/first-cyber-yeet/NapoleonicGame)

## Start here

1. Read the root `AGENTS.md`.
2. Read this file completely.
3. Read:
   - `Data/Maps/M1-STRATEGIC-MAP-FOUNDATION.md`
   - `Data/Maps/game-region-policy.json`
   - `Data/Maps/region-overrides.json`
   - `Data/Maps/geographic-scope.json`
   - `Data/Maps/README.md`
   - `Tools/GeoImport/README.md` if present; otherwise inspect the importer and validators in that directory.
4. Once you understand the assignment, your first user-facing response must be exactly **Wassermelone!** on its own line. Then continue the work in this same session without waiting for another prompt.

## Role boundary

You are the GIS/software implementation agent.

**You own:** inspecting and implementing data acquisition, GIS import, geometry processing, topology validation, automated tests, reproducible build integration, technical provenance, and a pull request.

**The Game Director owns:** historical research, which strategic regions should exist, period-specific regional identities, gameplay rationale, and approval of region merges/splits.

Do not make historical or gameplay decisions on behalf of the Game Director. Do not select or merge regions simply to reach the provisional 350–600 region target.

## Current repository baseline

- Natural Earth Admin-1 v5.1.1 is the modern geometric base, not an 1800 political map.
- The current campaign extent contains 2,131 source polygons across 71 modern source-country codes.
- The expanded, review-only GIS audit has passed in GitHub Actions. Its generated artifact contains the inventory, country roll-up, review queue, merge candidates, overlap review, and summary.
- The BKG VG250 WFS has been identified as a candidate source for the requested Bavarian subregions. Its exact service schema, layer names, identifiers, CRS, data currency, and geometry fit have **not** yet been verified.
- The overrides file records the proposed grouping:
  - Altbayern = Oberbayern + Niederbayern + Oberpfalz
  - Franken = Oberfranken + Mittelfranken + Unterfranken
  - Schwaben = Regierungsbezirk Schwaben
- These are modern, pragmatic game-geography groupings. They are not claimed to reconstruct Bavaria's exact historical borders or sovereignty in 1800.
- The browser alpha and current campaign-map data must remain functional and unchanged by this GIS task.

## Active task: verify and implement the Bavaria geometry source

### A. Verify BKG VG250 before coding against assumptions

1. Inspect the official BKG VG250 product documentation and WFS capabilities.
2. Discover the actual feature type/layer for Regierungsbezirke from service metadata. Do not guess its name.
3. Inspect the feature schema, stable identifiers, name fields, geometry field, CRS and supported output formats.
4. Confirm the current dataset date/version and the exact DL-DE BY 2.0 attribution text.
5. Query the seven Bavarian Regierungsbezirke and record the actual provider identifiers and names.
6. If the endpoint is inaccessible, the schema is ambiguous, or the licence/source date cannot be verified, stop that substep and document the blocker. Never fabricate a response or source identifier.

### B. Build a reproducible importer

1. Implement a focused importer under `Tools/GeoImport/` that retrieves or reads the verified BKG data.
2. Make the data source reproducible: record provider, product, dataset date/version, retrieval date, request parameters, CRS, licence, required attribution, and a SHA-256 hash of the raw response or source snapshot.
3. Do not make a CI build silently depend on an unstable live WFS response. Prefer a documented pinned source snapshot or an explicit fetch-and-verify step with a clear failure mode.
4. Reproject to the campaign's established CRS only where required by the existing pipeline. Preserve source geometry and source identifiers in provenance.
5. Aggregate the seven Regierungsbezirke into the three stable game IDs already specified in `region-overrides.json`.
6. Write generated geometry to the build output (for example `build/bavaria-game-regions.geojson`) unless repository conventions justify a small, versioned source manifest. Do not commit generated build files unnecessarily.
7. Retain the original Natural Earth Bavaria source ID and the BKG feature IDs used to derive every child region.

### C. Validate geometry rigorously

Add tests/validation for:

- All seven expected Regierungsbezirke were found exactly once.
- All source geometries are non-empty and valid after any documented repair.
- The three output regions have the required stable IDs and are individually valid.
- No unintended overlap between Altbayern, Franken and Schwaben.
- Their union is compared with the parent Bavaria polygon and the discrepancy is quantified.
- Any gap or boundary mismatch caused by differences between BKG VG250 and Natural Earth is reported; do not silently snap, stretch, hand-edit or conceal it.
- Output coordinate system, bounds, properties and provenance are correct.
- Repeated runs from the pinned input produce deterministic output.

The Natural Earth parent and BKG VG250 are at different mapping scales. Do not force exact equality if the source datasets genuinely differ. Report the measured symmetric difference and propose a technically sound resolution for review.

### D. Integrate and document

1. Add the importer and validators to the appropriate GIS workflow.
2. Ensure failures are explicit and diagnostics identify the offending feature.
3. Update `Data/Maps/README.md`, the M1 document, and override metadata with verified source identifiers and measured results.
4. Keep status as pending/unapproved until geometry validation and Game Director review are complete.
5. Do not update political ownership or the 1800 scenario from modern BKG fields.
6. Do not modify the browser alpha's 2,131 campaign polygons or owners in this task.

## Deliverables

Open a pull request from `agent/m1-bavaria-gis` into `main`, containing:

- Verified BKG source metadata and exact layer/schema/feature identifiers.
- Reproducible importer and pinned-source strategy.
- Three generated Bavaria game-region geometries.
- Automated geometry, topology, provenance and deterministic-output tests.
- CI workflow integration.
- A concise validation report including the measured Bavaria parent/child union difference.
- Clear unresolved questions and any source/license limitations.

## Acceptance criteria

This assignment is complete only when:

- The source and licence have been verified against official BKG documentation.
- The seven input geometries and their identifiers are source-backed.
- The three derived regions pass all geometry/topology checks or have clearly documented source-boundary discrepancies awaiting review.
- The process is repeatable and does not rely on an unpinned live response.
- Existing GIS, .NET and browser-alpha checks remain green.
- The pull request contains no speculative historical boundaries, unapproved province merges, or changes to scenario ownership.

## Explicitly out of scope for this task

- Curating all 350–600 strategic regions.
- Merging the United Kingdom, Slovenia, Latvia, Malta, North Macedonia or other source-country units.
- Adding or redrawing Palestine/Levant, microstate or Holy Roman Empire geometry.
- Historical sovereignty/control data for 1800.
- Godot campaign-map migration or battle presentation.

Those require a separate historical/strategic region catalogue from the Game Director.

## Final report format

In the PR description, report:

1. What BKG service and layer were actually used.
2. Dataset date/version and licence/attribution.
3. Seven source feature IDs/names.
4. Three output game-region IDs.
5. Validity, overlap, gap and symmetric-difference measurements.
6. Commands/tests/workflows run and their actual results.
7. Remaining blockers for Game Director review.
