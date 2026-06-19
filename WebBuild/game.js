// ============================================================
// Parking Frenzy Remake - 疯狂停车场 3D Web版
// WASD驾驶 + Shift刹车 + Space手刹 + C切换视角
// ============================================================

const { Scene, PerspectiveCamera, WebGLRenderer, Color, Fog, AmbientLight, DirectionalLight,
  BoxGeometry, CylinderGeometry, SphereGeometry, PlaneGeometry,
  MeshStandardMaterial, MeshPhongMaterial, Mesh, Group, Vector3, Raycaster,
  Clock, MathUtils, GridHelper, SpotLight, PointLight } = THREE;

// ---- 全局状态 ----
let scene, camera, renderer, clock;
let car, carGroup;
let parkingSpots = [], obstacles = [], walls = [];
let gameState = 'menu'; // menu, playing, paused, complete, failed
let currentLevel = 0, timer = 60, collisions = 0, stars = 0;
let speed = 0, steerAngle = 0, isDrifting = false;
let camMode = 0; // 0=third, 1=top, 2=follow
let levelStars = new Array(10).fill(0);
let levelUnlocked = new Array(10).fill(false);
levelUnlocked[0] = true;

// ---- 输入状态 ----
const keys = {};
document.addEventListener('keydown', e => { keys[e.code] = true; e.preventDefault(); });
document.addEventListener('keyup', e => { keys[e.code] = false; });

// ---- 关卡数据 ----
const LEVELS = [
  { name: "新手停车", time: 90, spots: [{x:0, z:12, rot:0}],
    obstacles: [{x:-4,z:8,w:2,d:4},{x:4,z:8,w:2,d:4},{x:-4,z:16,w:2,d:4},{x:4,z:16,w:2,d:4}],
    spawn: {x:0, z:-8, rot:0} },
  { name: "侧方停车", time: 75, spots: [{x:8, z:0, rot:90}],
    obstacles: [{x:8,z:-5,w:2,d:4},{x:8,z:5,w:2,d:4},{x:4,z:-5,w:2,d:4},{x:4,z:5,w:2,d:4}],
    spawn: {x:0, z:0, rot:0} },
  { name: "倒车入库", time: 70, spots: [{x:0, z:15, rot:180}],
    obstacles: [{x:-3,z:15,w:2,d:4},{x:3,z:15,w:2,d:4},{x:-3,z:10,w:2,d:4},{x:3,z:10,w:2,d:4},{x:0,z:20,w:8,d:1}],
    spawn: {x:0, z:-5, rot:0} },
  { name: "窄道穿行", time: 80, spots: [{x:12, z:18, rot:0}],
    obstacles: [{x:-2,z:3,w:1,d:6},{x:2,z:3,w:1,d:6},{x:-2,z:12,w:1,d:6},{x:2,z:12,w:1,d:6},
      {x:6,z:12,w:1,d:6},{x:10,z:12,w:1,d:6},{x:6,z:3,w:8,d:1},{x:16,z:18,w:1,d:8}],
    spawn: {x:0, z:-5, rot:0} },
  { name: "弯道停车", time: 75, spots: [{x:-10, z:15, rot:90}],
    obstacles: [{x:-5,z:5,w:8,d:1},{x:-15,z:10,w:1,d:10},{x:-10,z:20,w:10,d:1},
      {x:-5,z:10,w:1,d:4},{x:0,z:15,w:2,d:4},{x:-15,z:5,w:2,d:4}],
    spawn: {x:5, z:0, rot:90} },
  { name: "多车干扰", time: 90, spots: [{x:0, z:12, rot:0}],
    obstacles: [{x:-4,z:8,w:2,d:4},{x:4,z:8,w:2,d:4},{x:-4,z:16,w:2,d:4},{x:4,z:16,w:2,d:4},
      {x:0,z:4,w:2,d:4},{x:-8,z:12,w:2,d:4},{x:8,z:12,w:2,d:4},{x:0,z:20,w:12,d:1}],
    spawn: {x:0, z:-8, rot:0} },
  { name: "极限空间", time: 60, spots: [{x:0, z:10, rot:0}],
    obstacles: [{x:-2,z:10,w:1,d:5},{x:2,z:10,w:1,d:5},{x:0,z:13,w:5,d:1},
      {x:-4,z:5,w:2,d:4},{x:4,z:5,w:2,d:4}],
    spawn: {x:0, z:-6, rot:0} },
  { name: "S形通道", time: 80, spots: [{x:10, z:20, rot:180}],
    obstacles: [{x:-3,z:2,w:1,d:6},{x:3,z:6,w:1,d:6},{x:-3,z:10,w:1,d:6},{x:3,z:14,w:1,d:6},
      {x:-3,z:18,w:1,d:6},{x:14,z:20,w:1,d:6}],
    spawn: {x:0, z:-3, rot:0} },
  { name: "环形停车", time: 90, spots: [{x:0, z:0, rot:0}],
    obstacles: [{x:-5,z:0,w:2,d:4},{x:5,z:0,w:2,d:4},{x:0,z:5,w:4,d:2},{x:0,z:-5,w:4,d:2},
      {x:-8,z:-8,w:2,d:4},{x:8,z:-8,w:2,d:4},{x:-8,z:8,w:2,d:4},{x:8,z:8,w:2,d:4}],
    spawn: {x:0, z:-15, rot:0} },
  { name: "终极挑战", time: 60, spots: [{x:0, z:15, rot:180}],
    obstacles: [{x:-2,z:15,w:1,d:5},{x:2,z:15,w:1,d:5},{x:0,z:18,w:5,d:1},
      {x:-4,z:3,w:1,d:8},{x:4,z:3,w:1,d:8},{x:-4,z:10,w:1,d:6},{x:4,z:10,w:1,d:6},
      {x:0,z:7,w:3,d:1}],
    spawn: {x:0, z:-8, rot:0} },
];

