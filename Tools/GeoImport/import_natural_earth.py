#!/usr/bin/env python3
"""Build a clipped, validated game polygon layer from Natural Earth Admin-1."""
from __future__ import annotations
import argparse, hashlib, json, math, sys, urllib.request, zipfile
from pathlib import Path
import shapefile
from shapely.geometry import shape, box, mapping
from shapely.strtree import STRtree

VERSION = "5.1.1"
URL = "https://naciscdn.org/naturalearth/10m/cultural/ne_10m_admin_1_states_provinces.zip"
SHA256 = "efc59726337323058f9446210adc96673179cd344e053666ee3d28cb58ba2b05"
EXTENT = (-25.0, 8.0, 65.0, 75.0)  # lon/lat: Europe, North Africa, Near East
FIELDS = ("adm1_code", "name", "name_en", "name_de", "admin", "adm0_a3", "iso_3166_2", "type", "type_en", "region", "region_cod")

def download(path: Path) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    if path.exists() and hashlib.sha256(path.read_bytes()).hexdigest() == SHA256:
        return
    request = urllib.request.Request(URL, headers={"User-Agent": "NapoleonicConquest-GeoImporter/1.0"})
    with urllib.request.urlopen(request, timeout=90) as response, path.open("wb") as out:
        while chunk := response.read(1024 * 1024):
            out.write(chunk)
    digest = hashlib.sha256(path.read_bytes()).hexdigest()
    if digest != SHA256:
        path.unlink(missing_ok=True)
        raise SystemExit(f"Natural Earth archive hash mismatch: {digest}")

def safe_id(code: str, props: dict) -> str:
    raw = code or (str(props.get("adm0_a3", "UNK")) + "-" + str(props.get("name", "unknown")))
    return "".join(c.lower() if c.isalnum() else "-" for c in raw).strip("-")

def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--archive", type=Path, default=Path("build/ne_admin1.zip"))
    ap.add_argument("--output", type=Path, default=Path("build/europe-north-africa-near-east.geojson"))
    ap.add_argument("--summary", type=Path, default=Path("build/polygon-map-summary.json"))
    ap.add_argument("--scope-config", type=Path, default=Path("Data/Maps/geographic-scope.json"))
    args = ap.parse_args()
    download(args.archive)
    extent = box(*EXTENT)
    with zipfile.ZipFile(args.archive) as zf:
        shp_name = next(n for n in zf.namelist() if n.lower().endswith(".shp"))
        dbf_name = shp_name[:-4] + ".dbf"
        shx_name = shp_name[:-4] + ".shx"
        shp = zf.read(shp_name); dbf = zf.read(dbf_name); shx = zf.read(shx_name)
    import io
    reader = shapefile.Reader(shp=io.BytesIO(shp), shx=io.BytesIO(shx), dbf=io.BytesIO(dbf), encoding="utf-8")
    fields = [f[0] for f in reader.fields[1:]]
    features = []
    scope = json.loads(args.scope_config.read_text(encoding="utf-8"))
    allowed_countries = set(scope["included_admin0_a3"])
    skipped = {"empty": 0, "outside": 0, "out_of_scope": 0, "invalid": 0, "no_polygon": 0}
    for sr in reader.iterShapeRecords():
        props = dict(zip(fields, sr.record))
        if str(props.get("adm0_a3") or "") not in allowed_countries:
            skipped["out_of_scope"] += 1
            continue
        if sr.shape.shapeType not in (shapefile.POLYGON, shapefile.POLYGONM, shapefile.POLYGONZ):
            skipped["no_polygon"] += 1; continue
        geom = shape(sr.shape.__geo_interface__)
        if geom.is_empty:
            skipped["empty"] += 1; continue
        if not geom.is_valid:
            geom = geom.buffer(0)
        if geom.is_empty or not geom.is_valid:
            skipped["invalid"] += 1; continue
        if not geom.intersects(extent):
            skipped["outside"] += 1; continue
        clipped = geom.intersection(extent)
        if clipped.is_empty or clipped.geom_type not in ("Polygon", "MultiPolygon"):
            skipped["empty"] += 1; continue
        code = str(props.get("adm1_code") or "")
        if not code:
            skipped["invalid"] += 1; continue
        selected = {k: (str(props.get(k)) if props.get(k) is not None else None) for k in FIELDS}
        selected.update({
            "game_region_id": safe_id(code, props),
            "source": "Natural Earth Admin-1",
            "source_version": VERSION,
            "geometry_status": "clipped-to-game-extent",
            "historical_owner": None
        })
        features.append({"type":"Feature","id":safe_id(code, props),"properties":selected,"geometry":mapping(clipped)})
    features.sort(key=lambda f: f["id"])
    ids = [f["id"] for f in features]
    if len(ids) != len(set(ids)):
        raise SystemExit("Duplicate stable game region IDs detected.")
    # Shared-border adjacency is generated from the clipped polygon geometry.
    geoms = [shape(f["geometry"]) for f in features]
    adjacency = {fid: [] for fid in ids}
    tree = STRtree(geoms)
    for i, a in enumerate(geoms):
        for j in tree.query(a, predicate="intersects"):
            j = int(j)
            if j <= i:
                continue
            shared = a.boundary.intersection(geoms[j].boundary)
            if not shared.is_empty and shared.length > 1e-5:
                adjacency[ids[i]].append(ids[j]); adjacency[ids[j]].append(ids[i])
    for fid in adjacency:
        adjacency[fid].sort()
    collection = {
        "type":"FeatureCollection",
        "name":"Napoleonic Conquest — Europe, North Africa and Near East",
        "metadata":{"source":"Natural Earth 1:10m Admin-1 States/Provinces","source_version":VERSION,"source_sha256":SHA256,"license":"Public domain","crs":"OGC:CRS84 / WGS84 longitude-latitude","extent":{"west":EXTENT[0],"south":EXTENT[1],"east":EXTENT[2],"north":EXTENT[3]},"geographic_scope":scope["description"],"included_admin0_a3":sorted(allowed_countries),"note":"Modern administrative polygons are a geometric base only; they do not represent 1800 borders or ownership."},
        "features":features
    }
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(collection, ensure_ascii=False, separators=(",",":")), encoding="utf-8")
    summary = {"source_version":VERSION,"source_sha256":SHA256,"source_record_count":len(reader),"included_country_count":len(set(f["properties"]["adm0_a3"] for f in features)),"output_region_count":len(features),"adjacency_edge_count":sum(map(len,adjacency.values()))//2,"isolated_regions":[{"id":ids[i],"name":features[i]["properties"].get("name_en") or features[i]["properties"].get("name"),"country":features[i]["properties"].get("admin")} for i,k in enumerate(ids) if not adjacency[k]],"skipped":skipped,"adjacency":adjacency,"extent":EXTENT}
    args.summary.parent.mkdir(parents=True, exist_ok=True)
    args.summary.write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding="utf-8")
    print(f"Imported {len(features)} polygons; {summary['adjacency_edge_count']} shared-border links; {len(summary['isolated_regions'])} isolated regions.")
    print(f"GeoJSON: {args.output}")
    print(f"Summary: {args.summary}")

if __name__ == "__main__":
    main()
