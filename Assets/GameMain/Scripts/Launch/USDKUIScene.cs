using UnityEngine;

namespace Flower
{
    /// <summary>
    /// USDKUI 场景的根节点管理器。
    /// 场景加载后立即调用 DontDestroyOnLoad，使其在整个游戏生命周期内持久存在。
    /// USDK 的所有 UI 组件都挂载在此场景的 Canvas 下。
    /// </summary>
    public class USDKUIScene : MonoBehaviour
    {
        public static USDKUIScene Instance { get; private set; }

        [SerializeField] private Canvas uiCanvas;

        public Canvas UICanvas => uiCanvas;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}
