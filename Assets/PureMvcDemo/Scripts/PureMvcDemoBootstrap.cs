using PureMvcDemo.Views;
using UnityEngine;

namespace PureMvcDemo
{
    [DefaultExecutionOrder(-1000)]
    public sealed class PureMvcDemoBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateRuntimeDemo()
        {
            if (FindObjectOfType<PureMvcDemoBootstrap>() != null) return;

            GameObject bootstrap = new GameObject("PureMVC 示例启动器");
            DontDestroyOnLoad(bootstrap);
            bootstrap.AddComponent<PureMvcDemoBootstrap>();
        }

        private void Awake()
        {
            DemoScreen screen = GetComponent<DemoScreen>();
            if (screen == null)
            {
                screen = gameObject.AddComponent<DemoScreen>();
            }

            PureMvcDemoFacade.Get().Boot(screen);
        }
    }
}
