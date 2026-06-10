using System;
using System.Collections.Generic;
using System.Text;

namespace PureMvcDemo.Models
{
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

        public LearningStep Clone()
        {
            return new LearningStep(Id, Label)
            {
                Completed = Completed
            };
        }
    }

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
