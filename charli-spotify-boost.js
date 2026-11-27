/* Charli Spotify Boost 1.2.0 — independent, unofficial Spicetify extension. */
(() => {
  "use strict";
  const VERSION = "1.2.0", KEY = "charliBoost:settings:v1", INSTANCE = "__charliBoostV1";
  const modes = { original: "Original", balanced: "Smart Balanced", gaming: "Gaming", eco: "Ultra Eco" };
  const root = document.documentElement, ATTR = "data-charli-boost-v1";
  const covers = [".main-cardImage-image", ".main-cardImage-imageWrapper", ".main-nowPlayingView-coverArtVisualEnhancement", ".main-nowPlayingWidget-coverArt"];
  const scoped = (p, selectors) => selectors.map(x => "html["+ATTR+"="+p+"] "+x).join(",\n");
  const css = ["balanced","gaming","eco"].map(p=>scoped(p,covers)+" { animation-play-state: paused !important; }").join("\n")
    + "\n" + scoped("gaming",covers)+" { transition-duration: 0ms !important; }"
    + "\n" + scoped("eco",[".main-card-imageContainerSkeleton"])+" { animation-play-state: paused !important; transition-duration: 0ms !important; }";
  const defaults = () => ({ profile:"original", enabled:true, background:true, effects:true });
  let settings = defaults(), style, menu, items = [], startup, diagnostic, dead = false, api;
  function normalize(s) { const d=defaults(); return { profile: Object.hasOwn(modes,s?.profile) ? s.profile : d.profile, enabled: typeof s?.enabled==="boolean"?s.enabled:d.enabled, background:typeof s?.background==="boolean"?s.background:d.background, effects:typeof s?.effects==="boolean"?s.effects:d.effects }; }
  function load() { try { return normalize(JSON.parse(api.LocalStorage.get(KEY)||"null")); } catch { return defaults(); } }
  function save() { try { api.LocalStorage.set(KEY, JSON.stringify(settings)); } catch { notify("Charli Boost: Einstellungen konnten nicht gespeichert werden.",true); } }
  function notify(s, error=false) { try { api.showNotification?.(s,error); } catch {} }
  function stopDiagnostic() { if(diagnostic) { cancelAnimationFrame(diagnostic.id); diagnostic=null; } }
  function apply() {
    const hidden = document.hidden, p=settings.profile;
    const low = settings.enabled && settings.effects && (p==="gaming" || (settings.background && hidden && (p==="balanced" || p==="eco")));
    if(low) { if(!style) { style=document.createElement("style"); style.id="charli-boost-v1-style"; style.textContent=css; document.head.append(style); } root.setAttribute(ATTR,p); }
    else { root.removeAttribute(ATTR); style?.remove(); style=null; }
    if(hidden || !settings.enabled || p==="original") stopDiagnostic();
    for(const item of items) item.obj.setState(item.checked());
    menu?.setName("Charli Boost · "+(settings.enabled?modes[p]:"Aus"));
  }
  function update(patch) { settings=normalize({...settings,...patch}); save(); try { apply(); } catch(e) { fail(e); } }
  function diagnose() {
    if(document.hidden || !settings.enabled || settings.profile==="original") { notify("Diagnose: sichtbares Spotify und aktives Profil erforderlich."); return; }
    stopDiagnostic();
    const d={id:0,start:performance.now(),last:null,frames:0,intervals:[]}; diagnostic=d;
    const tick=(now)=>{
      if(diagnostic!==d || dead) return;
      if(document.hidden){stopDiagnostic();return;}
      if(d.last!==null) { d.intervals.push(now-d.last); d.frames++; }
      d.last=now;
      if(now-d.start>=3000) {
        const times=d.intervals.sort((a,b)=>a-b), p95=times[Math.max(0,Math.ceil(times.length*.95)-1)];
        diagnostic=null;
        notify("UI-Diagnose: "+(d.frames*1000/(now-d.start)).toFixed(1)+" rAF/s · p95 "+(p95??0).toFixed(1)+" ms. Keine Windows-CPU/GPU/RAM-Messung.");
      } else d.id=requestAnimationFrame(tick);
    };
    d.id=requestAnimationFrame(tick);
  }
  function dispose() {
    dead=true; clearTimeout(startup); stopDiagnostic();
    document.removeEventListener("visibilitychange",onVisibility);
    root.removeAttribute(ATTR); style?.remove(); style=null;
    try { menu?.deregister(); } catch {}
    items=[]; if(window[INSTANCE]?.dispose===dispose) delete window[INSTANCE];
  }
  function fail(e) { console.warn("[Charli Boost] Disabled after error", e); try { settings.enabled=false; save(); } catch {} dispose(); }
  function onVisibility() { try { apply(); } catch(e) { fail(e); } }
  function init(n=0) {
    if(dead) return;
    api=window.Spicetify;
    if(!api?.Menu?.Item || !api?.Menu?.SubMenu || !api?.LocalStorage || !document.head) {
      if(n<40) startup=setTimeout(()=>init(n+1),500);
      else { console.warn("[Charli Boost] Required APIs unavailable; inactive."); dispose(); }
      return;
    }
    try {
      settings=load();
      const add=(label,checked,action)=>{ const obj=new api.Menu.Item(label,checked(),()=>{try{action();}catch(e){fail(e);}}); items.push({obj,checked}); return obj; };
      const entries=Object.entries(modes).map(([p,label])=>add(label,()=>settings.enabled&&settings.profile===p,()=>update({profile:p,enabled:true})));
      entries.push(add("Erweiterung aktiv",()=>settings.enabled,()=>update({enabled:!settings.enabled})));
      entries.push(add("Hintergrundoptimierung",()=>settings.background,()=>update({background:!settings.background})));
      entries.push(add("Dekorative Cover-Effekte reduzieren",()=>settings.effects,()=>update({effects:!settings.effects})));
      entries.push(add("UI-Diagnose (3 Sek.)",()=>false,diagnose));
      entries.push(add("Status / Version",()=>false,()=>notify("Charli Boost "+VERSION+" · "+modes[settings.profile]+" · "+(root.hasAttribute(ATTR)?"Cover-Effekte reduziert":"keine UI-Eingriffe")+" · Windows-Messung separat")));
      entries.push(add("Zurücksetzen / Original",()=>false,()=>update(defaults())));
      menu=new api.Menu.SubMenu("Charli Boost",entries); menu.register();
      document.addEventListener("visibilitychange",onVisibility);
      apply();
    } catch(e) { fail(e); }
  }
  try { window[INSTANCE]?.dispose?.(); } catch {}
  window[INSTANCE]={dispose};
  init();
})();
