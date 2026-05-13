# Tongji University Sakura Avenue Simulation  
# 同济大学樱花大道模拟

A Unity-based simulation project that recreates Tongji University's Sakura Avenue and visualizes pedestrian and bicycle movement flows in the scene. The project combines campus scene modeling, NavMesh-based movement, station-based origin-destination flow generation, IPF flow estimation, character animation, carbon value labels, and first-person roaming.

本项目基于 Unity 构建，用于模拟同济大学樱花大道的空间场景，并在场景中生成人流与自行车流。项目结合了校园场景建模、NavMesh 自动寻路、站点式 OD 流量生成、IPF 流量估算、角色动画、碳排/碳汇标签显示以及第一人称漫游功能。

---

## Preview / 效果预览

> Put demo videos or screenshots in a `Docs/` or `Media/` folder, then update the path below.  
> 建议将演示视频或截图放入 `Docs/` 或 `Media/` 文件夹，并修改下面的路径。

```html
<video src="./Docs/demo.mp4" controls width="720"></video>
```

Or use images:

```markdown
![Preview](./Docs/preview.png)
```

---

## GitHub Description / 仓库简介

**English:**  
Unity simulation of Tongji University's Sakura Avenue, featuring pedestrian and bicycle flow generation, IPF-based OD flow estimation, NavMesh movement, carbon labels, and first-person roaming.

**中文：**  
基于 Unity 的同济大学樱花大道模拟项目，包含人流与自行车流生成、IPF OD 流量估算、NavMesh 移动、碳排/碳汇标签以及第一人称漫游功能。

---

## Features / 功能特点

- **Sakura Avenue scene simulation / 樱花大道场景模拟**  
  Recreates the spatial environment of Tongji University's Sakura Avenue as an interactive Unity scene.  
  构建同济大学樱花大道的三维模拟场景，支持在 Unity 中实时浏览。

- **Pedestrian and bicycle flow / 人流与自行车流模拟**  
  Supports slow walking, fast walking/running, and bicycle movement types.  
  支持慢走、快走/跑步、骑自行车等不同移动类型。

- **Station-based flow generation / 基于出入口站点的流量生成**  
  Characters are generated from station areas and move toward target stations.  
  角色从不同出入口区域生成，并移动到目标出入口。

- **IPF flow estimation / IPF 流量估算**  
  Uses an Iterative Proportional Fitting method to estimate origin-destination flow matrices from inflow and outflow values.  
  使用迭代比例拟合法，根据进流量和出流量估算 OD 流量矩阵。

- **NavMeshAgent movement / NavMesh 自动寻路**  
  Moving objects navigate through the scene using Unity's NavMeshAgent system.  
  移动物体通过 Unity NavMeshAgent 在场景中自动寻路。

- **Character and bicycle animation / 角色与自行车动画**  
  Pedestrians play walking/running animations, while bicycle models trigger pedaling animations.  
  行人播放走路/跑步动画，自行车模型播放骑行动画。

- **Carbon value labels / 碳排与碳汇标签显示**  
  Moving and static objects can display visual labels representing carbon-related values.  
  移动物体和静态物体可显示碳排/碳汇数值对应的可视化标签。

- **First-person roaming / 第一人称漫游**  
  The scene supports first-person camera control for free exploration.  
  支持通过第一人称视角在场景中自由漫游。

---

## Unity Version / Unity 版本

- **Unity:** `2022.3.62f3c1`

Recommended to open the project with the same Unity version to avoid compatibility issues.  
建议使用相同版本的 Unity 打开项目，以避免兼容性问题。

---

## Main Scripts / 主要脚本

| Script | Description | 中文说明 |
|---|---|---|
| `CharacterManager.cs` | Manages flow generation, loads NPC prefabs, calculates OD matrices, and instantiates moving characters. | 管理人流/车流生成，加载 NPC 预制体，计算 OD 矩阵并实例化移动角色。 |
| `IpfFlowEstimation.cs` | Implements the IPF algorithm for estimating flow matrices from inflow and outflow arrays. | 实现 IPF 迭代比例拟合法，用于根据进出流量估算流量矩阵。 |
| `MoveItem.cs` | Base class for movable objects using `NavMeshAgent`. | 移动物体基类，基于 `NavMeshAgent` 实现目标移动。 |
| `CharacterItem.cs` | Controls pedestrian type and plays walk/run animations. | 控制行人类型，并播放走路/跑步动画。 |
| `BikeControl.cs` | Controls bicycle animation triggers. | 控制自行车骑行动画触发。 |
| `StationItem.cs` | Defines station areas and random spawn/target positions. | 定义出入口区域，并生成随机起点/终点位置。 |
| `StaticObjItem.cs` | Adds carbon labels to static objects. | 为静态物体添加碳排/碳汇标签。 |
| `LabelItem.cs` | Displays carbon-value labels and keeps them facing the camera. | 显示碳值标签，并使其朝向主相机。 |
| `FirstPersonCamera.cs` | Provides first-person camera movement and mouse look. | 实现第一人称相机移动与鼠标视角控制。 |
| `CarItem.cs` | Movable vehicle type derived from `MoveItem`. | 继承自 `MoveItem` 的车辆移动类型。 |
| `RoamItem.cs` | Placeholder/component for roaming objects. | 漫游对象组件。 |

