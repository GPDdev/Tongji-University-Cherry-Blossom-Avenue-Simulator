# Tongji University Sakura Avenue Simulation  
# 同济大学樱花大道模拟

A Unity-based simulation project that recreates Tongji University's Sakura Avenue and visualizes pedestrian and bicycle movement flows in the scene. The project combines campus scene modeling, NavMesh-based movement, station-based origin-destination flow generation, IPF flow estimation, character animation, carbon value labels, and first-person roaming.

本项目基于 Unity 构建，用于模拟同济大学樱花大道的空间场景，并在场景中生成人流与自行车流。项目结合了校园场景建模、NavMesh 自动寻路、站点式 OD 流量生成、IPF 流量估算、角色动画、碳排/碳汇标签显示以及第一人称漫游功能。

---

## What is included / 仓库内容

This repository contains 11 Unity C# scripts and their `.meta` files. You can study the flow estimator or import the scripts into a scene you create. The original campus scene, prefabs, textures and Unity project settings are not included.

仓库包含 11 个 C# 脚本及对应的 `.meta` 文件。原校园场景、预制体、贴图和 Unity 工程设置未随脚本发布。若只关注流量估算，可以从 [IpfFlowEstimation.cs](IpfFlowEstimation.cs) 中的 `G_CalculateIPF` 读起，再看 [CharacterManager.cs](CharacterManager.cs) 如何分别处理步行、跑步和自行车流量。

## Features / 功能特点

- **Sakura Avenue scene simulation / 樱花大道场景模拟**  
  The scripts drive pedestrian and bicycle movement in a separately prepared Unity scene.  
  在另行搭建的樱花大道场景中，脚本驱动人流和自行车流。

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

1. Create or open a Unity project and copy the `.cs` files with their matching `.meta` files into `Assets/Scripts/`.  
   新建或打开 Unity 工程，将根目录的 `.cs` 文件及配套的 `.meta` 文件一起复制到 `Assets/Scripts/`。
2. Prepare the scene, bake its NavMesh and add the prefabs under `Resources/Model/` as listed above.  
   自行准备场景，烘焙 NavMesh，并按上面的目录结构放置标签和角色预制体。
3. Create `CharacterParent`, assign stations and configure the flow arrays in `CharacterManager`. Each station needs `range1` and `range2` child objects.  
   创建 `CharacterParent`，在 `CharacterManager` 中指定各站点及其进出流量。给每个站点添加 `range1`、`range2` 两个子物体。
4. Press **Play** and check the flow matrices in the Console before adjusting the scene.  
   点击 **Play**，在控制台核对流量矩阵，再调整场景中的角色生成参数。

## License / 许可证

The scripts are licensed under the [Apache License 2.0](LICENSE).  
本仓库中的脚本采用 [Apache License 2.0](LICENSE)。
