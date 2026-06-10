using System;
using System.Collections.Generic;
using PureMvcDemo.Models;
using UnityEngine;

namespace PureMvcDemo.Views
{
    public sealed class DemoScreen : MonoBehaviour
    {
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
            _snapshot = snapshot;
        }

        public void AppendLog(string message)
        {
            if (string.IsNullOrEmpty(message)) return;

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

            float maxHeight = Mathf.Max(360f, Screen.height - 48f);
            _windowRect.height = Mathf.Min(680f, maxHeight);
            _windowRect = GUILayout.Window(GetInstanceID(), _windowRect, DrawWindow, "PureMVC 学习流程示例");
        }

        private void DrawWindow(int windowId)
        {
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
