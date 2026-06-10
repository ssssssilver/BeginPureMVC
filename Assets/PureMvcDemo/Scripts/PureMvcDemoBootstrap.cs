using PureMvcDemo.Views;
using UnityEngine;

namespace PureMvcDemo
{
    // Unity 启动入口：负责创建示例界面，并把界面交给 PureMVC Facade。
    [DefaultExecutionOrder(-1000)]
    public sealed class PureMvcDemoBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateRuntimeDemo()
        {
            if (FindObjectOfType<PureMvcDemoBootstrap>() != null) return;

            // 场景里没有手动放启动器时，运行时自动创建一个，保证 Demo 打开即能运行。
            GameObject bootstrap = new GameObject("PureMVC 示例启动器");
            DontDestroyOnLoad(bootstrap);
            bootstrap.AddComponent<PureMvcDemoBootstrap>();
        }

        private void Awake()
        {
            // DemoScreen 是 Unity View，负责画出学习面板。
            DemoScreen screen = GetComponent<DemoScreen>();
            if (screen == null)
            {
                screen = gameObject.AddComponent<DemoScreen>();
            }

            // 真正的 PureMVC 注册流程从 Facade.Boot(...) 开始。
            PureMvcDemoFacade.Get().Boot(screen);
        }
    }
}
