// ===========================================================
// Parking Frenzy Remake - Flat Cartoon Edition
// WASD drive | Shift brake | Space handbrake | C camera
// ===========================================================
const T = THREE;
const {Scene,PerspectiveCamera,WebGLRenderer,Color,Fog,AmbientLight,DirectionalLight,HemisphereLight,
  BoxGeometry,CylinderGeometry,SphereGeometry,PlaneGeometry,ConeGeometry,
  MeshStandardMaterial,Mesh,Group,Vector3,Clock,MathUtils,DoubleSide} = T;

const C = {
  blue:0x4361ee, blueDk:0x3a0ca3, blueLt:0x748ffc,
  yellow:0xffd43b, yellowDk:0xf59f00, yellowLt:0xfff3bf,
  green:0x51cf66, greenDk:0x2f9e44,
  red:0xff6b6b, redDk:0xe03131,
  orange:0xff922b, teal:0x20c997,
  asphalt:0x495057, asphaltDk:0x343a40, line:0xf8f9fa,
  grass:0x82c91e, grassDk:0x66a517,
  concrete:0xced4da, concreteDk:0xadb5bd,
  bldg:[0xe8edff,0xffe8cc,0xd3f9d8,0xfff0f6],
  sky:0x74c0fc, skyLt:0xa5d8ff,
  carBody:0x4361ee, carRoof:0x3a5bc7, win:0xa5d8ff,
  wheel:0x343a40, hub:0x6c757d,
  head:0xfff9db, tail:0xff8787,
  trunk:0x8B6914, leaf:0x82c91e, leafDk:0x5c9e13,
};
const CAR_COLORS=[0xff6b6b,0x51cf66,0xffd43b,0xadb5bd,0xff922b,0x9775fa,0x343a40,0x4361ee];

let scene,camera,renderer,clock;
let car,carGroup;
let spots=[],obs=[];
let state='menu',curLv=0,timer=60,hits=0,stars=0,startT=0;
let speed=0,steer=0,drift=false;
let camMode=0,shakeT=0,shakeI=0;
let lvStars=Array(10).fill(0),lvUnlock=Array(10).fill(false);
lvUnlock[0]=true;

const keys={};
document.addEventListener('keydown',e=>{keys[e.code]=true;if(e.code!=='F5')e.preventDefault();});
document.addEventListener('keyup',e=>{keys[e.code]=false;});

