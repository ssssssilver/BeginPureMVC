using System;
using System.Collections.Generic;
using PureMvcDemo.Models;
using UnityEngine;

namespace PureMvcDemo.Views
{
    // View 是纯 Unity 显示层：负责画面、按钮事件和日志显示。
    // 它不直接访问 Proxy，也不直接执行 Command，这样界面和业务逻辑可以分开。
    public sealed class DemoScreen : MonoBehaviour
    {
        // 暴露给 Mediator 的界面事件。View 只说“发生了什么”，不决定“怎么处理”。
        public event Action StartClicked;
        public event Action<string> RoleSelected;
        public event Action<string> StepClicked;
        public event Action ToggleFocusModeClicked;
        public event Action ResetClicked;

        private readonly List<string> _logs = new List<string>();
        private LearningProgressSnapshot _snapshot;
        private Rect _windowRect = new Rect(24f, 24f, 560f, 680f);
        private GUIStyle _smallText;
        private GUIStyle _stateBox;
        private GUIStyle _sectionLabel;

        public void RenderSnapshot(LearningProgressSnapshot snapshot)
        {
            // Mediator 传入 Proxy 创建的状态快照，View 根据快照重绘界面。
            _snapshot = snapshot;
        }

        public void AppendLog(string message)
        {
            if (string.IsNullOrEmpty(message)) return;

            // 同一条日志既显示在 Game 面板，也输出到 Unity Console，便于学习和调试。
            Debug.Log("[PureMVC 示例] " + message);

            _logs.Add(DateTime.Now.ToString("HH:mm:ss") + "  " + message);
            while (_logs.Count > 20)
            {
                _logs.RemoveAt(0);
            }
        }

        private void OnGUI()
        {
            EnsureStyles();

            // 使用 IMGUI 保持示例轻量，重点放在 PureMVC 流程而不是 UI 系统本身。
            float maxHeight = Mathf.Max(360f, Screen.height - 48f);
            _windowRect.height = Mathf.Min(680f, maxHeight);
            _windowRect = GUILayout.Window(GetInstanceID(), _windowRect, DrawWindow, "PureMVC 学习流程示例");
        }

        private void DrawWindow(int windowId)
        {
            // 这行文字对应本示例的完整消息链路。
            GUILayout.Label("流程：界面 -> Mediator -> Facade.Send -> Command -> Proxy -> 通知 -> Mediator -> 界面", _smallText);
            GUILayout.Space(6f);

            DrawScenarioControls();
            DrawRoleControls();
            DrawStepControls();
            DrawState();
            DrawLogs();

            GUI.DragWindow(new Rect(0f, 0f, 10000f, 24f));
        }

        private void DrawScenarioControls()
        {
            GUILayout.Label("学习流程", _sectionLabel);
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("开始学习", GUILayout.Height(30f)))
            {
                Raise(StartClicked);
            }

            if (GUILayout.Button("切换专注模式", GUILayout.Height(30f)))
            {
                Raise(ToggleFocusModeClicked);
            }

            if (GUILayout.Button("重置", GUILayout.Height(30f)))
            {
                Raise(ResetClicked);
            }

            GUILayout.EndHorizontal();
        }

        private void DrawRoleControls()
        {
            GUILayout.Space(6f);
            GUILayout.Label("角色", _sectionLabel);
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("学习者", GUILayout.Height(28f)))
            {
                Raise(RoleSelected, "学习者");
            }

            if (GUILayout.Button("讲解者", GUILayout.Height(28f)))
            {
                Raise(RoleSelected, "讲解者");
            }

            if (GUILayout.Button("观察员", GUILayout.Height(28f)))
            {
                Raise(RoleSelected, "观察员");
            }

            GUILayout.EndHorizontal();
        }

        private void DrawStepControls()
        {
            GUILayout.Space(6f);
            GUILayout.Label("学习清单", _sectionLabel);

            if (_snapshot == null)
            {
                GUILayout.Label("等待 PureMVC 启动...", _smallText);
                return;
            }

            for (int i = 0; i < _snapshot.Steps.Count; i++)
            {
                LearningStep step = _snapshot.Steps[i];
                // 未开始学习或已完成的步骤不可点击，业务规则仍由 Proxy 做最终判断。
                GUI.enabled = _snapshot.LearningStarted && !step.Completed;

                string prefix = step.Completed ? "[已完成] " : "[执行] ";
                if (GUILayout.Button(prefix + step.Label, GUILayout.Height(28f)))
                {
                    Raise(StepClicked, step.Id);
                }

                GUI.enabled = true;
            }
        }

        private void DrawState()
        {
            GUILayout.Space(6f);
            GUILayout.Label("当前状态", _sectionLabel);

            string stateText = _snapshot != null ? _snapshot.ToStateText() : "暂无状态。";
            GUILayout.TextArea(stateText, _stateBox, GUILayout.Height(128f));
        }

        private void DrawLogs()
        {
            GUILayout.Space(6f);
            GUILayout.Label("通知日志", _sectionLabel);

            if (_logs.Count == 0)
            {
                GUILayout.TextArea("暂无通知。", _stateBox, GUILayout.Height(150f));
                return;
            }

            GUILayout.TextArea(string.Join("\n", _logs.ToArray()), _stateBox, GUILayout.Height(150f));
        }

        private void EnsureStyles()
        {
            // GUIStyle 只初始化一次，避免 OnGUI 每帧重复创建样式对象。
            if (_smallText != null) return;

            _smallText = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                wordWrap = true
            };

            _sectionLabel = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold
            };

            _stateBox = new GUIStyle(GUI.skin.textArea)
            {
                fontSize = 12,
                wordWrap = true
            };
        }

        private static void Raise(Action action)
        {
            // 统一做空值判断，让按钮代码保持简洁。
            if (action != null)
            {
                action();
            }
        }

        private static void Raise<T>(Action<T> action, T value)
        {
            if (action != null)
            {
                action(value);
            }
        }
    }
}
