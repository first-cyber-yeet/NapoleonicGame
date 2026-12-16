import { readFileSync } from "node:fs";
import vm from "node:vm";
import assert from "node:assert/strict";

const context = { window: {} };
vm.runInNewContext(readFileSync(new URL("./map-data.js", import.meta.url), "utf8"), context);
vm.runInNewContext(readFileSync(new URL("./scenario-1800.js", import.meta.url), "utf8"), context);
const regions = context.window.NCMapData;
const scenario = context.window.NCScenario1800;

assert.equal(scenario.date, "1800-01-01");
assert.ok(Array.isArray(scenario.factions) && scenario.factions.length >= 2);
assert.equal(new Set(regions.map(r => r.id)).size, regions.length, "region IDs must be unique");
assert.equal(new Set(regions.map(r => `${r.q},${r.r}`)).size, regions.length, "hex coordinates must be unique");

const factionIds = new Set(scenario.factions.map(f => f.id));
for (const region of regions) {
  assert.ok(factionIds.has(scenario.owners[region.id]), `unknown owner for ${region.id}`);
  assert.ok(Number.isInteger(scenario.garrisons[region.id]) && scenario.garrisons[region.id] >= 1,
    `invalid starting garrison for ${region.id}`);
  assert.ok(typeof region.name === "string" && region.name.length > 0);
  assert.ok(typeof region.terrain === "string" && region.terrain.length > 0);
}
assert.equal(Object.keys(scenario.owners).length, regions.length, "every map region must have exactly one initial owner");
assert.equal(Object.keys(scenario.garrisons).length, regions.length, "every map region must have a starting garrison");
const portableMap = JSON.parse(readFileSync(new URL("../Data/Maps/europe-north-africa-near-east.json", import.meta.url), "utf8"));
const portableScenario = JSON.parse(readFileSync(new URL("../Data/Scenarios/1800-01-01.json", import.meta.url), "utf8"));
assert.equal(portableMap.regions.length, regions.length, "portable map JSON must match browser map data");
assert.equal(portableScenario.factions.length, scenario.factions.length, "portable scenario JSON must match browser faction data");
assert.equal(Object.keys(portableScenario.owners).length, portableMap.regions.length);
console.log(`Validated ${regions.length} regions and ${scenario.factions.length} factions for ${scenario.date}.`);
