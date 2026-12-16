# M1 — Strategic Map Foundation

## Purpose

Turn the imported Natural Earth Admin-1 layer into a reviewable, traceable inventory for a historically inspired campaign map. This milestone does not claim that modern administrative polygons are 1800 borders and does not silently alter geometry.

## Current baseline

The geographic alpha currently validates 2,131 source polygons across 71 modern source-country codes. That layer is an import baseline, not an approved strategic-region catalogue. The campaign design target of 350–600 playable regions remains provisional until curation and playtesting.

## Audit outputs

The GIS workflow generates these files under `build/region-audit/`:

- `regions.csv`: one row per imported source polygon, stable ID, source code, name, modern source country, area, geometry type/parts, land-neighbor count, representative point and review flags.
- `countries.csv`: source polygon counts, total area and review-flag counts by modern source-country code.
- `review-queue.csv`: all polygons with one or more review flags.
- `merge-candidates.json`: same-country adjacent small-polygon pairs, ranked by combined area; candidates are not merge instructions.
- `overlap-review.json`: polygon pairs with at least 1 km² material overlap, for source-topology inspection.
- `summary.json`: source/version/hash, extent, aggregate review counts, limitations and confirmation that no automatic edits occurred.

## Review flags and interpretation

- Small and very small: inspect strategic identity and legibility; do not merge on area alone.
- No land neighbor: check island status and add an explicit sea lane or documented isolation exception in the game layer.
- High connectivity: inspect borders, chokepoints and whether the source geometry creates an implausible movement graph.
- Large region: consider a split only when defensible geometry and gameplay justify it.
- Multipart geometry: inspect islands and disconnected enclaves; preserve them unless there is a reason to separate them.
- Campaign-extent edge: inspect because the source geometry was clipped at the campaign boundary; the flag is not automatically an error.
- Material overlap: inspect source topology and provenance before changing anything.

The audit cannot prove historical completeness or identify every missing polity from Natural Earth alone. Missing-coverage work therefore needs a separately maintained historical/geographic reference catalogue.

## Explicit coverage review queue

1. **Bavaria:** split the modern Bavaria source polygon into Altbayern, Franken and Schwaben only after obtaining openly licensed regional boundaries or documenting a project-authored trace. Validate that children cover the parent without unintended overlap or gaps. Keep the override at `geometry-required` until then.
2. **Microstates and enclaves:** individually check Andorra, Liechtenstein, Monaco, San Marino, Vatican City, Malta, free cities, ecclesiastical territories and enclaves against source coverage. Do not invent polygons where the source has none.
3. **Palestine and the Levant:** decide which historically appropriate localities or administrative units are needed for the campaign and identify a traceable open geometry source.
4. **North African and Saharan fringe:** review the southern campaign edge, western Sahara/Mauritania and Nile/Sahel fringe for meaningful coverage and cut-off geometry.
5. **Islands and sea lanes:** review Mediterranean, North Atlantic, Baltic, Aegean and Red Sea islands; distinguish legitimate islands from accidental disconnected fragments.
6. **Central/Eastern Europe:** check historical strategic units not represented by modern Admin-1 divisions, including partitioned Polish lands and the patchwork of the Holy Roman Empire. Political authority remains scenario metadata, not geometry ownership.

## First generated audit — 16 December 2026

The pinned-source workflow completed successfully and generated this baseline:

- 2,131 source polygons across 71 modern source-country codes.
- 1,319 polygons have at least one review flag.
- 960 polygons are below 1,500 km²; 534 are below 250 km².
- 55 polygons exceed 100,000 km².
- 203 geometries are multipart; 19 have no land neighbor.
- 13 geometries touch the campaign extent edge and need clipping review.
- No polygon pair has a material overlap of at least 1 km².
- 2,344 same-country adjacent pairs meet the purely geometric 5,000 km² combined-area triage threshold. No merges or splits were applied.

The per-country roll-up exposes substantial modern administrative over-segmentation. Examples include the United Kingdom (232 source polygons, 181 below 1,500 km²), Slovenia (193, all 193 below 1,500 km²), Latvia (119, 110 below 1,500 km²), Malta (68, all 68 below 1,500 km²) and North Macedonia (84, all 84 below 1,500 km²). These figures are not a ranking of historical provinces; they identify where the modern source's administrative granularity is unsuitable as a one-polygon/one-game-region rule.

### Curation order derived from the audit

1. **Source-granularity reduction:** review Malta, Slovenia, North Macedonia, Latvia, the United Kingdom and Liechtenstein first. Their modern source units are too numerous or too small to carry directly into the strategic map. Build historically meaningful game regions rather than simply merging the smallest neighboring polygons.
2. **Microstate policy:** Andorra, Liechtenstein, Monaco, San Marino and Vatican City need explicit treatment. Natural Earth does contain some of these as multiple tiny Admin-1 records; that does not make those records sensible playable provinces.
3. **Island and sea-lane pass:** inspect all 19 no-land-neighbor features and the multipart geometries. Separate geometry connectivity from movement connectivity.
4. **Large-region pass:** inspect the 55 large polygons for strategically justified splits, with sourced boundaries only.
5. **Extent-edge pass:** inspect the 13 clipped features before finalizing the campaign frame.
6. **Historical coverage pass:** resolve Bavaria's three requested game regions, Palestine/Levant, partitioned Polish lands and the Holy Roman Empire's patchwork against separate historical reference material.

