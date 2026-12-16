#!/usr/bin/env python3
"""Create a review-only strategic-region audit; never changes or merges geometry."""
from __future__ import annotations
import argparse, csv, json
from pathlib import Path
from shapely.geometry import shape
from pyproj import Geod

GEOD = Geod(ellps="WGS84")

def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--geojson", type=Path, default=Path("build/europe-north-africa-near-east.geojson"))
    ap.add_argument("--summary", type=Path, default=Path("build/polygon-map-summary.json"))
    ap.add_argument("--out", type=Path, default=Path("build/region-audit"))
    args = ap.parse_args()
    data = json.loads(args.geojson.read_text(encoding="utf-8"))
    summary = json.loads(args.summary.read_text(encoding="utf-8"))
    adjacency = summary["adjacency"]
    rows = []
    by_id = {}
    for feature in data["features"]:
        p = feature["properties"]
        geom = shape(feature["geometry"])
        area_m2, _ = GEOD.geometry_area_perimeter(geom)
        area = abs(area_m2) / 1_000_000
        centroid = geom.representative_point()
        row = {
            "id": feature["id"], "name": p.get("name_en") or p.get("name"),
            "country": p.get("admin"), "country_code": p.get("adm0_a3"),
            "admin1_type": p.get("type_en") or p.get("type"),
            "area_km2": round(area, 2), "neighbor_count": len(adjacency.get(feature["id"], [])),
            "representative_lon": round(centroid.x, 5), "representative_lat": round(centroid.y, 5),
            "review_flags": ";".join(flag for flag, yes in [
                ("small_region_review", area < 1500),
                ("very_small_region_review", area < 250),
                ("island_or_disconnected", len(adjacency.get(feature["id"], [])) == 0),
                ("high_connectivity", len(adjacency.get(feature["id"], [])) >= 8),
                ("large_region_review", area > 100000),
            ] if yes)
        }
        rows.append(row); by_id[row["id"]] = row
    rows.sort(key=lambda r: (r["country_code"], r["name"] or "", r["id"]))
    args.out.mkdir(parents=True, exist_ok=True)
    fields = list(rows[0].keys()) if rows else []
    with (args.out / "regions.csv").open("w", newline="", encoding="utf-8-sig") as f:
        writer = csv.DictWriter(f, fieldnames=fields); writer.writeheader(); writer.writerows(rows)

    # Candidate pairs are suggestions, not edits.
    pairs = []
    for source, targets in adjacency.items():
        a = by_id.get(source)
        if not a: continue
        for target in targets:
            if source >= target: continue
            b = by_id.get(target)
            if not b or a["country_code"] != b["country_code"]: continue
            combined = a["area_km2"] + b["area_km2"]
            if combined <= 5000:
                pairs.append({
                    "source_ids": [source, target], "names": [a["name"], b["name"]],
                    "country": a["country"], "combined_area_km2": round(combined, 2),
                    "decision": "human-review-required",
                    "warning": "Do not merge without checking historical identity, terrain, coastlines and strategic value."
                })
    pairs.sort(key=lambda x: (x["combined_area_km2"], x["source_ids"]))
    (args.out / "merge-candidates.json").write_text(json.dumps(pairs[:500], ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    counts = {
        "source_regions": len(rows),
        "countries": len({r["country_code"] for r in rows}),
        "small_region_review": sum("small_region_review" in r["review_flags"] for r in rows),
        "isolated_or_disconnected": sum("island_or_disconnected" in r["review_flags"] for r in rows),
        "large_region_review": sum("large_region_review" in r["review_flags"] for r in rows),
        "same_country_merge_candidates_capped_at_500": min(500, len(pairs)),
        "merge_candidates_total": len(pairs),
        "automatic_merges_performed": 0,
        "policy_target_region_count": "350-600; design target, not a generated result"
    }
    (args.out / "summary.json").write_text(json.dumps(counts, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(counts, ensure_ascii=False))

if __name__ == "__main__":
    main()
