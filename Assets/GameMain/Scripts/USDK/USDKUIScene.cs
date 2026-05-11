using UnityEngine;

public class USDKUIScene : MonoBehaviour
{
    public static USDKUIScene Instance { get; private set; }
    [SerializeField] private Canvas uiCanvas;
    public Canvas UICanvas => uiCanvas;

    // GF UI 最高 SortingOrder = DepthFactor(100) * maxGroupDepth(~8) + DepthFactor(100) * depthInGroup
    // 实测最高约 900，设为 2000 确保 USDK UI 始终在最顶层
    private const int SortingOrder = 2000;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (uiCanvas != null)
            uiCanvas.sortingOrder = SortingOrder;
    }
}
