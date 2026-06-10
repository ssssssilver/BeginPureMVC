# PureMVC 学习工程说明

这个 Unity 项目被整理成一个独立的 PureMVC 学习工程。你可以把它当作一个最小可运行样例：它不依赖外部业务项目，也不暴露任何特定项目名称。

学习目标：

- 理解 PureMVC 的核心角色：Facade、Command、Proxy、Mediator、Notification、View。
- 理解 Unity MonoBehaviour 如何接入 PureMVC。
- 理解一次 UI 操作如何变成通知、业务处理、状态更新和界面刷新。
- 学会按固定套路新增一条 PureMVC 功能链路。

## 目录结构

- 场景：`Assets/Scenes/SampleScene.unity`
- 启动对象：场景层级中的 `PureMVC 示例启动器`
- PureMVC 运行库：`Assets/ThirdParty/PureMVC`
- 示例入口：`Assets/PureMvcDemo/Scripts/PureMvcDemoBootstrap.cs`
- Facade：`Assets/PureMvcDemo/Scripts/PureMvcDemoFacade.cs`
- 通知名：`Assets/PureMvcDemo/Scripts/PureMvcDemoNotifications.cs`
- Commands：`Assets/PureMvcDemo/Scripts/Commands/DemoCommands.cs`
- Proxy：`Assets/PureMvcDemo/Scripts/Models/LearningProgressProxy.cs`
- Mediator：`Assets/PureMvcDemo/Scripts/Mediators/DemoScreenMediator.cs`
- View：`Assets/PureMvcDemo/Scripts/Views/DemoScreen.cs`

## 1. 先跑起来

1. 打开 Unity 项目 `C:\Project\PureMvc`。
2. 打开 `Assets/Scenes/SampleScene.unity`。
3. 点击 Play。
4. 画面左上角会出现 `PureMVC 学习流程示例`。
5. 依次点击：
   - `学习者`
   - `开始学习`
   - 学习清单里的每个步骤
   - `切换专注模式`
   - `重置`

观察两个地方：

- Game 面板里的 `通知日志`
- Unity Console 里带有 `[PureMVC 示例]` 前缀的日志

每次按钮点击都会变成一条通知，然后通过 Command、Proxy、Mediator 回到 UI。

如果面板没有出现，先确认场景层级中是否存在 `PureMVC 示例启动器`，并且它挂着 `PureMvcDemoBootstrap` 组件。

## 2. 主线流程

这个示例的主线是：

```text
Unity 界面
  -> Mediator 监听界面事件
  -> Facade.Send(notification)
  -> Command 执行业务动作
  -> Proxy 保存或修改业务状态
  -> Proxy 发出状态变化通知
  -> Mediator 收到通知
  -> Mediator 刷新界面
```

一句话记忆：

> View 只负责显示和按钮事件，Mediator 做翻译，Command 做动作，Proxy 管状态，Facade 做统一入口。

## 3. Facade：统一入口

示例使用 `PureMvcDemoFacade.Get()` 获取全局 Facade。

重点看：

```csharp
PureMvcDemoFacade.Get().Boot(screen);
PureMvcDemoFacade.Get().Send(PureMvcDemoNotifications.StartLearning);
```

Facade 在这个工程里负责：

- 注册 Command。
- 注册 Proxy。
- 注册 Mediator。
- 发送通知。
- 提供统一的 `RetrieveProxy<T>()` 和 `RetrieveMediator<T>()`。

学习文件：

- `Assets/PureMvcDemo/Scripts/PureMvcDemoFacade.cs`
- `Assets/PureMvcDemo/Scripts/Commands/DemoCommands.cs`

## 4. Notification：系统里的消息名

通知名集中放在：

```text
Assets/PureMvcDemo/Scripts/PureMvcDemoNotifications.cs
```

示例：

```csharp
public const string StartLearning = "PureMvcDemo.StartLearning";
public const string LearningStateChanged = "PureMvcDemo.LearningStateChanged";
```

建议习惯：

- 所有通知名集中管理。
- 动作类通知通常触发 Command。
- 状态变化类通知通常由 Mediator 监听。
- `notification.Body` 用来携带角色名、步骤 id、状态快照等数据。