const LEVELS=[
  {name:"Beginner",time:90,spots:[{x:0,z:12,r:0}],
    obs:[{x:-4,z:8,w:2,d:4,t:'car'},{x:4,z:8,w:2,d:4,t:'car'},{x:-4,z:16,w:2,d:4,t:'car'},{x:4,z:16,w:2,d:4,t:'car'}],
    spawn:{x:0,z:-8,r:0}},
  {name:"Parallel",time:75,spots:[{x:8,z:0,r:90}],
    obs:[{x:8,z:-5,w:2,d:4,t:'car'},{x:8,z:5,w:2,d:4,t:'car'},{x:4,z:-5,w:2,d:4,t:'car'},{x:4,z:5,w:2,d:4,t:'car'}],
    spawn:{x:0,z:0,r:0}},
  {name:"Reverse",time:70,spots:[{x:0,z:15,r:180}],
    obs:[{x:-3,z:15,w:2,d:4,t:'car'},{x:3,z:15,w:2,d:4,t:'car'},{x:-3,z:10,w:2,d:4,t:'car'},{x:3,z:10,w:2,d:4,t:'car'},{x:0,z:20,w:8,d:1,t:'wall'}],
    spawn:{x:0,z:-5,r:0}},
  {name:"Narrow",time:80,spots:[{x:12,z:18,r:0}],
    obs:[{x:-2,z:3,w:1,d:6,t:'barrier'},{x:2,z:3,w:1,d:6,t:'barrier'},{x:-2,z:12,w:1,d:6,t:'barrier'},{x:2,z:12,w:1,d:6,t:'barrier'},
      {x:6,z:12,w:1,d:6,t:'barrier'},{x:10,z:12,w:1,d:6,t:'barrier'},{x:6,z:3,w:8,d:1,t:'wall'},{x:16,z:18,w:1,d:8,t:'barrier'}],
    spawn:{x:0,z:-5,r:0}},
  {name:"Curve",time:75,spots:[{x:-10,z:15,r:90}],
    obs:[{x:-5,z:5,w:8,d:1,t:'wall'},{x:-15,z:10,w:1,d:10,t:'wall'},{x:-10,z:20,w:10,d:1,t:'wall'},
      {x:-5,z:10,w:1,d:4,t:'cone'},{x:0,z:15,w:2,d:4,t:'car'},{x:-15,z:5,w:2,d:4,t:'car'}],
    spawn:{x:5,z:0,r:90}},
  {name:"Multi-Car",time:90,spots:[{x:0,z:12,r:0}],
    obs:[{x:-4,z:8,w:2,d:4,t:'car'},{x:4,z:8,w:2,d:4,t:'car'},{x:-4,z:16,w:2,d:4,t:'car'},{x:4,z:16,w:2,d:4,t:'car'},
      {x:0,z:4,w:2,d:4,t:'car'},{x:-8,z:12,w:2,d:4,t:'car'},{x:8,z:12,w:2,d:4,t:'car'},{x:0,z:20,w:12,d:1,t:'wall'}],
    spawn:{x:0,z:-8,r:0}},
  {name:"Tight",time:60,spots:[{x:0,z:10,r:0}],
    obs:[{x:-2,z:10,w:1,d:5,t:'bollard'},{x:2,z:10,w:1,d:5,t:'bollard'},{x:0,z:13,w:5,d:1,t:'wall'},
      {x:-4,z:5,w:2,d:4,t:'car'},{x:4,z:5,w:2,d:4,t:'car'}],
    spawn:{x:0,z:-6,r:0}},
  {name:"S-Curve",time:80,spots:[{x:10,z:20,r:180}],
    obs:[{x:-3,z:2,w:1,d:6,t:'barrier'},{x:3,z:6,w:1,d:6,t:'barrier'},{x:-3,z:10,w:1,d:6,t:'barrier'},{x:3,z:14,w:1,d:6,t:'barrier'},
      {x:-3,z:18,w:1,d:6,t:'barrier'},{x:14,z:20,w:1,d:6,t:'barrier'}],
    spawn:{x:0,z:-3,r:0}},
  {name:"Round",time:90,spots:[{x:0,z:0,r:0}],
    obs:[{x:-5,z:0,w:2,d:4,t:'car'},{x:5,z:0,w:2,d:4,t:'car'},{x:0,z:5,w:4,d:2,t:'car'},{x:0,z:-5,w:4,d:2,t:'car'},
      {x:-8,z:-8,w:2,d:4,t:'car'},{x:8,z:-8,w:2,d:4,t:'car'},{x:-8,z:8,w:2,d:4,t:'car'},{x:8,z:8,w:2,d:4,t:'car'}],
    spawn:{x:0,z:-15,r:0}},
  {name:"Final",time:60,spots:[{x:0,z:15,r:180}],
    obs:[{x:-2,z:15,w:1,d:5,t:'bollard'},{x:2,z:15,w:1,d:5,t:'bollard'},{x:0,z:18,w:5,d:1,t:'wall'},
      {x:-4,z:3,w:1,d:8,t:'barrier'},{x:4,z:3,w:1,d:8,t:'barrier'},{x:-4,z:10,w:1,d:6,t:'cone'},{x:4,z:10,w:1,d:6,t:'cone'},
      {x:0,z:7,w:3,d:1,t:'wall'}],
    spawn:{x:0,z:-8,r:0}},
];

