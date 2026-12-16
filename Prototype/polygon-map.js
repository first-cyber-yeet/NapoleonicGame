(() => {
"use strict";
const URL="../build/europe-north-africa-near-east.geojson";
const svg=document.getElementById("map"),ns="http://www.w3.org/2000/svg",W=1200,H=700;
const bounds={west:-25,south:-5,east:65,north:75};
const project=([lon,lat])=>[(lon-bounds.west)/(bounds.east-bounds.west)*W,(bounds.north-lat)/(bounds.north-bounds.south)*H];
function pathForGeometry(g){const ps=g.type==="Polygon"?[g.coordinates]:g.type==="MultiPolygon"?g.coordinates:[];return ps.map(poly=>poly.map(ring=>ring.map((p,i)=>{const [x,y]=project(p);return(i?"L":"M")+x.toFixed(2)+" "+y.toFixed(2)}).join(" ")+" Z").join(" ")).join(" ")}
function colorFor(code){let h=0;for(const c of String(code||""))h=(h*31+c.charCodeAt(0))|0;return "hsl("+Math.abs(h)%360+" 27% 68%)"}
function esc(s){return String(s??"—").replace(/[&<>"']/g,c=>({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]))}
function show(p){const x=p.properties;document.getElementById("info").innerHTML="<h2>"+esc(x.name_en||x.name)+"</h2><p><b>Land:</b> "+esc(x.admin)+" ("+esc(x.adm0_a3)+")</p><p><b>Admin-1 code:</b> "+esc(x.adm1_code)+"</p><p><b>ISO:</b> "+esc(x.iso_3166_2)+"</p><p><b>Typ:</b> "+esc(x.type_en||x.type)+"</p><p><b>Spielregion-ID:</b> "+esc(x.game_region_id)+"</p><p class='small'>Politischer Besitzer 1800: nicht zugewiesen. Szenariodaten bleiben getrennt.</p>"}
async function main(){try{const res=await fetch(URL);if(!res.ok)throw new Error("GeoJSON fehlt ("+res.status+"). Zuerst GitHub-Workflow ausführen und build-Ordner entpacken.");const data=await res.json();
const bg=document.createElementNS(ns,"rect");bg.setAttribute("width",W);bg.setAttribute("height",H);bg.setAttribute("fill","#d7d0b9");svg.appendChild(bg);
for(const f of data.features){const el=document.createElementNS(ns,"path");el.setAttribute("d",pathForGeometry(f.geometry));el.setAttribute("class","land");el.setAttribute("fill",colorFor(f.properties.adm0_a3));el.setAttribute("fill-rule","evenodd");el.addEventListener("click",()=>show(f));const title=document.createElementNS(ns,"title");title.textContent=(f.properties.name_en||f.properties.name)+" — "+f.properties.admin;el.appendChild(title);svg.appendChild(el)}
document.getElementById("status").textContent=data.features.length+" Admin-1-Polygone · Natural Earth "+data.metadata.source_version;
}catch(e){document.getElementById("status").textContent=e.message;document.getElementById("info").innerHTML="<h2>Import noch nicht vorhanden</h2><p>"+esc(e.message)+"</p><p class='small'>Starte den GitHub-Workflow oder führe das Importskript lokal aus.</p>"}}
main();
})();