## 5. Command：一次业务动作

Command 适合处理“一次性动作”，例如开始学习、选择角色、记录步骤。

示例：

```csharp
public sealed class StartLearningCommand : SimpleCommand
{
    public override void Execute(INotification notification)
    {
        LearningProgressProxy proxy = PureMvcDemoFacade.Get().RetrieveProxy<LearningProgressProxy>();
        proxy.StartLearning();
    }
}
```

Command 的特点：

- 每次执行时由 Controller 创建实例。
- 不保存长期状态。
- 需要状态时去拿 Proxy。
- 执行完业务后通常由 Proxy 发状态变化通知。

学习文件：

- `Assets/PureMvcDemo/Scripts/Commands/DemoCommands.cs`

## 6. Proxy：业务状态中心

示例里的 `LearningProgressProxy` 保存学习状态：

- 当前角色
- 是否开始学习
- 是否开启专注模式
- 学习清单完成情况
- 当前状态文案

重点看：

```csharp
Facade.Notify(new Notification(PureMvcDemoNotifications.LearningStateChanged, CreateSnapshot()));
```

这表示 Proxy 不直接操作 UI，而是广播新的状态快照。

Proxy 的特点：

- 生命周期较长。
- 管数据和业务状态。
- 可以封装配置、存档、网络、学习数据等。
- 状态变化后通知 Mediator。

学习文件：

- `Assets/PureMvcDemo/Scripts/Models/LearningProgressProxy.cs`
- `Assets/PureMvcDemo/Scripts/Models/LearningProgressSnapshot.cs`

## 7. Mediator：界面和框架之间的翻译层

示例里的 `DemoScreenMediator` 做两件事：

- 把界面按钮事件转换成 PureMVC 通知。
- 把 PureMVC 状态变化通知转换成界面刷新。

示例：

```csharp
Screen.StartClicked += HandleStartClicked;
PureMvcDemoFacade.Get().Send(PureMvcDemoNotifications.StartLearning);
```

Mediator 的特点：

- 它知道 View。
- 它知道通知名。
- 它可以读取通知体。
- 它不保存核心业务状态。

学习文件：

- `Assets/PureMvcDemo/Scripts/Mediators/DemoScreenMediator.cs`

## 8. View：Unity 显示层

示例 View 是 `DemoScreen`，用 Unity `OnGUI` 画出学习面板。

它只做这些事：

- 暴露按钮事件。
- 显示状态快照。
- 显示通知日志。
- 同步输出 Unity Console 日志。

View 不直接拿 Proxy，也不直接执行 Command。这样 UI 可以保持简单，业务逻辑也更容易测试和替换。

学习文件：

- `Assets/PureMvcDemo/Scripts/Views/DemoScreen.cs`

## 9. 建议学习顺序

1. 跑 demo，只观察按钮、状态和日志。
2. 打开 `DemoScreenMediator.cs`，看 UI 事件怎么变成通知。
3. 打开 `DemoCommands.cs`，看通知怎么触发业务动作。
4. 打开 `LearningProgressProxy.cs`，看状态怎么保存和广播。
5. 打开 `DemoScreen.cs`，看 UI 为什么不直接拿 Proxy。
6. 打开 `PureMvcDemoFacade.cs`，看启动时如何注册 Command、Proxy、Mediator。
7. 自己新增一个通知和 Command。

## 10. 小练习：增加“暂停学习”

目标：给示例增加一个 `暂停学习` 按钮。

建议步骤：

1. 在 `PureMvcDemoNotifications.cs` 增加 `PauseLearning`。
2. 在 `DemoCommands.cs` 增加 `PauseLearningCommand`。
3. 在 `BootDemoCommand` 里注册它。
4. 在 `LearningProgressProxy` 增加 `PauseLearning()`。
5. 在 `DemoScreen` 增加按钮事件。
6. 在 `DemoScreenMediator` 里把按钮事件转成 `Facade.Send(PauseLearning)`。
7. Play，观察 Game 面板日志和 Console 日志是否符合预期。

完成这个练习后，你就掌握了在这个学习工程里新增一条 PureMVC 功能链路的基本手法。
