using System;
using System.Reflection;
using PureMvcDemo.Commands;
using PureMvcDemo.Views;
using Union.Framework.PureMVC.Patterns;

namespace PureMvcDemo
{
    // Facade 是 PureMVC 的统一门面：外部通过它注册模块、发送通知、取回 Proxy/Mediator。
    public sealed class PureMvcDemoFacade : Facade
    {
        private PureMvcDemoFacade()
        {
        }

        public new static PureMvcDemoFacade Instance
        {
            get
            {
                if (m_instance != null) return (PureMvcDemoFacade)m_instance;

                // PureMVC 默认使用全局单例 Facade，本示例只维护一个应用实例。
                lock (m_staticSyncRoot)
                {
                    if (m_instance == null)
                    {
                        m_instance = new PureMvcDemoFacade();
                    }
                }

                return (PureMvcDemoFacade)m_instance;
            }
        }

        public static PureMvcDemoFacade Get()
        {
            return Instance;
        }

        public void Boot(DemoScreen screen)
        {
            // Boot 通知只注册一次，然后把 Unity View 作为上下文交给启动命令。
            if (!HasCommand(PureMvcDemoNotifications.Boot))
            {
                RegisterCommand(PureMvcDemoNotifications.Boot, typeof(BootDemoCommand));
            }

            Send(PureMvcDemoNotifications.Boot, new DemoBootstrapContext(screen));
        }

        public T RetrieveProxy<T>() where T : Proxy
        {
            // 约定每个 Proxy 都有 public const string NAME，取回时不用到处手写字符串。
            return RetrieveProxy(GetPureMvcName(typeof(T))) as T;
        }

        public T RetrieveMediator<T>() where T : Mediator
        {
            return RetrieveMediator(GetPureMvcName(typeof(T))) as T;
        }

        public void NotifyOnly(string notificationName, object body = null, string type = null)
        {
            // 对原生 Notify(...) 做一个轻量包装，便于需要时直接广播通知。
            Notify(new Notification(notificationName, body, type));
        }

        private static string GetPureMvcName(Type type)
        {
            // 优先读取 PureMVC 类上的 NAME 常量；没有 NAME 时退回类型名。
            FieldInfo nameField = type.GetField("NAME", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            object value = nameField != null ? nameField.GetValue(null) : null;
            return value as string ?? type.Name;
        }
    }

    public sealed class DemoBootstrapContext
    {
        public DemoBootstrapContext(DemoScreen screen)
        {
            Screen = screen;
        }

        public DemoScreen Screen { get; private set; }
    }
}