// === INIT ===
function init(){
  scene=new Scene();
  scene.background=new Color(C.sky);
  scene.fog=new Fog(C.skyLt,60,130);
  camera=new PerspectiveCamera(55,innerWidth/innerHeight,0.1,200);
  camera.position.set(0,8,-12);
  renderer=new WebGLRenderer({antialias:true});
  renderer.setSize(innerWidth,innerHeight);
  renderer.setPixelRatio(Math.min(devicePixelRatio,2));
  renderer.shadowMap.enabled=true;
  renderer.shadowMap.type=T.PCFSoftShadowMap;
  renderer.toneMapping=T.ACESFilmicToneMapping;
  renderer.toneMappingExposure=1.1;
  document.body.appendChild(renderer.domElement);
  scene.add(new HemisphereLight(C.skyLt,C.grass,0.5));
  scene.add(new AmbientLight(0xffffff,0.4));
  const sun=new DirectionalLight(0xfff5e6,1.3);
  sun.position.set(20,30,15);sun.castShadow=true;
  sun.shadow.mapSize.set(2048,2048);
  sun.shadow.camera.left=-35;sun.shadow.camera.right=35;
  sun.shadow.camera.top=35;sun.shadow.camera.bottom=-35;
  sun.shadow.bias=-0.001;sun.name='sun';
  scene.add(sun);
  clock=new Clock();
  addEventListener('resize',()=>{camera.aspect=innerWidth/innerHeight;camera.updateProjectionMatrix();renderer.setSize(innerWidth,innerHeight);});
}

// === CARTOON CAR ===
function makeCar(col,roofCol,isP){
  const g=new Group();
  const bm=new MeshStandardMaterial({color:col,roughness:0.35,metalness:0.25});
  const rm=new MeshStandardMaterial({color:roofCol||col,roughness:0.35,metalness:0.25});
  const body=new Mesh(new BoxGeometry(2.1,0.75,4.4,2,1,2),bm);
  body.position.y=0.72;body.castShadow=true;g.add(body);
  const roof=new Mesh(new BoxGeometry(1.75,0.65,2.4,2,1,2),rm);
  roof.position.set(0,1.4,-0.15);roof.castShadow=true;g.add(roof);
  const stripe=new Mesh(new BoxGeometry(1.8,0.03,4.0),new MeshStandardMaterial({color:0xffffff,transparent:true,opacity:0.12}));
  stripe.position.y=1.12;g.add(stripe);
  const wm=new MeshStandardMaterial({color:C.win,roughness:0.05,metalness:0.85,transparent:true,opacity:0.75});
  const wF=new Mesh(new BoxGeometry(1.6,0.45,0.06),wm);wF.position.set(0,1.32,1.0);wF.rotation.x=-0.15;g.add(wF);
  const wB=new Mesh(new BoxGeometry(1.5,0.4,0.06),wm);wB.position.set(0,1.32,-1.25);wB.rotation.x=0.2;g.add(wB);
  [[-0.88,1.3,0],[0.88,1.3,0]].forEach(([x,y,z])=>{const s=new Mesh(new BoxGeometry(0.06,0.4,1.8),wm);s.position.set(x,y,z);g.add(s);});
  const wg=new CylinderGeometry(0.34,0.34,0.22,16);
  const hg=new CylinderGeometry(0.16,0.16,0.24,8);
  const wMat=new MeshStandardMaterial({color:C.wheel,roughness:0.85});
  const hMat=new MeshStandardMaterial({color:C.hub,roughness:0.4,metalness:0.6});
  g.userData.wheels=[];
  [[-0.98,0.34,1.35],[0.98,0.34,1.35],[-0.98,0.34,-1.35],[0.98,0.34,-1.35]].forEach(([x,y,z])=>{
    const wgr=new Group();
    const w=new Mesh(wg,wMat);w.rotation.z=Math.PI/2;wgr.add(w);
    const h=new Mesh(hg,hMat);h.rotation.z=Math.PI/2;wgr.add(h);
    wgr.position.set(x,y,z);wgr.castShadow=true;g.add(wgr);g.userData.wheels.push(wgr);
  });
  const hlM=new MeshStandardMaterial({color:C.head,emissive:C.head,emissiveIntensity:isP?0.6:0.2});
  [[-0.72,0.72,2.22],[0.72,0.72,2.22]].forEach(([x,y,z])=>{const h=new Mesh(new BoxGeometry(0.32,0.2,0.08),hlM);h.position.set(x,y,z);g.add(h);});
  const tlM=new MeshStandardMaterial({color:C.tail,emissive:C.red,emissiveIntensity:0.25});
  [[-0.72,0.72,-2.22],[0.72,0.72,-2.22]].forEach(([x,y,z])=>{const t=new Mesh(new BoxGeometry(0.35,0.18,0.08),tlM);t.position.set(x,y,z);g.add(t);});
  const bpM=new MeshStandardMaterial({color:0x495057,roughness:0.7});
  const bF=new Mesh(new BoxGeometry(2.0,0.2,0.15),bpM);bF.position.set(0,0.42,2.15);g.add(bF);
  const bB=new Mesh(new BoxGeometry(2.0,0.2,0.15),bpM);bB.position.set(0,0.42,-2.15);g.add(bB);
  return g;
}
function createCar(){carGroup=makeCar(C.blue,C.blueDk,true);scene.add(carGroup);car=carGroup;}