### Bavaria geometry source identified

A suitable open source candidate has been identified: the BKG VG250 Web Feature Service, which provides the administrative hierarchy down to Regierungsbezirke. It is published under the German attribution license dl-de/by-2.0 and requires a visible BKG attribution. The proposed aggregation is Oberbayern + Niederbayern + Oberpfalz = Altbayern; Oberfranken + Mittelfranken + Unterfranken = Franken; Schwaben = Schwaben. This is a practical geographic/game-region division, not a reconstruction of 1800 borders. The override records the source, grouping and caveats, but remains unimported until the WFS layer schema, feature identifiers, CRS and geometry validation are checked. <https://gdz.bkg.bund.de/index.php/default/wfs-verwaltungsgebiete-1-250-000-stand-01-01-wfs-vg250.html>

The first audit artifact initially showed only the 500 smallest merge candidates. The pipeline has since been adjusted to retain the complete candidate set (the current dataset has 2,344) so review is not biased toward Malta and Slovenia merely because their municipal polygons are exceptionally small.

## Acceptance gates

- Every retained strategic region has a stable ID, source feature IDs, geometry provenance and a curation rationale.
- Every split has traceable boundary provenance and passes coverage, overlap and gap checks within a documented tolerance.
- Every merge records all source IDs and a historical/gameplay rationale; no area-only merges.
- Every disconnected region has an explicit sea-lane connection or a documented exception.
- The curated map has symmetric, valid adjacency and passes map-preview review.
- Historical authority/controller metadata is kept separate from modern geometry.
- The browser alpha remains usable while curation proceeds; native Godot campaign integration waits until the strategic-region catalogue is stable.

## Current status

The expanded audit pipeline is implemented. Its numerical outputs are generated by CI from the pinned source archive and should be read from that workflow artifact, not copied from stale local notes. The historical coverage queue and Bavaria geometry remain open review work; M1 is not complete until those decisions are documented and the curated catalogue passes validation.


## Historical region catalogue — Game Director workstream

The first six researched region tranches is available in [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md) and its structured counterpart [historical-region-catalogue.json](historical-region-catalogue.json). It currently contains 153 candidate concepts spanning the HRE framework, Bavarian geographic groupings, Prussian partition lands, Habsburg composite lands and the Batavian Republic's 1798 departments. These are candidate identities, not approved polygons or ownership assignments.

The most important correction is that **Franken and Schwaben are not single Bavarian political possessions on 1 January 1800**. Both broad geographic labels cover multiple imperial estates. The Bavarian BKG split may be retained as a map-geography abstraction, but a historically accurate scenario needs internal ownership regions or an explicitly declared simplification. Max IV Joseph succeeded Karl Theodor in 1799; Innviertel had been ceded to Austria in 1779; the major Franconian/Swabian mediatizations occurred after the start date, chiefly 1803–1806. Political control must remain separate from modern geometry.


The first tranche also distinguishes the Habsburg Dalmatian coast from the Austrian Venetian mainland settlement. Article VI of the Treaty of Campo Formio (17 October 1797) transferred Venice, Istria, Dalmatia and specified other Venetian possessions to Austria, while the treaty's Adige/Po line left other former Venetian territories to the Cisalpine Republic. See the [treaty text, Article VI](https://documentsdedroitinternational.fr/ressources/TdP/1797-10-17-TraitedeCampo-Formio.pdf).


The second researched tranche adds 22 Italian and eastern Adriatic/Ionian candidates. It documents several date-sensitive control states: Austrian administration in Lombardy (May 1799–31 May 1800), continued Ligurian Republic institutions until June 1800, Lucca's Austrian regency until 8 July 1800, Tuscany's provisional government for Ferdinand III through 15 October 1800, and the French garrison/blockade of Malta until September 1800. These are separate from geometry ownership and require valid-date controller records. See [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md).


The third tranche adds 25 candidates: strategic groupings of Metropolitan France's 1800 departments, all nine French departments in the annexed Low Countries, and the four departments of the left-bank Rhineland. The key distinction is that the Austrian Netherlands and Liège territories had been annexed in 1795, while the left-bank Rhineland was under French occupation and French-style administration in 1800 but its formal de jure annexation followed the Treaty of Lunéville in 1801. See [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md).


The fourth tranche adds 25 Iberian candidates: late-eighteenth-century Spanish provincial/intendancy groupings, Portugal's six historic provinces, the Azores and Madeira, and Gibraltar. It records that Olivenza remained Portuguese on 1 January 1800 and only passed to Spain after the 1801 War of the Oranges/Treaty of Badajoz. See [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md).


The fifth tranche adds 15 Scandinavian and Baltic candidates. A key correction is that Finland was part of the Swedish realm in 1800, not an independent state or a Russian Grand Duchy. Estonia and Livonia had been ceded to Russia in 1721; Courland entered the Russian Empire in 1795. Schleswig is distinguished from Holstein, which remained a fief of the Holy Roman Empire until 1806. See [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md).


The sixth tranche adds 13 North African and Egyptian candidates. It distinguishes Morocco's Alaouite sultanate, the Regency of Algiers and its three beyliks, Hammuda Pasha's Regency of Tunis, the semi-autonomous Karamanli domains in Tripolitania/Cyrenaica, contested Fezzan and the French-occupied Egyptian theatre. Ottoman de jure claims, local dynastic authority and de facto military occupation remain separate. See [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md).
