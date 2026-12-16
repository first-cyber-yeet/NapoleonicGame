#!/usr/bin/env python3
"""Create a review-only strategic-region audit; never changes or merges geometry."""
from __future__ import annotations

import argparse
import csv
import json
from collections import Counter, defaultdict
from pathlib import Path

from pyproj import Geod
from shapely.geometry import shape, box
from shapely.strtree import STRtree

GEOD = Geod(ellps="WGS84")


def area_km2(geometry) -> float:
    area_m2, _ = GEOD.geometry_area_perimeter(geometry)
    return abs(area_m2) / 1_000_000


def write_csv(path: Path, rows: list[dict]) -> None:
    if not rows:
        path.write_text("", encoding="utf-8")
        return
    with path.open("w", newline="", encoding="utf-8-sig") as stream:
        writer = csv.DictWriter(stream, fieldnames=list(rows[0]))
        writer.writeheader()
        writer.writerows(rows)


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--geojson", type=Path, default=Path("build/europe-north-africa-near-east.geojson"))
    parser.add_argument("--summary", type=Path, default=Path("build/polygon-map-summary.json"))
    parser.add_argument("--out", type=Path, default=Path("build/region-audit"))
    parser.add_argument("--merge-candidate-limit", type=int, default=5000)
    args = parser.parse_args()

    data = json.loads(args.geojson.read_text(encoding="utf-8"))
    source_summary = json.loads(args.summary.read_text(encoding="utf-8"))
    extent_data = data["metadata"]["extent"]
    extent = box(extent_data["west"], extent_data["south"], extent_data["east"], extent_data["north"])
    adjacency = source_summary["adjacency"]
    features = data["features"]

    rows: list[dict] = []
    by_id: dict[str, dict] = {}
    geometries = []
    for feature in features:
        props = feature["properties"]
        geometry = shape(feature["geometry"])
        area = area_km2(geometry)
        point = geometry.representative_point()
        part_count = len(geometry.geoms) if geometry.geom_type == "MultiPolygon" else 1
        neighbor_count = len(adjacency.get(feature["id"], []))
        clipped_length = geometry.boundary.intersection(extent.boundary).length
        flags = [
            (area < 1500, "small_region_review"),
            (area < 250, "very_small_region_review"),
            (neighbor_count == 0, "no_land_neighbor_sea_link_required"),
            (neighbor_count >= 8, "high_connectivity_review"),
            (area > 100000, "large_region_review"),
            (part_count > 1, "multipart_geometry_review"),
            (clipped_length > 1e-7, "touches_campaign_extent_edge"),
        ]
        row = {
            "id": feature["id"],
            "source_admin1_code": props.get("iso_3166_2") or props.get("adm1_code"),
            "name": props.get("name_en") or props.get("name"),
            "name_local": props.get("name"),
            "country": props.get("admin"),
            "country_code": props.get("adm0_a3"),
            "admin1_type": props.get("type_en") or props.get("type"),
            "area_km2": round(area, 2),
            "geometry_type": geometry.geom_type,
            "geometry_parts": part_count,
            "neighbor_count": neighbor_count,
            "representative_lon": round(point.x, 5),
            "representative_lat": round(point.y, 5),
            "touches_extent_edge": clipped_length > 1e-7,
            "review_flags": ";".join(flag for enabled, flag in flags if enabled),
        }
        rows.append(row)
        rows_by_feature.append(row)
        by_id[row["id"]] = row
        geometries.append(geometry)

    rows.sort(key=lambda row: (row["country_code"] or "", row["name"] or "", row["id"]))
    args.out.mkdir(parents=True, exist_ok=True)
    write_csv(args.out / "regions.csv", rows)
    review_rows = [row for row in rows if row["review_flags"]]
    write_csv(args.out / "review-queue.csv", review_rows)

    # Candidate pairs are advisory only. No geometry is changed here.
    pairs = []
    for source, targets in adjacency.items():
        first = by_id.get(source)
        if not first:
            continue
        for target in targets:
            if source >= target:
                continue
            second = by_id.get(target)
            if not second or first["country_code"] != second["country_code"]:
                continue
            combined = first["area_km2"] + second["area_km2"]
            if combined <= 5000:
                pairs.append({
                    "source_ids": [source, target],
                    "names": [first["name"], second["name"]],
                    "country": first["country"],
                    "country_code": first["country_code"],
                    "combined_area_km2": round(combined, 2),
                    "decision": "human-review-required",
                    "review_questions": [
                        "Do the source units share a defensible historical or regional identity?",
                        "Would a merge erase a strategically meaningful coastline, pass, river, island or frontier?",
                        "Would the resulting region remain legible at campaign zoom?",
                        "Is the merge compatible with the 1800 scenario rather than merely modern administration?",
                    ],
                    "warning": "Candidate ranking is geometric triage, not a recommendation to merge.",
                })
    pairs.sort(key=lambda item: (item["combined_area_km2"], item["source_ids"]))
    (args.out / "merge-candidates.json").write_text(
        json.dumps(pairs[:args.merge_candidate_limit], ensure_ascii=False, indent=2) + "\n",
        encoding="utf-8",
    )

    # Find material polygon overlaps. Shared borders have zero intersection area and are ignored.
    overlaps = []
    tree = STRtree(geometries)
    for index, geometry in enumerate(geometries):
        for other_index in tree.query(geometry, predicate="intersects"):
            other_index = int(other_index)
            if other_index <= index:
                continue
            intersection = geometry.intersection(geometries[other_index])
            if intersection.is_empty or intersection.geom_type not in ("Polygon", "MultiPolygon"):
                continue
            overlap_area = area_km2(intersection)
            if overlap_area >= 1.0:
                a, b = rows_by_feature[index], rows_by_feature[other_index]
                overlaps.append({
                    "source_ids": [a["id"], b["id"]],
                    "names": [a["name"], b["name"]],
                    "countries": [a["country"], b["country"]],
                    "overlap_km2": round(overlap_area, 2),
                    "decision": "inspect-source-topology",
                })
    overlaps.sort(key=lambda item: item["overlap_km2"], reverse=True)
    (args.out / "overlap-review.json").write_text(
        json.dumps(overlaps, ensure_ascii=False, indent=2) + "\n", encoding="utf-8"
    )

    country_groups: dict[str, list[dict]] = defaultdict(list)
    for row in rows:
        country_groups[row["country_code"]].append(row)
    country_rows = []
    for code, country_features in sorted(country_groups.items()):
        country_rows.append({
            "country_code": code,
            "country": country_features[0]["country"],
            "source_polygon_count": len(country_features),
            "campaign_extent_area_km2": round(sum(row["area_km2"] for row in country_features), 2),
            "small_under_1500_km2": sum(row["area_km2"] < 1500 for row in country_features),
            "very_small_under_250_km2": sum(row["area_km2"] < 250 for row in country_features),
            "multipart_geometries": sum(row["geometry_parts"] > 1 for row in country_features),
            "no_land_neighbor": sum(row["neighbor_count"] == 0 for row in country_features),
            "touches_extent_edge": sum(row["touches_extent_edge"] for row in country_features),
        })
    write_csv(args.out / "countries.csv", country_rows)

    flag_counts = Counter(
        flag for row in rows for flag in row["review_flags"].split(";") if flag
    )
    counts = {
        "source": data["metadata"]["source"],
        "source_version": data["metadata"]["source_version"],
        "source_sha256": data["metadata"]["source_sha256"],
        "campaign_extent": extent_data,
        "source_regions": len(rows),
        "countries": len(country_groups),
        "review_queue_regions": len(review_rows),
        "review_flag_counts": dict(sorted(flag_counts.items())),
        "small_region_review": flag_counts["small_region_review"],
        "very_small_region_review": flag_counts["very_small_region_review"],
        "isolated_or_no_land_neighbor": flag_counts["no_land_neighbor_sea_link_required"],
        "large_region_review": flag_counts["large_region_review"],
        "multipart_geometry_review": flag_counts["multipart_geometry_review"],
        "extent_edge_review": flag_counts["touches_campaign_extent_edge"],
        "same_country_merge_candidates_total": len(pairs),
        "same_country_merge_candidates_written": min(args.merge_candidate_limit, len(pairs)),
        "material_overlap_pairs_at_least_1_km2": len(overlaps),
        "automatic_merges_performed": 0,
        "automatic_splits_performed": 0,
        "policy_target_region_count": "350-600; design target, not a generated result",
        "coverage_limitations": [
            "This audit describes coverage of the imported Natural Earth Admin-1 layer only.",
            "It cannot prove complete historical coverage or detect absent historical polities without an external reference catalogue.",
            "Extent-edge flags identify clipped source geometries for human review; they are not necessarily errors.",
            "Small-area and merge flags are triage signals, not instructions to merge.",
        ],
    }
    (args.out / "summary.json").write_text(
        json.dumps(counts, ensure_ascii=False, indent=2) + "\n", encoding="utf-8"
    )
    print(json.dumps(counts, ensure_ascii=False))


if __name__ == "__main__":
    # Keep feature-order lookup explicit for STRtree results.
    rows_by_feature = []
    main()
