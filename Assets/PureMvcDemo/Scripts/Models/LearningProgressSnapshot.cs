using System;
using System.Collections.Generic;
using System.Text;

namespace PureMvcDemo.Models
{
    // 单个学习步骤。这个类型会被 Proxy 保存，也会被快照复制给界面显示。
    [Serializable]
    public sealed class LearningStep
    {
        public LearningStep(string id, string label)
        {
            Id = id;
            Label = label;
        }

        public string Id { get; private set; }
        public string Label { get; private set; }
        public bool Completed { get; set; }

        // 返回一份新的步骤对象，避免 View 直接改到 Proxy 内部保存的真实状态。
        public LearningStep Clone()
        {
            return new LearningStep(Id, Label)
            {
                Completed = this.Completed
            };
        }
    }

    // 快照是“某一刻的状态”。Mediator 把它交给 View，View 只负责显示，不反向修改业务数据。
    [Serializable]
    public sealed class LearningProgressSnapshot
    {
        public string Role;
        public bool LearningStarted;
        public bool FocusMode;
        public bool IsCompleted;
        public int CompletedCount;
        public int TotalCount;
        public string Status;
        public string LastMessage;
        public List<LearningStep> Steps = new List<LearningStep>();

        // 把状态整理成适合 IMGUI 文本框显示的中文文本。
        public string ToStateText()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("角色：" + Role);
            builder.AppendLine("学习已开始：" + (LearningStarted ? "是" : "否"));
            builder.AppendLine("专注模式：" + (FocusMode ? "开启" : "关闭"));
            builder.AppendLine("进度：" + CompletedCount + "/" + TotalCount);
            builder.AppendLine("状态：" + Status);
            builder.AppendLine("最后消息：" + LastMessage);
            return builder.ToString();
        }
    }
}
