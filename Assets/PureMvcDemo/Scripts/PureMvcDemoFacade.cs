using System;
using System.Reflection;
using PureMvcDemo.Commands;
using PureMvcDemo.Views;
using Union.Framework.PureMVC.Patterns;

namespace PureMvcDemo
{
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
            if (!HasCommand(PureMvcDemoNotifications.Boot))
            {
                RegisterCommand(PureMvcDemoNotifications.Boot, typeof(BootDemoCommand));
            }

            Send(PureMvcDemoNotifications.Boot, new DemoBootstrapContext(screen));
        }

        public T RetrieveProxy<T>() where T : Proxy
        {
            return RetrieveProxy(GetPureMvcName(typeof(T))) as T;
        }

        public T RetrieveMediator<T>() where T : Mediator
        {
            return RetrieveMediator(GetPureMvcName(typeof(T))) as T;
        }

        public void NotifyOnly(string notificationName, object body = null, string type = null)
        {
            Notify(new Notification(notificationName, body, type));
        }

        private static string GetPureMvcName(Type type)
        {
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
