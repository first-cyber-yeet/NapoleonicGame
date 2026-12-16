# Polygon map architecture

## Pipeline stages
1. Pin and download Natural Earth Admin-1 1:10m v5.1.1.
2. Verify the archive SHA-256 before parsing.
3. Apply the explicit ISO_A3 country whitelist in `Data/Maps/geographic-scope.json`; this prevents the rectangular bounding box from importing unrelated West/Central African regions and Indian Ocean islands.
4. Clip polygons to the campaign extent (west -25°, south 8°, east 65°, north 75°).
5. Repair invalid source rings where possible; reject irreparable or non-polygon records.
6. Assign stable IDs from Natural Earth Admin-1 codes.
7. Build a symmetric land-adjacency graph from shared polygon boundaries.
8. Validate geometry, IDs, scope membership and adjacency symmetry.
9. Emit GeoJSON and an import summary as a GitHub Actions artifact.

## Current generated base
The scoped build currently contains 2,083 valid polygons across 70 countries, with 5,317 shared-border links. Nineteen polygons have no land neighbor. The inspected list consists primarily of legitimate islands or disconnected territories (for example Balearic Islands, Orkney, Crete, Gotland, Madeira and Svalbard), not failed polygon imports. These need naval adjacency or explicit gameplay exceptions.

The full worldwide source has approximately 4,600 Admin-1 records. The scope filter excluded 2,455 source records; 58 additional in-scope records fell outside the clipped rectangle. No invalid, empty or non-polygon records were rejected in the current run.

## Why this is not yet the final game-region layer
The import is intentionally one source feature to one provisional region. A production game map needs curated merges and occasional hand-drawn splits; doing these automatically would create arbitrary gameplay regions. The `region-overrides.json` file tracks those decisions. Bavaria is represented by one Natural Earth Admin-1 feature (`deu-1591`); Altbayern, Franken and Schwaben require separately sourced or project-authored child polygons. No guessed child geometry is applied.

Natural Earth Admin-1 is a modern geometric reference, not a map of Europe in 1800. Political ownership remains separate. Natural Earth describes the Admin-1 theme as beta; disputed boundaries, small-state coverage and missing microstates need review.

## Map renderer
`Prototype/polygon-map.html` and `polygon-map.js` render the generated GeoJSON in an SVG preview. Extract the two artifact files into the repository's `build/` folder, start a local HTTP server from the repository root (`python -m http.server 8000`) and open `/Prototype/polygon-map.html`.

The preview uses a Lambert azimuthal equal-area projection centred at 20°E, 40°N. The renderer is a geometry QA view, not yet connected to the campaign turn/combat UI or Godot runtime.

## Coordinate system
Input and output use WGS84 longitude/latitude (GeoJSON CRS84 convention). Projection is applied only at display time; the stored source geometry remains unprojected. A production map should apply one consistent projection to polygons, labels, hit testing and distance calculations.
