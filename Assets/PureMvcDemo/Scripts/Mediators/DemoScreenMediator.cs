using System.Collections.Generic;
using PureMvcDemo.Models;
using PureMvcDemo.Views;
using Union.Framework.PureMVC.Interfaces;
using Union.Framework.PureMVC.Patterns;

namespace PureMvcDemo.Mediators
{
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

            Screen.StartClicked -= HandleStartClicked;
            Screen.RoleSelected -= HandleRoleSelected;
            Screen.StepClicked -= HandleStepClicked;
            Screen.ToggleFocusModeClicked -= HandleToggleFocusModeClicked;
            Screen.ResetClicked -= HandleResetClicked;
        }

        public override IList<string> ListNotificationInterests()
        {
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
