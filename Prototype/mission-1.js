
const factions=[
{id:'fr',name:'Frankreich',color:'#315d91'},{id:'gb',name:'Großbritannien',color:'#a34d4d'},
{id:'at',name:'Österreich',color:'#d2c9b8'},{id:'pr',name:'Preußen',color:'#53677e'},
{id:'ba',name:'Bayern',color:'#6e9bc5'},{id:'ru',name:'Russland',color:'#557b55'},
{id:'ot',name:'Osmanisches Reich',color:'#a58a55'},{id:'es',name:'Spanien',color:'#b77a38'},
{id:'se',name:'Schweden',color:'#638caa'},{id:'dn',name:'Dänemark-Norwegen',color:'#527d91'},{id:'pt',name:'Portugal',color:'#4e8a65'},
{id:'ma',name:'Marokko',color:'#8a674e'},{id:'dz',name:'Algier',color:'#8d765b'},
{id:'tn',name:'Tunis',color:'#9b8757'},{id:'eg',name:'Ägypten',color:'#a78a4d'},
{id:'br',name:'Batavische Republik',color:'#b47b42'},{id:'tu',name:'Toskana',color:'#8a8c68'},{id:'na',name:'Königreich Neapel',color:'#9b684e'},{id:'tr',name:'Tripolitanien',color:'#8e7853'}
];
const regions=[
['scot','Schottland','gb',1,'highlands',1,0],['sweden','Schweden','se',2,'forest',3,0],['norway','Norwegen','dn',1,'mountain',2,1],
['ireland','Irland','gb',1,'hills',0,1],['england','England','gb',3,'plains',1,2],['denmark','Dänemark','dn',1,'plains',4,1],['eastpr','Ostpreußen','pr',2,'plains',6,1],
['brittany','Bretagne','fr',2,'hills',2,3],['normandy','Normandie','fr',2,'plains',3,3],['paris','Île-de-France','fr',3,'plains',4,3],['burgundy','Burgund','fr',2,'hills',5,3],['provence','Provence','fr',2,'hills',6,4],
['portugal','Portugal','pt',2,'hills',0,5],['castile','Kastilien','es',3,'plains',1,5],['catalonia','Katalonien','es',2,'hills',2,4],['holland','Holland','br',2,'plains',4,2],['flanders','Flandern','fr',1,'plains',5,2],['hanover','Hannover','pr',2,'plains',6,2],
['brandenburg','Brandenburg','pr',3,'plains',7,2],['saxony','Sachsen','pr',2,'hills',7,3],['franken','Franken','ba',2,'hills',8,3],['altbayern','Altbayern','ba',3,'hills',8,4],['schwaben','Schwaben','ba',2,'hills',7,4],
['bohemia','Böhmen','at',2,'mountain',8,2],['austria','Österreich','at',3,'hills',9,3],['tyrol','Tirol','at',1,'mountain',9,4],['swiss','Schweiz','at',1,'mountain',5,4],
['piedmont','Piemont','fr',1,'mountain',5,5],['tuscany','Toskana','tu',1,'hills',6,5],['naples','Neapel','na',2,'hills',7,6],
['poland','Warschau','pr',2,'plains',9,1],['belarus','Weißrussland','ru',3,'forest',10,1],['ukraine','Ukraine','ru',3,'plains',10,2],['moscow','Großrussland','ru',4,'forest',11,0],
['serbia','Serbien','ot',1,'hills',10,4],['rumelia','Rumelien','ot',3,'hills',11,4],['anatolia','Anatolien','ot',3,'hills',12,4],['levant','Syrien','ot',2,'desert',13,4],
['morocco','Marokko','ma',2,'desert',1,7],['algiers','Algier','dz',2,'desert',3,7],['tunis','Tunis','tn',1,'desert',5,7],['tripoli','Tripolitanien','tr',1,'desert',7,7],['egypt','Ägypten','eg',3,'desert',9,7]
].map(([id,name,owner,troops,terrain,q,r])=>({id,name,owner,troops,terrain,q,r}));
const key=(q,r)=>q+','+r;
const byCoord=new Map(regions.map(x=>[key(x.q,x.r),x]));
const neighbours=new Map(regions.map(x=>[x.id,[]]));
// Pointy-top axial hex grid; explicit coordinate adjacency creates the initial land graph.
for(const x of regions)for(const [dq,dr] of [[1,0],[-1,0],[0,1],[0,-1],[1,-1],[-1,1]]){
 const n=byCoord.get(key(x.q+dq,x.r+dr));if(n)neighbours.get(x.id).push(n.id);
}
// Add a small number of historically plausible sea connections to make the board playable.
[['scot','england'],['ireland','england'],['norway','sweden'],['norway','denmark'],['england','normandy'],['england','holland'],['england','brittany'],['sweden','denmark'],['holland','hanover'],['brandenburg','poland'],['bohemia','austria'],['provence','swiss'],['provence','piedmont'],['swiss','tyrol'],['swiss','schwaben'],['swiss','tuscany'],['piedmont','tuscany'],['tuscany','naples'],['schwaben','tyrol'],['austria','serbia'],['ukraine','rumelia'],['ukraine','moscow'],['naples','tripoli'],['anatolia','egypt'],['egypt','levant'],['tripoli','egypt'],['morocco','algiers'],['algiers','tunis'],['tunis','tripoli'],['morocco','portugal']].forEach(([a,b])=>{if(!neighbours.get(a).includes(b))neighbours.get(a).push(b);if(!neighbours.get(b).includes(a))neighbours.get(b).push(a)});
const regionIdSet=new Set(regions.map(r=>r.id));
if(regionIdSet.size!==regions.length)throw new Error('Region IDs must be unique.');
if(new Set(regions.map(r=>key(r.q,r.r))).size!==regions.length)throw new Error('Map coordinates must be unique.');
for(const r of regions){
 if(!factions.some(f=>f.id===r.owner))throw new Error('Unknown initial owner for '+r.id);
 for(const n of neighbours.get(r.id)){
  if(!regionIdSet.has(n)||!neighbours.get(n).includes(r.id))throw new Error('Invalid or asymmetric adjacency: '+r.id+' / '+n);
 }
}
const state={player:'fr',turn:1,active:'fr',selected:null,target:null,reinforcements:0,log:[],options:{left:'select',right:'context',confirm:true},gameOver:false};
const fallbackStore={};
function storageGet(key){try{return localStorage.getItem(key)}catch{return fallbackStore[key]??null}}
function storageSet(key,value){try{localStorage.setItem(key,value)}catch{fallbackStore[key]=value}}
try{const saved=JSON.parse(storageGet('nc-options'));if(saved)state.options={...state.options,...saved}}catch{}
const svg=document.getElementById('map'),ns='http://www.w3.org/2000/svg';
function faction(id){return factions.find(f=>f.id===id)}
function region(id){return regions.find(r=>r.id===id)}
function addSvg(tag,attrs,parent=svg){const el=document.createElementNS(ns,tag);Object.entries(attrs).forEach(([k,v])=>el.setAttribute(k,v));parent.appendChild(el);return el}
function hexPoints(cx,cy){return Array.from({length:6},(_,i)=>{const a=Math.PI/3*i-Math.PI/6;return (cx+38*Math.cos(a))+','+(cy+38*Math.sin(a))}).join(' ')}
function renderMap(){
 svg.innerHTML='';
 addSvg('rect',{x:0,y:0,width:1200,height:610,fill:'#182a36'});
 for(let i=0;i<30;i++){const x=20+(i%6)*175,y=18+Math.floor(i/6)*115;addSvg('path',{d:`M ${x} ${y+48} q 35 -24 72 0 t 72 0`,stroke:'#263f4c','stroke-width':1,fill:'none',opacity:.45})}
 regions.forEach(r=>{
  const cx=65+r.q*66+r.r*33,cy=65+r.r*57;
  const g=addSvg('g',{});
  const f=faction(r.owner);
  const p=addSvg('polygon',{points:hexPoints(cx,cy),fill:f.color,class:'hex'+(state.selected===r.id?' selected':'')+(state.target===r.id?' target':'')},g);
  p.dataset.id=r.id;p.addEventListener('click',e=>{if(state.options.left==='select'){const picked=region(state.selected);if(picked&&picked.owner===state.player&&r.owner!==state.player&&neighbours.get(picked.id).includes(r.id))prepareAttack(r.id);else selectRegion(r.id)}else if(state.options.left==='attack')prepareAttack(r.id);else openContext(r.id)});
  p.addEventListener('contextmenu',e=>{e.preventDefault();if(state.options.right==='select')selectRegion(r.id);else if(state.options.right==='attack')prepareAttack(r.id);else openContext(r.id)});
  addSvg('text',{x:cx,y:cy-3,class:'region-label'},g).textContent=r.name;
  addSvg('text',{x:cx,y:cy+15,class:'troops'},g).textContent='⚔ '+r.troops;
 });
}
function log(msg){state.log.unshift(msg);state.log=state.log.slice(0,20);document.getElementById('log').innerHTML=state.log.map(x=>'<div>• '+x+'</div>').join('')}
function selectRegion(id){state.selected=id;state.target=null;render();updatePanels()}
function render(){renderMap();updatePanels()}
function updatePanels(){
 const mine=regions.filter(r=>r.owner===state.player),troops=mine.reduce((s,r)=>s+r.troops,0);
 document.getElementById('myRegions').textContent=mine.length;document.getElementById('myTroops').textContent=troops;
 document.getElementById('myPercent').textContent=Math.round(mine.length/regions.length*100)+'%';
 document.getElementById('reinforceHint').textContent='Verstärkungen: '+state.reinforcements;
 document.getElementById('turnLabel').textContent='Runde '+state.turn+' · '+faction(state.player).name;
 document.getElementById('phase').textContent=state.active===state.player?'Dein Zug':'KI-Zug';
 document.getElementById('endTurnBtn').disabled=state.active!==state.player||state.gameOver;
 document.getElementById('factions').innerHTML=factions.map(f=>{const rs=regions.filter(r=>r.owner===f.id);return '<div class="faction"><span><i class="dot" style="background:'+f.color+'"></i>'+f.name+'</span><b>'+rs.length+' Regionen · '+rs.reduce((s,r)=>s+r.troops,0)+' Bt.</b></div>'}).join('');
 const r=region(state.selected);
 document.getElementById('regionInfo').innerHTML=r?'<div class="row"><b>'+r.name+'</b><span>'+faction(r.owner).name+'</span></div><div class="row"><span>Garnison</span><b>'+r.troops+' Bataillone</b></div><div class="row"><span>Gelände</span><b>'+r.terrain+'</b></div><div class="row"><span>Nachbarn</span><b>'+neighbours.get(r.id).length+'</b></div><p class="muted">'+(r.owner===state.player?'Eigene Region.':'Feindliche Region.')+'</p>':'Wähle eine Region auf der Karte.';
 const own=r&&r.owner===state.player;
 document.getElementById('deployBtn').disabled=!own||state.reinforcements<1||state.active!==state.player;
 document.getElementById('attackBtn').disabled=!own||r.troops<2||state.active!==state.player;
 document.getElementById('fortifyBtn').disabled=!own||r.troops<2||state.active!==state.player;
}
function startCampaign(){state.reinforcements=reinforceCount(state.player);log('Kampagne beginnt am 1. Januar 1800. Deine Fraktion: '+faction(state.player).name+'.');render()}
function saveGame(){const data={player:state.player,turn:state.turn,regions:regions.map(r=>({id:r.id,owner:r.owner,troops:r.troops}))};storageSet('nc-save',JSON.stringify(data));log('Spielstand lokal gespeichert.')}
function loadGame(){try{const data=JSON.parse(storageGet('nc-save'));if(!data)throw new Error('Kein Spielstand gefunden.');state.player=data.player;state.active=data.player;state.turn=data.turn;data.regions.forEach(x=>{const r=region(x.id);if(r){r.owner=x.owner;r.troops=x.troops}});state.reinforcements=reinforceCount(state.player);state.gameOver=false;log('Spielstand geladen.');render()}catch(e){log(e.message)}}
function reinforceCount(id){return Math.max(3,Math.floor(regions.filter(r=>r.owner===id).length/3))}
function deploy(id){const r=region(id);if(!r||r.owner!==state.player||state.reinforcements<1)return;r.troops++;state.reinforcements--;log('Verstärkung nach '+r.name+' verlegt.');render()}
function prepareAttack(targetId){
 const source=region(state.selected),target=region(targetId);
 if(!source||source.owner!==state.player||!target||target.owner===state.player||!neighbours.get(source.id).includes(target.id)||source.troops<2){log('Ungültiger Angriff: Wähle eine eigene Region und ein angrenzendes Feindgebiet.');return}
 state.target=targetId;renderMap();
 const terrainBonus=['mountain','highlands'].includes(target.terrain)?1:0;document.getElementById('attackDetails').innerHTML='<p><b>'+source.name+'</b> greift <b>'+target.name+'</b> an.</p><p>Angriff: bis zu '+Math.min(3,source.troops-1)+' Würfel · Verteidigung: bis zu '+Math.min(2,target.troops)+' Würfel.</p><p>Gelände: '+target.terrain+' · Verteidigungsbonus: +'+terrainBonus+'. Verteidiger gewinnen bei Gleichstand. Jeder Würfelvergleich verursacht einen Verlust.</p>';
 if(state.options.confirm)document.getElementById('attackDialog').showModal();else resolveAttack();
}
function roll(n){return Array.from({length:n},()=>1+Math.floor(Math.random()*6)).sort((a,b)=>b-a)}
function resolveAttack(){
 const a=region(state.selected),d=region(state.target);if(!a||!d)return;
 const ad=roll(Math.min(3,a.troops-1)),dd=roll(Math.min(2,d.troops));let al=0,dl=0;const bonus=['mountain','highlands'].includes(d.terrain)?1:0;
 for(let i=0;i<Math.min(ad.length,dd.length);i++){if(ad[i]>dd[i]+bonus)dl++;else al++}
 a.troops-=al;d.troops-=dl;
 log(a.name+' → '+d.name+' | Angriff ['+ad+'] / Verteidigung ['+dd+'] | Verluste: '+al+' / '+dl);
 if(d.troops<=0){d.owner=a.owner;d.troops=Math.max(1,a.troops-1);a.troops=1;log('Eroberung! '+faction(a.owner).name+' übernimmt '+d.name+'.')}
 state.target=null;document.getElementById('attackDialog').close();render();checkVictory()
}
function fortify(){const a=region(state.selected);if(!a||a.owner!==state.player||a.troops<2)return;const target=neighbours.get(a.id).map(region).find(r=>r.owner===state.player);if(!target){log('Keine eigene Nachbarregion für Truppenverlegung.');return}const moved=Math.floor((a.troops-1)/2);if(moved<1){log('Nicht genügend Truppen zum Verlegen.');return}a.troops-=moved;target.troops+=moved;log(moved+' Bataillone von '+a.name+' nach '+target.name+' verlegt.');render()}
function endTurn(){
 if(state.active!==state.player||state.gameOver)return;
 for(const f of factions.filter(x=>x.id!==state.player)){
  const owned=regions.filter(r=>r.owner===f.id);if(!owned.length)continue;
  const rein=reinforceCount(f.id);owned.sort((a,b)=>a.troops-b.troops);owned[0].troops+=rein;
  // Simple, deterministic-in-structure opportunistic AI; dice remain random.
  const candidates=owned.flatMap(src=>neighbours.get(src.id).map(region).filter(t=>t&&t.owner!==f.id&&src.troops>=3).map(t=>({src,t}))).sort((a,b)=>(b.src.troops-b.t.troops)-(a.src.troops-a.t.troops));
  const choice=candidates[0];if(choice){const {src,t}=choice;const ad=roll(Math.min(3,src.troops-1)),dd=roll(Math.min(2,t.troops));let al=0,dl=0;const bonus=['mountain','highlands'].includes(t.terrain)?1:0;for(let i=0;i<Math.min(ad.length,dd.length);i++){if(ad[i]>dd[i]+bonus)dl++;else al++}src.troops-=al;t.troops-=dl;if(t.troops<=0){t.owner=f.id;t.troops=Math.max(1,src.troops-1);src.troops=1;log(f.name+' erobert '+t.name+'.')}}
 }
 state.turn++;state.active=state.player;state.reinforcements=reinforceCount(state.player);log('Dein Zug beginnt. '+state.reinforcements+' Verstärkungen verfügbar.');render();checkVictory()
}
function checkVictory(){const count=regions.filter(r=>r.owner===state.player).length;if(count>=Math.ceil(regions.length*.75)){state.gameOver=true;log('SIEG! Du kontrollierst mindestens 75 % der Regionen.')}if(count===0){state.gameOver=true;log('NIEDERLAGE! Du kontrollierst keine Regionen mehr.')}if(state.gameOver){document.getElementById('phase').textContent='Kampagne beendet';document.getElementById('endTurnBtn').disabled=true}}
function openContext(id){selectRegion(id);document.getElementById('contextDetails').textContent=region(id).name+' — '+faction(region(id).owner).name+' — '+region(id).troops+' Bataillone';document.getElementById('contextDialog').showModal()}
document.getElementById('deployBtn').onclick=()=>deploy(state.selected);
document.getElementById('attackBtn').onclick=()=>{const r=region(state.selected);const t=neighbours.get(r.id).map(region).find(x=>x.owner!==state.player);if(t)prepareAttack(t.id);else log('Kein angrenzendes Feindgebiet gefunden. Wähle das Ziel direkt auf der Karte.')};
document.getElementById('fortifyBtn').onclick=fortify;document.getElementById('clearBtn').onclick=()=>{state.selected=null;render()};
document.getElementById('endTurnBtn').onclick=endTurn;
document.getElementById('resolveAttack').onclick=resolveAttack;document.getElementById('cancelAttack').onclick=()=>{state.target=null;document.getElementById('attackDialog').close();renderMap()};
document.getElementById('contextClose').onclick=()=>document.getElementById('contextDialog').close();
document.getElementById('contextDeploy').onclick=()=>{deploy(state.selected);document.getElementById('contextDialog').close()};
document.getElementById('contextFortify').onclick=()=>{fortify();document.getElementById('contextDialog').close()};
const playerPicker=document.getElementById('playerFaction');playerPicker.innerHTML=factions.map(f=>'<option value="'+f.id+'">'+f.name+'</option>').join('');playerPicker.value=state.player;playerPicker.onchange=()=>{if(state.turn===1){state.player=playerPicker.value;state.active=state.player;state.reinforcements=reinforceCount(state.player);log('Spielerfraktion: '+faction(state.player).name+'.');render()}else{playerPicker.value=state.player;log('Die Fraktion kann nach Kampagnenbeginn nicht mehr gewechselt werden.')}};
document.getElementById('saveBtn').onclick=saveGame;document.getElementById('loadBtn').onclick=loadGame;
document.getElementById('optionsBtn').onclick=()=>{document.getElementById('leftAction').value=state.options.left;document.getElementById('rightAction').value=state.options.right;document.getElementById('confirmAttack').checked=state.options.confirm;document.getElementById('optionsDialog').showModal()};
document.getElementById('saveOptions').onclick=()=>{state.options={left:document.getElementById('leftAction').value,right:document.getElementById('rightAction').value,confirm:document.getElementById('confirmAttack').checked};storageSet('nc-options',JSON.stringify(state.options));document.getElementById('optionsDialog').close();log('Steuerung aktualisiert und gespeichert.');};
document.getElementById('resetOptions').onclick=()=>{state.options={left:'select',right:'context',confirm:true};document.getElementById('leftAction').value='select';document.getElementById('rightAction').value='context';document.getElementById('confirmAttack').checked=true};
document.addEventListener('contextmenu',e=>{if(e.target.closest('#map'))e.preventDefault()});
startCampaign();