// ---- 初始化 ----
function init() {
  scene = new Scene();
  scene.background = new Color(0x87CEEB);
  scene.fog = new Fog(0x87CEEB, 50, 120);

  camera = new PerspectiveCamera(60, window.innerWidth / window.innerHeight, 0.1, 200);
  camera.position.set(0, 8, -12);

  renderer = new WebGLRenderer({ antialias: true });
  renderer.setSize(window.innerWidth, window.innerHeight);
  renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.type = THREE.PCFSoftShadowMap;
  document.body.appendChild(renderer.domElement);

  // 光照
  const amb = new AmbientLight(0xffffff, 0.6);
  scene.add(amb);
  const dir = new DirectionalLight(0xfff5e6, 1.2);
  dir.position.set(15, 25, 10);
  dir.castShadow = true;
  dir.shadow.mapSize.set(2048, 2048);
  dir.shadow.camera.left = -30; dir.shadow.camera.right = 30;
  dir.shadow.camera.top = 30; dir.shadow.camera.bottom = -30;
  scene.add(dir);

  clock = new Clock();
  window.addEventListener('resize', onResize);
}

function onResize() {
  camera.aspect = window.innerWidth / window.innerHeight;
  camera.updateProjectionMatrix();
  renderer.setSize(window.innerWidth, window.innerHeight);
}

