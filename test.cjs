const assert=require("node:assert/strict"),vm=require("node:vm"),fs=require("node:fs");
const code=fs.readFileSync(__dirname+"/charli-spotify-boost.js","utf8");
const attrs=new Map(),styles=new Set(),listeners=new Map(),store=new Map();
let menu,notices=[],raf=0,scheduled=new Map(),now=0;
const document={hidden:false,documentElement:{setAttribute:(k,v)=>attrs.set(k,v),removeAttribute:k=>attrs.delete(k),hasAttribute:k=>attrs.has(k)},head:{append:s=>styles.add(s)},createElement:()=>({remove(){styles.delete(this)}}),addEventListener:(k,v)=>listeners.set(k,v),removeEventListener:(k,v)=>{if(listeners.get(k)===v)listeners.delete(k)}};
class Item{constructor(name,state,click){Object.assign(this,{name,state,click})}setState(v){this.state=v}}
class SubMenu{constructor(name,items){Object.assign(this,{name,items})}register(){menu=this}deregister(){if(menu===this)menu=null}setName(v){this.name=v}}
const window={Spicetify:{Menu:{Item,SubMenu},LocalStorage:{get:k=>store.get(k),set:(k,v)=>store.set(k,v)},showNotification:s=>notices.push(s)}};
const ctx=vm.createContext({window,document,console,setTimeout,clearTimeout,performance:{now:()=>now},requestAnimationFrame:f=>{scheduled.set(++raf,f);return raf},cancelAnimationFrame:i=>scheduled.delete(i)});
const click=n=>menu.items.find(i=>i.name===n).click();
const visibility=v=>{document.hidden=v;listeners.get("visibilitychange")()};
const low=()=>attrs.has("data-charli-boost-v1");
vm.runInContext(code,ctx);
assert(menu);assert(!low());assert.equal(styles.size,0);
click("Smart Balanced");assert(!low());visibility(true);assert(low());assert.equal(styles.size,1);visibility(false);assert(!low());
click("Gaming");assert(low());click("Erweiterung aktiv");assert(!low());click("Erweiterung aktiv");assert(low());
click("Dekorative Cover-Effekte reduzieren");assert(!low());click("Dekorative Cover-Effekte reduzieren");assert(low());
click("Ultra Eco");assert(!low());visibility(true);assert(low());click("Hintergrundoptimierung");assert(!low());visibility(false);
click("Gaming");click("UI-Diagnose (3 Sek.)");assert.equal(scheduled.size,1);
for(let i=0;i<190&&scheduled.size;i++){now+=17;const [id,f]=scheduled.entries().next().value;scheduled.delete(id);f(now)}
assert(notices.some(s=>s.includes("rAF/s")));assert.equal(scheduled.size,0);
click("UI-Diagnose (3 Sek.)");visibility(true);assert.equal(scheduled.size,0);visibility(false);
vm.runInContext(code,ctx);assert.equal(styles.size,1);assert.equal(listeners.size,1);assert(low());
click("Zurücksetzen / Original");assert(!low());assert.equal(styles.size,0);
window.__charliBoostV1.dispose();assert.equal(listeners.size,0);assert.equal(styles.size,0);assert.equal(menu,null);
console.log("PASS: profiles, toggles, hidden/visible, diagnostic completion/cancel, reload, reset, cleanup (mock API).");
