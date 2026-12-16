# Polygon map architecture

## Pipeline stages
1. Pin and download Natural Earth Admin-1 1:10m v5.1.1.
2. Verify the archive SHA-256 before parsing.
3. Filter to the campaign extent and clip polygons to the rectangular map boundary.
4. Repair invalid polygon geometry where possible; reject irreparable or non-polygon records.
5. Assign stable IDs from the Natural Earth Admin-1 code.
6. Build a symmetric land-adjacency graph from shared polygon boundaries.
7. Emit GeoJSON and an import summary as a GitHub Actions artifact.

## Why this is not yet the final game-region layer
The import is intentionally one source feature to one provisional game region. A production game map needs curated merges and occasional hand-drawn splits; doing these automatically would create arbitrary gameplay regions. The region-overrides.json file is the controlled place for those decisions. Its three Bavarian names are provisional and must be reconciled against actual imported source codes before they are applied.

Natural Earth Admin-1 has no feature for some microstates and its own documentation describes the theme as beta. Small-country fills and disputed-border policy therefore need explicit review. The rectangular extent also clips edge regions; this is deliberate for a bounded campaign map, but the final UI should add a subtle map frame rather than imply those clipped borders are real national borders.

## Map renderer
Prototype/polygon-map.html and polygon-map.js render the generated GeoJSON in a simple SVG preview. Start a local HTTP server from the repository root (python -m http.server 8000) and open /Prototype/polygon-map.html. The renderer is a geometry QA view, not yet connected to campaign turn/combat UI or the Godot runtime.

## Coordinate system
Input and output use WGS84 longitude/latitude (GeoJSON CRS84 convention). The preview uses a simple equirectangular display projection for the regional extent. A production map should use a projection selected for Europe/North Africa/Near East and apply it consistently to polygons, labels, hit testing and distance calculations.