// ---- 创建车辆 ----
function createCar() {
  carGroup = new Group();
  
  // 车身
  const bodyGeo = new BoxGeometry(2, 0.8, 4.2);
  const bodyMat = new MeshStandardMaterial({ color: 0x3498db, metalness: 0.6, roughness: 0.3 });
  const body = new Mesh(bodyGeo, bodyMat);
  body.position.y = 0.7;
  body.castShadow = true;
  carGroup.add(body);

  // 车顶
  const roofGeo = new BoxGeometry(1.7, 0.7, 2.2);
  const roofMat = new MeshStandardMaterial({ color: 0x2980b9, metalness: 0.6, roughness: 0.3 });
  const roof = new Mesh(roofGeo, roofMat);
  roof.position.set(0, 1.4, -0.2);
  roof.castShadow = true;
  carGroup.add(roof);

  // 车窗
  const winMat = new MeshStandardMaterial({ color: 0x85c1e9, metalness: 0.9, roughness: 0.1 });
  const winF = new Mesh(new BoxGeometry(1.6, 0.5, 0.05), winMat);
  winF.position.set(0, 1.3, 0.85);
  carGroup.add(winF);

  // 车轮
  const wheelGeo = new CylinderGeometry(0.35, 0.35, 0.25, 16);
  const wheelMat = new MeshStandardMaterial({ color: 0x222222, roughness: 0.8 });
  const wheelPositions = [[-0.95,0.35,1.3],[0.95,0.35,1.3],[-0.95,0.35,-1.3],[0.95,0.35,-1.3]];
  carGroup.userData.wheels = [];
  wheelPositions.forEach(([x,y,z]) => {
    const w = new Mesh(wheelGeo, wheelMat);
    w.rotation.z = Math.PI / 2;
    w.position.set(x, y, z);
    w.castShadow = true;
    carGroup.add(w);
    carGroup.userData.wheels.push(w);
  });

  // 前灯
  const lightMat = new MeshStandardMaterial({ color: 0xffffcc, emissive: 0xffffcc, emissiveIntensity: 0.5 });
  [[-0.7,0.7,2.1],[0.7,0.7,2.1]].forEach(([x,y,z]) => {
    const hl = new Mesh(new BoxGeometry(0.3,0.2,0.1), lightMat);
    hl.position.set(x,y,z);
    carGroup.add(hl);
  });

  // 尾灯
  const tailMat = new MeshStandardMaterial({ color: 0xff3333, emissive: 0xff0000, emissiveIntensity: 0.3 });
  [[-0.7,0.7,-2.1],[0.7,0.7,-2.1]].forEach(([x,y,z]) => {
    const tl = new Mesh(new BoxGeometry(0.3,0.2,0.1), tailMat);
    tl.position.set(x,y,z);
    carGroup.add(tl);
  });

  carGroup.userData.velocity = new Vector3();
  scene.add(carGroup);
  car = carGroup;
}

// ---- 加载关卡 ----
function loadLevel(idx) {
  // 清除旧场景
  parkingSpots.forEach(s => scene.remove(s.mesh));
  obstacles.forEach(o => scene.remove(o.mesh));
  walls.forEach(w => scene.remove(w));
  parkingSpots = []; obstacles = []; walls = [];
  
  const oldGround = scene.getObjectByName('ground');
  if (oldGround) scene.remove(oldGround);
  const oldLines = scene.getObjectByName('lines');
  if (oldLines) scene.remove(oldLines);
  const oldDecor = scene.getObjectByName('decor');
  if (oldDecor) scene.remove(oldDecor);

  currentLevel = idx;
  const lv = LEVELS[idx];
  timer = lv.time;
  collisions = 0;
  stars = 0;
  speed = 0;
  steerAngle = 0;

  // 地面
  const groundGeo = new PlaneGeometry(60, 60);
  const groundMat = new MeshStandardMaterial({ color: 0x444455, roughness: 0.9 });
  const ground = new Mesh(groundGeo, groundMat);
  ground.rotation.x = -Math.PI / 2;
  ground.receiveShadow = true;
  ground.name = 'ground';
  scene.add(ground);

  // 网格线
  const grid = new GridHelper(60, 30, 0x555566, 0x333344);
  grid.position.y = 0.01;
  grid.name = 'lines';
  scene.add(grid);

  // 装饰 (围栏/路灯)
  const decor = new Group();
  decor.name = 'decor';
  for (let i = -28; i <= 28; i += 4) {
    const post = new Mesh(new CylinderGeometry(0.08, 0.08, 2, 8),
      new MeshStandardMaterial({ color: 0x888888 }));
    post.position.set(i, 1, -28);
    post.castShadow = true;
    decor.add(post);
    const post2 = post.clone();
    post2.position.set(i, 1, 28);
    decor.add(post2);
  }
  scene.add(decor);

  // 停车位
  lv.spots.forEach(sp => {
    const spotGroup = new Group();
    // 车位框
    const lineMat = new MeshStandardMaterial({ color: 0xffff00, emissive: 0xffff00, emissiveIntensity: 0.3 });
    const lineW = 0.12;
    // 四条边
    const lines = [
      { s: [2.8, 0.05, lineW], p: [0, 0.02, 2.7] },
      { s: [2.8, 0.05, lineW], p: [0, 0.02, -2.7] },
      { s: [lineW, 0.05, 5.4], p: [1.4, 0.02, 0] },
      { s: [lineW, 0.05, 5.4], p: [-1.4, 0.02, 0] },
    ];
    lines.forEach(({s, p}) => {
      const m = new Mesh(new BoxGeometry(...s), lineMat);
      m.position.set(...p);
      spotGroup.add(m);
    });
    // P标记
    const pMark = new Mesh(new BoxGeometry(0.8, 0.03, 0.8),
      new MeshStandardMaterial({ color: 0x3498db, emissive: 0x3498db, emissiveIntensity: 0.2 }));
    pMark.position.y = 0.02;
    spotGroup.add(pMark);

    spotGroup.position.set(sp.x, 0, sp.z);
    spotGroup.rotation.y = (sp.rot || 0) * Math.PI / 180;
    scene.add(spotGroup);
    parkingSpots.push({
      mesh: spotGroup, x: sp.x, z: sp.z,
      rot: (sp.rot || 0) * Math.PI / 180,
      completed: false
    });
  });

  // 障碍物
  lv.obstacles.forEach(ob => {
    const h = 1.2 + Math.random() * 0.5;
    const colors = [0xe74c3c, 0x95a5a6, 0x7f8c8d, 0xe67e22, 0x2ecc71];
    const geo = new BoxGeometry(ob.w || 2, h, ob.d || 4);
    const mat = new MeshStandardMaterial({
      color: colors[Math.floor(Math.random() * colors.length)],
      roughness: 0.7, metalness: 0.2
    });
    const mesh = new Mesh(geo, mat);
    mesh.position.set(ob.x, h / 2, ob.z);
    mesh.castShadow = true;
    mesh.receiveShadow = true;
    scene.add(mesh);
    obstacles.push({
      mesh, x: ob.x, z: ob.z,
      hw: (ob.w || 2) / 2 + 0.9,  // 半宽+车辆半径
      hd: (ob.d || 4) / 2 + 0.9   // 半长+车辆半径
    });
  });

  // 设置车辆位置
  if (car) {
    car.position.set(lv.spawn.x, 0, lv.spawn.z);
    car.rotation.y = (lv.spawn.rot || 0) * Math.PI / 180;
    speed = 0;
    steerAngle = 0;
  }

  // 更新HUD
  document.getElementById('hLv').textContent = `${idx + 1} · ${lv.name}`;
  gameState = 'playing';
}