// === ENVIRONMENT ===
function buildEnv(){
  const grass=new Mesh(new PlaneGeometry(80,80),new MeshStandardMaterial({color:C.grass,roughness:0.95}));
  grass.rotation.x=-Math.PI/2;grass.position.y=-0.02;grass.receiveShadow=true;grass.name='env';scene.add(grass);
  const road=new Mesh(new PlaneGeometry(58,58),new MeshStandardMaterial({color:C.asphalt,roughness:0.92}));
  road.rotation.x=-Math.PI/2;road.position.y=0;road.receiveShadow=true;road.name='env';scene.add(road);
  const eM=new MeshStandardMaterial({color:C.grassDk,roughness:0.9});
  [[-29.5,0.03,0,1,0.06,59],[29.5,0.03,0,1,0.06,59],[0,0.03,-29.5,59,0.06,1],[0,0.03,29.5,59,0.06,1]].forEach(([x,y,z,w,h,d])=>{
    const e=new Mesh(new BoxGeometry(w,h,d),eM);e.position.set(x,y,z);e.name='env';scene.add(e);});
  const dM=new MeshStandardMaterial({color:C.line,roughness:0.8});
  for(let i=-25;i<=25;i+=4){const d=new Mesh(new BoxGeometry(0.18,0.02,1.2),dM);d.position.set(0,0.015,i);d.name='env';scene.add(d);}
  const bC=C.bldg;
  for(let x=-26;x<=26;x+=6){
    const h=4+Math.random()*8,w=3+Math.random()*3;
    const bM=new MeshStandardMaterial({color:bC[Math.floor(Math.random()*4)],roughness:0.85});
    const b=new Mesh(new BoxGeometry(w,h,3),bM);b.position.set(x,h/2,-32);b.castShadow=true;b.name='env';scene.add(b);
    const wnM=new MeshStandardMaterial({color:C.win,emissive:C.win,emissiveIntensity:0.15});
    for(let wy=1.5;wy<h-1;wy+=2)for(let wx=-w/3;wx<=w/3;wx+=w/3){
      const wn=new Mesh(new BoxGeometry(0.5,0.7,0.05),wnM);wn.position.set(x+wx,wy,-30.4);wn.name='env';scene.add(wn);}
  }
  const tM=new MeshStandardMaterial({color:C.trunk,roughness:0.9});
  const lM=new MeshStandardMaterial({color:C.leaf,roughness:0.85});
  const lDM=new MeshStandardMaterial({color:C.leafDk,roughness:0.85});
  [[-22,-28],[22,-28],[-15,28],[15,28],[-28,-10],[28,10],[-28,15],[28,-15]].forEach(([tx,tz])=>{
    const tg=new Group();
    const trunk=new Mesh(new CylinderGeometry(0.15,0.2,2,8),tM);trunk.position.set(0,1,0);tg.add(trunk);
    const c1=new Mesh(new SphereGeometry(1.2,12,8),lM);c1.position.y=2.6;c1.castShadow=true;tg.add(c1);
    const c2=new Mesh(new SphereGeometry(0.9,10,6),lDM);c2.position.set(0.3,3.2,0.2);c2.castShadow=true;tg.add(c2);
    tg.position.set(tx,0,tz);tg.name='env';scene.add(tg);
  });
  const pM=new MeshStandardMaterial({color:C.concreteDk,roughness:0.7,metalness:0.3});
  [[-20,-28],[-8,-28],[8,-28],[20,-28]].forEach(([lx,lz])=>{
    const lg=new Group();
    const pole=new Mesh(new CylinderGeometry(0.08,0.1,4,8),pM);pole.position.set(0,2,0);lg.add(pole);
    const arm=new Mesh(new BoxGeometry(1.2,0.08,0.08),pM);arm.position.set(0.6,3.95,0);lg.add(arm);
    const bulb=new Mesh(new SphereGeometry(0.18,8,6),new MeshStandardMaterial({color:C.yellowLt,emissive:C.yellowLt,emissiveIntensity:0.5}));
    bulb.position.set(1.1,3.85,0);lg.add(bulb);
    lg.position.set(lx,0,lz);lg.name='env';scene.add(lg);
  });
  const cM=new MeshStandardMaterial({color:0xffffff,roughness:1,transparent:true,opacity:0.7});
  [[10,22,-20],[-15,25,-25],[25,20,15],[-20,23,10],[5,26,20]].forEach(([cx,cy,cz])=>{
    const cg=new Group();
    cg.add(new Mesh(new SphereGeometry(2,10,8),cM));
    const s2=new Mesh(new SphereGeometry(1.5,8,6),cM);s2.position.set(1.5,0.3,0.5);cg.add(s2);
    const s3=new Mesh(new SphereGeometry(1.2,8,6),cM);s3.position.set(-1.3,0.2,-0.3);cg.add(s3);
    cg.position.set(cx,cy,cz);cg.name='cloud';scene.add(cg);
  });
}

