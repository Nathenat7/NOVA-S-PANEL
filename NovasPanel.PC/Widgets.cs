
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
<link rel="icon" href="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 64 64'%3E%3Cpath d='M32 3 56 17v30L32 61 8 47V17Z' fill='%23111321' stroke='%23a855f7' stroke-width='4'/%3E%3Cpath d='M22 44V20l20 24V20' fill='none' stroke='%2300d9ff' stroke-width='5' stroke-linecap='round'/%3E%3C/svg%3E">
<style>
*{box-sizing:border-box}
body{margin:0;padding:20px;min-height:100vh;color:#f8f8ff;background:radial-gradient(ellipse at 12% 0%,#30134b 0%,transparent 42%),radial-gradient(ellipse at 92% 10%,#063449 0%,transparent 36%),#080910;font-family:Arial,sans-serif}
main{max-width:1100px;margin:auto}
.brand{display:flex;align-items:center;gap:13px}
.nova-logo{width:52px;height:52px;border-radius:14px;object-fit:cover;filter:drop-shadow(0 0 10px rgba(168,85,247,.65))}
::selection{background:#7c3aed;color:#fff}
:focus-visible{outline:2px solid #00d9ff;outline-offset:2px}
.tour-dim{position:fixed;inset:0;background:rgba(3,4,10,.72);z-index:60}
.tour-highlight{position:relative;z-index:61;outline:3px solid #00d9ff;outline-offset:5px;border-radius:14px;box-shadow:0 0 0 6px rgba(0,217,255,.18),0 0 34px rgba(168,85,247,.65)}
#tourCard{position:fixed;left:50%;bottom:24px;transform:translateX(-50%);z-index:62;width:min(430px,calc(100vw - 32px));display:flex;gap:13px;padding:16px;border:1px solid #604080;border-radius:20px;background:linear-gradient(160deg,#211631,#0d1424);box-shadow:0 24px 60px rgba(0,0,0,.65)}
#tourCard img{width:74px;height:96px;object-fit:cover;object-position:center 22%;border-radius:14px;border:1px solid #a855f7}
#tourCard strong{color:#65dfff}
#tourText{margin:6px 0 12px;color:#e8e9ff;font-size:14px;line-height:1.5}
.tour-actions{display:flex;gap:8px;align-items:center}
.tour-actions button{border:0;border-radius:10px;padding:9px 14px;font-weight:bold;cursor:pointer;background:linear-gradient(100deg,#7025a5,#174e70);color:#fff}
.tour-actions .skip{background:#29283a}
#tourProgress{margin-left:auto;color:#aab0c2;font-size:12px}
#chatToggle{position:fixed;right:18px;bottom:18px;z-index:40;width:62px;height:62px;border-radius:50%;border:2px solid #a855f7;padding:0;overflow:hidden;background:#111321;cursor:pointer;box-shadow:0 14px 34px rgba(0,0,0,.5),0 0 18px rgba(168,85,247,.55)}
#chatToggle img{width:100%;height:100%;object-fit:cover;object-position:center 18%;display:block}
#chatPanel{position:fixed;right:18px;bottom:88px;z-index:40;width:min(370px,calc(100vw - 36px));height:min(520px,calc(100vh - 120px));display:flex;flex-direction:column;border:1px solid #604080;border-radius:20px;background:linear-gradient(160deg,#1c1430,#0d1424);box-shadow:0 24px 60px rgba(0,0,0,.6);overflow:hidden}
#chatPanel[hidden]{display:none}
.chat-head{display:flex;align-items:center;gap:10px;padding:13px 15px;border-bottom:1px solid #35334c}
.chat-head .nova-logo{width:42px;height:42px;border-radius:50%;object-fit:cover;object-position:center 28%}
.chat-head strong{font-size:15px}
.chat-head small{display:block;color:#8fffd4;font-size:11px}
.chat-hero{width:100%;height:170px;object-fit:cover;object-position:center 32%;display:block;border-bottom:1px solid #35334c}
#chatMessages{flex:1;overflow-y:auto;padding:14px;display:flex;flex-direction:column;gap:9px}
.chat-msg{max-width:86%;padding:10px 12px;border-radius:15px;font-size:13px;line-height:1.45;white-space:pre-line}
.chat-msg.bot{align-self:flex-start;background:#211631;border:1px solid #4c3570;border-bottom-left-radius:5px}
.chat-msg.user{align-self:flex-end;background:linear-gradient(100deg,#7025a5,#174e70);border-bottom-right-radius:5px}
.chat-quick{display:flex;gap:6px;flex-wrap:wrap;padding:0 12px 10px}
.chat-quick button{border:1px solid #51436a;border-radius:999px;background:#111321;color:#cfe9ff;padding:6px 10px;font-size:11px;cursor:pointer}
.chat-form{display:flex;gap:8px;padding:12px;border-top:1px solid #35334c}
#chatInput{flex:1;border:1px solid #51436a;border-radius:11px;background:#0d1020;color:#fff;padding:11px}
#chatSend{border:0;border-radius:11px;background:linear-gradient(100deg,#7025a5,#174e70);color:#fff;font-weight:bold;padding:0 16px;cursor:pointer}
h1{font-size:29px;letter-spacing:1px;background:linear-gradient(90deg,#bd55ff,#00d9ff);-webkit-background-clip:text;background-clip:text;color:transparent}
h2{font-size:25px;margin-bottom:8px}
p{color:#aab0c2;line-height:1.5}
.eyebrow{font-size:10px;letter-spacing:2px;color:#65dfff;font-weight:bold}
.nav{display:flex;gap:18px;flex-wrap:wrap;margin:18px 0 25px}
.nav a{color:#73ddff;text-decoration:none;font-size:14px}
.heading{display:flex;justify-content:space-between;align-items:center;gap:15px;flex-wrap:wrap}
.settings{display:flex;align-items:center;gap:10px;padding:12px 15px;border:1px solid #35334c;border-radius:13px;background:#151727;color:#fff}
.settings input{accent-color:#bd55ff;width:18px;height:18px}
.grid{display:grid;width:100%;max-width:1100px;grid-template-columns:repeat(4,minmax(0,1fr));grid-template-rows:repeat(4,145px);gap:13px;margin:20px 0;overflow:hidden}
.widget{grid-column:calc(var(--x) + 1) / span var(--span);grid-row:calc(var(--y) + 1) / span var(--rowspan,1)}
.widget{height:100%;max-width:100%}
.widget.shaped{border:0;overflow:hidden}
.widget>.shape-outline{position:absolute;inset:0;width:100%;height:100%;z-index:2;pointer-events:none;overflow:visible}
.shape-outline path{fill:none;stroke:#a855f7;stroke-width:3;stroke-linejoin:round;stroke-linecap:round;filter:drop-shadow(0 0 6px rgba(168,85,247,.8)) drop-shadow(0 10px 18px rgba(0,0,0,.35))}
.widget.shaped .widget-top,.widget.shaped h3,.widget.shaped .widget-value,.widget.shaped .widget-sub,.widget.shaped .action-btn{
 margin-left:var(--safe-left,0%);max-width:calc(var(--safe-width,100%) - 4px)}
.widget.shaped .action-btn{left:calc(var(--safe-left,0%) + 14px);right:auto;width:calc(var(--safe-width,100%) - 28px);margin-left:0}
.widget.shaped .widget-controls{gap:3px;justify-content:flex-end;max-width:100%}
.widget.shaped .widget-controls select,.widget.shaped .widget-controls button{padding:4px 5px;font-size:10px;border-radius:7px}
.widget.shaped{padding:14px}
.add-slot{grid-column:calc(var(--x) + 1);grid-row:calc(var(--y) + 1)}
.layout-bar{display:flex;gap:8px;flex-wrap:wrap;align-items:center;margin:14px 0 0}
.layout-bar select,.layout-bar button,.layout-bar input{border:1px solid #51436a;border-radius:9px;background:#111321;color:#fff;padding:8px 10px}
.layout-bar button{cursor:pointer}
#editToggle{font-weight:bold;border-color:#7c3aed;background:linear-gradient(100deg,#3b1470,#123a52)}
body.edit-mode #editToggle{background:linear-gradient(100deg,#7025a5,#174e70);border-color:#bd55ff}
body:not(.edit-mode) .widget-controls{display:none}
body:not(.edit-mode) .add-slot{display:none}
body:not(.edit-mode) .edit-only{display:none}
body:not(.edit-mode) .widget{cursor:default}
body.edit-mode .widget{outline:1px dashed rgba(168,85,247,.45);outline-offset:-5px}
.bell{position:relative}
.badge{position:absolute;top:-7px;right:-7px;background:#ff4fc8;color:#fff;border-radius:999px;font-size:10px;padding:2px 6px;font-weight:bold}
.notif-panel{margin-top:12px;padding:14px;border:1px solid #35334c;border-radius:14px;background:#151727}
.notif-panel[hidden]{display:none}
.notif-item{padding:9px 0;border-bottom:1px solid #29283a;font-size:13px}
.notif-item small{color:#aab0c2;display:block;margin-top:3px}
#toasts{position:fixed;right:16px;bottom:16px;z-index:30;display:flex;flex-direction:column;gap:9px;max-width:min(92vw,360px)}
.toast{padding:13px 15px;border-radius:13px;background:linear-gradient(145deg,#241536,#101c2b);border:1px solid #604080;color:#fff;box-shadow:0 14px 35px rgba(0,0,0,.45);animation:toastIn .25s ease}
.toast.error{border-color:#ff658b}
.toast.warning{border-color:#ffb84d}
@keyframes toastIn{from{opacity:0;transform:translateY(10px)}to{opacity:1;transform:none}}
body.glass .toast,body.glass .notif-panel{background:linear-gradient(135deg,rgba(255,255,255,.18),rgba(255,255,255,.06));-webkit-backdrop-filter:blur(20px) saturate(160%);backdrop-filter:blur(20px) saturate(160%);border-color:rgba(255,255,255,.32)}
.widget,.add-slot{min-width:0;min-height:145px;border-radius:17px}
.widget{position:relative;padding:17px;border:1px solid #604080;background:linear-gradient(145deg,#211631,#111321);overflow:hidden}
.rgb-on .widget{animation:rgbGlow 5s linear infinite}
.widget[draggable="true"]{cursor:grab}
.widget.dragging{opacity:.45}
@keyframes rgbGlow{0%,100%{border-color:#a34dff;box-shadow:0 0 12px #a34dff30}33%{border-color:#00d9ff;box-shadow:0 0 16px #00d9ff35}66%{border-color:#ff4fc8;box-shadow:0 0 16px #ff4fc835}}
.widget-top{display:flex;justify-content:space-between;align-items:center;gap:8px}
.widget-icon{font-size:25px}
.widget-logo{width:42px;height:42px;object-fit:contain;border-radius:10px;filter:drop-shadow(0 4px 10px rgba(0,0,0,.45))}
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
.action-btn{position:absolute;left:14px;right:14px;bottom:12px;z-index:3;display:block;width:auto;margin:0;padding:10px;border:0;border-radius:11px;background:linear-gradient(100deg,#7025a5,#174e70);color:#fff;font-weight:bold;cursor:pointer}
.widget.has-action{padding-bottom:58px}
.sparkline{position:absolute;left:12px;right:12px;bottom:8px;width:calc(100% - 24px);height:42px;pointer-events:none}
.widget.has-action .sparkline{bottom:52px}
.widget.shaped .sparkline{left:calc(var(--safe-left,0%) + 12px);width:calc(var(--safe-width,100%) - 24px)}
.action-btn:hover{filter:brightness(1.2)}
.modal input{width:100%;padding:12px;border:1px solid #51436a;border-radius:10px;background:#0d1020;color:#fff}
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
/* Formes des blocs */
body.shape-round .widget,body.shape-round .add-slot{border-radius:34px}
body.shape-square .widget,body.shape-square .add-slot{border-radius:4px}
body.shape-pill .widget,body.shape-pill .add-slot{border-radius:999px;padding-left:30px;padding-right:30px}
body.shape-ice .widget,body.shape-ice .add-slot{
 border-radius:22px;
 border:1px solid rgba(190,242,255,.75);
 background:
  repeating-linear-gradient(90deg,transparent 0 calc(100% / var(--span,1) - 2px),rgba(224,251,255,.55) calc(100% / var(--span,1) - 2px) calc(100% / var(--span,1))),
  linear-gradient(145deg,rgba(224,251,255,.42),rgba(125,211,252,.16) 42%,rgba(56,189,248,.30) 78%,rgba(186,230,253,.38));
 -webkit-backdrop-filter:blur(14px) saturate(150%);
 backdrop-filter:blur(14px) saturate(150%);
 box-shadow:inset 0 2px 0 rgba(255,255,255,.85),inset 0 -14px 24px rgba(56,189,248,.28),inset 12px 0 24px rgba(255,255,255,.20),0 16px 34px rgba(14,116,233,.28);
 animation:none;
}
body.shape-ice .widget::after{
 content:"";position:absolute;inset:0;pointer-events:none;
 background:linear-gradient(115deg,transparent 30%,rgba(255,255,255,.42) 44%,transparent 58%);
}
body.shape-ice .widget h3{color:#e0f7ff;text-shadow:0 1px 8px rgba(2,132,199,.55)}
body.shape-ice .widget-value{color:#ffffff;text-shadow:0 2px 12px rgba(2,132,199,.65)}
body.shape-ice .widget-sub{color:rgba(224,247,255,.92)}
body.shape-ice .add-slot{color:#e0f7ff}
body.shape-ice .add-slot span{color:#ffffff;text-shadow:0 0 14px rgba(125,211,252,.95)}
@media(max-width:650px){
 body{padding:14px}
 .grid{grid-template-columns:repeat(2,minmax(0,1fr));grid-template-rows:none}
 .widget{grid-column:span var(--mobile-span);grid-row:span var(--rowspan,1)}
 .add-slot{grid-column:auto;grid-row:auto}
 h1{font-size:25px}
 .widget-controls select,.widget-controls button{padding:5px}
}
</style>
</head>
<body>
<main>
<div class="brand"><img class="nova-logo" src="/assets/nova-logo.webp" alt="Logo NOVA"><h1>NOVA'S PANEL</h1></div>
<div class="eyebrow">PC CONTROL CENTER · RGB EDITION · V1.2.0</div>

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
<label>Forme
<select id="shapeSelect">
<option value="classic">Classique</option>
<option value="ice">🧊 Glaçon</option>
<option value="round">Arrondie</option>
<option value="square">Carrée</option>
<option value="pill">Pilule</option>
</select>
</label>
</div>
</div>

<div class="layout-bar">
<label>Disposition
<button type="button" id="editToggle" aria-pressed="false">✏️ Modifier</button>
<select id="layoutSelect"></select>
</label>
<button type="button" class="edit-only" id="layoutNew">＋ Nouvelle</button>
<button type="button" class="edit-only" id="layoutRename">Renommer</button>
<button type="button" class="edit-only" id="layoutDelete">Supprimer</button>
<button type="button" class="edit-only" id="layoutExport">⬇ Exporter</button>
<button type="button" class="edit-only" id="layoutImport">⬆ Importer</button>
<input type="file" id="layoutFile" accept="application/json" hidden>
<button type="button" class="bell" id="notifBell">🔔 Notifications<span class="badge" id="notifBadge" hidden>0</span></button>
</div>
<div class="notif-panel" id="notifPanel" hidden>
<strong>Notifications</strong>
<div id="notifList"></div>
<button type="button" id="notifClear">Tout effacer</button>
</div>
<div class="layout-bar">
<label>Code PIN téléphone
<input id="pinSet" type="password" inputmode="numeric" maxlength="8" placeholder="4 à 8 chiffres">
</label>
<button type="button" id="pinEnable">Activer / modifier</button>
<button type="button" id="pinDisable">Désactiver</button>
<span id="pinState">Sécurité : vérification...</span>
</div>
<div class="layout-bar">
<strong>📱 Appairage téléphone</strong>
<button type="button" id="pairGenerate">Générer un code sur le PC</button>
<span id="pairCode"></span>
<span id="pairQr" style="display:inline-block;background:#fff;padding:8px;border-radius:12px;line-height:0"></span>
<label>Code reçu
<input id="pairInput" type="text" inputmode="numeric" maxlength="6" placeholder="6 chiffres">
</label>
<label>Nom de l'appareil
<input id="pairName" type="text" maxlength="40" placeholder="Mon téléphone">
</label>
<button type="button" id="pairClaim">Appairer cet appareil</button>
<span id="pairState">Appairage : vérification...</span>
</div>
<div class="layout-bar" id="pairDevices"></div>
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
<option value="steam">🎮 Jeu Steam installé</option>
<option value="disk">💽 Espace disque libre</option>
<option value="uptime">⏱️ Durée de fonctionnement</option>
<option value="clock">🕐 Horloge</option>
<option value="volume">🔊 Volume général</option>
</select>
<div id="steamFields" hidden>
<label for="steamGame">Jeu détecté dans ta bibliothèque Steam</label>
<select id="steamGame"><option value="">Chargement des jeux Steam...</option></select>
<div class="hint" id="steamHint">Les jeux installés sur le PC apparaissent ici automatiquement.</div>
</div>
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

<div class="modal-backdrop" id="pinModal" hidden>
<div class="modal">
<h2>Code PIN requis</h2>
<p>Entre le code PIN défini sur le PC pour contrôler le panneau depuis cet appareil.</p>
<label for="pinInput">Code PIN</label>
<input id="pinInput" type="password" inputmode="numeric" maxlength="8">
<div class="modal-actions">
<button class="cancel" onclick="closePinModal()">Annuler</button>
<button onclick="submitPin()">Déverrouiller</button>
</div>
</div>
</div>
<div id="toasts"></div>
<div id="tourRoot" hidden>
 <div class="tour-dim"></div>
 <div id="tourCard">
  <img src="/assets/nova-robot.webp" alt="NOVA">
  <div>
   <strong id="tourTitle">NOVA</strong>
   <p id="tourText"></p>
   <div class="tour-actions">
    <button type="button" id="tourNext">Suivant</button>
    <button type="button" class="skip" id="tourSkip">Passer</button>
    <span id="tourProgress"></span>
   </div>
  </div>
 </div>
</div>
<button type="button" id="chatToggle" aria-label="Ouvrir l'assistant NOVA"><img src="/assets/nova-robot.webp" alt="NOVA"></button>
<section id="chatPanel" hidden aria-label="Assistant NOVA">
 <div class="chat-head"><img class="nova-logo" src="/assets/nova-robot.webp" alt="NOVA"><div><strong>NOVA</strong><small>● Assistant du panneau</small></div></div>
 <img class="chat-hero" src="/assets/nova-robot.webp" alt="NOVA, robot assistant">
 <div id="chatMessages"></div>
 <div class="chat-quick">
  <button type="button" data-chat="état du pc">État du PC</button>
  <button type="button" data-chat="température gpu">Température GPU</button>
  <button type="button" data-chat="ouvre steam">Ouvrir Steam</button>
  <button type="button" data-chat="coupe le micro">Couper le micro</button>
  <button type="button" data-chat="aide">Aide</button>
 </div>
 <div class="chat-form">
  <input id="chatInput" type="text" placeholder="Demande à NOVA..." autocomplete="off">
  <button type="button" id="chatSend">Envoyer</button>
 </div>
</section>

<script>
/* qrcode-generator 1.4.4 — MIT License, Kazuhiko Arase */
/**
 * Minified by jsDelivr using Terser v5.37.0.
 * Original file: /npm/qrcode-generator@1.4.4/qrcode.js
 *
 * Do NOT use SRI with dynamically generated files! More information: https://www.jsdelivr.com/using-sri-with-dynamic-files
 */
var qrcode=function(){var t=function(t,r){var e=t,n=g[r],o=null,i=0,a=null,u=[],f={},c=function(t,r){o=function(t){for(var r=new Array(t),e=0;e<t;e+=1){r[e]=new Array(t);for(var n=0;n<t;n+=1)r[e][n]=null}return r}(i=4*e+17),l(0,0),l(i-7,0),l(0,i-7),s(),h(),d(t,r),e>=7&&v(t),null==a&&(a=p(e,n,u)),w(a,r)},l=function(t,r){for(var e=-1;e<=7;e+=1)if(!(t+e<=-1||i<=t+e))for(var n=-1;n<=7;n+=1)r+n<=-1||i<=r+n||(o[t+e][r+n]=0<=e&&e<=6&&(0==n||6==n)||0<=n&&n<=6&&(0==e||6==e)||2<=e&&e<=4&&2<=n&&n<=4)},h=function(){for(var t=8;t<i-8;t+=1)null==o[t][6]&&(o[t][6]=t%2==0);for(var r=8;r<i-8;r+=1)null==o[6][r]&&(o[6][r]=r%2==0)},s=function(){for(var t=B.getPatternPosition(e),r=0;r<t.length;r+=1)for(var n=0;n<t.length;n+=1){var i=t[r],a=t[n];if(null==o[i][a])for(var u=-2;u<=2;u+=1)for(var f=-2;f<=2;f+=1)o[i+u][a+f]=-2==u||2==u||-2==f||2==f||0==u&&0==f}},v=function(t){for(var r=B.getBCHTypeNumber(e),n=0;n<18;n+=1){var a=!t&&1==(r>>n&1);o[Math.floor(n/3)][n%3+i-8-3]=a}for(n=0;n<18;n+=1){a=!t&&1==(r>>n&1);o[n%3+i-8-3][Math.floor(n/3)]=a}},d=function(t,r){for(var e=n<<3|r,a=B.getBCHTypeInfo(e),u=0;u<15;u+=1){var f=!t&&1==(a>>u&1);u<6?o[u][8]=f:u<8?o[u+1][8]=f:o[i-15+u][8]=f}for(u=0;u<15;u+=1){f=!t&&1==(a>>u&1);u<8?o[8][i-u-1]=f:u<9?o[8][15-u-1+1]=f:o[8][15-u-1]=f}o[i-8][8]=!t},w=function(t,r){for(var e=-1,n=i-1,a=7,u=0,f=B.getMaskFunction(r),c=i-1;c>0;c-=2)for(6==c&&(c-=1);;){for(var g=0;g<2;g+=1)if(null==o[n][c-g]){var l=!1;u<t.length&&(l=1==(t[u]>>>a&1)),f(n,c-g)&&(l=!l),o[n][c-g]=l,-1==(a-=1)&&(u+=1,a=7)}if((n+=e)<0||i<=n){n-=e,e=-e;break}}},p=function(t,r,e){for(var n=A.getRSBlocks(t,r),o=b(),i=0;i<e.length;i+=1){var a=e[i];o.put(a.getMode(),4),o.put(a.getLength(),B.getLengthInBits(a.getMode(),t)),a.write(o)}var u=0;for(i=0;i<n.length;i+=1)u+=n[i].dataCount;if(o.getLengthInBits()>8*u)throw"code length overflow. ("+o.getLengthInBits()+">"+8*u+")";for(o.getLengthInBits()+4<=8*u&&o.put(0,4);o.getLengthInBits()%8!=0;)o.putBit(!1);for(;!(o.getLengthInBits()>=8*u||(o.put(236,8),o.getLengthInBits()>=8*u));)o.put(17,8);return function(t,r){for(var e=0,n=0,o=0,i=new Array(r.length),a=new Array(r.length),u=0;u<r.length;u+=1){var f=r[u].dataCount,c=r[u].totalCount-f;n=Math.max(n,f),o=Math.max(o,c),i[u]=new Array(f);for(var g=0;g<i[u].length;g+=1)i[u][g]=255&t.getBuffer()[g+e];e+=f;var l=B.getErrorCorrectPolynomial(c),h=k(i[u],l.getLength()-1).mod(l);for(a[u]=new Array(l.getLength()-1),g=0;g<a[u].length;g+=1){var s=g+h.getLength()-a[u].length;a[u][g]=s>=0?h.getAt(s):0}}var v=0;for(g=0;g<r.length;g+=1)v+=r[g].totalCount;var d=new Array(v),w=0;for(g=0;g<n;g+=1)for(u=0;u<r.length;u+=1)g<i[u].length&&(d[w]=i[u][g],w+=1);for(g=0;g<o;g+=1)for(u=0;u<r.length;u+=1)g<a[u].length&&(d[w]=a[u][g],w+=1);return d}(o,n)};f.addData=function(t,r){var e=null;switch(r=r||"Byte"){case"Numeric":e=M(t);break;case"Alphanumeric":e=x(t);break;case"Byte":e=m(t);break;case"Kanji":e=L(t);break;default:throw"mode:"+r}u.push(e),a=null},f.isDark=function(t,r){if(t<0||i<=t||r<0||i<=r)throw t+","+r;return o[t][r]},f.getModuleCount=function(){return i},f.make=function(){if(e<1){for(var t=1;t<40;t++){for(var r=A.getRSBlocks(t,n),o=b(),i=0;i<u.length;i++){var a=u[i];o.put(a.getMode(),4),o.put(a.getLength(),B.getLengthInBits(a.getMode(),t)),a.write(o)}var g=0;for(i=0;i<r.length;i++)g+=r[i].dataCount;if(o.getLengthInBits()<=8*g)break}e=t}c(!1,function(){for(var t=0,r=0,e=0;e<8;e+=1){c(!0,e);var n=B.getLostPoint(f);(0==e||t>n)&&(t=n,r=e)}return r}())},f.createTableTag=function(t,r){t=t||2;var e="";e+='<table style="',e+=" border-width: 0px; border-style: none;",e+=" border-collapse: collapse;",e+=" padding: 0px; margin: "+(r=void 0===r?4*t:r)+"px;",e+='">',e+="<tbody>";for(var n=0;n<f.getModuleCount();n+=1){e+="<tr>";for(var o=0;o<f.getModuleCount();o+=1)e+='<td style="',e+=" border-width: 0px; border-style: none;",e+=" border-collapse: collapse;",e+=" padding: 0px; margin: 0px;",e+=" width: "+t+"px;",e+=" height: "+t+"px;",e+=" background-color: ",e+=f.isDark(n,o)?"#000000":"#ffffff",e+=";",e+='"/>';e+="</tr>"}return e+="</tbody>",e+="</table>"},f.createSvgTag=function(t,r,e,n){var o={};"object"==typeof arguments[0]&&(t=(o=arguments[0]).cellSize,r=o.margin,e=o.alt,n=o.title),t=t||2,r=void 0===r?4*t:r,(e="string"==typeof e?{text:e}:e||{}).text=e.text||null,e.id=e.text?e.id||"qrcode-description":null,(n="string"==typeof n?{text:n}:n||{}).text=n.text||null,n.id=n.text?n.id||"qrcode-title":null;var i,a,u,c,g=f.getModuleCount()*t+2*r,l="";for(c="l"+t+",0 0,"+t+" -"+t+",0 0,-"+t+"z ",l+='<svg version="1.1" xmlns="http://www.w3.org/2000/svg"',l+=o.scalable?"":' width="'+g+'px" height="'+g+'px"',l+=' viewBox="0 0 '+g+" "+g+'" ',l+=' preserveAspectRatio="xMinYMin meet"',l+=n.text||e.text?' role="img" aria-labelledby="'+y([n.id,e.id].join(" ").trim())+'"':"",l+=">",l+=n.text?'<title id="'+y(n.id)+'">'+y(n.text)+"</title>":"",l+=e.text?'<description id="'+y(e.id)+'">'+y(e.text)+"</description>":"",l+='<rect width="100%" height="100%" fill="white" cx="0" cy="0"/>',l+='<path d="',a=0;a<f.getModuleCount();a+=1)for(u=a*t+r,i=0;i<f.getModuleCount();i+=1)f.isDark(a,i)&&(l+="M"+(i*t+r)+","+u+c);return l+='" stroke="transparent" fill="black"/>',l+="</svg>"},f.createDataURL=function(t,r){t=t||2,r=void 0===r?4*t:r;var e=f.getModuleCount()*t+2*r,n=r,o=e-r;return I(e,e,(function(r,e){if(n<=r&&r<o&&n<=e&&e<o){var i=Math.floor((r-n)/t),a=Math.floor((e-n)/t);return f.isDark(a,i)?0:1}return 1}))},f.createImgTag=function(t,r,e){t=t||2,r=void 0===r?4*t:r;var n=f.getModuleCount()*t+2*r,o="";return o+="<img",o+=' src="',o+=f.createDataURL(t,r),o+='"',o+=' width="',o+=n,o+='"',o+=' height="',o+=n,o+='"',e&&(o+=' alt="',o+=y(e),o+='"'),o+="/>"};var y=function(t){for(var r="",e=0;e<t.length;e+=1){var n=t.charAt(e);switch(n){case"<":r+="&lt;";break;case">":r+="&gt;";break;case"&":r+="&amp;";break;case'"':r+="&quot;";break;default:r+=n}}return r};return f.createASCII=function(t,r){if((t=t||1)<2)return function(t){t=void 0===t?2:t;var r,e,n,o,i,a=1*f.getModuleCount()+2*t,u=t,c=a-t,g={"██":"█","█ ":"▀"," █":"▄","  ":" "},l={"██":"▀","█ ":"▀"," █":" ","  ":" "},h="";for(r=0;r<a;r+=2){for(n=Math.floor((r-u)/1),o=Math.floor((r+1-u)/1),e=0;e<a;e+=1)i="█",u<=e&&e<c&&u<=r&&r<c&&f.isDark(n,Math.floor((e-u)/1))&&(i=" "),u<=e&&e<c&&u<=r+1&&r+1<c&&f.isDark(o,Math.floor((e-u)/1))?i+=" ":i+="█",h+=t<1&&r+1>=c?l[i]:g[i];h+="\n"}return a%2&&t>0?h.substring(0,h.length-a-1)+Array(a+1).join("▀"):h.substring(0,h.length-1)}(r);t-=1,r=void 0===r?2*t:r;var e,n,o,i,a=f.getModuleCount()*t+2*r,u=r,c=a-r,g=Array(t+1).join("██"),l=Array(t+1).join("  "),h="",s="";for(e=0;e<a;e+=1){for(o=Math.floor((e-u)/t),s="",n=0;n<a;n+=1)i=1,u<=n&&n<c&&u<=e&&e<c&&f.isDark(o,Math.floor((n-u)/t))&&(i=0),s+=i?g:l;for(o=0;o<t;o+=1)h+=s+"\n"}return h.substring(0,h.length-1)},f.renderTo2dContext=function(t,r){r=r||2;for(var e=f.getModuleCount(),n=0;n<e;n++)for(var o=0;o<e;o++)t.fillStyle=f.isDark(n,o)?"black":"white",t.fillRect(n*r,o*r,r,r)},f};t.stringToBytes=(t.stringToBytesFuncs={default:function(t){for(var r=[],e=0;e<t.length;e+=1){var n=t.charCodeAt(e);r.push(255&n)}return r}}).default,t.createStringToBytes=function(t,r){var e=function(){for(var e=S(t),n=function(){var t=e.read();if(-1==t)throw"eof";return t},o=0,i={};;){var a=e.read();if(-1==a)break;var u=n(),f=n()<<8|n();i[String.fromCharCode(a<<8|u)]=f,o+=1}if(o!=r)throw o+" != "+r;return i}(),n="?".charCodeAt(0);return function(t){for(var r=[],o=0;o<t.length;o+=1){var i=t.charCodeAt(o);if(i<128)r.push(i);else{var a=e[t.charAt(o)];"number"==typeof a?(255&a)==a?r.push(a):(r.push(a>>>8),r.push(255&a)):r.push(n)}}return r}};var r,e,n,o,i,a=1,u=2,f=4,c=8,g={L:1,M:0,Q:3,H:2},l=0,h=1,s=2,v=3,d=4,w=5,p=6,y=7,B=(r=[[],[6,18],[6,22],[6,26],[6,30],[6,34],[6,22,38],[6,24,42],[6,26,46],[6,28,50],[6,30,54],[6,32,58],[6,34,62],[6,26,46,66],[6,26,48,70],[6,26,50,74],[6,30,54,78],[6,30,56,82],[6,30,58,86],[6,34,62,90],[6,28,50,72,94],[6,26,50,74,98],[6,30,54,78,102],[6,28,54,80,106],[6,32,58,84,110],[6,30,58,86,114],[6,34,62,90,118],[6,26,50,74,98,122],[6,30,54,78,102,126],[6,26,52,78,104,130],[6,30,56,82,108,134],[6,34,60,86,112,138],[6,30,58,86,114,142],[6,34,62,90,118,146],[6,30,54,78,102,126,150],[6,24,50,76,102,128,154],[6,28,54,80,106,132,158],[6,32,58,84,110,136,162],[6,26,54,82,110,138,166],[6,30,58,86,114,142,170]],e=1335,n=7973,i=function(t){for(var r=0;0!=t;)r+=1,t>>>=1;return r},(o={}).getBCHTypeInfo=function(t){for(var r=t<<10;i(r)-i(e)>=0;)r^=e<<i(r)-i(e);return 21522^(t<<10|r)},o.getBCHTypeNumber=function(t){for(var r=t<<12;i(r)-i(n)>=0;)r^=n<<i(r)-i(n);return t<<12|r},o.getPatternPosition=function(t){return r[t-1]},o.getMaskFunction=function(t){switch(t){case l:return function(t,r){return(t+r)%2==0};case h:return function(t,r){return t%2==0};case s:return function(t,r){return r%3==0};case v:return function(t,r){return(t+r)%3==0};case d:return function(t,r){return(Math.floor(t/2)+Math.floor(r/3))%2==0};case w:return function(t,r){return t*r%2+t*r%3==0};case p:return function(t,r){return(t*r%2+t*r%3)%2==0};case y:return function(t,r){return(t*r%3+(t+r)%2)%2==0};default:throw"bad maskPattern:"+t}},o.getErrorCorrectPolynomial=function(t){for(var r=k([1],0),e=0;e<t;e+=1)r=r.multiply(k([1,C.gexp(e)],0));return r},o.getLengthInBits=function(t,r){if(1<=r&&r<10)switch(t){case a:return 10;case u:return 9;case f:case c:return 8;default:throw"mode:"+t}else if(r<27)switch(t){case a:return 12;case u:return 11;case f:return 16;case c:return 10;default:throw"mode:"+t}else{if(!(r<41))throw"type:"+r;switch(t){case a:return 14;case u:return 13;case f:return 16;case c:return 12;default:throw"mode:"+t}}},o.getLostPoint=function(t){for(var r=t.getModuleCount(),e=0,n=0;n<r;n+=1)for(var o=0;o<r;o+=1){for(var i=0,a=t.isDark(n,o),u=-1;u<=1;u+=1)if(!(n+u<0||r<=n+u))for(var f=-1;f<=1;f+=1)o+f<0||r<=o+f||0==u&&0==f||a==t.isDark(n+u,o+f)&&(i+=1);i>5&&(e+=3+i-5)}for(n=0;n<r-1;n+=1)for(o=0;o<r-1;o+=1){var c=0;t.isDark(n,o)&&(c+=1),t.isDark(n+1,o)&&(c+=1),t.isDark(n,o+1)&&(c+=1),t.isDark(n+1,o+1)&&(c+=1),0!=c&&4!=c||(e+=3)}for(n=0;n<r;n+=1)for(o=0;o<r-6;o+=1)t.isDark(n,o)&&!t.isDark(n,o+1)&&t.isDark(n,o+2)&&t.isDark(n,o+3)&&t.isDark(n,o+4)&&!t.isDark(n,o+5)&&t.isDark(n,o+6)&&(e+=40);for(o=0;o<r;o+=1)for(n=0;n<r-6;n+=1)t.isDark(n,o)&&!t.isDark(n+1,o)&&t.isDark(n+2,o)&&t.isDark(n+3,o)&&t.isDark(n+4,o)&&!t.isDark(n+5,o)&&t.isDark(n+6,o)&&(e+=40);var g=0;for(o=0;o<r;o+=1)for(n=0;n<r;n+=1)t.isDark(n,o)&&(g+=1);return e+=Math.abs(100*g/r/r-50)/5*10},o),C=function(){for(var t=new Array(256),r=new Array(256),e=0;e<8;e+=1)t[e]=1<<e;for(e=8;e<256;e+=1)t[e]=t[e-4]^t[e-5]^t[e-6]^t[e-8];for(e=0;e<255;e+=1)r[t[e]]=e;var n={glog:function(t){if(t<1)throw"glog("+t+")";return r[t]},gexp:function(r){for(;r<0;)r+=255;for(;r>=256;)r-=255;return t[r]}};return n}();function k(t,r){if(void 0===t.length)throw t.length+"/"+r;var e=function(){for(var e=0;e<t.length&&0==t[e];)e+=1;for(var n=new Array(t.length-e+r),o=0;o<t.length-e;o+=1)n[o]=t[o+e];return n}(),n={getAt:function(t){return e[t]},getLength:function(){return e.length},multiply:function(t){for(var r=new Array(n.getLength()+t.getLength()-1),e=0;e<n.getLength();e+=1)for(var o=0;o<t.getLength();o+=1)r[e+o]^=C.gexp(C.glog(n.getAt(e))+C.glog(t.getAt(o)));return k(r,0)},mod:function(t){if(n.getLength()-t.getLength()<0)return n;for(var r=C.glog(n.getAt(0))-C.glog(t.getAt(0)),e=new Array(n.getLength()),o=0;o<n.getLength();o+=1)e[o]=n.getAt(o);for(o=0;o<t.getLength();o+=1)e[o]^=C.gexp(C.glog(t.getAt(o))+r);return k(e,0).mod(t)}};return n}var A=function(){var t=[[1,26,19],[1,26,16],[1,26,13],[1,26,9],[1,44,34],[1,44,28],[1,44,22],[1,44,16],[1,70,55],[1,70,44],[2,35,17],[2,35,13],[1,100,80],[2,50,32],[2,50,24],[4,25,9],[1,134,108],[2,67,43],[2,33,15,2,34,16],[2,33,11,2,34,12],[2,86,68],[4,43,27],[4,43,19],[4,43,15],[2,98,78],[4,49,31],[2,32,14,4,33,15],[4,39,13,1,40,14],[2,121,97],[2,60,38,2,61,39],[4,40,18,2,41,19],[4,40,14,2,41,15],[2,146,116],[3,58,36,2,59,37],[4,36,16,4,37,17],[4,36,12,4,37,13],[2,86,68,2,87,69],[4,69,43,1,70,44],[6,43,19,2,44,20],[6,43,15,2,44,16],[4,101,81],[1,80,50,4,81,51],[4,50,22,4,51,23],[3,36,12,8,37,13],[2,116,92,2,117,93],[6,58,36,2,59,37],[4,46,20,6,47,21],[7,42,14,4,43,15],[4,133,107],[8,59,37,1,60,38],[8,44,20,4,45,21],[12,33,11,4,34,12],[3,145,115,1,146,116],[4,64,40,5,65,41],[11,36,16,5,37,17],[11,36,12,5,37,13],[5,109,87,1,110,88],[5,65,41,5,66,42],[5,54,24,7,55,25],[11,36,12,7,37,13],[5,122,98,1,123,99],[7,73,45,3,74,46],[15,43,19,2,44,20],[3,45,15,13,46,16],[1,135,107,5,136,108],[10,74,46,1,75,47],[1,50,22,15,51,23],[2,42,14,17,43,15],[5,150,120,1,151,121],[9,69,43,4,70,44],[17,50,22,1,51,23],[2,42,14,19,43,15],[3,141,113,4,142,114],[3,70,44,11,71,45],[17,47,21,4,48,22],[9,39,13,16,40,14],[3,135,107,5,136,108],[3,67,41,13,68,42],[15,54,24,5,55,25],[15,43,15,10,44,16],[4,144,116,4,145,117],[17,68,42],[17,50,22,6,51,23],[19,46,16,6,47,17],[2,139,111,7,140,112],[17,74,46],[7,54,24,16,55,25],[34,37,13],[4,151,121,5,152,122],[4,75,47,14,76,48],[11,54,24,14,55,25],[16,45,15,14,46,16],[6,147,117,4,148,118],[6,73,45,14,74,46],[11,54,24,16,55,25],[30,46,16,2,47,17],[8,132,106,4,133,107],[8,75,47,13,76,48],[7,54,24,22,55,25],[22,45,15,13,46,16],[10,142,114,2,143,115],[19,74,46,4,75,47],[28,50,22,6,51,23],[33,46,16,4,47,17],[8,152,122,4,153,123],[22,73,45,3,74,46],[8,53,23,26,54,24],[12,45,15,28,46,16],[3,147,117,10,148,118],[3,73,45,23,74,46],[4,54,24,31,55,25],[11,45,15,31,46,16],[7,146,116,7,147,117],[21,73,45,7,74,46],[1,53,23,37,54,24],[19,45,15,26,46,16],[5,145,115,10,146,116],[19,75,47,10,76,48],[15,54,24,25,55,25],[23,45,15,25,46,16],[13,145,115,3,146,116],[2,74,46,29,75,47],[42,54,24,1,55,25],[23,45,15,28,46,16],[17,145,115],[10,74,46,23,75,47],[10,54,24,35,55,25],[19,45,15,35,46,16],[17,145,115,1,146,116],[14,74,46,21,75,47],[29,54,24,19,55,25],[11,45,15,46,46,16],[13,145,115,6,146,116],[14,74,46,23,75,47],[44,54,24,7,55,25],[59,46,16,1,47,17],[12,151,121,7,152,122],[12,75,47,26,76,48],[39,54,24,14,55,25],[22,45,15,41,46,16],[6,151,121,14,152,122],[6,75,47,34,76,48],[46,54,24,10,55,25],[2,45,15,64,46,16],[17,152,122,4,153,123],[29,74,46,14,75,47],[49,54,24,10,55,25],[24,45,15,46,46,16],[4,152,122,18,153,123],[13,74,46,32,75,47],[48,54,24,14,55,25],[42,45,15,32,46,16],[20,147,117,4,148,118],[40,75,47,7,76,48],[43,54,24,22,55,25],[10,45,15,67,46,16],[19,148,118,6,149,119],[18,75,47,31,76,48],[34,54,24,34,55,25],[20,45,15,61,46,16]],r=function(t,r){var e={};return e.totalCount=t,e.dataCount=r,e},e={};return e.getRSBlocks=function(e,n){var o=function(r,e){switch(e){case g.L:return t[4*(r-1)+0];case g.M:return t[4*(r-1)+1];case g.Q:return t[4*(r-1)+2];case g.H:return t[4*(r-1)+3];default:return}}(e,n);if(void 0===o)throw"bad rs block @ typeNumber:"+e+"/errorCorrectionLevel:"+n;for(var i=o.length/3,a=[],u=0;u<i;u+=1)for(var f=o[3*u+0],c=o[3*u+1],l=o[3*u+2],h=0;h<f;h+=1)a.push(r(c,l));return a},e}(),b=function(){var t=[],r=0,e={getBuffer:function(){return t},getAt:function(r){var e=Math.floor(r/8);return 1==(t[e]>>>7-r%8&1)},put:function(t,r){for(var n=0;n<r;n+=1)e.putBit(1==(t>>>r-n-1&1))},getLengthInBits:function(){return r},putBit:function(e){var n=Math.floor(r/8);t.length<=n&&t.push(0),e&&(t[n]|=128>>>r%8),r+=1}};return e},M=function(t){var r=a,e=t,n={getMode:function(){return r},getLength:function(t){return e.length},write:function(t){for(var r=e,n=0;n+2<r.length;)t.put(o(r.substring(n,n+3)),10),n+=3;n<r.length&&(r.length-n==1?t.put(o(r.substring(n,n+1)),4):r.length-n==2&&t.put(o(r.substring(n,n+2)),7))}},o=function(t){for(var r=0,e=0;e<t.length;e+=1)r=10*r+i(t.charAt(e));return r},i=function(t){if("0"<=t&&t<="9")return t.charCodeAt(0)-"0".charCodeAt(0);throw"illegal char :"+t};return n},x=function(t){var r=u,e=t,n={getMode:function(){return r},getLength:function(t){return e.length},write:function(t){for(var r=e,n=0;n+1<r.length;)t.put(45*o(r.charAt(n))+o(r.charAt(n+1)),11),n+=2;n<r.length&&t.put(o(r.charAt(n)),6)}},o=function(t){if("0"<=t&&t<="9")return t.charCodeAt(0)-"0".charCodeAt(0);if("A"<=t&&t<="Z")return t.charCodeAt(0)-"A".charCodeAt(0)+10;switch(t){case" ":return 36;case"$":return 37;case"%":return 38;case"*":return 39;case"+":return 40;case"-":return 41;case".":return 42;case"/":return 43;case":":return 44;default:throw"illegal char :"+t}};return n},m=function(r){var e=f,n=t.stringToBytes(r),o={getMode:function(){return e},getLength:function(t){return n.length},write:function(t){for(var r=0;r<n.length;r+=1)t.put(n[r],8)}};return o},L=function(r){var e=c,n=t.stringToBytesFuncs.SJIS;if(!n)throw"sjis not supported.";!function(){var t=n("友");if(2!=t.length||38726!=(t[0]<<8|t[1]))throw"sjis not supported."}();var o=n(r),i={getMode:function(){return e},getLength:function(t){return~~(o.length/2)},write:function(t){for(var r=o,e=0;e+1<r.length;){var n=(255&r[e])<<8|255&r[e+1];if(33088<=n&&n<=40956)n-=33088;else{if(!(57408<=n&&n<=60351))throw"illegal char at "+(e+1)+"/"+n;n-=49472}n=192*(n>>>8&255)+(255&n),t.put(n,13),e+=2}if(e<r.length)throw"illegal char at "+(e+1)}};return i},D=function(){var t=[],r={writeByte:function(r){t.push(255&r)},writeShort:function(t){r.writeByte(t),r.writeByte(t>>>8)},writeBytes:function(t,e,n){e=e||0,n=n||t.length;for(var o=0;o<n;o+=1)r.writeByte(t[o+e])},writeString:function(t){for(var e=0;e<t.length;e+=1)r.writeByte(t.charCodeAt(e))},toByteArray:function(){return t},toString:function(){var r="";r+="[";for(var e=0;e<t.length;e+=1)e>0&&(r+=","),r+=t[e];return r+="]"}};return r},S=function(t){var r=t,e=0,n=0,o=0,i={read:function(){for(;o<8;){if(e>=r.length){if(0==o)return-1;throw"unexpected end of file./"+o}var t=r.charAt(e);if(e+=1,"="==t)return o=0,-1;t.match(/^\s$/)||(n=n<<6|a(t.charCodeAt(0)),o+=6)}var i=n>>>o-8&255;return o-=8,i}},a=function(t){if(65<=t&&t<=90)return t-65;if(97<=t&&t<=122)return t-97+26;if(48<=t&&t<=57)return t-48+52;if(43==t)return 62;if(47==t)return 63;throw"c:"+t};return i},I=function(t,r,e){for(var n=function(t,r){var e=t,n=r,o=new Array(t*r),i={setPixel:function(t,r,n){o[r*e+t]=n},write:function(t){t.writeString("GIF87a"),t.writeShort(e),t.writeShort(n),t.writeByte(128),t.writeByte(0),t.writeByte(0),t.writeByte(0),t.writeByte(0),t.writeByte(0),t.writeByte(255),t.writeByte(255),t.writeByte(255),t.writeString(","),t.writeShort(0),t.writeShort(0),t.writeShort(e),t.writeShort(n),t.writeByte(0);var r=a(2);t.writeByte(2);for(var o=0;r.length-o>255;)t.writeByte(255),t.writeBytes(r,o,255),o+=255;t.writeByte(r.length-o),t.writeBytes(r,o,r.length-o),t.writeByte(0),t.writeString(";")}},a=function(t){for(var r=1<<t,e=1+(1<<t),n=t+1,i=u(),a=0;a<r;a+=1)i.add(String.fromCharCode(a));i.add(String.fromCharCode(r)),i.add(String.fromCharCode(e));var f,c,g,l=D(),h=(f=l,c=0,g=0,{write:function(t,r){if(t>>>r!=0)throw"length over";for(;c+r>=8;)f.writeByte(255&(t<<c|g)),r-=8-c,t>>>=8-c,g=0,c=0;g|=t<<c,c+=r},flush:function(){c>0&&f.writeByte(g)}});h.write(r,n);var s=0,v=String.fromCharCode(o[s]);for(s+=1;s<o.length;){var d=String.fromCharCode(o[s]);s+=1,i.contains(v+d)?v+=d:(h.write(i.indexOf(v),n),i.size()<4095&&(i.size()==1<<n&&(n+=1),i.add(v+d)),v=d)}return h.write(i.indexOf(v),n),h.write(e,n),h.flush(),l.toByteArray()},u=function(){var t={},r=0,e={add:function(n){if(e.contains(n))throw"dup key:"+n;t[n]=r,r+=1},size:function(){return r},indexOf:function(r){return t[r]},contains:function(r){return void 0!==t[r]}};return e};return i}(t,r),o=0;o<r;o+=1)for(var i=0;i<t;i+=1)n.setPixel(i,o,e(i,o));var a=D();n.write(a);for(var u=function(){var t=0,r=0,e=0,n="",o={},i=function(t){n+=String.fromCharCode(a(63&t))},a=function(t){if(t<0);else{if(t<26)return 65+t;if(t<52)return t-26+97;if(t<62)return t-52+48;if(62==t)return 43;if(63==t)return 47}throw"n:"+t};return o.writeByte=function(n){for(t=t<<8|255&n,r+=8,e+=1;r>=6;)i(t>>>r-6),r-=6},o.flush=function(){if(r>0&&(i(t<<6-r),t=0,r=0),e%3!=0)for(var o=3-e%3,a=0;a<o;a+=1)n+="="},o.toString=function(){return n},o}(),f=a.toByteArray(),c=0;c<f.length;c+=1)u.writeByte(f[c]);return u.flush(),"data:image/gif;base64,"+u};return t}();qrcode.stringToBytesFuncs["UTF-8"]=function(t){return function(t){for(var r=[],e=0;e<t.length;e++){var n=t.charCodeAt(e);n<128?r.push(n):n<2048?r.push(192|n>>6,128|63&n):n<55296||n>=57344?r.push(224|n>>12,128|n>>6&63,128|63&n):(e++,n=65536+((1023&n)<<10|1023&t.charCodeAt(e)),r.push(240|n>>18,128|n>>12&63,128|n>>6&63,128|63&n))}return r}(t)},function(t){"function"==typeof define&&define.amd?define([],t):"object"==typeof exports&&(module.exports=t())}((function(){return qrcode}));
//# sourceMappingURL=/sm/26b4b0d0b1e283d6b3ec9857ac597d7a60c76ac17be1ef4c965f03086de426bb.map
</script>
<script>
const STORAGE_KEY = 'novas-panel-widgets-v08';
const RGB_KEY = 'novas-panel-rgb-v08';
const THEME_KEY = 'novas-panel-theme-v09';
const LAYOUTS_KEY = 'novas-panel-layouts-v12';
const NOTIF_KEY = 'novas-panel-notifications-v12';
const SHAPE_KEY = 'novas-panel-shape-v12';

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
 mic:{title:'Microphone',icon:'🎙️',get:()=>audioData?(audioData.microphone.muted?'Micro coupé':'Micro actif'):'--',sub:()=>audioData?audioData.microphone.name:'État du micro indisponible',actionLabel:()=>audioData&&audioData.microphone.muted?'Réactiver le micro':'Couper le micro',action:()=>toggleMicrophone()},
 steam:{title:'Jeu Steam',icon:'🎮',get:(d,w)=>w.appName||'Jeu Steam',sub:()=>'Installé via Steam',actionLabel:()=>'Jouer',action:w=>openSteamGame(w)},
 disk:{title:'Espace disque libre',icon:'💽',get:d=>d&&d.diskFreeGB!=null?d.diskFreeGB+' Go libres':'--',sub:d=>d&&d.diskTotalGB?'Sur '+d.diskTotalGB+' Go au total':'Disque système'},
 uptime:{title:'Durée de fonctionnement',icon:'⏱️',get:d=>d&&d.uptimeSeconds!=null?formatUptime(d.uptimeSeconds):'--',sub:'Depuis le démarrage du PC'},
 clock:{title:'Horloge',icon:'🕐',get:()=>new Date().toLocaleTimeString('fr-FR',{hour:'2-digit',minute:'2-digit'}),sub:()=>new Date().toLocaleDateString('fr-FR',{weekday:'long',day:'numeric',month:'long'})},
 volume:{title:'Volume général',icon:'🔊',get:()=>audioData&&audioData.output?audioData.output.volume+'%':'--',sub:()=>audioData&&audioData.output?audioData.output.name:'Sortie audio',actionLabel:()=>'+10 % de volume',action:()=>raiseVolume()}
};

const TETRIS_SHAPES={
 rect:null,
 square:[[0,0],[1,0],[0,1],[1,1]],
 bar:[[0,0],[1,0],[2,0],[3,0]],
 L:[[0,0],[0,1],[0,2],[1,2]],
 T:[[0,0],[1,0],[2,0],[1,1]],
 S:[[1,0],[2,0],[0,1],[1,1]],
 Z:[[0,0],[1,0],[1,1],[2,1]]
};

function formatUptime(seconds){
 const days=Math.floor(seconds/86400);
 const hours=Math.floor(seconds%86400/3600);
 const minutes=Math.floor(seconds%3600/60);
 return (days?days+' j ':'')+hours+' h '+minutes+' min';
}

async function raiseVolume(){
 if(!audioData||!audioData.output)return;
 const next=Math.min(100,(audioData.output.volume||0)+10);
 try{
  const response=await fetch('/api/audio/output/volume',{method:'POST',
   headers:{'Content-Type':'application/json'},body:JSON.stringify({volume:next})});
  if(response.status===401){openPinModal(null);return;}
  if(!response.ok)throw new Error('Volume refusé');
  notify('Volume','Volume réglé à '+next+' %.','success');
  refreshWidgets();
 }catch(error){
  notify('Volume impossible',error.message,'error');
 }
}

const HISTORY={cpu:[],gpuLoad:[],temp:[],ram:[],download:[],upload:[]};
const HISTORY_TYPES={cpu:'cpu',gpuLoad:'gpuLoad',temp:'temp',ram:'ram',download:'download',upload:'upload'};

function pushHistory(d){
 if(!d)return;
 const values={
  cpu:d.cpu?d.cpu.percent:null,
  gpuLoad:d.gpuLoad,
  temp:d.gpuTemperature,
  ram:d.ramPercent,
  download:d.download,
  upload:d.upload
 };
 for(const key of Object.keys(HISTORY)){
  if(values[key]!=null&&isFinite(values[key])){
   HISTORY[key].push(values[key]);
   if(HISTORY[key].length>40)HISTORY[key].shift();
  }
 }
}

function drawSparkline(canvas,values){
 const ctx=canvas.getContext('2d');
 const width=canvas.width=canvas.clientWidth*2||300;
 const height=canvas.height=84;
 ctx.clearRect(0,0,width,height);
 if(values.length<2)return;
 const max=Math.max(...values,10)*1.15;
 const min=Math.min(...values,0);
 const range=(max-min)||1;
 const points=values.map((value,index)=>[
  index/(values.length-1)*width,
  height-6-((value-min)/range)*(height-14)
 ]);
 const gradient=ctx.createLinearGradient(0,0,width,0);
 gradient.addColorStop(0,'#a855f7');
 gradient.addColorStop(1,'#00d9ff');
 ctx.beginPath();
 points.forEach(([x,y],index)=>index===0?ctx.moveTo(x,y):ctx.lineTo(x,y));
 ctx.strokeStyle=gradient;
 ctx.lineWidth=3.5;
 ctx.lineJoin='round';
 ctx.stroke();
 ctx.lineTo(width,height);
 ctx.lineTo(0,height);
 ctx.closePath();
 ctx.fillStyle='rgba(124,58,237,.18)';
 ctx.fill();
}

let widgets=[];
let layoutsData={active:'Principal',layouts:{Principal:[]}};
let editMode=localStorage.getItem('novas-panel-edit-v15')==='1';

function applyEditMode(){
 document.body.classList.toggle('edit-mode',editMode);
 const toggle=document.getElementById('editToggle');
 if(toggle){
  toggle.textContent=editMode?'✅ Terminer':'✏️ Modifier';
  toggle.setAttribute('aria-pressed',editMode?'true':'false');
 }
 localStorage.setItem('novas-panel-edit-v15',editMode?'1':'0');
}
let monitorData=null;
let audioData=null;
let dragId=null;
let targetCell=null;
let notifications=[];
let unreadNotifs=0;
let gpuTempAlerted=false;
let pendingPinRetry=null;

function makeId(){
 return Date.now().toString(36)+Math.random().toString(36).slice(2,8);
}

function cleanWidgets(saved){
 if(!Array.isArray(saved))return [];
 return saved.filter(w=>w&&catalog[w.type]).map(w=>({
  id:String(w.id||makeId()),
  type:w.type,
  size:Math.max(1,Math.min(4,Number(w.size)||2)),
  x:Number.isInteger(w.x)?Math.max(0,Math.min(3,w.x)):null,
  y:Number.isInteger(w.y)?Math.max(0,Math.min(3,w.y)):null,
  appName:typeof w.appName==='string'?w.appName:'',
  appPath:typeof w.appPath==='string'?w.appPath:'',
  steamAppId:typeof w.steamAppId==='string'?w.steamAppId:'',
  shape:TETRIS_SHAPES.hasOwnProperty(w.shape)?w.shape:'rect',
  rotation:[0,1,2,3].includes(w.rotation)?w.rotation:0
 }));
}

function defaultLayout(){
 return ['cpu','gpu','temp','ram'].map((type,i)=>({
  id:makeId(),type:type,size:2,x:(i%2)*2,y:Math.floor(i/2),
  appName:'',appPath:'',steamAppId:'',shape:'rect',rotation:0
 }));
}

function shapeCells(w){
 let cells;
 if(!w.shape||w.shape==='rect'){
  cells=[];
  for(let dx=0;dx<w.size;dx++)cells.push([dx,0]);
 }else{
  cells=TETRIS_SHAPES[w.shape].map(([x,y])=>[x,y]);
  for(let r=0;r<(w.rotation||0);r++){
   cells=cells.map(([x,y])=>[-y,x]);
   const minX=Math.min(...cells.map(c=>c[0]));
   const minY=Math.min(...cells.map(c=>c[1]));
   cells=cells.map(([x,y])=>[x-minX,y-minY]);
  }
 }
 return cells;
}

function shapeOutlinePoints(w){
 const bounds=shapeBounds(w);
 const filled=new Set(bounds.cells.map(([x,y])=>x+','+y));
 const edges=new Map();
 function addEdge(x1,y1,x2,y2){
  const key=x1+','+y1;
  if(!edges.has(key))edges.set(key,[]);
  edges.get(key).push([x2,y2]);
 }
 for(const [x,y] of bounds.cells){
  if(!filled.has(x+','+(y-1)))addEdge(x,y,x+1,y);
  if(!filled.has((x+1)+','+y))addEdge(x+1,y,x+1,y+1);
  if(!filled.has(x+','+(y+1)))addEdge(x+1,y+1,x,y+1);
  if(!filled.has((x-1)+','+y))addEdge(x,y+1,x,y);
 }
 const startKey=edges.keys().next().value;
 const start=startKey.split(',').map(Number);
 const points=[start];
 let current=start;
 for(let guard=0;guard<200;guard++){
  const nexts=edges.get(current[0]+','+current[1])||[];
  if(nexts.length===0)break;
  const next=nexts.shift();
  if(next[0]===start[0]&&next[1]===start[1])break;
  points.push(next);
  current=next;
 }
 const simplified=points.filter((point,i)=>{
  const prev=points[(i+points.length-1)%points.length];
  const next=points[(i+1)%points.length];
  return !((prev[0]===point[0]&&point[0]===next[0])||(prev[1]===point[1]&&point[1]===next[1]));
 });
 return simplified;
}

function shapeSafeSegment(w){
 const bounds=shapeBounds(w);
 const topCells=bounds.cells.filter(([x,y])=>y===0).map(([x])=>x).sort((a,b)=>a-b);
 let start=topCells[0], end=topCells[0];
 for(const x of topCells.slice(1)){
  if(x===end+1)end=x;
  else break;
 }
 return {
  left:start/bounds.width*100,
  width:(end-start+1)/bounds.width*100
 };
}

function roundedShapePath(points,radius){
 const count=points.length;
 let path='';
 for(let i=0;i<count;i++){
  const prev=points[(i+count-1)%count];
  const current=points[i];
  const next=points[(i+1)%count];
  const toPrev=[prev[0]-current[0],prev[1]-current[1]];
  const toNext=[next[0]-current[0],next[1]-current[1]];
  const lenPrev=Math.hypot(toPrev[0],toPrev[1])||1;
  const lenNext=Math.hypot(toNext[0],toNext[1])||1;
  const r=Math.min(radius,lenPrev/2,lenNext/2);
  const start=[current[0]+toPrev[0]/lenPrev*r,current[1]+toPrev[1]/lenPrev*r];
  const end=[current[0]+toNext[0]/lenNext*r,current[1]+toNext[1]/lenNext*r];
  path+=(i===0?'M':'L')+start[0].toFixed(1)+' '+start[1].toFixed(1);
  path+=' Q'+current[0].toFixed(1)+' '+current[1].toFixed(1)+' '+end[0].toFixed(1)+' '+end[1].toFixed(1);
 }
 return path+' Z';
}

function shapePixelPoints(w,totalWidth,totalHeight){
 const bounds=shapeBounds(w);
 const gap=13;
 const cellWidth=(totalWidth-(bounds.width-1)*gap)/bounds.width;
 const cellHeight=(totalHeight-(bounds.height-1)*gap)/bounds.height;
 return shapeOutlinePoints(w).map(([x,y])=>[
  x===0?0:x*cellWidth+(x-1)*gap,
  y===0?0:y*cellHeight+(y-1)*gap
 ]);
}

function applyShapeGeometry(card,w){
 const width=card.offsetWidth;
 const height=card.offsetHeight;
 if(!width||!height)return;
 const points=shapePixelPoints(w,width,height);
 const path=roundedShapePath(points,16);
 card.style.clipPath="path('"+path+"')";
 const svg=card.querySelector('.shape-outline');
 if(svg){
  svg.setAttribute('viewBox','0 0 '+width+' '+height);
  const outline=svg.querySelector('path');
  if(outline)outline.setAttribute('d',path);
 }
}

function shapeBounds(w){
 const cells=shapeCells(w);
 return {
  width:Math.max(...cells.map(c=>c[0]))+1,
  height:Math.max(...cells.map(c=>c[1]))+1,
  cells:cells
 };
}

function occupiedCells(exceptId){
 const cells=new Set();
 for(const w of widgets){
  if(w.id===exceptId||w.x===null||w.y===null)continue;
  for(const [dx,dy] of shapeCells(w))cells.add((w.x+dx)+','+(w.y+dy));
 }
 return cells;
}

function canPlaceCells(x,y,cells,exceptId){
 const occupied=occupiedCells(exceptId);
 for(const [dx,dy] of cells){
  const cx=x+dx, cy=y+dy;
  if(cx<0||cy<0||cx>3||cy>3)return false;
  if(occupied.has(cx+','+cy))return false;
 }
 return true;
}

function canPlace(x,y,size,exceptId){
 const cells=[];
 for(let dx=0;dx<size;dx++)cells.push([dx,0]);
 return canPlaceCells(x,y,cells,exceptId);
}

function firstFreeCell(size){
 for(let y=0;y<4;y++){
  for(let x=0;x<4;x++){
   if(canPlace(x,y,size,null))return {x:x,y:y};
  }
 }
 return null;
}

function firstFreeOriginFor(w){
 const cells=shapeCells(w);
 for(let y=0;y<4;y++){
  for(let x=0;x<4;x++){
   if(canPlaceCells(x,y,cells,w.id))return {x:x,y:y};
  }
 }
 return null;
}

function setWidgetShape(id,shape){
 const w=widgets.find(x=>x.id===id);
 if(!w||!TETRIS_SHAPES.hasOwnProperty(shape))return;
 const oldShape=w.shape, oldRotation=w.rotation, oldX=w.x, oldY=w.y;
 w.shape=shape;
 if(shape==='rect')w.rotation=0;
 if(!canPlaceCells(w.x,w.y,shapeCells(w),w.id)){
  const origin=firstFreeOriginFor(w);
  if(!origin){
   w.shape=oldShape; w.rotation=oldRotation; w.x=oldX; w.y=oldY;
   notify('Forme impossible','Pas assez de place libre pour cette forme dans la grille.','warning');
   render();
   return;
  }
  w.x=origin.x; w.y=origin.y;
 }
 saveLayout();
 render();
 notify('Forme','Widget en forme '+(shape==='rect'?'rectangle':shape)+'.','success');
}

function rotateWidget(id){
 const w=widgets.find(x=>x.id===id);
 if(!w||!w.shape||w.shape==='rect'||w.shape==='square'){
  notify('Rotation','Choisis d\'abord une forme Tetris à tourner.','info');
  return;
 }
 const oldRotation=w.rotation, oldX=w.x, oldY=w.y;
 w.rotation=(w.rotation+1)%4;
 if(!canPlaceCells(w.x,w.y,shapeCells(w),w.id)){
  const origin=firstFreeOriginFor(w);
  if(!origin){
   w.rotation=oldRotation; w.x=oldX; w.y=oldY;
   notify('Rotation impossible','Pas assez de place libre pour tourner ce widget.','warning');
   render();
   return;
  }
  w.x=origin.x; w.y=origin.y;
 }
 saveLayout();
 render();
}

function normalizePositions(){
 let changed=false;
 for(const w of widgets){
  const bounds=shapeBounds(w);
  const inside=w.x!==null&&w.y!==null&&w.x>=0&&w.y>=0&&
   w.x+bounds.width<=4&&w.y+bounds.height<=4;
  if(inside&&canPlaceCells(w.x,w.y,bounds.cells,w.id))continue;
  const origin=firstFreeOriginFor(w);
  if(origin){
   w.x=origin.x; w.y=origin.y; changed=true;
  }else if(w.shape&&w.shape!=='rect'){
   w.shape='rect'; w.rotation=0; w.size=1;
   const cell=firstFreeCell(1);
   if(cell){w.x=cell.x; w.y=cell.y;}
   else{w.x=null; w.y=null;}
   changed=true;
  }else{
   w.x=null; w.y=null; changed=true;
  }
 }
 const before=widgets.length;
 widgets=widgets.filter(w=>w.x!==null&&w.y!==null);
 if(widgets.length!==before)changed=true;
 if(changed)saveLayout();
}

function assignMissingPositions(){
 for(const w of widgets){
  if(w.x!==null&&w.y!==null&&canPlaceCells(w.x,w.y,shapeCells(w),w.id))continue;
  let placed=firstFreeOriginFor(w);
  if(!placed&&(!w.shape||w.shape==='rect')){
   for(let size=w.size;size>=1&&!placed;size--){
    placed=firstFreeCell(size);
    if(placed)w.size=size;
   }
  }
  if(placed){w.x=placed.x;w.y=placed.y;}
  else{w.x=null;w.y=null;}
 }
 widgets=widgets.filter(w=>w.x!==null&&w.y!==null);
 normalizePositions();
 saveLayout();
}

function loadLayout(){
 let loaded=false;
 try{
  const rawLayouts=localStorage.getItem(LAYOUTS_KEY);
  if(rawLayouts){
   const parsed=JSON.parse(rawLayouts);
   if(parsed&&parsed.layouts&&typeof parsed.layouts==='object'){
    layoutsData={active:String(parsed.active||'Principal'),layouts:{}};
    for(const name of Object.keys(parsed.layouts)){
     layoutsData.layouts[name]=cleanWidgets(parsed.layouts[name]);
    }
    if(!layoutsData.layouts[layoutsData.active]){
     layoutsData.active=Object.keys(layoutsData.layouts)[0]||'Principal';
    }
    if(!layoutsData.layouts[layoutsData.active])layoutsData.layouts.Principal=[];
    widgets=layoutsData.layouts[layoutsData.active];
    loaded=true;
   }
  }
 }catch{}
 if(!loaded){
  let firstVisit=false;
  try{
   const raw=localStorage.getItem(STORAGE_KEY);
   firstVisit=raw===null;
   widgets=cleanWidgets(JSON.parse(raw||'[]'));
  }catch{
   widgets=[];
  }
  if(firstVisit&&widgets.length===0)widgets=defaultLayout();
  layoutsData={active:'Principal',layouts:{Principal:widgets}};
 }
 assignMissingPositions();
 layoutsData.layouts[layoutsData.active]=widgets;
 refreshLayoutSelect();
 loadNotifications();
 let rgb=null;
 try{rgb=localStorage.getItem(RGB_KEY);}catch{}
 document.getElementById('rgbToggle').checked=rgb!=='false';
 applyRgb();
 let theme=null;
 try{theme=localStorage.getItem(THEME_KEY);}catch{}
 applyTheme(theme==='glass'?'glass':'nova');
 let shape=null;
 try{shape=localStorage.getItem(SHAPE_KEY);}catch{}
 applyShape(['ice','round','square','pill'].includes(shape)?shape:'classic');
}

function applyShape(shape){
 document.body.classList.remove('shape-ice','shape-round','shape-square','shape-pill');
 if(shape!=='classic')document.body.classList.add('shape-'+shape);
 document.getElementById('shapeSelect').value=shape;
 try{localStorage.setItem(SHAPE_KEY,shape);}catch{}
}

function applyTheme(theme){
 document.body.classList.toggle('glass',theme==='glass');
 document.getElementById('themeSelect').value=theme;
 try{localStorage.setItem(THEME_KEY,theme);}catch{}
}

function saveLayout(){
 layoutsData.layouts[layoutsData.active]=widgets;
 try{
  localStorage.setItem(LAYOUTS_KEY,JSON.stringify(layoutsData));
  localStorage.setItem(STORAGE_KEY,JSON.stringify(widgets));
 }catch{
  document.getElementById('status').textContent=
   'Disposition non sauvegardée : le stockage du navigateur est indisponible.';
 }
}

function refreshLayoutSelect(){
 const select=document.getElementById('layoutSelect');
 select.innerHTML='';
 for(const name of Object.keys(layoutsData.layouts)){
  const option=document.createElement('option');
  option.value=name;
  option.textContent=name;
  option.selected=name===layoutsData.active;
  select.appendChild(option);
 }
}

function switchLayout(name){
 if(!layoutsData.layouts[name])return;
 layoutsData.layouts[layoutsData.active]=widgets;
 layoutsData.active=name;
 widgets=layoutsData.layouts[name];
 assignMissingPositions();
 saveLayout();
 refreshLayoutSelect();
 render();
 notify('Disposition','Disposition « '+name+' » affichée.','info');
}

function createLayout(){
 const name=(prompt('Nom de la nouvelle disposition :','Jeux')||'').trim();
 if(!name)return;
 if(layoutsData.layouts[name]){
  alert('Une disposition porte déjà ce nom.');
  return;
 }
 layoutsData.layouts[layoutsData.active]=widgets;
 layoutsData.layouts[name]=[];
 layoutsData.active=name;
 widgets=layoutsData.layouts[name];
 saveLayout();
 refreshLayoutSelect();
 render();
 notify('Disposition','Disposition « '+name+' » créée. Ajoute tes widgets où tu veux dans la grille.','success');
}

function renameLayout(){
 const oldName=layoutsData.active;
 const name=(prompt('Nouveau nom de la disposition :',oldName)||'').trim();
 if(!name||name===oldName)return;
 if(layoutsData.layouts[name]){
  alert('Une disposition porte déjà ce nom.');
  return;
 }
 layoutsData.layouts[name]=widgets;
 delete layoutsData.layouts[oldName];
 layoutsData.active=name;
 saveLayout();
 refreshLayoutSelect();
 notify('Disposition','Disposition renommée en « '+name+' ».','success');
}

function deleteLayout(){
 const names=Object.keys(layoutsData.layouts);
 if(names.length<=1){
  alert('Il faut garder au moins une disposition.');
  return;
 }
 if(!confirm('Supprimer la disposition « '+layoutsData.active+' » ?'))return;
 delete layoutsData.layouts[layoutsData.active];
 layoutsData.active=Object.keys(layoutsData.layouts)[0];
 widgets=layoutsData.layouts[layoutsData.active];
 assignMissingPositions();
 saveLayout();
 refreshLayoutSelect();
 render();
 notify('Disposition','Disposition supprimée.','info');
}

function applyRgb(){
 const enabled=document.getElementById('rgbToggle').checked;
 document.getElementById('widgetGrid').classList.toggle('rgb-on',enabled);
 try{localStorage.setItem(RGB_KEY,String(enabled));}catch{}
}

function moveWidgetPosition(id,dx,dy){
 const w=widgets.find(x=>x.id===id);
 if(!w)return;
 const nx=w.x+dx;
 const ny=w.y+dy;
 if(!canPlaceCells(nx,ny,shapeCells(w),w.id)){
  notify('Déplacement impossible','Cette case est occupée ou hors de la grille.','warning');
  return;
 }
 w.x=nx;
 w.y=ny;
 saveLayout();
 render();
}

// Notifications intégrées : toasts + historique consultable avec la cloche.
function loadNotifications(){
 try{
  const saved=JSON.parse(localStorage.getItem(NOTIF_KEY)||'[]');
  notifications=Array.isArray(saved)?saved.slice(0,30):[];
 }catch{
  notifications=[];
 }
 renderNotifications();
}

function notify(title,message,type){
 const item={title:title,message:message,type:type||'info',time:new Date().toLocaleTimeString('fr-FR')};
 notifications.unshift(item);
 notifications=notifications.slice(0,30);
 unreadNotifs++;
 try{localStorage.setItem(NOTIF_KEY,JSON.stringify(notifications));}catch{}
 const toast=document.createElement('div');
 toast.className='toast'+(item.type==='error'?' error':item.type==='warning'?' warning':'');
 const strong=document.createElement('strong');
 strong.textContent=title;
 const text=document.createElement('div');
 text.textContent=message;
 toast.append(strong,text);
 document.getElementById('toasts').appendChild(toast);
 setTimeout(()=>toast.remove(),5200);
 renderNotifications();
}

function renderNotifications(){
 const badge=document.getElementById('notifBadge');
 badge.hidden=unreadNotifs===0;
 badge.textContent=String(unreadNotifs);
 const list=document.getElementById('notifList');
 list.innerHTML='';
 if(notifications.length===0){
  list.textContent='Aucune notification pour le moment.';
  return;
 }
 for(const item of notifications){
  const row=document.createElement('div');
  row.className='notif-item';
  const strong=document.createElement('strong');
  strong.textContent=item.title+' — ';
  const span=document.createElement('span');
  span.textContent=item.message;
  const small=document.createElement('small');
  small.textContent=item.time;
  row.append(strong,span,small);
  list.appendChild(row);
 }
}

// Sécurisation téléphone : code PIN défini depuis le PC, demandé sur les actions.
async function refreshPinState(){
 const el=document.getElementById('pinState');
 try{
  const response=await fetch('/api/security/status',{cache:'no-store'});
  const data=await response.json();
  el.textContent=data.pinEnabled
   ?(data.authenticated?'Sécurité : PIN activé, appareil déverrouillé.':'Sécurité : PIN activé, appareil verrouillé.')
   :'Sécurité : PIN désactivé.';
  if(data.pinEnabled&&!data.authenticated)openPinModal(null);
 }catch{
  el.textContent='Sécurité : état indisponible.';
 }
}

function openPinModal(retry){
 pendingPinRetry=retry;
 document.getElementById('pinModal').hidden=false;
}

function closePinModal(){
 document.getElementById('pinModal').hidden=true;
 pendingPinRetry=null;
}

async function submitPin(){
 const pin=document.getElementById('pinInput').value.trim();
 try{
  const response=await fetch('/api/security/login',{
   method:'POST',
   headers:{'Content-Type':'application/json'},
   body:JSON.stringify({pin:pin})
  });
  const data=await response.json();
  if(!response.ok)throw new Error(data.message||'Code PIN refusé.');
  document.getElementById('pinInput').value='';
  document.getElementById('pinModal').hidden=true;
  notify('Sécurité','Appareil déverrouillé.','success');
  refreshPinState();
  const retry=pendingPinRetry;
  pendingPinRetry=null;
  if(retry)retry();
 }catch(error){
  notify('Sécurité',error.message,'error');
 }
}

async function setPinFromPc(pin){
 try{
  const response=await fetch('/api/security/pin',{
   method:'POST',
   headers:{'Content-Type':'application/json'},
   body:JSON.stringify({pin:pin})
  });
  const data=await response.json();
  if(!response.ok)throw new Error(data.message||'Modification refusée.');
  notify('Sécurité',data.message,'success');
  refreshPinState();
 }catch(error){
  notify('Sécurité',error.message,'error');
 }
}

async function handlePinRequired(response,retry){
 if(response.status!==401)return false;
 try{
  const data=await response.clone().json();
  if(data&&data.pinRequired){
   openPinModal(retry);
   return true;
  }
 }catch{}
 return false;
}

function render(){
 normalizePositions();
 const grid=document.getElementById('widgetGrid');
 grid.innerHTML='';


 for(const w of widgets){
  const info=catalog[w.type];
  const card=document.createElement('article');
  const bounds=shapeBounds(w);
  const isShaped=w.shape&&w.shape!=='rect';
  card.className='widget'+(isShaped?' shaped':'');
  card.style.setProperty('--span',bounds.width);
  card.style.setProperty('--rowspan',bounds.height);
  card.style.setProperty('--mobile-span',Math.min(bounds.width,2));
  card.style.setProperty('--x',w.x);
  card.style.setProperty('--y',w.y);
  if(isShaped){
   const svg=document.createElementNS('http://www.w3.org/2000/svg','svg');
   svg.setAttribute('class','shape-outline');
   svg.setAttribute('preserveAspectRatio','none');
   const outline=document.createElementNS('http://www.w3.org/2000/svg','path');
   svg.appendChild(outline);
   card.appendChild(svg);
   card.dataset.shapedWidgetId=w.id;
   const safe=shapeSafeSegment(w);
   card.style.setProperty('--safe-left',safe.left+'%');
   card.style.setProperty('--safe-width',safe.width+'%');
  }
  card.draggable=editMode;
  card.addEventListener('dragstart',()=>{dragId=w.id;card.classList.add('dragging');});
  card.addEventListener('dragend',()=>{dragId=null;card.classList.remove('dragging');});
  card.addEventListener('dragover',event=>event.preventDefault());
  card.addEventListener('drop',event=>{
   event.preventDefault();
   if(!dragId||dragId===w.id)return;
   const moved=widgets.find(x=>x.id===dragId);
   if(!moved)return;
   const oldX=moved.x, oldY=moved.y, targetX=w.x, targetY=w.y;
   moved.x=targetX; moved.y=targetY;
   w.x=oldX; w.y=oldY;
   const movedOk=canPlaceCells(moved.x,moved.y,shapeCells(moved),moved.id);
   const targetOk=canPlaceCells(w.x,w.y,shapeCells(w),w.id);
   if(!movedOk||!targetOk){
    moved.x=oldX; moved.y=oldY;
    w.x=targetX; w.y=targetY;
    notify('Déplacement impossible','Ces widgets ne peuvent pas échanger leurs cases.','warning');
    render();
    return;
   }
   saveLayout();
   render();
  });

  const value=info.get(monitorData,w);
  const sub=typeof info.sub==='function'?info.sub(monitorData,w):info.sub;

  const top=document.createElement('div');
  top.className='widget-top';

  const fallbackIcon=document.createElement('span');
  fallbackIcon.className='widget-icon';
  fallbackIcon.textContent=info.icon;
  let icon=fallbackIcon;
  if((w.type==='app'&&w.appPath)||(w.type==='steam'&&w.steamAppId)){
   const logo=document.createElement('img');
   logo.className='widget-logo';
   logo.alt='Logo de '+(w.appName||'l\'application');
   logo.src=w.type==='steam'
    ?'/api/widgets/steam-icon?appId='+encodeURIComponent(w.steamAppId)
    :'/api/widgets/app-icon?path='+encodeURIComponent(w.appPath);
   logo.onerror=()=>logo.replaceWith(fallbackIcon);
   icon=logo;
  }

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

  const shapeSelect=document.createElement('select');
  shapeSelect.setAttribute('aria-label','Forme du widget');
  shapeSelect.title='Forme du widget';
  for(const [value,label] of [['rect','▭'],['square','⬛'],['bar','▬'],['L','L'],['T','T'],['S','S'],['Z','Z']]){
   const option=document.createElement('option');
   option.value=value;
   option.textContent=label;
   option.selected=(w.shape||'rect')===value;
   shapeSelect.appendChild(option);
  }
  shapeSelect.onchange=()=>setWidgetShape(w.id,shapeSelect.value);

  const rotate=document.createElement('button');
  rotate.textContent='⟳';
  rotate.title='Tourner la forme';
  rotate.onclick=()=>rotateWidget(w.id);

  const arrows=[['←',-1,0,'Déplacer à gauche'],['→',1,0,'Déplacer à droite'],
                ['↑',0,-1,'Déplacer en haut'],['↓',0,1,'Déplacer en bas']];
  const arrowButtons=arrows.map(([label,dx,dy,title])=>{
   const button=document.createElement('button');
   button.textContent=label;
   button.title=title;
   button.onclick=()=>moveWidgetPosition(w.id,dx,dy);
   return button;
  });

  const remove=document.createElement('button');
  remove.className='delete';
  remove.textContent='✕';
  remove.title='Supprimer le widget';
  remove.onclick=()=>removeWidget(w.id);

  controls.append(size,shapeSelect,rotate,...arrowButtons,remove);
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
  if(HISTORY_TYPES[w.type]){
   const canvas=document.createElement('canvas');
   canvas.className='sparkline';
   canvas.dataset.historyKey=HISTORY_TYPES[w.type];
   card.appendChild(canvas);
  }
  if(info.action){
   card.classList.add('has-action');
   const actionButton=document.createElement('button');
   actionButton.className='action-btn';
   actionButton.textContent=info.actionLabel(w);
   actionButton.onclick=()=>info.action(w);
   card.appendChild(actionButton);
  }
  grid.appendChild(card);
 }

 const occupied=occupiedCells(null);
 for(let y=0;y<4;y++){
  for(let x=0;x<4;x++){
   if(occupied.has(x+','+y))continue;
   const slot=document.createElement('button');
   slot.className='add-slot';
   slot.style.setProperty('--x',x);
   slot.style.setProperty('--y',y);
   slot.innerHTML='<span>＋</span><small>Ajouter ici</small>';
   slot.title='Ajouter un widget à cette case';
   slot.onclick=()=>openPickerAt(x,y);
   slot.addEventListener('dragover',event=>event.preventDefault());
   slot.addEventListener('drop',event=>{
    event.preventDefault();
    const moved=widgets.find(item=>item.id===dragId);
    if(!moved)return;
    if(!canPlaceCells(x,y,shapeCells(moved),moved.id)){
     notify('Déplacement impossible','Le widget ne tient pas à cette case.','warning');
     return;
    }
    moved.x=x;
    moved.y=y;
    saveLayout();
    render();
   });
   grid.appendChild(slot);
  }
 }

 for(const canvas of grid.querySelectorAll('.sparkline')){
  drawSparkline(canvas,HISTORY[canvas.dataset.historyKey]||[]);
 }
 for(const card of grid.querySelectorAll('[data-shaped-widget-id]')){
  const shapedWidget=widgets.find(item=>item.id===card.dataset.shapedWidgetId);
  if(shapedWidget)applyShapeGeometry(card,shapedWidget);
 }

 document.getElementById('status').textContent=widgets.length===0
  ?'Ta grille est vide. Appuie sur + pour ajouter ton premier widget.'
  :'Disposition sauvegardée automatiquement sur cet appareil.';
}

function updatePickerFields(){
 const type=document.getElementById('widgetType').value;
 document.getElementById('appFields').hidden=type!=='app';
 document.getElementById('steamFields').hidden=type!=='steam';
 if(type==='steam')loadSteamGames();
}

async function loadSteamGames(){
 const select=document.getElementById('steamGame');
 const hint=document.getElementById('steamHint');
 select.innerHTML='<option value="">Chargement des jeux Steam...</option>';
 try{
  const response=await fetch('/api/steam/games',{cache:'no-store'});
  if(!response.ok)throw new Error('HTTP '+response.status);
  const data=await response.json();
  select.innerHTML='';
  if(!data.steamFound){
   select.innerHTML='<option value="">Steam non détecté sur le PC</option>';
   hint.textContent="Steam n'a pas été trouvé sur le PC. Vérifie qu'il est installé.";
   return;
  }
  if(!data.games||data.games.length===0){
   select.innerHTML='<option value="">Aucun jeu installé détecté</option>';
   hint.textContent='Aucun jeu Steam installé n\'a été détecté sur le PC.';
   return;
  }
  for(const game of data.games){
   const option=document.createElement('option');
   option.value=String(game.appId);
   option.textContent=game.name;
   option.dataset.name=game.name;
   select.appendChild(option);
  }
  hint.textContent=data.games.length+' jeu(x) Steam détecté(s) sur le PC.';
 }catch(error){
  select.innerHTML='<option value="">Détection impossible</option>';
  hint.textContent='Impossible de détecter les jeux Steam : '+error.message;
 }
}

function openPicker(){
 targetCell=null;
 updatePickerFields();
 document.getElementById('picker').hidden=false;
}

function openPickerAt(x,y){
 targetCell={x:x,y:y};
 updatePickerFields();
 document.getElementById('picker').hidden=false;
}

function closePicker(){
 document.getElementById('picker').hidden=true;
}

function confirmAdd(){
 const type=document.getElementById('widgetType').value;
 if(!catalog[type])return;

 let cell=null;
 let size=2;
 if(targetCell){
  cell=targetCell;
  while(size>1&&!canPlace(cell.x,cell.y,size,null))size--;
  if(!canPlace(cell.x,cell.y,size,null)){
   alert('Cette case ne peut pas accueillir de widget.');
   return;
  }
 }else{
  cell=firstFreeCell(2);
  if(!cell){size=1;cell=firstFreeCell(1);}
  if(!cell){
   alert('Ta grille est pleine. Réduis la taille ou supprime un widget.');
   return;
  }
 }

 const widget={id:makeId(),type:type,size:size,x:cell.x,y:cell.y,appName:'',appPath:'',steamAppId:'',shape:'rect',rotation:0};
 if(type==='steam'){
  const select=document.getElementById('steamGame');
  const option=select.options[select.selectedIndex];
  if(!select.value||!option){
   alert("Choisis d'abord un jeu Steam dans la liste.");
   return;
  }
  widget.steamAppId=select.value;
  widget.appName=option.dataset.name||option.textContent;
 }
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
 if(w.shape&&w.shape!=='rect'){
  notify('Taille','En forme Tetris, la taille est fixée par la forme. Repasse en rectangle pour redimensionner.','info');
  render();
  return;
 }

 const newSize=Math.max(1,Math.min(4,Number(value)||1));

 if(!canPlace(w.x,w.y,newSize,w.id)){
  alert('Pas assez de place libre à droite de ce widget pour cette taille.');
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
  if(await handlePinRequired(response,()=>openApp(w)))return;
  const data=await response.json();
  if(!response.ok)throw new Error(data.message||data.detail||('HTTP '+response.status));
  showStatus('✓ '+data.message);
  notify('Application',data.message,'success');
 }catch(error){
  showStatus("Impossible d'ouvrir l'application : "+error.message);
  notify('Application',"Impossible d'ouvrir l'application : "+error.message,'error');
 }
}

async function openSteamGame(w){
 if(!confirm('Lancer '+(w.appName||'ce jeu')+' via Steam ?'))return;
 showStatus('Lancement de '+(w.appName||'le jeu')+' via Steam...');
 try{
  const response=await fetch('/api/widgets/open-steam',{
   method:'POST',
   headers:{'Content-Type':'application/json'},
   body:JSON.stringify({appId:Number(w.steamAppId)})
  });
  if(await handlePinRequired(response,()=>openSteamGame(w)))return;
  const data=await response.json();
  if(!response.ok)throw new Error(data.message||data.detail||('HTTP '+response.status));
  showStatus('✓ '+data.message);
  notify('Steam',data.message,'success');
 }catch(error){
  showStatus('Impossible de lancer le jeu Steam : '+error.message);
  notify('Steam','Impossible de lancer le jeu : '+error.message,'error');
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
  if(await handlePinRequired(response,()=>toggleMicrophone()))return;
  if(!response.ok)throw new Error('HTTP '+response.status);
  await refreshWidgets();
  showStatus(muted?'🎙️ Micro coupé.':'🎙️ Micro réactivé.');
  notify('Microphone',muted?'Micro coupé.':'Micro réactivé.','success');
 }catch(error){
  showStatus('Impossible de changer le micro : '+error.message);
  notify('Microphone','Impossible de changer le micro : '+error.message,'error');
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
  pushHistory(data);
  if(data.gpuTemperature!=null&&data.gpuTemperature>=85&&!gpuTempAlerted){
   gpuTempAlerted=true;
   notify('Température GPU élevée','Ta carte graphique est à '+data.gpuTemperature+' °C.','warning');
  }
  if(data.gpuTemperature!=null&&data.gpuTemperature<80)gpuTempAlerted=false;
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
document.getElementById('shapeSelect').addEventListener('change',event=>{
 applyShape(event.target.value);
 notify('Forme','Forme des blocs : '+event.target.options[event.target.selectedIndex].textContent+'.','success');
});
document.getElementById('widgetType').addEventListener('change',updatePickerFields);
document.getElementById('layoutSelect').addEventListener('change',event=>switchLayout(event.target.value));
document.getElementById('editToggle').addEventListener('click',()=>{
 editMode=!editMode;
 applyEditMode();
 render();
 notify(editMode?'Mode édition':'Mode normal',
  editMode?'Boutons, formes et cases vides affichés.':'Panneau propre, contrôles masqués.','info');
});
document.getElementById('layoutNew').addEventListener('click',createLayout);
document.getElementById('layoutRename').addEventListener('click',renameLayout);
document.getElementById('layoutDelete').addEventListener('click',deleteLayout);
document.getElementById('notifBell').addEventListener('click',()=>{
 const panel=document.getElementById('notifPanel');
 panel.hidden=!panel.hidden;
 if(!panel.hidden){unreadNotifs=0;renderNotifications();}
});
document.getElementById('notifClear').addEventListener('click',()=>{
 notifications=[];
 unreadNotifs=0;
 try{localStorage.removeItem(NOTIF_KEY);}catch{}
 renderNotifications();
});
document.getElementById('pinEnable').addEventListener('click',()=>{
 const pin=document.getElementById('pinSet').value.trim();
 if(!/^\d{4,8}$/.test(pin)){
  notify('Sécurité','Le code PIN doit contenir 4 à 8 chiffres.','warning');
  return;
 }
 setPinFromPc(pin);
});
document.getElementById('pinDisable').addEventListener('click',()=>setPinFromPc(''));

let resizeTimer=null;
window.addEventListener('resize',()=>{
 clearTimeout(resizeTimer);
 resizeTimer=setTimeout(render,160);
});

function chatAdd(text,who){
 const box=document.getElementById('chatMessages');
 const msg=document.createElement('div');
 msg.className='chat-msg '+who;
 msg.textContent=text;
 box.appendChild(msg);
 box.scrollTop=box.scrollHeight;
}

async function chatAction(action,label){
 try{
  const response=await fetch('/api/action',{method:'POST',
   headers:{'Content-Type':'application/json'},
   body:JSON.stringify({action:action})});
  if(response.status===401){openPinModal(null);return 'Code PIN requis : déverrouille le panneau, puis redemande-moi.';}
  const data=await response.json().catch(()=>({}));
  if(!response.ok)throw new Error(data.detail||data.message||'Commande refusée');
  return '✓ '+label+' : fait.';
 }catch(error){
  return '✕ '+label+' impossible : '+error.message;
 }
}

let chatMemory={lastTopic:null,turns:0};

async function chatReply(raw){
 chatMemory.turns++;
 const text=raw.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g,'');

 // Commandes multiples : « ouvre steam et coupe le micro »
 if(/ et /.test(text)&&!chatReply._nested){
  const parts=raw.split(/\s+et\s+/i).filter(part=>part.trim().length>2);
  if(parts.length>1){
   chatReply._nested=true;
   const answers=[];
   for(const part of parts)answers.push(await chatReply(part));
   chatReply._nested=false;
   return answers.join('\n');
  }
 }

 // Contrôle du panneau lui-même
 if(/mode edition|modifier les widgets/.test(text)){
  if(!editMode){editMode=true;applyEditMode();render();}
  return '✏️ Mode édition activé : déplace, redimensionne et change les formes de tes widgets.';
 }
 if(/mode normal|termine|ferme l edition/.test(text)){
  if(editMode){editMode=false;applyEditMode();render();}
  return '✅ Mode normal : panneau propre, contrôles masqués.';
 }
 if(/theme glass|mode glass/.test(text)){
  document.getElementById('themeSelect').value='glass';
  document.getElementById('themeSelect').dispatchEvent(new Event('change'));
  return '🪟 Thème Glass activé.';
 }
 if(/theme nova|mode nova/.test(text)){
  document.getElementById('themeSelect').value='nova';
  document.getElementById('themeSelect').dispatchEvent(new Event('change'));
  return '🌌 Thème NOVA activé.';
 }
 if(/glaçon|glacon|forme glace/.test(text)){
  document.getElementById('shapeSelect').value='ice';
  document.getElementById('shapeSelect').dispatchEvent(new Event('change'));
  return '🧊 Forme Glaçon activée.';
 }
 const layoutMatch=text.match(/disposition\s+(.+)/);
 if(layoutMatch&&/passe|change|mets|ouvre|affiche/.test(text)){
  const wanted=Object.keys(layoutsData.layouts).find(name=>
   name.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g,'')===layoutMatch[1].trim());
  if(wanted){switchLayout(wanted);return '🗂️ Disposition « '+wanted+' » affichée.';}
  return 'Je ne trouve pas cette disposition. Tu as : '+Object.keys(layoutsData.layouts).join(', ')+'.';
 }
 if(/mes dispositions|quelles dispositions/.test(text)){
  return '🗂️ Tes dispositions : '+Object.keys(layoutsData.layouts).join(', ')+'. Active : '+layoutsData.active+'.';
 }

 // Conversions, hasard, choix
 const conv=text.match(/(-?\d+(?:[.,]\d+)?)\s*(km|m|cm|kg|g|go|mo|°c|degres?)\s*(?:en|vers|=)\s*(km|m|cm|kg|g|go|mo|°f|fahrenheit)/);
 if(conv){
  const value=parseFloat(conv[1].replace(',','.'));
  const from=conv[2], to=conv[3];
  const factors={'km>m':1000,'m>km':0.001,'m>cm':100,'cm>m':0.01,'kg>g':1000,'g>kg':0.001,'go>mo':1000,'mo>go':0.001};
  if((from==='°c'||from.startsWith('degre'))&&(to==='°f'||to==='fahrenheit')){
   return '🌡️ '+value+' °C = '+(value*9/5+32).toFixed(1)+' °F';
  }
  const factor=factors[from+'>'+to];
  if(factor)return '🔄 '+value+' '+from+' = '+(value*factor)+' '+to;
 }
 if(/pile ou face|lance une piece/.test(text))return '🪙 '+(Math.random()<0.5?'Pile !':'Face !');
 const dice=text.match(/lance un de(?:\s*(\d+))?/);
 if(dice)return '🎲 Tu as fait '+(1+Math.floor(Math.random()*(parseInt(dice[1]||'6'))))+'.';
 const choice=text.match(/choisis entre (.+) ou (.+)/);
 if(choice)return '🎯 Je choisis : '+(Math.random()<0.5?choice[1]:choice[2])+'.';

 // Notes et rappels locaux
 const note=text.match(/note\s+(.+)/);
 if(note&&/note|rappelle|retiens/.test(text)){
  const notes=JSON.parse(localStorage.getItem('novas-panel-notes-v18')||'[]');
  notes.push(note[1]);
  localStorage.setItem('novas-panel-notes-v18',JSON.stringify(notes));
  return '📝 Noté : « '+note[1]+' ». Demande-moi « mes notes » pour les relire.';
 }
 if(/mes notes/.test(text)){
  const notes=JSON.parse(localStorage.getItem('novas-panel-notes-v18')||'[]');
  return notes.length?'📝 Tes notes :\n'+notes.map((n,i)=>(i+1)+'. '+n).join('\n'):'Tu n\'as pas encore de notes. Dis-moi « note ... » pour en créer une.';
 }
 const reminder=text.match(/rappelle[- ]moi dans (\d+)\s*(secondes?|minutes?)/);
 if(reminder){
  const amount=parseInt(reminder[1]);
  const ms=reminder[2].startsWith('minute')?amount*60000:amount*1000;
  setTimeout(()=>{notify('Rappel NOVA','⏰ C\'est le moment !','info');chatAdd('⏰ Rappel : c\'est le moment !','bot');},ms);
  return '⏰ Rappel programmé dans '+amount+' '+reminder[2]+'.';
 }

 // Conseils selon l'état réel du PC
 if(/conseil|optimise|ralentit|lag|rame/.test(text)&&monitorData){
  const tips=[];
  if(monitorData.ramPercent>80)tips.push('ta RAM est à '+monitorData.ramPercent.toFixed(0)+' %, ferme les applis inutiles');
  if(monitorData.gpuTemperature>=80)tips.push('ton GPU chauffe à '+Math.round(monitorData.gpuTemperature)+' °C, vérifie la ventilation');
  if(monitorData.cpu.percent>80)tips.push('ton CPU est à '+monitorData.cpu.percent.toFixed(0)+' %, regarde le Gestionnaire des tâches');
  return tips.length?'💡 Mon conseil : '+tips.join(' ; ')+'.':'💡 Ton PC va bien : CPU '+monitorData.cpu.percent.toFixed(0)+' %, RAM '+monitorData.ramPercent.toFixed(0)+' %, GPU '+(monitorData.gpuTemperature==null?'--':Math.round(monitorData.gpuTemperature)+' °C')+'. Rien à optimiser pour le moment.';
 }
 const d=monitorData;
 if(/aide|que peux|commandes/.test(text)){
  return 'Je sais faire beaucoup de choses :\n• État du PC, température, conseils d\'optimisation\n• Ouvrir Steam, Discord, l\'Explorateur... même plusieurs à la fois : « ouvre steam et coupe le micro »\n• Contrôler le panneau : « mode édition », « thème glass », « passe à la disposition Jeux »\n• Répondre à tes questions de connaissances, calculer, convertir\n• Prendre des notes et programmer des rappels\n• Relancer le tuto : dis « tuto »';
 }
 if(/bonjour|salut|hello/.test(text))return 'Salut Nathan ! Demande-moi l\'état du PC, ou dis-moi quoi ouvrir.';
 if(/tuto|intro|visite|montre moi le panel/.test(text)){startTour();return 'Je te fais visiter mon panel, suis le guide !';}
 if(/qui es|ton nom|tu es qui|c est quoi ce panel|ton panel/.test(text)){
  return 'Je suis NOVA 🤖, le robot assistant de NOVA\'S PANEL. C\'est mon panel : il surveille ton PC, lance tes jeux et applications, contrôle ton audio, et je suis là pour t\'aider. Demande-moi « tuto » si tu veux la visite guidée.';
 }
 if(/heure|quelle date|quel jour/.test(text)){
  return '🕐 Nous sommes le '+new Date().toLocaleDateString('fr-FR',{weekday:'long',day:'numeric',month:'long',year:'numeric'})+', il est '+new Date().toLocaleTimeString('fr-FR',{hour:'2-digit',minute:'2-digit'})+'.';
 }
 if(/merci/.test(text))return 'Avec plaisir, Nathan ! C\'est mon panel, je suis là pour ça.';
 if(/blague|rigole|drole/.test(text)){
  const jokes=['Pourquoi les plongeurs plongent-ils toujours en arrière ? Parce que sinon, ils tombent dans le bateau.','Que dit un bit à l\'autre ? On se retrouve dans le bus.','Pourquoi mon PC ne prend-il jamais de vacances ? Il a trop de fenêtres ouvertes.'];
  return '😄 '+jokes[Math.floor(Math.random()*jokes.length)];
 }
 const math=text.replace(/,/g,'.').match(/(-?\d+(?:\.\d+)?)\s*([+\-*\/x])\s*(-?\d+(?:\.\d+)?)/);
 if(math&&/combien|calcule|font|egal/.test(text)){
  const a=parseFloat(math[1]), b=parseFloat(math[3]);
  const result=math[2]==='+'?a+b:math[2]==='-'?a-b:math[2]==='/'?(b===0?null:a/b):a*b;
  return result===null?'Division par zéro impossible, même pour un robot.':'🧮 '+a+' '+math[2]+' '+b+' = '+result;
 }
 if(/verrouille|lock/.test(text)){
  if(!confirm('Verrouiller ton ordinateur maintenant ?'))return 'Verrouillage annulé.';
  return chatAction('lock','Verrouillage du PC');
 }
 if(/micro/.test(text)){
  const audio=await fetch('/api/audio').then(r=>r.json()).catch(()=>null);
  const muted=audio&&audio.microphone?audio.microphone.muted:null;
  const wantMute=/coupe|desactive|mute/.test(text);
  const wantOn=/reactive|active|demute/.test(text);
  if(muted===null)return 'Je n\'arrive pas à lire l\'état du micro.';
  if((wantMute&&muted)||(wantOn&&!muted))return 'Le micro est déjà '+(muted?'coupé':'actif')+'.';
  await toggleMicrophone();
  return '✓ Micro '+(muted?'réactivé':'coupé')+'.';
 }
 const apps=[['steam','steam','Steam'],['discord','discord','Discord'],
  ['explorateur','explorer','Explorateur'],['bloc-notes','notepad','Bloc-notes'],
  ['bloc notes','notepad','Bloc-notes'],['calculatrice','calculator','Calculatrice'],
  ['gestionnaire','taskmanager','Gestionnaire des tâches'],['parametres','settings','Paramètres']];
 for(const [word,action,label] of apps){
  if(text.includes(word)&&/ouvre|lance|demarre|go/.test(text))return chatAction(action,'Ouverture de '+label);
 }
 if(!d)return 'Je n\'ai pas encore les données du PC, réessaie dans deux secondes.';
 if(/temperature|chaud|degre/.test(text)){
  chatMemory.lastTopic='temperature';
  return d.gpuTemperature==null?'Température GPU non remontée par le matériel.'
   :'🌡️ GPU à '+Math.round(d.gpuTemperature)+' °C'+(d.gpuTemperature>=85?' — attention, c\'est chaud !':' — tout va bien.');
 }
 if(/cpu|processeur/.test(text)){chatMemory.lastTopic='cpu';return '🧠 CPU à '+d.cpu.percent.toFixed(1)+' %.';}
 if(/gpu|carte graphique/.test(text))return '🎮 '+(d.gpuName||'GPU')+' à '+(d.gpuLoad==null?'--':Math.round(d.gpuLoad)+' %')+', '+(d.gpuTemperature==null?'température inconnue':Math.round(d.gpuTemperature)+' °C')+'.';
 if(/ram|memoire/.test(text)){chatMemory.lastTopic='ram';return '💾 RAM : '+d.ramUsed.toFixed(1)+' / '+d.ramTotal.toFixed(1)+' Go ('+d.ramPercent.toFixed(1)+' %).';}
 if(/reseau|internet|debit|telechargement/.test(text))return '🌐 Téléchargement '+d.download.toFixed(2)+' Mb/s, envoi '+d.upload.toFixed(2)+' Mb/s.';
 if(/etat|sante|resume|pc/.test(text)){
  return 'État du PC :\n🧠 CPU '+d.cpu.percent.toFixed(1)+' %\n🎮 GPU '+(d.gpuLoad==null?'--':Math.round(d.gpuLoad)+' %')+' · '+(d.gpuTemperature==null?'--':Math.round(d.gpuTemperature)+' °C')+'\n💾 RAM '+d.ramPercent.toFixed(1)+' %\n🌐 ↓ '+d.download.toFixed(2)+' Mb/s · ↑ '+d.upload.toFixed(2)+' Mb/s';
 }
 try{
  const query=raw.replace(/^(c'est quoi|qu'est-ce que|qui est|que sais-tu sur|parle-moi de)\s+/i,'').trim();
  const url='https://fr.wikipedia.org/w/api.php?action=query&generator=search&gsrsearch='
   +encodeURIComponent(query)+'&gsrlimit=1&prop=extracts&exintro=1&explaintext=1&format=json&origin=*';
  const wiki=await fetch(url).then(r=>r.json());
  const pages=wiki&&wiki.query&&wiki.query.pages?Object.values(wiki.query.pages):[];
  if(pages.length&&pages[0].extract){
   const extract=pages[0].extract.length>520?pages[0].extract.slice(0,520)+'…':pages[0].extract;
   return '📚 '+pages[0].title+' — '+extract;
  }
 }catch(error){}
 try{
  const ddg=await fetch('https://api.duckduckgo.com/?q='+encodeURIComponent(raw)+'&format=json&no_html=1&skip_disambig=1').then(r=>r.json());
  if(ddg&&ddg.AbstractText)return '📚 '+ddg.AbstractText;
  if(ddg&&ddg.Answer)return '📚 '+ddg.Answer;
 }catch(error){}
 return 'Je n\'ai pas trouvé de réponse à ça. Essaie de me demander l\'état du PC, d\'ouvrir quelque chose, un calcul, ou tape « aide ».';
}

async function chatSend(text){
 const clean=(text||'').trim();
 if(!clean)return;
 chatAdd(clean,'user');
 chatAdd(await chatReply(clean),'bot');
}

document.getElementById('chatToggle').addEventListener('click',()=>{
 const panel=document.getElementById('chatPanel');
 panel.hidden=!panel.hidden;
 if(!panel.hidden&&document.getElementById('chatMessages').children.length===0){
  chatAdd('Salut Nathan, je suis NOVA. Demande-moi l\'état du PC, ou dis-moi quoi ouvrir.','bot');
 }
});
document.getElementById('chatSend').addEventListener('click',()=>{
 const input=document.getElementById('chatInput');
 chatSend(input.value);
 input.value='';
});
document.getElementById('chatInput').addEventListener('keydown',event=>{
 if(event.key==='Enter'){
  chatSend(event.target.value);
  event.target.value='';
 }
});
for(const button of document.querySelectorAll('[data-chat]')){
 button.addEventListener('click',()=>chatSend(button.dataset.chat));
}

const TOUR_STEPS=[
 {selector:'.brand',title:'Salut, moi c\'est NOVA 🤖',
  text:'Je suis le robot assistant de ce panneau. Ici, c\'est mon panel : NOVA\'S PANEL, ton centre de contrôle pour surveiller et piloter ton PC depuis ton navigateur ou ton téléphone. Je vais te montrer où cliquer.'},
 {selector:'.nav',title:'La navigation',
  text:'En haut, tu changes de page : Accueil pour l\'état général, Commandes PC pour lancer des actions, Audio pour le son et le micro, et Widgets, la page où tu es, pour ton tableau de bord personnalisable.'},
 {selector:'#widgetGrid',title:'Tes widgets',
  text:'Ici vivent tes widgets : CPU, GPU, RAM, réseau, jeux Steam, applications, micro... Tu peux même leur donner des formes spéciales, en L, T, S ou Z, avec le petit menu de forme en mode édition.'},
 {selector:'#editToggle',title:'Le bouton Modifier',
  text:'Clique sur Modifier pour faire apparaître les contrôles : déplacer, redimensionner, changer de forme, ajouter ou supprimer des widgets. Clique sur Terminer pour retrouver un panneau propre.'},
 {selector:'#layoutSelect',title:'Tes dispositions',
  text:'Tu peux créer plusieurs dispositions, par exemple une pour jouer et une pour surveiller, et basculer entre elles ici. Tout est sauvegardé automatiquement.'},
 {selector:'#chatToggle',title:'Moi, je suis là 💬',
  text:'Et ce bouton rond, c\'est moi. Si tu as besoin d\'aide, viens me demander : je réponds à tes questions, je te donne l\'état du PC, j\'ouvre tes applications et tes jeux, et je peux relancer ce tuto si tu me dis « tuto ». À toi de jouer !'}
];
let tourIndex=0;
let tourHighlighted=null;

function endTour(){
 if(tourHighlighted)tourHighlighted.classList.remove('tour-highlight');
 tourHighlighted=null;
 document.getElementById('tourRoot').hidden=true;
 localStorage.setItem('novas-panel-intro-v17','1');
}

function showTourStep(){
 if(tourHighlighted)tourHighlighted.classList.remove('tour-highlight');
 const step=TOUR_STEPS[tourIndex];
 document.getElementById('tourTitle').textContent=step.title;
 document.getElementById('tourText').textContent=step.text;
 document.getElementById('tourProgress').textContent=(tourIndex+1)+' / '+TOUR_STEPS.length;
 document.getElementById('tourNext').textContent=tourIndex===TOUR_STEPS.length-1?'C\'est parti !':'Suivant';
 const target=document.querySelector(step.selector);
 if(target){
  tourHighlighted=target;
  target.classList.add('tour-highlight');
  target.scrollIntoView({behavior:'smooth',block:'center'});
 }
}

function startTour(){
 tourIndex=0;
 document.getElementById('tourRoot').hidden=false;
 document.getElementById('chatPanel').hidden=true;
 showTourStep();
}

document.getElementById('tourNext').addEventListener('click',()=>{
 tourIndex++;
 if(tourIndex>=TOUR_STEPS.length)endTour();
 else showTourStep();
});
document.getElementById('tourSkip').addEventListener('click',endTour);

document.getElementById('layoutExport').addEventListener('click',()=>{
 const blob=new Blob([JSON.stringify(layoutsData,null,2)],{type:'application/json'});
 const link=document.createElement('a');
 link.href=URL.createObjectURL(blob);
 link.download='novas-panel-dispositions.json';
 link.click();
 URL.revokeObjectURL(link.href);
 notify('Export','Dispositions exportées en JSON.','success');
});
document.getElementById('layoutImport').addEventListener('click',()=>{
 document.getElementById('layoutFile').click();
});
document.getElementById('layoutFile').addEventListener('change',async event=>{
 const file=event.target.files[0];
 if(!file)return;
 try{
  const parsed=JSON.parse(await file.text());
  if(!parsed||!parsed.layouts||typeof parsed.layouts!=='object')throw new Error('format invalide');
  layoutsData={active:String(parsed.active||Object.keys(parsed.layouts)[0]||'Principal'),layouts:{}};
  for(const name of Object.keys(parsed.layouts)){
   layoutsData.layouts[name]=cleanWidgets(parsed.layouts[name]);
  }
  if(!layoutsData.layouts[layoutsData.active])layoutsData.active=Object.keys(layoutsData.layouts)[0];
  widgets=layoutsData.layouts[layoutsData.active];
  assignMissingPositions();
  saveLayout();
  refreshLayoutSelect();
  render();
  notify('Import','Dispositions importées avec succès.','success');
 }catch(error){
  notify('Import impossible',error.message,'error');
 }
 event.target.value='';
});

async function refreshPairing(){
 try{
  const status=await fetch('/api/pairing/status').then(r=>r.json());
  document.getElementById('pairState').textContent=status.paired
   ?'✅ Cet appareil est appairé'+(status.deviceName?' ('+status.deviceName+')':'')
   :'📱 Cet appareil n\'est pas encore appairé';
 }catch(error){}
 try{
  const data=await fetch('/api/pairing/devices').then(r=>r.json());
  const box=document.getElementById('pairDevices');
  box.innerHTML='';
  if(data.success&&data.devices.length){
   const label=document.createElement('span');
   label.textContent='Appareils appairés :';
   box.appendChild(label);
   for(const device of data.devices){
    const item=document.createElement('span');
    item.textContent='📱 '+device.name+' ';
    const revoke=document.createElement('button');
    revoke.type='button';
    revoke.textContent='Révoquer';
    revoke.onclick=async()=>{
     if(!confirm('Révoquer '+device.name+' ? Il devra être ré-appairé.'))return;
     await fetch('/api/pairing/revoke',{method:'POST',
      headers:{'Content-Type':'application/json'},body:JSON.stringify({id:device.id})});
     notify('Appairage',device.name+' révoqué.','info');
     refreshPairing();
    };
    item.appendChild(revoke);
    box.appendChild(item);
   }
  }
 }catch(error){}
}

document.getElementById('pairGenerate').addEventListener('click',async()=>{
 try{
  const response=await fetch('/api/pairing/code',{method:'POST'});
  const data=await response.json();
  if(!response.ok)throw new Error(data.message||'Génération refusée');
  document.getElementById('pairCode').textContent='Code : '+data.code+' (valable 5 minutes) — ou scanne le QR code avec ton téléphone :';
  const qrBox=document.getElementById('pairQr');
  qrBox.innerHTML='';
  const pairingUrl=(data.urls&&data.urls[0])||(location.origin+'/widgets?pair='+data.code);
  try{
   const qr=qrcode(0,'M');
   qr.addData(pairingUrl);
   qr.make();
   qrBox.innerHTML=qr.createSvgTag({cellSize:5,margin:8,scalable:true});
   const svg=qrBox.querySelector('svg');
   if(svg){svg.style.width='180px';svg.style.height='180px';}
  }catch(error){}
  notify('Appairage','QR code prêt : scanne-le avec ton téléphone pour l\'appairer.','success');
 }catch(error){
  notify('Appairage impossible',error.message,'error');
 }
});
document.getElementById('pairClaim').addEventListener('click',async()=>{
 try{
  const response=await fetch('/api/pairing/claim',{method:'POST',
   headers:{'Content-Type':'application/json'},
   body:JSON.stringify({
    code:document.getElementById('pairInput').value.trim(),
    name:document.getElementById('pairName').value.trim()||'Mon téléphone'
   })});
  const data=await response.json();
  if(!response.ok)throw new Error(data.message||'Appairage refusé');
  notify('Appairage réussi',data.message,'success');
  refreshPairing();
 }catch(error){
  notify('Appairage impossible',error.message,'error');
 }
});
refreshPairing();

(async()=>{
 const pairCode=new URLSearchParams(location.search).get('pair');
 if(!pairCode)return;
 history.replaceState(null,'',location.pathname);
 try{
  const response=await fetch('/api/pairing/claim',{method:'POST',
   headers:{'Content-Type':'application/json'},
   body:JSON.stringify({code:pairCode,name:'Mon téléphone'})});
  const data=await response.json();
  if(!response.ok)throw new Error(data.message||'Appairage refusé');
  notify('Appairage réussi 📱',data.message,'success');
  refreshPairing();
 }catch(error){
  notify('Appairage impossible',error.message,'error');
 }
})();

applyEditMode();
loadLayout();
if(localStorage.getItem('novas-panel-intro-v17')!=='1'){
 setTimeout(startTour,700);
}
render();
refreshPinState();
refreshWidgets();
setInterval(refreshWidgets,2000);
</script>
</body>
</html>
""";
}
