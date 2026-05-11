using UnityEngine;

public class USDKUIScene : MonoBehaviour
{
    public static USDKUIScene Instance { get; private set; }
    [SerializeField] private Canvas uiCanvas;
    public Canvas UICanvas => uiCanvas;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
