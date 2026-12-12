
public static class DashboardWidgets
{
    public static string Page => """
<!DOCTYPE html>
<html lang="fr">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta name="theme-color" content="#080910">
<title>Widgets — NOVA'S PANEL</title>
<style>
*{box-sizing:border-box}
body{margin:0;padding:20px;min-height:100vh;color:#f8f8ff;background:radial-gradient(ellipse at 12% 0%,#30134b 0%,transparent 42%),radial-gradient(ellipse at 92% 10%,#063449 0%,transparent 36%),#080910;font-family:Arial,sans-serif}
main{max-width:1100px;margin:auto}
h1{font-size:29px;letter-spacing:1px;background:linear-gradient(90deg,#bd55ff,#00d9ff);-webkit-background-clip:text;background-clip:text;color:transparent}
h2{font-size:25px;margin-bottom:8px}
p{color:#aab0c2;line-height:1.5}
.eyebrow{font-size:10px;letter-spacing:2px;color:#65dfff;font-weight:bold}
.nav{display:flex;gap:18px;flex-wrap:wrap;margin:18px 0 25px}
.nav a{color:#73ddff;text-decoration:none;font-size:14px}
.heading{display:flex;justify-content:space-between;align-items:center;gap:15px;flex-wrap:wrap}
.settings{display:flex;align-items:center;gap:10px;padding:12px 15px;border:1px solid #35334c;border-radius:13px;background:#151727;color:#fff}
.settings input{accent-color:#bd55ff;width:18px;height:18px}
.grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));grid-auto-flow:dense;gap:13px;margin:20px 0}
.widget,.add-slot{min-width:0;min-height:145px;border-radius:17px}
.widget{grid-column:span var(--span);position:relative;padding:17px;border:1px solid #604080;background:linear-gradient(145deg,#211631,#111321);overflow:hidden}
.rgb-on .widget{animation:rgbGlow 5s linear infinite}
.widget[draggable="true"]{cursor:grab}
.widget.dragging{opacity:.45}
@keyframes rgbGlow{0%,100%{border-color:#a34dff;box-shadow:0 0 12px #a34dff30}33%{border-color:#00d9ff;box-shadow:0 0 16px #00d9ff35}66%{border-color:#ff4fc8;box-shadow:0 0 16px #ff4fc835}}
.widget-top{display:flex;justify-content:space-between;align-items:center;gap:8px}
.widget-icon{font-size:25px}
.widget-controls{display:flex;gap:5px;align-items:center;flex-wrap:wrap}
.widget-controls select,.widget-controls button{border:1px solid #51436a;border-radius:8px;background:#111321;color:#fff;padding:6px;font-size:11px}
.widget-controls button{cursor:pointer}
.widget-controls .delete{color:#ff8ba6}
.widget h3{margin:13px 0 7px;color:#e5c9ff;font-size:14px}
.widget-value{font-size:25px;font-weight:bold;color:#fff;overflow-wrap:anywhere}
.widget-sub{font-size:11px;color:#aab0c2;margin-top:7px}
.add-slot{display:flex;justify-content:center;align-items:center;gap:8px;flex-direction:column;border:1px dashed #51436a;background:#111321;color:#aab0c2;cursor:pointer;transition:.2s}
.add-slot:hover{border-color:#bd55ff;color:#fff;background:#211631;box-shadow:0 0 16px #a34dff25}
.add-slot span{font-size:30px;color:#bd7bff}
.add-slot small{font-size:11px}
.modal-backdrop{position:fixed;inset:0;background:#000b;display:flex;align-items:center;justify-content:center;padding:20px;z-index:10}
.modal-backdrop[hidden]{display:none}
.modal{width:min(420px,100%);padding:22px;border:1px solid #604080;border-radius:18px;background:#151323;box-shadow:0 0 35px #a34dff30}
.modal label{display:block;margin:15px 0 7px;color:#65dfff;font-size:12px}
.modal select{width:100%;padding:12px;border:1px solid #51436a;border-radius:10px;background:#0d1020;color:#fff}
.modal-actions{display:flex;gap:10px;margin-top:18px}
.modal-actions button{flex:1;padding:12px;border:0;border-radius:10px;background:linear-gradient(100deg,#7025a5,#174e70);color:white;font-weight:bold;cursor:pointer}
.modal-actions .cancel{background:#29283a}
.notice{padding:13px;border:1px solid #35334c;border-radius:12px;background:#151727;color:#aab0c2;font-size:12px}
.settings select{border:1px solid #51436a;border-radius:8px;background:#111321;color:#fff;padding:6px}
.action-btn{display:block;width:100%;margin-top:13px;padding:11px;border:0;border-radius:11px;background:linear-gradient(100deg,#7025a5,#174e70);color:#fff;font-weight:bold;cursor:pointer}
.action-btn:hover{filter:brightness(1.2)}
.modal input[type="text"]{width:100%;padding:12px;border:1px solid #51436a;border-radius:10px;background:#0d1020;color:#fff}
.modal .hint{font-size:11px;color:#aab0c2;margin-top:6px}
/* Thème Glass : verre dépoli, reflets, bordures lumineuses */
body.glass{background:radial-gradient(ellipse at 15% 10%,#7c3aed88 0%,transparent 45%),radial-gradient(ellipse at 85% 15%,#06b6d488 0%,transparent 42%),radial-gradient(ellipse at 55% 95%,#ec489966 0%,transparent 45%),#0a0a14}
body.glass .widget,body.glass .add-slot,body.glass .settings,body.glass .notice,body.glass .modal{background:linear-gradient(135deg,rgba(255,255,255,.17),rgba(255,255,255,.05));-webkit-backdrop-filter:blur(22px) saturate(165%);backdrop-filter:blur(22px) saturate(165%);border:1px solid rgba(255,255,255,.30);box-shadow:0 18px 45px rgba(0,0,0,.35),inset 0 1px 0 rgba(255,255,255,.38)}
body.glass .widget{animation:none}
body.glass .widget h3{color:#fff}
body.glass .widget-sub,body.glass .notice,body.glass p{color:rgba(255,255,255,.78)}
body.glass .widget-controls select,body.glass .widget-controls button,body.glass .settings select{background:rgba(255,255,255,.14);border-color:rgba(255,255,255,.32)}
body.glass .action-btn{background:rgba(255,255,255,.20);border:1px solid rgba(255,255,255,.38);-webkit-backdrop-filter:blur(12px);backdrop-filter:blur(12px)}
body.glass .add-slot:hover{background:linear-gradient(135deg,rgba(255,255,255,.24),rgba(255,255,255,.08))}
@media(max-width:650px){
 body{padding:14px}
 .grid{grid-template-columns:repeat(2,minmax(0,1fr))}
 .widget{grid-column:span var(--mobile-span)}
 h1{font-size:25px}
 .widget-controls select,.widget-controls button{padding:5px}
}
</style>
</head>
<body>
<main>
<h1>✦ NOVA'S PANEL</h1>
<div class="eyebrow">PC CONTROL CENTER · RGB EDITION · V0.9.1</div>

<nav class="nav">
<a href="/">Accueil</a>
<a href="/commands">Commandes PC</a>
<a href="/audio">Audio</a>
<a href="/widgets">Widgets</a>
</nav>

<div class="heading">
<div>
<h2>Mon espace Widgets</h2>
<p>Ajoute, agrandis et organise tes widgets comme tu le souhaites.</p>
</div>
<div class="settings">
<label><input id="rgbToggle" type="checkbox" checked> Animation RGB</label>
<label>Thème
<select id="themeSelect">
<option value="nova">NOVA</option>
<option value="glass">Glass</option>
</select>
</label>
</div>
</div>

<div id="widgetGrid" class="grid rgb-on"></div>
<div class="notice" id="status">Chargement des widgets...</div>
</main>

<div class="modal-backdrop" id="picker" hidden>
<div class="modal">
<h2>Ajouter un widget</h2>
<p>Choisis ce que tu veux afficher.</p>
<label for="widgetType">Type de widget</label>
<select id="widgetType">
<option value="cpu">⚡ Utilisation CPU</option>
<option value="gpuLoad">🎮 Utilisation GPU</option>
<option value="temp">🌡️ Température GPU</option>
<option value="gpuName">🖥️ Nom de la carte graphique</option>
<option value="gpu">🎮 Carte graphique (nom + charge)</option>
<option value="ram">💾 Utilisation RAM</option>
<option value="ramUsed">💾 RAM utilisée</option>
<option value="download">⬇️ Téléchargement réseau</option>
<option value="upload">⬆️ Envoi réseau</option>
<option value="app">🚀 Ouvrir une application</option>
<option value="mic">🎙️ Couper / réactiver le micro</option>
</select>
<div id="appFields" hidden>
<label for="appName">Nom de l'application</label>
<input id="appName" type="text" placeholder="Ex : Discord">
<label for="appPath">Chemin complet du fichier</label>
<input id="appPath" type="text" placeholder="C:\Program Files\...\Discord.exe">
<div class="hint">Chemin complet d'un fichier .exe ou .lnk sur ton PC. Astuce : Maj + clic droit sur le fichier, puis « Copier en tant que chemin d'accès ».</div>
</div>
<div class="modal-actions">
<button class="cancel" onclick="closePicker()">Annuler</button>
<button onclick="confirmAdd()">Ajouter</button>
</div>
</div>
</div>

<script>
const STORAGE_KEY = 'novas-panel-widgets-v08';
const RGB_KEY = 'novas-panel-rgb-v08';
const THEME_KEY = 'novas-panel-theme-v09';

// Catalogue extensible : ajouter un widget = ajouter une entrée ici
// et une <option> dans le sélecteur. get/sub reçoivent les données (d),
// ou null si /api/monitor n'a pas encore répondu.
const catalog = {
 cpu:{title:'Utilisation CPU',icon:'⚡',get:d=>d&&d.cpu&&d.cpu.percent!=null?d.cpu.percent+'%':'--',sub:'Charge du processeur'},
 gpu:{title:'Carte graphique',icon:'🎮',get:d=>d?(d.gpuName||'GPU non détecté'):'--',sub:d=>d&&d.gpuLoad!=null?'Utilisation : '+d.gpuLoad+'%':'Charge non disponible'},
 gpuLoad:{title:'Utilisation GPU',icon:'🎮',get:d=>d&&d.gpuLoad!=null?d.gpuLoad+'%':'--',sub:'Charge de la carte graphique'},
 gpuName:{title:'Nom de la carte graphique',icon:'🖥️',get:d=>d?(d.gpuName||'GPU non détecté'):'--',sub:'Modèle détecté par Windows'},
 temp:{title:'Température GPU',icon:'🌡️',get:d=>d&&d.gpuTemperature!=null?d.gpuTemperature+' °C':'Indisponible',sub:'Température de la carte graphique'},
 ram:{title:'Mémoire RAM',icon:'💾',get:d=>d&&d.ramPercent!=null?d.ramPercent+'%':'--',sub:d=>d?d.ramUsed+' / '+d.ramTotal+' Go utilisés':'Mémoire système'},
 ramUsed:{title:'RAM utilisée',icon:'💾',get:d=>d&&d.ramUsed!=null?d.ramUsed+' Go':'--',sub:d=>d?'Sur '+d.ramTotal+' Go au total':'Mémoire système'},
 download:{title:'Téléchargement',icon:'⬇️',get:d=>d&&d.download!=null?d.download+' Mb/s':'--',sub:'Débit entrant'},
 upload:{title:'Envoi réseau',icon:'⬆️',get:d=>d&&d.upload!=null?d.upload+' Mb/s':'--',sub:'Débit sortant'},
 app:{title:'Ouvrir une application',icon:'🚀',get:(d,w)=>w.appName||'Application',sub:(d,w)=>w.appPath||'Aucun chemin renseigné',actionLabel:()=>'Ouvrir',action:w=>openApp(w)},
 mic:{title:'Microphone',icon:'🎙️',get:()=>audioData?(audioData.microphone.muted?'Micro coupé':'Micro actif'):'--',sub:()=>audioData?audioData.microphone.name:'État du micro indisponible',actionLabel:()=>audioData&&audioData.microphone.muted?'Réactiver le micro':'Couper le micro',action:()=>toggleMicrophone()}
};

let widgets=[];
let monitorData=null;
let audioData=null;
let dragId=null;

function makeId(){
 return Date.now().toString(36)+Math.random().toString(36).slice(2,8);
}

function defaultLayout(){
 return ['cpu','gpu','temp','ram'].map(type=>({id:makeId(),type:type,size:2}));
}

function loadLayout(){
 let firstVisit=false;
 try{
  const raw=localStorage.getItem(STORAGE_KEY);
  firstVisit=raw===null;
  const saved=JSON.parse(raw||'[]');
  if(Array.isArray(saved)){
   widgets=saved.filter(w=>w&&catalog[w.type]).map(w=>({
    id:String(w.id||makeId()),
    type:w.type,
    size:Math.max(1,Math.min(4,Number(w.size)||2)),
    appName:typeof w.appName==='string'?w.appName:'',
    appPath:typeof w.appPath==='string'?w.appPath:''
   }));
  }
 }catch{
  widgets=[];
 }
 // La grille ne doit jamais dépasser 16 cases, même avec une ancienne sauvegarde.
 let used=0;
 widgets=widgets.filter(w=>{
  if(used+w.size>16)return false;
  used+=w.size;
  return true;
 });
 if(firstVisit&&widgets.length===0)widgets=defaultLayout();
 let rgb=null;
 try{rgb=localStorage.getItem(RGB_KEY);}catch{}
 document.getElementById('rgbToggle').checked=rgb!=='false';
 applyRgb();
 let theme=null;
 try{theme=localStorage.getItem(THEME_KEY);}catch{}
 applyTheme(theme==='glass'?'glass':'nova');
}

function applyTheme(theme){
 document.body.classList.toggle('glass',theme==='glass');
 document.getElementById('themeSelect').value=theme;
 try{localStorage.setItem(THEME_KEY,theme);}catch{}
}

function saveLayout(){
 try{
  localStorage.setItem(STORAGE_KEY,JSON.stringify(widgets));
 }catch{
  document.getElementById('status').textContent=
   'Disposition non sauvegardée : le stockage du navigateur est indisponible.';
 }
}

function applyRgb(){
 const enabled=document.getElementById('rgbToggle').checked;
 document.getElementById('widgetGrid').classList.toggle('rgb-on',enabled);
 try{localStorage.setItem(RGB_KEY,String(enabled));}catch{}
}

function moveWidget(id,direction){
 const index=widgets.findIndex(w=>w.id===id);
 if(index<0)return;
 const target=index+direction;
 if(target<0||target>=widgets.length)return;
 [widgets[index],widgets[target]]=[widgets[target],widgets[index]];
 saveLayout();
 render();
}

function render(){
 const grid=document.getElementById('widgetGrid');
 grid.innerHTML='';

 const used=widgets.reduce((sum,w)=>sum+w.size,0);
 const emptySlots=Math.max(0,16-used);

 for(const w of widgets){
  const info=catalog[w.type];
  const card=document.createElement('article');
  card.className='widget';
  card.style.setProperty('--span',w.size);
  card.style.setProperty('--mobile-span',Math.min(w.size,2));
  card.draggable=true;
  card.addEventListener('dragstart',()=>{dragId=w.id;card.classList.add('dragging');});
  card.addEventListener('dragend',()=>{dragId=null;card.classList.remove('dragging');});
  card.addEventListener('dragover',event=>event.preventDefault());
  card.addEventListener('drop',event=>{
   event.preventDefault();
   if(!dragId||dragId===w.id)return;
   const from=widgets.findIndex(x=>x.id===dragId);
   const to=widgets.findIndex(x=>x.id===w.id);
   if(from<0||to<0)return;
   const moved=widgets.splice(from,1)[0];
   widgets.splice(to,0,moved);
   saveLayout();
   render();
  });

  const value=info.get(monitorData,w);
  const sub=typeof info.sub==='function'?info.sub(monitorData,w):info.sub;

  const top=document.createElement('div');
  top.className='widget-top';

  const icon=document.createElement('span');
  icon.className='widget-icon';
  icon.textContent=info.icon;

  const controls=document.createElement('div');
  controls.className='widget-controls';

  const size=document.createElement('select');
  size.setAttribute('aria-label','Taille du widget');
  for(let n=1;n<=4;n++){
   const option=document.createElement('option');
   option.value=String(n);
   option.textContent=n+' case'+(n>1?'s':'');
   option.selected=w.size===n;
   size.appendChild(option);
  }
  size.onchange=()=>resizeWidget(w.id,size.value);

  const up=document.createElement('button');
  up.textContent='↑';
  up.title='Déplacer vers le haut';
  up.disabled=widgets.indexOf(w)===0;
  up.onclick=()=>moveWidget(w.id,-1);

  const down=document.createElement('button');
  down.textContent='↓';
  down.title='Déplacer vers le bas';
  down.disabled=widgets.indexOf(w)===widgets.length-1;
  down.onclick=()=>moveWidget(w.id,1);

  const remove=document.createElement('button');
  remove.className='delete';
  remove.textContent='✕';
  remove.title='Supprimer le widget';
  remove.onclick=()=>removeWidget(w.id);

  controls.append(size,up,down,remove);
  top.append(icon,controls);

  const heading=document.createElement('h3');
  heading.textContent=info.title;

  const val=document.createElement('div');
  val.className='widget-value';
  val.textContent=value;

  const description=document.createElement('div');
  description.className='widget-sub';
  description.textContent=sub;

  card.append(top,heading,val,description);
  if(info.action){
   const actionButton=document.createElement('button');
   actionButton.className='action-btn';
   actionButton.textContent=info.actionLabel(w);
   actionButton.onclick=()=>info.action(w);
   card.appendChild(actionButton);
  }
  grid.appendChild(card);
 }

 for(let i=0;i<emptySlots;i++){
  const slot=document.createElement('button');
  slot.className='add-slot';
  slot.innerHTML='<span>＋</span><small>Ajouter un widget</small>';
  slot.onclick=openPicker;
  grid.appendChild(slot);
 }

 document.getElementById('status').textContent=widgets.length===0
  ?'Ta grille est vide. Appuie sur + pour ajouter ton premier widget.'
  :'Disposition sauvegardée automatiquement sur cet appareil.';
}

function updatePickerFields(){
 const isApp=document.getElementById('widgetType').value==='app';
 document.getElementById('appFields').hidden=!isApp;
}

function openPicker(){
 updatePickerFields();
 document.getElementById('picker').hidden=false;
}

function closePicker(){
 document.getElementById('picker').hidden=true;
}

function confirmAdd(){
 const type=document.getElementById('widgetType').value;
 if(!catalog[type])return;

 const used=widgets.reduce((sum,w)=>sum+w.size,0);
 if(used>=16){
  alert('Ta grille est pleine. Réduis la taille ou supprime un widget.');
  return;
 }

 const widget={id:makeId(),type:type,size:Math.min(2,16-used),appName:'',appPath:''};
 if(type==='app'){
  widget.appName=document.getElementById('appName').value.trim();
  widget.appPath=document.getElementById('appPath').value.trim().replace(/^"|"$/g,'');
  if(!widget.appName||!widget.appPath){
   alert("Donne un nom et le chemin complet du fichier de l'application.");
   return;
  }
  if(!/^[a-zA-Z]:\\/.test(widget.appPath)||!/\.(exe|lnk)$/i.test(widget.appPath)){
   alert('Le chemin doit être complet et se terminer par .exe ou .lnk, par exemple C:\\Program Files\\Discord\\Discord.exe');
   return;
  }
 }
 widgets.push(widget);
 saveLayout();
 closePicker();
 render();
}

function resizeWidget(id,value){
 const w=widgets.find(x=>x.id===id);
 if(!w)return;

 const newSize=Math.max(1,Math.min(4,Number(value)||1));
 const totalWithout=widgets.reduce((sum,x)=>sum+(x===w?0:x.size),0);

 if(totalWithout+newSize>16){
  alert('Il ne reste pas assez de cases disponibles pour cette taille.');
  render();
  return;
 }

 w.size=newSize;
 saveLayout();
 render();
}

function removeWidget(id){
 widgets=widgets.filter(w=>w.id!==id);
 saveLayout();
 render();
}

function showStatus(message){
 document.getElementById('status').textContent=message;
}

async function openApp(w){
 if(!confirm('Ouvrir '+(w.appName||'cette application')+' sur le PC ?'))return;
 showStatus('Ouverture de '+(w.appName||'l\'application')+'...');
 try{
  const response=await fetch('/api/widgets/open-app',{
   method:'POST',
   headers:{'Content-Type':'application/json'},
   body:JSON.stringify({path:w.appPath})
  });
  const data=await response.json();
  if(!response.ok)throw new Error(data.message||data.detail||('HTTP '+response.status));
  showStatus('✓ '+data.message);
 }catch(error){
  showStatus("Impossible d'ouvrir l'application : "+error.message);
 }
}

async function toggleMicrophone(){
 const muted=!(audioData&&audioData.microphone.muted);
 try{
  const response=await fetch('/api/audio/microphone/mute',{
   method:'POST',
   headers:{'Content-Type':'application/json'},
   body:JSON.stringify({muted:muted})
  });
  if(!response.ok)throw new Error('HTTP '+response.status);
  await refreshWidgets();
  showStatus(muted?'🎙️ Micro coupé.':'🎙️ Micro réactivé.');
 }catch(error){
  showStatus('Impossible de changer le micro : '+error.message);
 }
}

async function refreshWidgets(){
 try{
  const results=await Promise.allSettled([
   fetch('/api/monitor',{cache:'no-store'}),
   fetch('/api/audio',{cache:'no-store'})
  ]);
  const monitorResult=results[0];
  if(monitorResult.status!=='fulfilled')throw monitorResult.reason;
  const response=monitorResult.value;
  if(!response.ok)throw new Error('HTTP '+response.status);
  const data=await response.json();
  if(!data||typeof data!=='object')throw new Error('réponse JSON inattendue');
  monitorData=data;
  const audioResult=results[1];
  if(audioResult.status==='fulfilled'&&audioResult.value.ok){
   const audio=await audioResult.value.json();
   if(audio&&audio.microphone)audioData=audio;
  }
  render();
 }catch(error){
  // Les widgets restent affichés ; seul le message du bas signale le problème.
  render();
  document.getElementById('status').textContent=
   'Impossible de récupérer les données du PC ('+error.message+'). '+
   'Nouvel essai automatique dans 2 secondes.';
 }
}

document.getElementById('rgbToggle').addEventListener('change',applyRgb);
document.getElementById('themeSelect').addEventListener('change',event=>applyTheme(event.target.value));
document.getElementById('widgetType').addEventListener('change',updatePickerFields);

loadLayout();
render();
refreshWidgets();
setInterval(refreshWidgets,2000);
</script>
</body>
</html>
""";
}
