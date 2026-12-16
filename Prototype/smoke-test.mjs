import { readFileSync } from 'node:fs';
import vm from 'node:vm';
import assert from 'node:assert/strict';

const html=readFileSync(new URL('./mission-1.html',import.meta.url),'utf8');
const js=readFileSync(new URL('./mission-1.js',import.meta.url),'utf8');
const mapCode=readFileSync(new URL('./map-data.js',import.meta.url),'utf8');
const scenarioCode=readFileSync(new URL('./scenario-1800.js',import.meta.url),'utf8');
const ids=new Set([...html.matchAll(/\bid="([^"]+)"/g)].map(m=>m[1]));
for(const m of js.matchAll(/\$\('([^']+)'\)/g)) assert.ok(ids.has(m[1]),'Missing HTML control: '+m[1]);
assert.match(html,/id="mainMenu"/); assert.match(html,/id="setupScreen"/);
assert.match(html,/id="poolCount"/); assert.match(html,/id="deployAmount"/);
assert.match(html,/id="optionsDialog"/); assert.match(html,/id="helpDialog"/);

class El {
  constructor(id=''){this.id=id;this.children=[];this.handlers={};this.dataset={};this.attributes={};this.hidden=false;this.disabled=false;this.checked=false;this.value='';this.textContent='';this.open=false;this.style={};this.clientWidth=1000;this.clientHeight=600;this._html='';}
  set innerHTML(v){this._html=String(v);this.children=[];if(this.id==='opponentList'){this.boxes=[...this._html.matchAll(/data-opponent="([^"]+)"([^>]*)/g)].map(m=>{const e=new El();e.dataset.opponent=m[1];e.checked=/checked/.test(m[2]);return e;});}}
  get innerHTML(){return this._html;}
  addEventListener(n,fn){(this.handlers[n]??=[]).push(fn);}
  appendChild(e){this.children.push(e);return e;}
  setAttribute(k,v){this.attributes[k]=v;}
  setPointerCapture(){}
  getBoundingClientRect(){return {left:0,top:0,width:1000,height:600};}
  showModal(){this.open=true;}
  close(){this.open=false;}
  click(){if(this.disabled)return;this.onclick?.({target:this});for(const fn of this.handlers.click||[])fn({target:this,preventDefault(){}});}
  closest(){return null;}
}
const els=new Map();
const get=id=>{if(!els.has(id))els.set(id,new El(id));return els.get(id);};
const document={
 body:new El('body'), documentElement:Object.assign(new El('html'),{style:{setProperty(k,v){this[k]=v;}}}),
 getElementById:get,
 createElementNS:(_ns,tag)=>{const e=new El();e.tagName=tag;return e;},
 addEventListener(){},
 querySelectorAll(sel){const boxes=get('opponentList').boxes||[];return sel.includes(':checked')?boxes.filter(x=>x.checked):boxes;}
};
const window={};
const store=new Map();
const context={window,document,localStorage:{getItem:k=>store.get(k)??null,setItem:(k,v)=>store.set(k,v)},console,Math,Map,Set,Array,Object,String,Number,JSON,Error,RegExp,structuredClone,AudioContext:undefined};
vm.createContext(context);
vm.runInContext(mapCode,context);vm.runInContext(scenarioCode,context);
vm.runInContext(js,context);
assert.equal(get('mainMenu').hidden,false,'Main menu should be first screen');
get('newGameBtn').click();
assert.equal(get('setupScreen').hidden,false,'New Campaign should open setup');
assert.ok(get('playerFaction').innerHTML.includes('Frankreich'),'Faction picker should be populated');
get('playerFaction').value='fr';get('playerFaction').onchange();
get('beginCampaignBtn').click();
assert.equal(get('gameScreen').hidden,false,'Begin Campaign should open game');
const startingPool=Number(get('poolCount').textContent);
assert.ok(startingPool>=3,'Player should receive a visible starting reinforcement pool');
function findRegion(node,id){if(node.dataset?.id===id)return node;for(const c of node.children||[]){const x=findRegion(c,id);if(x)return x;}return null;}
const paris=findRegion(get('map'),'paris');assert.ok(paris,'Paris should be rendered');paris.click();
assert.equal(get('deployBtn').disabled,false,'Deployment should be enabled on an owned region');
get('deployAmount').value='2';get('deployBtn').click();
assert.equal(Number(get('poolCount').textContent),startingPool-2,'Deployment must deduct troops from pool');
assert.match(get('regionInfo').innerHTML,/5 Bataillone/,'Paris garrison should increase by two');
const holland=findRegion(get('map'),'holland');assert.ok(holland,'Holland should be rendered');holland.click();
assert.equal(get('attackDialog').open,true,'Clicking adjacent enemy after selecting source should prepare attack');
get('cancelAttack').click();
get('endTurnBtn').click();
assert.match(get('turnLabel').textContent,/Runde 2/,'End turn should advance round');
assert.ok(Number(get('poolCount').textContent)>=3,'New turn should replenish player pool');
get('saveBtn').click();get('loadBtn').click();
assert.equal(get('gameScreen').hidden,false,'Load should return to campaign');
get('menuOptionsBtn').click();assert.equal(get('optionsDialog').open,true,'Options should open from main menu');get('optionsDialog').close();
get('menuHelpBtn').click();assert.equal(get('helpDialog').open,true,'Commands/help should open from main menu');
console.log('Browser-alpha smoke test passed: menu, faction setup, visible troop pool, deployment, adjacent attack setup, turn income, save/load, options and help.');
