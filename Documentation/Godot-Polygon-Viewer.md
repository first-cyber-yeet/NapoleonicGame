# Godot polygon map viewer

The native Godot app now has a first polygon-map viewer with Lambert azimuthal equal-area projection, country-tinted source polygons, selection inspector, wheel zoom and middle-button panning.

## Build the map resource

Run the Natural Earth polygon workflow and download its `natural-earth-polygon-map` artifact. Extract `godot-regions.geojson` into:

`Data/Maps/godot-regions.geojson`

The viewer expects that exact resource path. The file is a display-simplified derivative (topology-preserving, 0.025° tolerance); the original unsimplified GeoJSON remains the authoritative source artifact.

## Controls

- Left-click: select a source polygon and inspect its Natural Earth metadata.
- Mouse wheel: zoom.
- Middle mouse button: pan.
- Main Menu: return to the start screen.

## Important limitation

This is a native map QA viewer, not yet the playable campaign. It deliberately colors modern source-country groupings and does not imply 1800 ownership. The 2,083 source polygons are not yet merged into the curated 350–600 strategic game regions. Historical scenario ownership, sea-lane adjacency, campaign state, and combat UI still need integration.
