# Polygon map pipeline

## Source
Natural Earth 1:10m Admin-1 States/Provinces, version 5.1.1. The worldwide source contains approximately 4,600 records. The project imports only countries explicitly listed in `geographic-scope.json` and clips them to the campaign extent (west -25°, south 8°, east 65°, north 75°).

- Official catalogue: https://www.naturalearthdata.com/downloads/10m-cultural-vectors/
- Terms: https://www.naturalearthdata.com/about/terms-of-use/
- Archive: https://naciscdn.org/naturalearth/10m/cultural/ne_10m_admin_1_states_provinces.zip
- Pinned SHA-256: `efc59726337323058f9446210adc96673179cd344e053666ee3d28cb58ba2b05`

## Rebuild
```bash
python -m pip install -r Tools/GeoImport/requirements.txt
python Tools/GeoImport/import_natural_earth.py
```

Generated files in `build/`: the clipped GeoJSON and a summary containing shared-border adjacency, isolated/no-land-neighbor features and import metadata. The `build/region-audit/` directory contains `regions.csv`, `countries.csv`, `review-queue.csv`, `merge-candidates.json`, `overlap-review.json` and `summary.json`.

The importer checks the archive hash, repairs invalid source rings where possible, filters the geographic scope, clips geometry, assigns stable IDs from Natural Earth `adm1_code`, and computes land adjacency from shared polygon boundaries. The strategic-region audit then writes a review inventory (CSV), per-country roll-up, flagged review queue, candidate merge pairs, material-overlap checks and a machine-readable summary. These are review outputs only; the audit never edits source geometry.

## Why the country whitelist matters
A rectangular bounding box alone also captures West/Central African regions and Indian Ocean islands. The explicit ISO_A3 whitelist keeps the campaign geography focused on Europe, North Africa and the Near East. It is a geographic filter, not a statement about 1800 sovereignty. Review the western Saharan and Nile/Sahel fringe before release.

## Important design boundary
Natural Earth Admin-1 is a modern geometric reference, not a map of Europe in 1800. Political ownership remains separate in `Data/Scenarios/`; manual game-region changes are tracked in `region-overrides.json`. The Altbayern/Franken/Schwaben split is a requirement only: no child geometry is invented. Bavaria is one Natural Earth Admin-1 polygon and needs a separately sourced or project-authored subdivision.

Natural Earth describes the Admin-1 theme as beta. Review disputed boundaries and missing microstates before release. Isolated/no-land-neighbor polygons are often legitimate islands or disconnected territories; they are not automatically import failures. They will need sea-lane adjacency or a documented exception in the game layer.


## Historical curation catalogue

See [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md) and [historical-region-catalogue.json](historical-region-catalogue.json) for the Game Director's first researched region-identity tranche. These records are candidates, not approved polygons or ownership. Do not feed them into production geometry generation until their status is explicitly approved. The current tranche has 153 candidate concepts covering Central Europe, Habsburg lands, Prussian partition lands and the Batavian Republic.


The latest candidate tranches include 22 Italian and eastern Adriatic/Ionian region identities. See [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md) for the sourced historical notes and date-specific control warnings. Active Game Director research work is tracked in [GAME-DIRECTOR-NEXT.md](../../Tasks/GAME-DIRECTOR-NEXT.md).


The current catalogue also includes date-specific concepts for Metropolitan France, the nine French-annexed Low Countries departments and the four left-bank Rhineland departments. Their status distinction is documented in [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md): the annexed Low Countries and the occupied/administrated Rhineland were not in the same legal position on 1 January 1800.


The fourth researched tranche adds Spain and Portugal's late-18th-century geographic structure, Atlantic/Balearic island regions and Gibraltar. It also records the 1801 transfer of Olivenza so that the 1800 starting scenario retains Portuguese control. See [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md).


The fifth tranche includes Denmark-Norway, the Swedish realm and eastern crown lands, Swedish Pomerania, and the Russian Baltic provinces. It records Finland's position as part of the Swedish realm in 1800 and keeps Holstein's imperial-fief status distinct from Schleswig. See [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md).


The sixth tranche adds Morocco, the three Beyliks of the Regency of Algiers, Tunis, Karamanli Tripolitania/Cyrenaica/Fezzan and the French-occupied Egyptian theatre. See [HISTORICAL-REGION-CATALOGUE.md](HISTORICAL-REGION-CATALOGUE.md) for the distinction between Ottoman suzerainty, local dynastic authority and French military occupation.
