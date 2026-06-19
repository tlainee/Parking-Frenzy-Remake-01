# 🅿️ Parking Frenzy Remake — 疯狂停车场重制版

> 致敬经典手游 Parking Frenzy 2.0 (Games2Win) 的开源重制原型项目
> Three.js 3D Web可玩原型 + Unity C# 完整框架代码

---

## 🎮 游戏截图

### 主菜单
![主菜单](screenshots/01_menu.png)

### 关卡选择 (10关逐步解锁)
![关卡选择](screenshots/02_levels.png)

### 3D游戏场景
![游戏场景](screenshots/03_gameplay.png)

### 驾驶操控 (WASD + Shift刹车)
![驾驶](screenshots/04_driving.png)

### 转向行驶
![转向](screenshots/05_steering.png)

### 停车成功！
![停车](screenshots/06_parked.png)

### 星级评价
![结算](screenshots/07_result.png)

---

## 🚀 快速开始

### 方式一：直接打开
双击 `WebBuild/index.html`（需联网加载 Three.js CDN）

### 方式二：本地服务器（推荐）
```bash
cd WebBuild
python -m http.server 8080
# 浏览器访问 http://localhost:8080
```

---

## 🎯 已实现功能

| 功能 | 说明 | 状态 |
|------|------|------|
| 3D停车场场景 | Three.js WebGL渲染，阴影+光照 | ✅ |
| Arcade驾驶物理 | 加速/刹车/转向/惯性/漂移 | ✅ |
| 碰撞检测 | AABB碰撞+反弹+计数 | ✅ |
| 停车位检测 | 位置精度+角度精度→3星评分 | ✅ |
| 10关原型关卡 | 新手→侧方→倒车→窄道→终极 | ✅ |
| 计时器系统 | 倒计时+超时失败 | ✅ |
| 关卡解锁 | 通关自动解锁下一关 | ✅ |
| 多视角摄像机 | 第三人称/俯视/跟随 (C键切换) | ✅ |
| 双人分屏 | F1~F4切换(单人/双人/左右/上下) | ✅ |
| 关卡重试 | R键即时重试 | ✅ |

---

## 🕹️ 操控方式

| 按键 | 功能 |
|------|------|
| **W** / ↑ | 前进加速 |
| **S** / ↓ | 倒车 |
| **A** / ← | 左转 |
| **D** / → | 右转 |
| **Shift** | 刹车 |
| **Space** | 手刹漂移 |
| **C** | 切换摄像机视角 |
| **R** | 重试当前关卡 |
| **N** | 下一关（通关后） |
| **ESC** | 暂停/返回菜单 |
| **F1** | 仅P1视角 |
| **F2** | 仅P2视角 |
| **F3** | 左右分屏 |
| **F4** | 上下分屏 |

---

## 📂 项目结构

```
Parking-Frenzy-Remake-01/
├── WebBuild/                  # 🌐 Web可玩原型 (Three.js)
│   ├── index.html             #    主页面+UI
│   └── game.js                #    完整游戏逻辑 (~600行)
├── Assets/Scripts/            # 🎮 Unity C# 完整框架
│   ├── Core/                  #    GameManager / Camera / SplitScreen / SceneGen
│   ├── Input/                 #    多平台输入接口 (键盘/手柄/触屏)
│   ├── Vehicle/               #    Arcade车辆物理控制器
│   ├── Gameplay/              #    停车检测 / 关卡管理 / 天气 / 关卡数据
│   ├── AI/                    #    AI交通车辆 (路径点+避障)
│   ├── UI/                    #    HUD信息显示
│   ├── Save/                  #    JSON本地存档系统
│   └── Editor/                #    Unity关卡编辑器工具
├── Tools/                     # 🔧 APK资产提取脚本 (UnityPy)
├── screenshots/               # 📸 游戏截图+概念图
├── COMPARISON.md              # 📊 原版对比分析
└── README.md                  # 📖 本文档
```

---

## 🗺️ 功能路线图

### Phase 1: 核心原型 ← 当前阶段
- [x] Three.js 3D Web可玩原型
- [x] PC键盘操控 (WASD + Shift + Space)
- [x] 10关原型关卡 + 3星评分
- [x] 多视角摄像机系统
- [x] 双人分屏模式
- [x] Unity C#框架代码

### Phase 2: 体验增强
- [ ] 音效系统 (引擎声/刹车声/碰撞声/BGM)
- [ ] 屏幕震动反馈 (碰撞时)
- [ ] 结算UI弹窗 (星级动画+重试/下一关按钮)
- [ ] 迷你地图 (右上角俯视)
- [ ] 车辆尾灯光效 (刹车灯/倒车灯)

### Phase 3: 美术升级
- [ ] 替换真实车辆模型 (Asset Store)
- [ ] 城市环境搭建 (建筑/道路/路灯/树木)
- [ ] 道路纹理 (沥青+标线+人行道)
- [ ] 天气粒子效果 (雨/雪/雾)
- [ ] 日夜光照变化

### Phase 4: 多平台扩展
- [ ] 手柄完整支持 (摇杆+Trigger阻力震动)
- [ ] 移动端触屏适配 (虚拟摇杆+浮动刹车按钮)
- [ ] 车辆选择/自定义 (车库+换色+改装)
- [ ] 关卡编辑器 (可视化拖拽摆放)
- [ ] 50+关卡内容扩展

### Phase 5: 社交与运营
- [ ] 排行榜系统 (本地+在线)
- [ ] 每日挑战 (随机关卡+转盘奖励)
- [ ] 成就系统
- [ ] 多语言支持 (中/英/日)

---

## 🔮 未来拓展概念图

### 精细3D画面目标
![未来画面概念](screenshots/future_concept.png)

*目标：从方块原型升级为精细Low-Poly卡通风格，包含真实车辆模型、城市建筑和天气效果*

### 移动端触屏适配目标
![移动端概念](screenshots/future_mobile.png)

*目标：虚拟摇杆+浮动刹车按钮，支持雨/雪天气关卡，手机/平板全适配*

---

## 📊 与原版对比

| 维度 | 原版 Parking Frenzy | 重制版 (当前) | 计划 |
|------|---------------------|---------------|------|
| 画面 | 2.5D卡通+贴图 | 几何体原型 | Phase 3替换 |
| 车辆 | 16款 | 1款方块 | Phase 3添加 |
| 关卡 | 200+ | 10关 | Phase 4扩展 |
| 城市 | 纽约+伦敦 | 灰色网格 | Phase 3搭建 |
| 天气 | 雾/雨/冬/秋 | 无视觉 | Phase 3粒子 |
| 音效 | 完整 | 无 | Phase 2添加 |
| 操控 | 倾斜+方向盘 | WASD+双人+手柄框架 | Phase 4完善 |

详细对比见 [COMPARISON.md](COMPARISON.md)

---

## 🛠️ 技术栈

| 组件 | 技术 |
|------|------|
| Web渲染 | Three.js (WebGL) |
| Unity框架 | C# / Unity 2022.3 LTS |
| 输入系统 | IInputProvider统一接口 |
| 物理引擎 | Arcade自定义 (速度+转向模型) |
| 资产提取 | Python + UnityPy |
| 存档 | JSON本地存储 |

---

## 📜 License

本项目仅供学习交流，原版游戏版权归 Games2Win 所有。
项目代码采用 MIT License。