// === OBSTACLES ===
function makeObs(o){
  const g=new Group();const w=o.w||2,d=o.d||4;
  if(o.t==='car'){const c=CAR_COLORS[Math.floor(Math.random()*CAR_COLORS.length)];g.add(makeCar(c,new Color(c).multiplyScalar(0.8).getHex(),false));}
  else if(o.t==='cone'){
    const cone=new Mesh(new ConeGeometry(0.3,0.8,8),new MeshStandardMaterial({color:C.orange,roughness:0.7}));cone.position.set(0,0.4,0);cone.castShadow=true;g.add(cone);
    const band=new Mesh(new CylinderGeometry(0.25,0.25,0.08,8),new MeshStandardMaterial({color:C.line,roughness:0.5}));band.position.set(0,0.45,0);g.add(band);
    const base=new Mesh(new BoxGeometry(0.5,0.08,0.5),new MeshStandardMaterial({color:C.orange,roughness:0.8}));base.position.set(0,0.04,0);g.add(base);
  } else if(o.t==='barrier'){
    const h=0.8;const bar=new Mesh(new BoxGeometry(w,h,d),new MeshStandardMaterial({color:C.red,roughness:0.6}));
    bar.position.y=h/2;bar.castShadow=true;g.add(bar);
    const sM=new MeshStandardMaterial({color:C.line,roughness:0.5});
    for(let i=-d/2+0.5;i<d/2;i+=1.5){const s=new Mesh(new BoxGeometry(w+0.02,0.2,0.3),sM);s.position.set(0,h/2,i);g.add(s);}
  } else if(o.t==='bollard'){
    const boll=new Mesh(new CylinderGeometry(0.15,0.18,1.0,10),new MeshStandardMaterial({color:C.concreteDk,roughness:0.6}));boll.position.set(0,0.5,0);boll.castShadow=true;g.add(boll);
    const yb=new Mesh(new CylinderGeometry(0.17,0.17,0.1,10),new MeshStandardMaterial({color:C.yellow,roughness:0.5}));yb.position.set(0,0.6,0);g.add(yb);
  } else {
    const h=1.0;const wl=new Mesh(new BoxGeometry(w,h,d),new MeshStandardMaterial({color:C.concrete,roughness:0.85}));
    wl.position.y=h/2;wl.castShadow=true;wl.receiveShadow=true;g.add(wl);
  }
  g.position.set(o.x,0,o.z);scene.add(g);
  return{mesh:g,x:o.x,z:o.z,hw:w/2+0.85,hd:d/2+0.85};
}

