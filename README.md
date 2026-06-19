# Parking Frenzy Remake — 疯狂停车场重制版

致敬经典手游 Parking Frenzy 2.0 (Games2Win) 的开源重制原型。

## 快速开始

### 方式一：直接打开
双击 `WebBuild/index.html`（需联网加载 Three.js CDN）

### 方式二：本地服务器
```bash
cd WebBuild
python -m http.server 8080
# 浏览器访问 http://localhost:8080
```

## 操控方式

| 按键 | 功能 |
|------|------|
| W / ↑ | 前进加速 |
| S / ↓ | 倒车 |
| A / ← | 左转 |
| D / → | 右转 |
| Shift | 刹车 |
| Space | 手刹漂移 |
| C | 切换摄像机视角 |
| R | 重试当前关卡 |
| N | 下一关（通关后） |
| ESC | 暂停/返回菜单 |
| F1 | 仅显示P1视角 |
| F2 | 仅显示P2视角 |
| F3 | 左右分屏 |
| F4 | 上下分屏 |

## 项目结构

```
ParkingFrenzyRemake/
├── WebBuild/              # Web可玩原型 (Three.js)
│   ├── index.html
│   └── game.js
├── Assets/Scripts/        # Unity C# 完整版本代码
│   ├── Core/              # 游戏管理/摄像机/场景生成
│   ├── Input/             # 多平台输入系统
│   ├── Vehicle/           # 车辆物理控制
│   ├── Gameplay/          # 关卡/停车/天气系统
│   ├── AI/                # AI交通车辆
│   ├── UI/                # HUD界面
│   ├── Save/              # 存档系统
│   └── Editor/            # 关卡编辑器工具
├── Tools/                 # 资产提取脚本
├── COMPARISON.md          # 原版对比分析
└── .gitignore
```

## 技术栈

- **Web原型**: Three.js + 原生 JavaScript
- **Unity版本**: C# / Unity 2022.3 LTS
- **资产提取**: Python + UnityPy

## 当前进度

- [x] 核心驾驶物理 (Arcade风格)
- [x] 10关原型关卡
- [x] 3星评分系统
- [x] 碰撞检测
- [x] 多视角摄像机
- [x] 双人分屏模式
- [x] 关卡解锁系统
- [ ] 音效系统
- [ ] 车辆模型替换
- [ ] 环境美术
- [ ] 天气粒子效果
- [ ] 迷你地图
- [ ] 车辆选择/自定义

## License

本项目仅供学习交流，原版游戏版权归 Games2Win 所有。
