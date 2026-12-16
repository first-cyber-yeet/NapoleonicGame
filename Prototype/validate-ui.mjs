import { readFileSync } from "node:fs";
import assert from "node:assert/strict";
const html = readFileSync(new URL("./mission-1.html", import.meta.url), "utf8");
const js = readFileSync(new URL("./mission-1.js", import.meta.url), "utf8");
const ids = [...html.matchAll(/\\bid="([^"]+)"/g)].map(m => m[1]);
assert.equal(new Set(ids).size, ids.length, "HTML IDs must be unique");
const idSet = new Set(ids);
for (const [, id] of js.matchAll(/\\$\\('([^']+)'\\)/g)) assert.ok(idSet.has(id), `Missing HTML element #${id}`);
for (const required of ["mainMenu", "setupScreen", "playerFaction", "opponentList", "poolCount", "deployAmount", "deployBtn", "optionsDialog", "graphicsQuality", "masterVolume", "keyBindings", "helpDialog"]) {
  assert.ok(idSet.has(required), `Missing required campaign UI element: ${required}`);
}
for (const required of ["function startCampaign", "function deploy", "function prepareAttack", "function endTurn", "function saveGame", "function loadGame", "function resetOptions"]) {
  assert.ok(js.includes(required), `Missing campaign action: ${required}`);
}
for (const required of ["Verfügbarer Truppenpool", "Neue Kampagne", "Befehle & Steuerung", "Tastaturbelegung"]) assert.ok(html.includes(required), `Missing UI label: ${required}`);
console.log(`Validated campaign UI: ${ids.length} unique element IDs, all JS references resolve, setup/deployment/options/help controls exist.`);