// ---- 车辆物理 ----
function updateCar(dt) {
  if (gameState !== 'playing' || !car) return;

  const maxSpeed = 12;
  const accel = 8;
  const brakeForce = 14;
  const reverseSpeed = 5;
  const maxSteer = 0.6;
  const steerSpd = 4;
  const friction = 2.5;

  // 输入
  let throttle = 0, brake = 0, steerInput = 0, handBrake = false;
  if (keys['KeyW'] || keys['ArrowUp']) throttle = 1;
  if (keys['KeyS'] || keys['ArrowDown']) throttle = -1;
  if (keys['KeyA'] || keys['ArrowLeft']) steerInput = 1;
  if (keys['KeyD'] || keys['ArrowRight']) steerInput = -1;
  if (keys['ShiftLeft'] || keys['ShiftRight']) brake = 1;
  if (keys['Space']) handBrake = true;

  // 油门/倒车
  if (throttle > 0 && speed < maxSpeed) {
    speed += accel * dt;
  } else if (throttle < 0 && speed > -reverseSpeed) {
    speed -= accel * 0.6 * dt;
  } else {
    // 自然减速
    if (Math.abs(speed) > 0.1) {
      speed -= Math.sign(speed) * friction * dt;
    } else {
      speed = 0;
    }
  }

  // 刹车
  if (brake > 0 && Math.abs(speed) > 0.1) {
    speed -= Math.sign(speed) * brakeForce * dt;
    if (Math.abs(speed) < 0.2) speed = 0;
  }

  // 手刹
  isDrifting = false;
  if (handBrake && Math.abs(speed) > 2) {
    speed -= Math.sign(speed) * brakeForce * 1.2 * dt;
    isDrifting = true;
  }

  // 转向
  const speedFactor = 1 - Math.abs(speed) / maxSpeed * 0.5;
  const targetSteer = steerInput * maxSteer * speedFactor;
  steerAngle = MathUtils.lerp(steerAngle, targetSteer, steerSpd * dt);
  if (steerInput === 0) steerAngle = MathUtils.lerp(steerAngle, 0, steerSpd * 2 * dt);

  // 移动车辆
  if (Math.abs(speed) > 0.05) {
    const turnRate = steerAngle * (speed / maxSpeed) * 2.5;
    car.rotation.y += turnRate * dt;
  }

  const forward = new Vector3(0, 0, 1).applyQuaternion(car.quaternion);
  car.position.addScaledVector(forward, speed * dt);

  // 车轮旋转
  car.userData.wheels.forEach((w, i) => {
    w.rotation.x += speed * dt * 3;
    if (i < 2) w.rotation.y = steerAngle * 30 * Math.PI / 180;
  });

  // 碰撞检测
  checkCollisions();

  // 停车检测
  if (Math.abs(speed) < 0.3) checkParking();

  // 限制范围
  car.position.x = MathUtils.clamp(car.position.x, -28, 28);
  car.position.z = MathUtils.clamp(car.position.z, -28, 28);

  // 更新计时器
  timer -= dt;
  if (timer <= 0) {
    timer = 0;
    gameState = 'failed';
    showMessage('⏰ 时间耗尽！', '#ff6b6b');
  }
}