// === PARKING SPOT ===
function makeSpot(sp){
  const g=new Group();
  const yM=new MeshStandardMaterial({color:C.yellow,emissive:C.yellow,emissiveIntensity:0.2,roughness:0.5});
  [[2.6,0.04,0.14,0,0.02,2.6],[2.6,0.04,0.14,0,0.02,-2.6],[0.14,0.04,5.2,1.3,0.02,0],[0.14,0.04,5.2,-1.3,0.02,0]].forEach(([w,h,d,x,y,z])=>{
    const m=new Mesh(new BoxGeometry(w,h,d),yM);m.position.set(x,y,z);g.add(m);});
  const pM=new MeshStandardMaterial({color:C.blue,emissive:C.blue,emissiveIntensity:0.15});
  const p=new Mesh(new T.RingGeometry(0.3,0.5,16),pM);p.rotation.x=-Math.PI/2;p.position.y=0.02;g.add(p);
  const glM=new MeshStandardMaterial({color:C.yellow,transparent:true,opacity:0.08,side:DoubleSide});
  const gl=new Mesh(new PlaneGeometry(2.6,5.2),glM);gl.rotation.x=-Math.PI/2;gl.position.y=0.01;g.add(gl);
  g.position.set(sp.x,0,sp.z);g.rotation.y=(sp.r||0)*Math.PI/180;scene.add(g);
  return{mesh:g,x:sp.x,z:sp.z,rot:(sp.r||0)*Math.PI/180,done:false};
}

// === LOAD LEVEL ===
function loadLevel(idx){
  spots.forEach(s=>scene.remove(s.mesh));obs.forEach(o=>scene.remove(o.mesh));
  spots=[];obs=[];
  scene.children.filter(c=>c.name==='env'||c.name==='cloud').forEach(c=>scene.remove(c));
  curLv=idx;const lv=LEVELS[idx];timer=lv.time;startT=lv.time;hits=0;stars=0;speed=0;steer=0;
  buildEnv();
  lv.spots.forEach(s=>spots.push(makeSpot(s)));
  lv.obs.forEach(o=>obs.push(makeObs(o)));
  if(car){car.position.set(lv.spawn.x,0,lv.spawn.z);car.rotation.y=(lv.spawn.r||0)*Math.PI/180;}
  document.getElementById('hLv').textContent=(idx+1)+' '+lv.name;
  document.getElementById('hCo').textContent='0';
  state='playing';
}

// === PHYSICS ===
function updateCar(dt){
  if(state!=='playing'||!car)return;
  const MS=12,AC=8,BF=14,FR=2.5,MS2=0.6,SS=4;
  let thr=0,brk=0,stI=0,hb=false;
  if(keys.KeyW||keys.ArrowUp)thr=1;if(keys.KeyS||keys.ArrowDown)thr=-1;
  if(keys.KeyA||keys.ArrowLeft)stI=1;if(keys.KeyD||keys.ArrowRight)stI=-1;
  if(keys.ShiftLeft||keys.ShiftRight)brk=1;if(keys.Space)hb=true;
  if(thr>0&&speed<MS)speed+=AC*dt;
  else if(thr<0&&speed>-5)speed-=AC*0.6*dt;
  else if(Math.abs(speed)>0.1)speed-=Math.sign(speed)*FR*dt;
  else speed=0;
  if(brk>0&&Math.abs(speed)>0.1){speed-=Math.sign(speed)*BF*dt;if(Math.abs(speed)<0.2)speed=0;}
  drift=false;
  if(hb&&Math.abs(speed)>2){speed-=Math.sign(speed)*BF*1.2*dt;drift=true;}
  const sf=1-Math.abs(speed)/MS*0.5;
  steer=MathUtils.lerp(steer,stI*MS2*sf,SS*dt);
  if(stI===0)steer=MathUtils.lerp(steer,0,SS*2*dt);
  if(Math.abs(speed)>0.05)car.rotation.y+=steer*(speed/MS)*2.5*dt;
  car.position.addScaledVector(new Vector3(0,0,1).applyQuaternion(car.quaternion),speed*dt);
  car.userData.wheels.forEach((w,i)=>{w.rotation.x+=speed*dt*3;if(i<2)w.children.forEach(c=>{c.rotation.y=steer;});});
  checkColl();
  if(Math.abs(speed)<0.3)checkPark();
  car.position.x=MathUtils.clamp(car.position.x,-28,28);
  car.position.z=MathUtils.clamp(car.position.z,-28,28);
  timer-=dt;if(timer<=0){timer=0;state='failed';showMsg('TIME UP!','#ff6b6b');}
}

