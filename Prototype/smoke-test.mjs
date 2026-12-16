import { readFileSync } from 'node:fs';
import vm from 'node:vm';
import assert from 'node:assert/strict';
const html=readFileSync(new URL('./mission-1.html',import.meta.url),'utf8');
const ids=new Set([...html.matchAll(/\bid="([^"]+)"/g)].map(m=>m[1]));
for(const name of ['mainMenu','setupScreen','gameScreen','poolCount','deployAmount','optionsDialog','helpDialog','battleDialog','battleCanvas','closeBattleBtn'])assert.ok(ids.has(name),'Missing UI '+name);
class El{
 constructor(id=''){this.id=id;this.children=[];this.handlers={};this.dataset={};this.attributes={};this.hidden=false;this.disabled=false;this.checked=false;this.value='';this.textContent='';this.open=false;this.style={};this.clientWidth=1000;this.clientHeight=700;this._html=''}
 set innerHTML(v){this._html=String(v);this.children=[];if(this.id==='opponentList')this.boxes=[...this._html.matchAll(/data-opponent="([^"]+)"([^>]*)/g)].map(m=>{const e=new El();e.dataset.opponent=m[1];e.checked=/checked/.test(m[2]);return e})}
 get innerHTML(){return this._html}
 addEventListener(n,fn){(this.handlers[n]??=[]).push(fn)}
 appendChild(e){this.children.push(e);return e}
 setAttribute(k,v){this.attributes[k]=v}
 setPointerCapture(){}
 getBoundingClientRect(){return{left:0,top:0,width:1000,height:700}}\n getContext(){return{}}
 showModal(){this.open=true}
 close(){this.open=false}
 click(){if(this.disabled)return;this.onclick?.({target:this});for(const fn of this.handlers.click||[])fn({target:this,preventDefault(){}})}
 closest(){return null}
}
const els=new Map(),get=id=>{if(!els.has(id))els.set(id,new El(id));return els.get(id)};
const document={body:new El('body'),documentElement:Object.assign(new El('html'),{style:{setProperty(k,v){this[k]=v}}}),getElementById:get,createElementNS:(_ns,tag)=>{const e=new El();e.tagName=tag;return e},addEventListener(){},querySelectorAll(sel){const b=get('opponentList').boxes||[];return sel.includes(':checked')?b.filter(x=>x.checked):b}};
const window={};const store=new Map();
const context={window,document,performance:{now:()=>0},requestAnimationFrame:()=>1,cancelAnimationFrame:()=>{},localStorage:{getItem:k=>store.get(k)??null,setItem:(k,v)=>store.set(k,v)},console,Math,Map,Set,Array,Object,String,Number,JSON,Error,RegExp,structuredClone};
vm.createContext(context);
for(const file of ['map-data.js','scenario-1800.js','campaign-map-data.js','mission-1.js'])vm.runInContext(readFileSync(new URL('./'+file,import.meta.url),'utf8'),context);
const data=window.NCCampaignMapData;
assert.equal(data.regions.length,2131);
assert.equal(get('mainMenu').hidden,false);
get('newGameBtn').click();assert.equal(get('setupScreen').hidden,false);
get('playerFaction').value='fr';get('playerFaction').onchange();get('beginCampaignBtn').click();
assert.equal(get('gameScreen').hidden,false);
assert.equal(get('map').children.length,data.regions.length+1,'Map should render the background plus every geographic region');
const source=data.regions.find(r=>r.owner==='fr'&&r.neighbors.some(id=>data.regions.find(x=>x.id===id)?.owner!=='fr'));
assert.ok(source,'France should have an adjacent enemy region');
const enemyId=source.neighbors.find(id=>data.regions.find(x=>x.id===id)?.owner!=='fr');
function findRegion(node,id){if(node.dataset?.id===id)return node;for(const c of node.children||[]){const x=findRegion(c,id);if(x)return x}return null}
const srcNode=findRegion(get('map'),source.id),enemyNode=findRegion(get('map'),enemyId);
assert.ok(srcNode&&enemyNode,'Clickable geographic regions must be rendered');
const pool=Number(get('poolCount').textContent);srcNode.click();assert.equal(get('deployBtn').disabled,false);
get('deployAmount').value='2';get('deployBtn').click();assert.equal(Number(get('poolCount').textContent),pool-2);
enemyNode.click();assert.equal(get('attackDialog').open,true,'Adjacent geographic enemy should open attack confirmation');
get('cancelAttack').click();enemyNode.click();assert.equal(get('attackDialog').open,true);get('resolveAttack').click();assert.equal(get('battleDialog').open,true,'Resolved attacks should open the tactical battle scene');get('battleDialog').close();get('endTurnBtn').click();assert.match(get('turnLabel').textContent,/Runde 2/);assert.match(get('log').innerHTML,/verstärkt/,'AI factions should deploy reinforcements during their turn');
get('saveBtn').click();const saved=JSON.parse(store.get('nc-save'));assert.ok(saved.battlefields&&Object.keys(saved.battlefields).length>0,'Battlefield aftermath must be included in campaign saves');get('loadBtn').click();assert.equal(get('gameScreen').hidden,false);
get('menuOptionsBtn').click();assert.equal(get('optionsDialog').open,true);get('optionsDialog').close();
get('menuHelpBtn').click();assert.equal(get('helpDialog').open,true);
console.log(`Geographic campaign smoke test passed: ${data.regions.length.toLocaleString('en-US')} clickable regions, faction setup, reinforcement deployment, adjacent attack, AI turn, save/load, options and help.`);
