using System.Collections.Generic;
using Union.Framework.PureMVC.Patterns;

namespace PureMvcDemo.Models
{
    // Proxy 是 PureMVC 里的“数据和业务状态层”。
    // 它不直接操作 Unity 界面，只在状态变化后发送 Notification。
    public sealed class LearningProgressProxy : Proxy
    {
        public new const string NAME = "LearningProgressProxy";

        private readonly List<LearningStep> _steps = new List<LearningStep>();
        private string _role;
        private string _status;
        private string _lastMessage;
        private bool _learningStarted;
        private bool _focusMode;
        private bool _completionNotified;

        public LearningProgressProxy() : base(NAME)
        {
        }

        public override void OnRegister()
        {
            // Proxy 被 Facade 注册时初始化默认学习状态。
            ResetState();
        }

        public void StartLearning()
        {
            if (_learningStarted)
            {
                PublishLog("学习流程已经开始，无需重复启动。");
                return;
            }

            _learningStarted = true;
            _status = "学习中";
            PublishCurrentState("学习流程已开始，请从上到下完成学习清单。");
        }

        public void SelectRole(string role)
        {
            _role = string.IsNullOrEmpty(role) ? "未分配" : role;
            PublishCurrentState("已选择角色：" + _role);
        }

        public void ToggleFocusMode()
        {
            _focusMode = !_focusMode;
            PublishCurrentState(_focusMode ? "专注模式已开启。" : "专注模式已关闭。");
        }

        public void RecordStep(string stepId)
        {
            // 所有业务规则都集中在 Proxy 中，View 和 Mediator 不判断这些细节。
            if (!_learningStarted)
            {
                PublishLog("请先开始学习，再记录清单步骤。");
                return;
            }

            LearningStep step = FindStep(stepId);
            if (step == null)
            {
                PublishLog("未知的学习步骤：" + stepId);
                return;
            }

            if (step.Completed)
            {
                PublishLog("该步骤已经完成：" + step.Label);
                return;
            }

            step.Completed = true;
            _status = AllStepsCompleted() ? "学习已完成" : "学习中";
            PublishCurrentState("完成步骤：" + step.Label);

            if (AllStepsCompleted() && !_completionNotified)
            {
                _completionNotified = true;
                // 完成通知是一个独立事件，Mediator 可以用它追加日志、播放效果或跳转界面。
                Facade.Notify(new Notification(PureMvcDemoNotifications.LearningCompleted, CreateSnapshot()));
            }
        }

        public void ResetLearning()
        {
            ResetState();
            PublishCurrentState("学习流程已重置。");
        }

        public void PublishCurrentState(string message)
        {
            _lastMessage = message;
            // 状态变化时发布快照。外部只看到快照，不直接拿到 Proxy 内部字段。
            Facade.Notify(new Notification(PureMvcDemoNotifications.LearningStateChanged, CreateSnapshot()));
            PublishLog(message);
        }

        private void ResetState()
        {
            _role = "未分配";
            _status = "就绪";
            _lastMessage = "等待操作。";
            _learningStarted = false;
            _focusMode = false;
            _completionNotified = false;
            _steps.Clear();
            _steps.Add(new LearningStep("read_flow", "阅读主线流程"));
            _steps.Add(new LearningStep("send_notification", "发送 Notification"));
            _steps.Add(new LearningStep("execute_command", "执行 Command"));
            _steps.Add(new LearningStep("update_proxy", "更新 Proxy 状态"));
            _steps.Add(new LearningStep("refresh_view", "刷新 View 显示"));
        }

        private LearningProgressSnapshot CreateSnapshot()
        {
            // 这里组装只读用途的状态快照，供 Mediator 转交给 View。
            LearningProgressSnapshot snapshot = new LearningProgressSnapshot
            {
                Role = _role,
                LearningStarted = _learningStarted,
                FocusMode = _focusMode,
                IsCompleted = AllStepsCompleted(),
                CompletedCount = CountCompletedSteps(),
                TotalCount = _steps.Count,
                Status = _status,
                LastMessage = _lastMessage
            };

            for (int i = 0; i < _steps.Count; i++)
            {
                // 步骤使用 Clone，避免 UI 误改 Proxy 内部的 _steps 列表元素。
                snapshot.Steps.Add(_steps[i].Clone());
            }

            return snapshot;
        }

        private LearningStep FindStep(string stepId)
        {
            for (int i = 0; i < _steps.Count; i++)
            {
                if (_steps[i].Id == stepId)
                {
                    return _steps[i];
                }
            }

            return null;
        }

        private int CountCompletedSteps()
        {
            int count = 0;
            for (int i = 0; i < _steps.Count; i++)
            {
                if (_steps[i].Completed)
                {
                    count++;
                }
            }

            return count;
        }

        private bool AllStepsCompleted()
        {
            return _steps.Count > 0 && CountCompletedSteps() == _steps.Count;
        }

        private void PublishLog(string message)
        {
            // Proxy 只广播日志消息，真正输出到 Game 面板和 Console 的工作交给 View。
            Facade.Notify(new Notification(PureMvcDemoNotifications.LogMessage, message));
        }
    }
}
