using PureMvcDemo.Mediators;
using PureMvcDemo.Models;
using PureMvcDemo.Views;
using Union.Framework.PureMVC.Interfaces;
using Union.Framework.PureMVC.Patterns;

namespace PureMvcDemo.Commands
{
    public sealed class BootDemoCommand : SimpleCommand
    {
        public override void Execute(INotification notification)
        {
            PureMvcDemoFacade facade = PureMvcDemoFacade.Get();

            RegisterCommandIfNeeded(facade, PureMvcDemoNotifications.StartLearning, typeof(StartLearningCommand));
            RegisterCommandIfNeeded(facade, PureMvcDemoNotifications.SelectRole, typeof(SelectRoleCommand));
            RegisterCommandIfNeeded(facade, PureMvcDemoNotifications.RecordStep, typeof(RecordLearningStepCommand));
            RegisterCommandIfNeeded(facade, PureMvcDemoNotifications.ToggleFocusMode, typeof(ToggleFocusModeCommand));
            RegisterCommandIfNeeded(facade, PureMvcDemoNotifications.ResetLearning, typeof(ResetLearningCommand));

            if (!facade.HasProxy(LearningProgressProxy.NAME))
            {
                facade.RegisterProxy(new LearningProgressProxy());
            }

            DemoBootstrapContext context = notification.Body as DemoBootstrapContext;
            DemoScreen screen = context != null ? context.Screen : null;
            if (screen != null)
            {
                if (facade.HasMediator(DemoScreenMediator.NAME))
                {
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