---

## Controls / 操作方式

| Key / Input | Function | 中文说明 |
|---|---|---|
| `W` / `A` / `S` / `D` | Move forward, left, backward, right | 前后左右移动 |
| Mouse movement | Look around | 鼠标控制视角 |
| `E` | Move upward | 上升 |
| `Q` | Move downward | 下降 |

---

## Project Setup / 项目配置说明

The scene is expected to include the following objects and resources:

项目中需要包含以下对象和资源：

```text
Assets/
├── Scenes/
├── Scripts/
├── Resources/
│   └── Model/
│       ├── LabelCanvas
│       └── NPC/
│           ├── Roam/
│           ├── Run/
│           └── Bike/
├── Models/
├── Materials/
├── Textures/
└── Prefabs/
```

Important scene requirements:

重要场景要求：

- A `CharacterParent` object should exist in the scene to store generated characters.  
  场景中应存在 `CharacterParent` 对象，用于存放运行时生成的角色。

- Each station object should contain two child transforms named `range1` and `range2`.  
  每个出入口站点对象应包含名为 `range1` 和 `range2` 的子物体，用于定义生成区域范围。

- Moving prefabs should include a `NavMeshAgent` component.  
  移动物体预制体需要包含 `NavMeshAgent` 组件。

- The scene should have a baked or configured NavMesh.  
  场景应完成 NavMesh 烘焙或配置。

- `CharacterManager` should be configured with station lists, inflow arrays, outflow arrays, movement speeds, and carbon values in the Unity Inspector.  
  需要在 Unity Inspector 中为 `CharacterManager` 配置站点列表、进流量数组、出流量数组、移动速度和碳值参数。

---

## Flow Simulation Logic / 流量模拟逻辑

1. Define inflow and outflow values for each movement type.  
   为每种移动类型设置进流量和出流量。

2. Use IPF to estimate an origin-destination flow matrix.  
   使用 IPF 算法估算 OD 流量矩阵。

3. Convert matrix values into individual movement paths.  
   将矩阵中的流量值转换为具体的移动路径。

4. Randomly shuffle generated paths to avoid overly regular spawning.  
   对路径列表随机打乱，避免生成顺序过于规律。

5. Spawn pedestrians or bicycles over the configured generation time.  
   在设定的生成时间内逐步生成人流或自行车流。

6. Use NavMeshAgent to move each object toward its target station.  
   使用 NavMeshAgent 让对象移动到目标站点。

7. Destroy the object after it reaches the destination area.  
   对象抵达目标区域后自动销毁。

---

## How to Run / 运行方式

1. Clone or download the repository.  
   克隆或下载本仓库。

2. Open the project with Unity `2022.3.62f3c1`.  
   使用 Unity `2022.3.62f3c1` 打开项目。

3. Open the main scene from the `Assets/Scenes/` folder.  
   从 `Assets/Scenes/` 文件夹打开主场景。

4. Check that NavMesh, station objects, prefabs, and `CharacterManager` parameters are correctly configured.  
   检查 NavMesh、站点对象、预制体以及 `CharacterManager` 参数是否配置正确。

5. Press **Play** in the Unity Editor.  
   点击 Unity 编辑器中的 **Play** 按钮运行。

---

## Repository Size Notice / 仓库体积说明

Unity projects can become very large because of generated folders and imported media assets. Do **not** upload the following folders to GitHub:

Unity 项目通常体积较大，尤其是生成缓存和素材资源。以下文件夹不建议上传到 GitHub：

```text
Library/
Temp/
Obj/
Build/
Builds/
Logs/
UserSettings/
.vs/
```

For large models, videos, textures, or binary assets, consider using **Git LFS** or uploading them through GitHub Releases.  
对于较大的模型、视频、贴图或二进制资源，建议使用 **Git LFS**，或通过 GitHub Releases 单独发布。

---

## Suggested GitHub Upload Structure / 推荐上传结构

```text
Tongji-Sakura-Avenue-Simulation/
├── Assets/
│   ├── Scenes/
│   ├── Scripts/
│   ├── Resources/
│   ├── Models/
│   ├── Materials/
│   ├── Textures/
│   └── Prefabs/
├── Packages/
├── ProjectSettings/
├── Docs/
│   ├── preview.png
│   └── demo.mp4
├── README.md
└── .gitignore
```

---

## Notes / 说明

This repository is intended for campus environment simulation, pedestrian/bicycle flow visualization, and Unity-based interactive scene demonstration.  
本仓库适用于校园空间环境模拟、人流/自行车流可视化，以及基于 Unity 的交互式场景展示。


GitHub_Description.txt
English:
