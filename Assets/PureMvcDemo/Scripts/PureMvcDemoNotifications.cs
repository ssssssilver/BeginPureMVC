namespace PureMvcDemo
{
    // 所有通知名集中管理，避免字符串散落在各个脚本里。
    public static class PureMvcDemoNotifications
    {
        // 动作类通知：通常由 Mediator 发送，并由 Command 接收处理。
        public const string Boot = "PureMvcDemo.Boot";
        public const string StartLearning = "PureMvcDemo.StartLearning";
        public const string SelectRole = "PureMvcDemo.SelectRole";
        public const string RecordStep = "PureMvcDemo.RecordStep";
        public const string ToggleFocusMode = "PureMvcDemo.ToggleFocusMode";
        public const string ResetLearning = "PureMvcDemo.ResetLearning";

        // 状态类通知：通常由 Proxy 发送，并由 Mediator 接收后刷新 View。
        public const string LearningStateChanged = "PureMvcDemo.LearningStateChanged";
        public const string LearningCompleted = "PureMvcDemo.LearningCompleted";
        public const string LogMessage = "PureMvcDemo.LogMessage";
    }
}
