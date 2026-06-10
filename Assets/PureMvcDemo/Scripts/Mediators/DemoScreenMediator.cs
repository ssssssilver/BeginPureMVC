using System.Collections.Generic;
using PureMvcDemo.Models;
using PureMvcDemo.Views;
using Union.Framework.PureMVC.Interfaces;
using Union.Framework.PureMVC.Patterns;

namespace PureMvcDemo.Mediators
{
    // Mediator 是 View 和 PureMVC 框架之间的翻译层。
    // 它把按钮事件翻译成通知，也把通知里的状态翻译成界面刷新。
    public sealed class DemoScreenMediator : Mediator
    {
        public new const string NAME = "DemoScreenMediator";

        public DemoScreenMediator(DemoScreen screen) : base(NAME, screen)
        {
        }

        private DemoScreen Screen
        {
            get { return ViewComponent as DemoScreen; }
        }

        public override void OnRegister()
        {
            if (Screen == null) return;

            // 订阅 Unity View 暴露出来的事件。View 不需要知道 Facade、Command 或 Proxy。
            Screen.StartClicked += HandleStartClicked;
            Screen.RoleSelected += HandleRoleSelected;
            Screen.StepClicked += HandleStepClicked;
            Screen.ToggleFocusModeClicked += HandleToggleFocusModeClicked;
            Screen.ResetClicked += HandleResetClicked;
            Screen.AppendLog("DemoScreenMediator 已注册，界面事件已连接到 PureMVC。");
        }

        public override void OnRemove()
        {
            if (Screen == null) return;

            // Mediator 移除时解除订阅，避免重复回调或对象释放后的悬挂引用。
            Screen.StartClicked -= HandleStartClicked;
            Screen.RoleSelected -= HandleRoleSelected;
            Screen.StepClicked -= HandleStepClicked;
            Screen.ToggleFocusModeClicked -= HandleToggleFocusModeClicked;
            Screen.ResetClicked -= HandleResetClicked;
        }

        public override IList<string> ListNotificationInterests()
        {
            // 这里声明“我关心哪些通知”，View 层只会收到这些消息。
            return new List<string>
            {
                PureMvcDemoNotifications.LearningStateChanged,
                PureMvcDemoNotifications.LearningCompleted,
                PureMvcDemoNotifications.LogMessage
            };
        }

        public override void HandleNotification(INotification notification)
        {
            if (Screen == null) return;

            // 根据通知名决定如何刷新界面。这里不修改业务状态，只消费 Proxy 发来的结果。
            switch (notification.Name)
            {
                case PureMvcDemoNotifications.LearningStateChanged:
                    Screen.RenderSnapshot(notification.Body as LearningProgressSnapshot);
                    break;

                case PureMvcDemoNotifications.LearningCompleted:
                    Screen.AppendLog("Mediator 收到学习完成通知。");
                    break;

                case PureMvcDemoNotifications.LogMessage:
                    Screen.AppendLog(notification.Body as string);
                    break;
            }
        }

        private void HandleStartClicked()
        {
            // UI 事件进入 PureMVC 的入口：Mediator 只发送通知，具体业务由 Command/Proxy 处理。
            PureMvcDemoFacade.Get().Send(PureMvcDemoNotifications.StartLearning);
        }

        private void HandleRoleSelected(string role)
        {
            PureMvcDemoFacade.Get().Send(PureMvcDemoNotifications.SelectRole, role);
        }

        private void HandleStepClicked(string stepId)
        {
            PureMvcDemoFacade.Get().Send(PureMvcDemoNotifications.RecordStep, stepId);
        }

        private void HandleToggleFocusModeClicked()
        {
            PureMvcDemoFacade.Get().Send(PureMvcDemoNotifications.ToggleFocusMode);
        }

        private void HandleResetClicked()
        {
            PureMvcDemoFacade.Get().Send(PureMvcDemoNotifications.ResetLearning);
        }
    }
}