// ---- 碰撞检测 ----
function checkCollisions() {
  const cx = car.position.x, cz = car.position.z;
  
  for (const ob of obstacles) {
    const dx = Math.abs(cx - ob.x);
    const dz = Math.abs(cz - ob.z);
    
    if (dx < ob.hw && dz < ob.hd) {
      // 碰撞!
      const overlapX = ob.hw - dx;
      const overlapZ = ob.hd - dz;
      
      if (overlapX < overlapZ) {
        car.position.x += Math.sign(cx - ob.x) * overlapX;
      } else {
        car.position.z += Math.sign(cz - ob.z) * overlapZ;
      }
      
      const impactSpeed = Math.abs(speed);
      if (impactSpeed > 1) {
        collisions++;
        showMessage(`💥 碰撞! (${collisions})`, '#ff6b6b');
        speed *= -0.3; // 反弹
      }
      break;
    }
  }
}

// ---- 停车检测 ----
function checkParking() {
  for (const sp of parkingSpots) {
    if (sp.completed) continue;
    
    const dx = car.position.x - sp.x;
    const dz = car.position.z - sp.z;
    const dist = Math.sqrt(dx * dx + dz * dz);
    
    // 角度检测
    let carAngle = car.rotation.y % (Math.PI * 2);
    let spotAngle = sp.rot % (Math.PI * 2);
    let angleDiff = Math.abs(carAngle - spotAngle);
    if (angleDiff > Math.PI) angleDiff = Math.PI * 2 - angleDiff;
    // 允许180度翻转 (倒车入库)
    let altDiff = Math.abs(angleDiff - Math.PI);
    let minAngleDiff = Math.min(angleDiff, altDiff);
    let angleDeg = minAngleDiff * 180 / Math.PI;
    
    if (dist < 1.5 && angleDeg < 20) {
      sp.completed = true;
      
      // 计算星级
      const posScore = 1 - dist / 1.5;
      const angScore = 1 - angleDeg / 20;
      const total = (posScore + angScore) / 2;
      
      if (total > 0.85 && collisions === 0) stars = 3;
      else if (total > 0.6 && collisions <= 1) stars = 2;
      else stars = 1;
      
      // 碰撞惩罚
      if (collisions > 3) stars = Math.max(1, stars - 1);
      
      gameState = 'complete';
      const starStr = '⭐'.repeat(stars) + '☆'.repeat(3 - stars);
      document.getElementById('stars').textContent = starStr;
      document.getElementById('stars').classList.add('show');
      showMessage(`停车成功!`, '#51cf66');
      
      // 解锁下一关
      if (currentLevel + 1 < LEVELS.length) {
        levelUnlocked[currentLevel + 1] = true;
      }
      levelStars[currentLevel] = Math.max(levelStars[currentLevel], stars);
      
      // 变绿
      sp.mesh.children.forEach(c => {
        if (c.material && c.material.emissive) {
          c.material.color.set(0x2ecc71);
          c.material.emissive.set(0x2ecc71);
        }
      });
    }
  }
}

