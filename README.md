# BeginPureMVC

一个面向初学者的 Unity PureMVC 学习工程。工程内置一个可运行的“学习流程”小示例，用尽量少的业务噪声展示 PureMVC 的核心链路：

```text
界面 -> Mediator -> Facade.Send -> Command -> Proxy -> Notification -> Mediator -> 界面
```

## 环境要求

- Unity `2021.3.21f1c1`
- Windows/macOS 均可打开，示例只依赖 Unity 内置 IMGUI 和项目内的 PureMVC C# 运行库

## 快速运行

1. 使用 Unity Hub 打开本仓库根目录。
2. 打开场景 `Assets/Scenes/SampleScene.unity`。
3. 点击 Play。
4. 左上角会出现 `PureMVC 学习流程示例` 面板。
5. 依次点击 `学习者`、`开始学习`、学习清单步骤、`切换专注模式`、`重置`。
6. 在 Game 面板查看 `通知日志`，或在 Unity Console 里过滤 `[PureMVC 示例]`。

## 学习入口

完整学习说明在：

```text
Assets/PureMvcDemo/README_PureMVC_Learning.md
```

建议阅读顺序：

1. `Assets/PureMvcDemo/Scripts/Mediators/DemoScreenMediator.cs`
2. `Assets/PureMvcDemo/Scripts/Commands/DemoCommands.cs`
3. `Assets/PureMvcDemo/Scripts/Models/LearningProgressProxy.cs`
4. `Assets/PureMvcDemo/Scripts/Views/DemoScreen.cs`
5. `Assets/PureMvcDemo/Scripts/PureMvcDemoFacade.cs`

## 目录说明

```text
Assets/
  PureMvcDemo/              示例业务代码和学习说明
  Scenes/                   Unity 示例场景
  ThirdParty/PureMVC/       PureMVC C# 运行库
Packages/                   Unity 包清单
ProjectSettings/            Unity 项目设置
```

## PureMVC 角色速记

- `Facade`：统一入口，负责注册和发送通知。
- `Notification`：系统内部消息。
- `Command`：处理一次业务动作。
- `Proxy`：保存和修改业务状态。
- `Mediator`：连接 Unity View 和 PureMVC。
- `View`：Unity 显示层，只暴露事件和渲染状态。

## 练习建议

在跑通示例后，可以尝试新增一个 `暂停学习` 功能：

1. 在 `PureMvcDemoNotifications.cs` 增加通知名。
2. 在 `DemoCommands.cs` 增加 Command。
3. 在 `BootDemoCommand` 中注册 Command。
4. 在 `LearningProgressProxy` 中增加状态修改方法。
5. 在 `DemoScreen` 中增加按钮事件。
6. 在 `DemoScreenMediator` 中把按钮事件转成 `Facade.Send(...)`。

完成这个练习后，你就掌握了在 Unity 中新增一条 PureMVC 功能链路的基本方法。
