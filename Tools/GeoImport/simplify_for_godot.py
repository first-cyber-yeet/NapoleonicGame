#!/usr/bin/env python3
"""Create a display-only, topology-preserving GeoJSON LOD for the Godot map viewer."""
import argparse, json
from pathlib import Path
from shapely.geometry import shape, mapping

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--input", type=Path, default=Path("build/europe-north-africa-near-east.geojson"))
    parser.add_argument("--output", type=Path, default=Path("build/godot-regions.geojson"))
    parser.add_argument("--tolerance", type=float, default=0.025)
    args = parser.parse_args()
    source = json.loads(args.input.read_text(encoding="utf-8"))
    features = []
    for feature in source["features"]:
        geometry = shape(feature["geometry"]).simplify(args.tolerance, preserve_topology=True)
        if geometry.is_empty or not geometry.is_valid:
            raise SystemExit(f"Invalid simplified geometry: {feature['id']}")
        item = dict(feature)
        item["geometry"] = mapping(geometry)
        features.append(item)
    result = dict(source)
    result["features"] = features
    result["metadata"] = dict(source["metadata"])
    result["metadata"]["display_simplification_degrees"] = args.tolerance
    result["metadata"]["display_simplification_note"] = "Display-only LOD; source geometry remains authoritative in the original Natural Earth import artifact."
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, ensure_ascii=False, separators=(",", ":")), encoding="utf-8")
    print(f"Created {args.output}: {len(features)} regions, {args.output.stat().st_size} bytes, tolerance={args.tolerance} degrees")

if __name__ == "__main__":
    main()
