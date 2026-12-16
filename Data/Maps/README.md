# Polygon map pipeline

## Source
Natural Earth 1:10m Admin-1 States/Provinces, version 5.1.1. It contains over 4,500 first-order administrative polygons worldwide. The source dataset is public domain. The imported layer is clipped to the project extent (west -25°, south 8°, east 65°, north 75°).

- Official catalogue: https://www.naturalearthdata.com/downloads/10m-cultural-vectors/
- Terms: https://www.naturalearthdata.com/about/terms-of-use/
- Archive: https://naciscdn.org/naturalearth/10m/cultural/ne_10m_admin_1_states_provinces.zip
- Pinned SHA-256: `efc59726337323058f9446210adc96673179cd344e053666ee3d28cb58ba2b05`

## Rebuild
From the repository root:

```bash
python -m pip install -r Tools/GeoImport/requirements.txt
python Tools/GeoImport/import_natural_earth.py
```

Outputs are generated under `build/`:
- `europe-north-africa-near-east.geojson`: clipped polygon geometry and selected source attributes.
- `polygon-map-summary.json`: shared-border adjacency graph, counts, isolated polygons and import metadata.

The importer checks the archive hash, repairs invalid source rings where possible, clips geometry to the campaign extent, assigns stable IDs from Natural Earth `adm1_code`, and computes land adjacency from shared polygon boundaries. It does not create maritime links. The 42 land-isolated features in the first import are chiefly islands and archipelagos (e.g. Åland, the Faroes, Balearics, Greek islands and British islands); they need explicit maritime adjacency rules rather than fabricated land borders.

## Important design boundary
Natural Earth Admin-1 is a modern geometric reference, not a map of Europe in 1800. The output must not be used as historical ownership. Scenario ownership stays in `Data/Scenarios/`; manual game-region changes are tracked in `region-overrides.json`. The current rename entries are provisional placeholders and must be checked against the actual source attributes before applying. Some modern countries and microstates have no Admin-1 feature; these require a separate documented fill-in layer.

The Admin-1 theme is marked beta by Natural Earth. Review disputed boundaries and small-country coverage before release.