function checkColl(){
  const cx=car.position.x,cz=car.position.z;
  for(const o of obs){
    const dx=Math.abs(cx-o.x),dz=Math.abs(cz-o.z);
    if(dx<o.hw&&dz<o.hd){
      const ox=o.hw-dx,oz=o.hd-dz;
      if(ox<oz)car.position.x+=Math.sign(cx-o.x)*ox;else car.position.z+=Math.sign(cz-o.z)*oz;
      if(Math.abs(speed)>1){hits++;showMsg('HIT! ('+hits+')','#ff6b6b');speed*=-0.3;shakeT=0.3;shakeI=Math.min(Math.abs(speed)*0.04,0.2);}
      break;
    }
  }
}

function checkPark(){
  for(const sp of spots){
    if(sp.done)continue;
    const dx=car.position.x-sp.x,dz=car.position.z-sp.z,dist=Math.sqrt(dx*dx+dz*dz);
    let ca=car.rotation.y%(Math.PI*2),sa=sp.rot%(Math.PI*2),ad=Math.abs(ca-sa);
    if(ad>Math.PI)ad=Math.PI*2-ad;
    const deg=Math.min(ad,Math.abs(ad-Math.PI))*180/Math.PI;
    if(dist<1.5&&deg<20){
      sp.done=true;
      const ps=1-dist/1.5,as2=1-deg/20,total=(ps+as2)/2;
      stars=total>0.85&&hits===0?3:total>0.6&&hits<=1?2:1;
      if(hits>3)stars=Math.max(1,stars-1);
      state='complete';
      if(curLv+1<LEVELS.length)lvUnlock[curLv+1]=true;
      lvStars[curLv]=Math.max(lvStars[curLv],stars);
      sp.mesh.children.forEach(c=>{if(c.material&&c.material.emissive){c.material.color.set(C.green);c.material.emissive.set(C.green);}});
      const elapsed=Math.round(startT-timer);
      const score=Math.max(0,Math.round(300*total)-hits*30+Math.round(timer)*2);
      showResult(stars,score,elapsed,hits);
    }
  }
}

// === CAMERA ===
function updateCam(dt){
  if(!car)return;const t=car.position;let off,des;
  if(camMode===0){off=new Vector3(0,7,-11).applyQuaternion(car.quaternion);des=t.clone().add(off);camera.position.lerp(des,5*dt);camera.lookAt(t.clone().add(new Vector3(0,1.5,0)));}
  else if(camMode===1){des=new Vector3(t.x,24,t.z-3);camera.position.lerp(des,4*dt);camera.lookAt(t);}
  else{off=new Vector3(0,3.5,-8).applyQuaternion(car.quaternion);des=t.clone().add(off);camera.position.lerp(des,6*dt);camera.lookAt(t.clone().add(new Vector3(0,1,0)));}
  if(shakeT>0){shakeT-=dt;const s=shakeI*(shakeT/0.3);camera.position.x+=(Math.random()-0.5)*s;camera.position.y+=(Math.random()-0.5)*s;}
}

