# Game Director — Active Workstream

**Owner:** Game Director (ChatGPT)  
**Branch:** `agent/game-director-historical-regions`  
**Current milestone:** M1 — Strategic Map Foundation  
**Current catalogue:** `Data/Maps/historical-region-catalogue.json` (version 0.2.0)  
**Status:** Draft historical concept catalogue; not approved production geometry or political ownership.

## Responsibility

This workstream owns historical research, strategic-region identity, campaign-scale decisions, historical control-model design, and final acceptance of the curated map.

It does not own the GIS importer, geometric processing, battlefield art, unit assets or animation code. Those remain with Kimi Code and Claude in their own branches.

## Existing work

A first researched catalogue now contains 75 unique candidate region concepts and 34 source records. It covers:

- Central Europe and the Holy Roman Empire's territorial framework.
- Bavaria's modern game-geography groupings and the 1800 political patchwork behind Franken/Schwaben.
- Prussian territorial growth and all three Polish partitions.
- Habsburg hereditary lands, Bohemian and Hungarian crown lands, Galicia/Bukovina, the Military Frontier and Adriatic lands.
- The eight Batavian Republic departments defined by the 1798 Staatsregeling.
- Italian states and the 1799–1800 restoration/occupation situation.
- Selected eastern Adriatic and Ionian theatres.

Read:
- `Data/Maps/HISTORICAL-REGION-CATALOGUE.md`
- `Data/Maps/historical-region-catalogue.json`
- `Data/Scenarios/1800-01-01-RESEARCH.md`
- `Data/Maps/M1-STRATEGIC-MAP-FOUNDATION.md`

The structured register was checked for unique region IDs and valid source references. Only the Bavarian Natural Earth parent ID `deu-1591` is currently recorded as a verified source feature ID; other possible modern geometry anchors are deliberately left blank until verified against source data.

## Next historical research tranche

Continue in this order:

1. **France and Low Countries:** map strategic French regions at campaign scale, distinguish metropolitan France from occupied/annexed territories, and verify the status of the Batavian Republic, Belgium/French departments and Luxembourg/left-bank Rhine areas on 1 January 1800.
2. **Iberia:** separate Portugal, Spain's major strategic regions, Catalonia/Pyrenees, Gibraltar and the Balearics; verify sovereignty/control and any French occupation or alliance arrangements.
3. **Scandinavia and Baltic:** Denmark-Norway, Sweden, Finland as a Swedish crown land, Swedish Pomerania, Baltic provinces, and relevant islands/straits.
4. **North Africa:** Morocco, Algiers, Tunis, Tripolitania and Egypt; distinguish Ottoman suzerainty, local dynastic authority, Regency control, Mamluk power and actual military occupation. Do not equate them all with uniform Ottoman administration.
5. **Levant and Ottoman Balkans:** identify major province-level or strategic regions, autonomous/tributary areas, Montenegro, Ragusa and the Ionian Islands; distinguish local authority from Ottoman claims.
6. **Microstates and city/fortress nodes:** Andorra, Monaco, San Marino, Vatican/Rome, Malta, key imperial/free cities, key ports and strategic crossings.

## Required method for each region

Each new candidate must record:

- Stable candidate ID and historically appropriate name.
- Geographic/gameplay role and strategic rationale.
- Historical status on 1 January 1800.
- De jure authority and de facto controller only when supported by a dated source.
- Control type: sovereign, occupation, personal union, vassal, autonomous regency, imperial estate, disputed, or another documented type.
- Validity dates for temporary arrangements.
- Source citations, source date, and confidence.
- Modern geometry anchor codes only as search references; do not invent Natural Earth feature IDs.
- Geometry status: source-backed modern proxy, historical overlay required, island review, microstate/city node, or unresolved.
- Open questions and known uncertainty.

## Decision rules

- A named region is not automatically a sovereign country or one political owner.
- Modern admin boundaries are not evidence of 1800 borders.
- Do not use the 1803–1806 mediatizations in the 1 January 1800 scenario.
- Keep de jure authority, de facto controller, local autonomy and military occupation separate.
- A small urban territory may be better as a fortress/city node than an artificial tiny province.
- Merge/split proposals require a historical or strategic rationale; area thresholds only prioritise review.
- Do not modify the current browser alpha, geometry importer or Claude visual assets.
- Do not mark draft region concepts as approved just because their JSON schema validates.

## Coordination with Kimi Code

Kimi's active GIS task is limited to verifying and importing the seven BKG Bavarian Regierungsbezirke and deriving the three proposed modern game-geography subdivisions. This historical catalogue is **design input only**. Kimi must not batch-import its 75 draft candidates or infer their political owners. When a tranche is reviewed, the Game Director will explicitly mark which region identities are approved for geometric implementation.

## Deliverables

- Iteratively expanded `historical-region-catalogue.json` and matching human-readable research document.
- Source-backed decision log for ambiguous territories.
- Proposed region hierarchy and target strategic granularity by theatre.
- Later, a separate dated political authority/controller table for 1 January 1800.
- Pull requests to `main` for reviewed catalogue increments; do not merge without owner approval.

## Current next action

Start the France/Low Countries tranche. Research the 1 January 1800 status of the French Republic, Batavian Republic, occupied Belgian/Netherlandish frontier, left-bank Rhine, Luxembourg, and key fortress/crossing regions. Keep France's annexed departments distinct from allied/satellite or occupied territories.
