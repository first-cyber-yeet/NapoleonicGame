#!/usr/bin/env python3
"""Validate generated game polygon geometry and its land adjacency graph."""
import json, sys
from pathlib import Path
from shapely.geometry import shape, box

geojson_path=Path(sys.argv[1] if len(sys.argv)>1 else "build/europe-north-africa-near-east.geojson")
summary_path=Path(sys.argv[2] if len(sys.argv)>2 else "build/polygon-map-summary.json")
scope_path=Path(sys.argv[3] if len(sys.argv)>3 else "Data/Maps/geographic-scope.json")
data=json.loads(geojson_path.read_text(encoding="utf-8"))
summary=json.loads(summary_path.read_text(encoding="utf-8"))
scope=json.loads(scope_path.read_text(encoding="utf-8"))
extent=data["metadata"]["extent"]
clip=box(extent["west"],extent["south"],extent["east"],extent["north"])
features=data["features"]
ids=[f["id"] for f in features]
assert len(ids)==len(set(ids)), "Duplicate feature IDs"
allowed=set(scope["included_admin0_a3"])
by_id={f["id"]:f for f in features}
for f in features:
    assert f["properties"]["adm0_a3"] in allowed, f"Out-of-scope country: {f['id']}"
    geom=shape(f["geometry"])
    assert not geom.is_empty and geom.is_valid, f"Invalid or empty geometry: {f['id']}"
    assert clip.covers(geom), f"Geometry exceeds map extent: {f['id']}"
adj=summary["adjacency"]
assert set(adj)==set(ids), "Adjacency keys do not match GeoJSON feature IDs"
for source,targets in adj.items():
    assert len(targets)==len(set(targets)), f"Duplicate neighbors: {source}"
    for target in targets:
        assert target in by_id, f"Unknown adjacency target: {target}"
        assert source in adj[target], f"Asymmetric adjacency: {source} -> {target}"
        assert source != target, f"Self adjacency: {source}"
assert summary["output_region_count"]==len(features), "Feature count mismatch"
print(f"Validated {len(features)} valid polygons across {len(set(f['properties']['adm0_a3'] for f in features))} countries.")
print(f"Validated {sum(len(v) for v in adj.values())//2} symmetric shared-border links.")
print(f"{len(summary.get('isolated_regions', []))} regions have no land neighbor; review as islands/disconnected territories.")
