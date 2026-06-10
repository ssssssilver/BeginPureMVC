using PureMvcDemo.Mediators;
using PureMvcDemo.Models;
using PureMvcDemo.Views;
using Union.Framework.PureMVC.Interfaces;
using Union.Framework.PureMVC.Patterns;

namespace PureMvcDemo.Commands
{
    // 启动命令负责搭建 PureMVC 示例的运行环境：注册 Command、Proxy、Mediator。
    public sealed class BootDemoCommand : SimpleCommand
    {
        public override void Execute(INotification notification)
        {
            PureMvcDemoFacade facade = PureMvcDemoFacade.Get();

            // 动作类通知先注册到对应 Command，后续 Send(...) 才能触发业务动作。
            RegisterCommandIfNeeded(facade, PureMvcDemoNotifications.StartLearning, typeof(StartLearningCommand));
            RegisterCommandIfNeeded(facade, PureMvcDemoNotifications.SelectRole, typeof(SelectRoleCommand));
            RegisterCommandIfNeeded(facade, PureMvcDemoNotifications.RecordStep, typeof(RecordLearningStepCommand));
            RegisterCommandIfNeeded(facade, PureMvcDemoNotifications.ToggleFocusMode, typeof(ToggleFocusModeCommand));
            RegisterCommandIfNeeded(facade, PureMvcDemoNotifications.ResetLearning, typeof(ResetLearningCommand));

            if (!facade.HasProxy(LearningProgressProxy.NAME))
            {
                // Proxy 保存学习进度，是这个示例的状态中心。
                facade.RegisterProxy(new LearningProgressProxy());
            }

            // Bootstrap 把 Unity 侧的 DemoScreen 放进通知体，Command 在这里取出来注册 Mediator。
            DemoBootstrapContext context = notification.Body as DemoBootstrapContext;
            DemoScreen screen = context != null ? context.Screen : null;
            if (screen != null)
            {
                if (facade.HasMediator(DemoScreenMediator.NAME))
                {
                    // Play 模式反复启动时，先移除旧 Mediator，避免重复订阅 UI 事件。
                    facade.RemoveMediator(DemoScreenMediator.NAME);
                }

                facade.RegisterMediator(new DemoScreenMediator(screen));
            }

            LearningProgressProxy proxy = facade.RetrieveProxy<LearningProgressProxy>();
            if (proxy != null)
            {
                proxy.PublishCurrentState("PureMVC 示例已启动。请先选择角色，然后开始学习。");
            }
        }

        private static void RegisterCommandIfNeeded(PureMvcDemoFacade facade, string notificationName, System.Type commandType)
        {
            // PureMVC 的 Command 注册以通知名为 key，同一个通知只需要注册一次。
            if (!facade.HasCommand(notificationName))
            {
                facade.RegisterCommand(notificationName, commandType);
            }
        }
    }

    public sealed class StartLearningCommand : SimpleCommand
    {
        public override void Execute(INotification notification)
        {
            // Command 不长期保存状态，需要状态时从 Facade 取出 Proxy。
            LearningProgressProxy proxy = PureMvcDemoFacade.Get().RetrieveProxy<LearningProgressProxy>();
            if (proxy != null)
            {
                proxy.StartLearning();
            }
        }
    }

    public sealed class SelectRoleCommand : SimpleCommand
    {
        public override void Execute(INotification notification)
        {
            LearningProgressProxy proxy = PureMvcDemoFacade.Get().RetrieveProxy<LearningProgressProxy>();
            if (proxy != null)
            {
                proxy.SelectRole(notification.Body as string);
            }
        }
    }

    public sealed class RecordLearningStepCommand : SimpleCommand
    {
        public override void Execute(INotification notification)
        {
            LearningProgressProxy proxy = PureMvcDemoFacade.Get().RetrieveProxy<LearningProgressProxy>();
            if (proxy != null)
            {
                proxy.RecordStep(notification.Body as string);
            }
        }
    }

    public sealed class ToggleFocusModeCommand : SimpleCommand
    {
        public override void Execute(INotification notification)
        {
            LearningProgressProxy proxy = PureMvcDemoFacade.Get().RetrieveProxy<LearningProgressProxy>();
            if (proxy != null)
            {
                proxy.ToggleFocusMode();
            }
        }
    }

    public sealed class ResetLearningCommand : SimpleCommand
    {
        public override void Execute(INotification notification)
        {
            LearningProgressProxy proxy = PureMvcDemoFacade.Get().RetrieveProxy<LearningProgressProxy>();
            if (proxy != null)
            {
                proxy.ResetLearning();
            }
        }
    }
}
