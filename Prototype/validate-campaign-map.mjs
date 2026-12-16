import { readFileSync } from 'node:fs';
import vm from 'node:vm';
import assert from 'node:assert/strict';
const window={};
vm.runInNewContext(readFileSync(new URL('./scenario-1800.js',import.meta.url),'utf8'),{window});
vm.runInNewContext(readFileSync(new URL('./campaign-map-data.js',import.meta.url),'utf8'),{window});
const data=window.NCCampaignMapData;
const factions=[...window.NCScenario1800.factions,...data.extraFactions];
const factionIds=new Set(factions.map(f=>f.id));
const ids=new Set(data.regions.map(r=>r.id));
assert.equal(data.regions.length,2131,'Expected complete Natural Earth regional layer including Algeria');
assert.equal(data.meta.regions,data.regions.length,'Map metadata region count mismatch');
assert.equal(data.meta.countries,71,'Expected 71 source countries including Algeria');
assert.equal(data.meta.sea_links,339,'Sea-lane metadata mismatch');
assert.equal(ids.size,data.regions.length,'Region IDs must be unique');
assert.equal(factionIds.size,factions.length,'Faction IDs must be unique');
assert.ok(data.extraFactions.length>=5,'Historical regional factions missing');
let links=0;
for(const r of data.regions){
 assert.ok(factionIds.has(r.owner),'Unknown owner for '+r.id+': '+r.owner);
 assert.ok(r.path.startsWith('M')&&r.path.includes('Z'),'Invalid SVG path: '+r.id);
 assert.ok(Number.isFinite(r.cx)&&Number.isFinite(r.cy),'Missing projected label point: '+r.id);
 assert.ok(Array.isArray(r.neighbors)&&r.neighbors.length>0,'Isolated region: '+r.id);
 for(const id of r.neighbors){assert.ok(ids.has(id),'Unknown neighbour '+id+' from '+r.id);const other=data.regions.find(x=>x.id===id);assert.ok(other.neighbors.includes(r.id),'Asymmetric adjacency '+r.id+'/'+id);links++}
}
console.log('Validated '+data.regions.length+' geographic regions across '+data.meta.countries+' countries, '+factions.length+' factions and '+(links/2)+' symmetric land/sea adjacency links.');