// === UI ===
function updateHUD(){
  const spd=Math.abs(speed*3.6).toFixed(0);
  document.getElementById('hSp').innerHTML=spd+' <small style="font-size:10px">km/h</small>';
  document.getElementById('hTm').textContent=Math.ceil(timer);
  document.getElementById('hTm').className=timer<15?'v warn':'v';
  const pct=Math.min(Math.abs(speed)/12,1);
  const r=38,cx=50,cy=50,sa=-225,ea=sa+pct*270;
  const rad=a=>(a*Math.PI)/180;
  const x1=cx+r*Math.cos(rad(sa)),y1=cy+r*Math.sin(rad(sa));
  const x2=cx+r*Math.cos(rad(ea)),y2=cy+r*Math.sin(rad(ea));
  const la=pct*270>180?1:0;
  document.getElementById('gaugeArc').setAttribute('d',pct>0.01?'M'+x1+','+y1+' A'+r+','+r+' 0 '+la+' 1 '+x2+','+y2:'');
  document.getElementById('gaugeArc').setAttribute('stroke',pct<0.5?'#51cf66':pct<0.8?'#ffd43b':'#ff6b6b');
  document.getElementById('gaugeVal').textContent=spd;
  document.getElementById('sfill').style.width=(pct*100)+'%';
}

let msgTO;
function showMsg(t,c){const e=document.getElementById('msg');e.textContent=t;e.style.color=c;e.classList.add('show');clearTimeout(msgTO);msgTO=setTimeout(()=>e.classList.remove('show'),1800);}

function showResult(sc,score,time,h){
  document.getElementById('rTitle').textContent=sc>=2?'GREAT PARKING!':'PARKED!';
  document.getElementById('rStars').textContent='*'.repeat(sc).split('').map(()=>'\u2B50').join('')+'\u2606'.repeat(3-sc);
  document.getElementById('rScore').textContent=score;
  document.getElementById('rTime').textContent=time+'s';
  document.getElementById('rHit').textContent=h;
  document.getElementById('rHit').style.color=h>0?'#ff6b6b':'#51cf66';
  document.getElementById('result').style.display='block';
}
function hideResult(){document.getElementById('result').style.display='none';}
function retryLevel(){hideResult();startLevel(curLv);}
function nextLevel(){hideResult();if(state==='complete'&&curLv+1<LEVELS.length)startLevel(curLv+1);}

function buildLevelSelect(){
  const sel=document.getElementById('lsel');sel.innerHTML='';
  LEVELS.forEach((lv,i)=>{
    const btn=document.createElement('div');
    btn.className='lb'+(lvUnlock[i]?'':' lk');
    const s=lvStars[i]>0?'\u2B50'.repeat(lvStars[i]):'';
    btn.innerHTML=(i+1)+'<div class="s">'+s+'</div><div class="ln">'+lv.name+'</div>';
    btn.onclick=()=>startLevel(i);sel.appendChild(btn);
  });sel.style.display='flex';
}

function startLevel(idx){
  document.getElementById('menu').style.display='none';
  document.getElementById('hud').style.display='flex';
  document.getElementById('sbar').style.display='block';
  document.getElementById('gauge').style.display='block';
  document.getElementById('hint').style.display='block';
  hideResult();loadLevel(idx);
}

function handleKeys(){
  if(keys.KeyC){keys.KeyC=false;camMode=(camMode+1)%3;}
  if(keys.KeyR){keys.KeyR=false;if(state!=='menu'){hideResult();startLevel(curLv);}}
  if(keys.KeyN){keys.KeyN=false;nextLevel();}
  if(keys.Escape){keys.Escape=false;
    if(state==='playing'){state='paused';showMsg('PAUSED','#ffd43b');}
    else if(state==='paused'){state='playing';showMsg('GO!','#51cf66');}
    else if(state==='complete'||state==='failed'){
      hideResult();document.getElementById('menu').style.display='flex';
      document.getElementById('hud').style.display='none';
      document.getElementById('sbar').style.display='none';
      document.getElementById('gauge').style.display='none';
      document.getElementById('hint').style.display='none';
      state='menu';buildLevelSelect();
    }
  }
}

function gameLoop(){
  requestAnimationFrame(gameLoop);
  const dt=Math.min(clock.getDelta(),0.05);
  handleKeys();
  scene.children.filter(c=>c.name==='cloud').forEach((c,i)=>{c.position.x+=Math.sin(Date.now()*0.0001+i)*0.003;});
  if(state==='playing'){updateCar(dt);updateHUD();}
  updateCam(dt);renderer.render(scene,camera);
}

init();createCar();gameLoop();
document.getElementById('startBtn').onclick=()=>buildLevelSelect();
console.log('Parking Frenzy Remake - Flat Cartoon Edition loaded');
