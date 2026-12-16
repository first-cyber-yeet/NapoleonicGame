(() => {
"use strict";
const URL="../build/europe-north-africa-near-east.geojson";
const svg=document.getElementById("map"),ns="http://www.w3.org/2000/svg";
const W=1200,H=900,PAD=24;
const RAD=Math.PI/180;
const LON0=20*RAD,LAT0=40*RAD;
function project([lon,lat]){
 const l=lon*RAD,p=lat*RAD,dl=l-LON0;
 const cosc=Math.sin(LAT0)*Math.sin(p)+Math.cos(LAT0)*Math.cos(p)*Math.cos(dl);
 const k=Math.sqrt(2/(1+cosc));
 return [k*Math.cos(p)*Math.sin(dl),k*(Math.cos(LAT0)*Math.sin(p)-Math.sin(LAT0)*Math.cos(p)*Math.cos(dl))];
}
function eachPoint(g,fn){
 const walk=v=>{if(typeof v[0]==="number")fn(v);else for(const c of v)walk(c)};
 walk(g.coordinates);
}
function esc(s){return String(s??"—").replace(/[&<>"']/g,c=>({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]))}
function colorFor(code){let h=0;for(const c of String(code||""))h=(h*31+c.charCodeAt(0))|0;return "hsl("+Math.abs(h)%360+" 27% 68%)"}
function show(f){
 const p=f.properties;
 document.getElementById("info").innerHTML="<h2>"+esc(p.name_en||p.name)+"</h2>"+
 "<p><b>Land:</b> "+esc(p.admin)+" ("+esc(p.adm0_a3)+")</p>"+
 "<p><b>Admin-1 code:</b> "+esc(p.adm1_code)+"</p>"+
 "<p><b>ISO:</b> "+esc(p.iso_3166_2)+"</p>"+
 "<p><b>Typ:</b> "+esc(p.type_en||p.type)+"</p>"+
 "<p><b>Spielregion-ID:</b> "+esc(p.game_region_id)+"</p>"+
 "<p class='small'>Geometriequelle: Natural Earth Admin-1. Politischer Besitzer 1800: noch nicht zugewiesen.</p>";
}
function makePath(g,transform){
 const polys=g.type==="Polygon"?[g.coordinates]:g.type==="MultiPolygon"?g.coordinates:[];
 return polys.map(poly=>poly.map(ring=>ring.map((pt,i)=>{const [x,y]=transform(project(pt));return(i?"L":"M")+x.toFixed(2)+" "+y.toFixed(2)}).join(" ")+" Z").join(" ")).join(" ");
}
async function main(){
 try{
  const res=await fetch(URL);
  if(!res.ok)throw new Error("GeoJSON fehlt ("+res.status+"). GitHub-Workflow ausführen und build-Ordner neben Prototype ablegen.");
  const data=await res.json();
  let minX=Infinity,minY=Infinity,maxX=-Infinity,maxY=-Infinity;
  for(const f of data.features)eachPoint(f.geometry,pt=>{const [x,y]=project(pt);minX=Math.min(minX,x);maxX=Math.max(maxX,x);minY=Math.min(minY,y);maxY=Math.max(maxY,y)});
  const scale=Math.min((W-2*PAD)/(maxX-minX),(H-2*PAD)/(maxY-minY));
  const ox=(W-(maxX-minX)*scale)/2-minX*scale;
  const oy=(H-(maxY-minY)*scale)/2+maxY*scale;
  const transform=([x,y])=>[ox+x*scale,oy-y*scale];
  const bg=document.createElementNS(ns,"rect");bg.setAttribute("width",W);bg.setAttribute("height",H);bg.setAttribute("fill","#d7d0b9");svg.appendChild(bg);
  for(const f of data.features){
   const el=document.createElementNS(ns,"path");el.setAttribute("d",makePath(f.geometry,transform));el.setAttribute("class","land");el.setAttribute("fill",colorFor(f.properties.adm0_a3));el.setAttribute("fill-rule","evenodd");el.addEventListener("click",()=>show(f));
   const title=document.createElementNS(ns,"title");title.textContent=(f.properties.name_en||f.properties.name)+" — "+f.properties.admin;el.appendChild(title);svg.appendChild(el);
  }
  svg.setAttribute("viewBox","0 0 "+W+" "+H);
  const e=data.metadata.extent;
  document.getElementById("status").textContent=data.features.length+" Admin-1-Polygone · Natural Earth "+data.metadata.source_version+" · LAEA-Vorschau · Ausschnitt "+e.west+"° bis "+e.east+"°";
 }catch(e){
  document.getElementById("status").textContent=e.message;
  document.getElementById("info").innerHTML="<h2>Import noch nicht vorhanden</h2><p>"+esc(e.message)+"</p><p class='small'>Starte den GitHub-Workflow oder führe das Importskript lokal aus.</p>";
 }
}
main();
})();