// ---- 摄像机 ----
function updateCamera(dt) {
  if (!car) return;
  const target = car.position;
  
  if (camMode === 0) {
    // 第三人称
    const offset = new Vector3(0, 6, -10).applyQuaternion(car.quaternion);
    const desired = target.clone().add(offset);
    camera.position.lerp(desired, 5 * dt);
    const lookAt = target.clone().add(new Vector3(0, 1, 0));
    camera.lookAt(lookAt);
  } else if (camMode === 1) {
    // 俯视
    const desired = new Vector3(target.x, 22, target.z - 2);
    camera.position.lerp(desired, 4 * dt);
    camera.lookAt(target);
  } else {
    // 跟随
    const offset = new Vector3(0, 3, -7).applyQuaternion(car.quaternion);
    const desired = target.clone().add(offset);
    camera.position.lerp(desired, 6 * dt);
    camera.lookAt(target.clone().add(new Vector3(0, 1, 0)));
  }
}

// ---- UI更新 ----
function updateHUD() {
  const spd = Math.abs(speed * 3.6).toFixed(0);
  document.getElementById('hSp').innerHTML = `${spd} <small>km/h</small>`;
  document.getElementById('hTm').textContent = Math.ceil(timer);
  document.getElementById('hTm').className = timer < 15 ? 'v warn' : 'v';
  document.getElementById('hCo').textContent = collisions;
  
  const pct = Math.min(Math.abs(speed) / 12 * 100, 100);
  document.getElementById('sfill').style.width = pct + '%';
}

function showMessage(text, color = '#fff') {
  const el = document.getElementById('msg');
  el.textContent = text;
  el.style.color = color;
  el.classList.add('show');
  setTimeout(() => el.classList.remove('show'), 2000);
}

// ---- 菜单 ----
function buildLevelSelect() {
  const sel = document.getElementById('lsel');
  sel.innerHTML = '';
  LEVELS.forEach((lv, i) => {
    const btn = document.createElement('div');
    btn.className = 'lb' + (levelUnlocked[i] ? '' : ' lk');
    const s = levelStars[i] > 0 ? '⭐'.repeat(levelStars[i]) : '';
    btn.innerHTML = `${i + 1}<div class="s">${s}</div>`;
    btn.onclick = () => startLevel(i);
    sel.appendChild(btn);
  });
  sel.style.display = 'flex';
}

function startLevel(idx) {
  document.getElementById('menu').style.display = 'none';
  document.getElementById('hud').style.display = 'flex';
  document.getElementById('sbar').style.display = 'block';
  document.getElementById('hint').style.display = 'block';
  document.getElementById('stars').classList.remove('show');
  loadLevel(idx);
}

// ---- 快捷键处理 ----
function handleKeys() {
  if (keys['KeyC']) { keys['KeyC'] = false; camMode = (camMode + 1) % 3; }
  if (keys['KeyR']) { keys['KeyR'] = false; if (gameState !== 'menu') startLevel(currentLevel); }
  if (keys['KeyN']) {
    keys['KeyN'] = false;
    if (gameState === 'complete' && currentLevel + 1 < LEVELS.length) {
      document.getElementById('stars').classList.remove('show');
      startLevel(currentLevel + 1);
    }
  }
  if (keys['Escape']) {
    keys['Escape'] = false;
    if (gameState === 'playing') {
      gameState = 'paused';
      showMessage('⏸ 已暂停 (ESC继续)', '#ffd43b');
    } else if (gameState === 'paused') {
      gameState = 'playing';
      showMessage('继续!', '#51cf66');
    } else if (gameState === 'complete' || gameState === 'failed') {
      document.getElementById('menu').style.display = 'flex';
      document.getElementById('hud').style.display = 'none';
      document.getElementById('sbar').style.display = 'none';
      document.getElementById('hint').style.display = 'none';
      document.getElementById('stars').classList.remove('show');
      gameState = 'menu';
      buildLevelSelect();
    }
  }
}

// ---- 主循环 ----
function gameLoop() {
  requestAnimationFrame(gameLoop);
  const dt = Math.min(clock.getDelta(), 0.05);
  
  handleKeys();
  
  if (gameState === 'playing') {
    updateCar(dt);
    updateHUD();
  }
  
  updateCamera(dt);
  renderer.render(scene, camera);
}

// ---- 启动 ----
init();
createCar();
gameLoop();

document.getElementById('startBtn').onclick = () => buildLevelSelect();

console.log('%c🅿️ Parking Frenzy Remake 已启动!', 'color:#4361ee;font-size:16px;font-weight:bold');
console.log('操控: WASD驾驶 | Shift刹车 | Space手刹 | C切换视角 | R重试 | N下一关');
