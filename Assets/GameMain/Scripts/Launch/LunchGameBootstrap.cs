using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Flower
{
    public class LunchGameBootstrap : MonoBehaviour
    {
        [SerializeField] private Slider progressSlider;
        [SerializeField] private Text progressText;
        [SerializeField] private Text statusText;

        private const float TotalDuration = 5f;
        private float elapsed = 0f;
        private bool finished = false;

        private readonly string[] statusMessages = new string[]
        {
            "初始化游戏...",
            "加载配置文件...",
            "检查资源更新...",
            "下载游戏资源...",
            "加载完成！"
        };

        private void Update()
        {
            if (finished) return;

            elapsed += Time.deltaTime;
            var progress = Mathf.Clamp01(elapsed / TotalDuration);

            progressSlider.value = progress;
            progressText.text = Mathf.FloorToInt(progress * 100f) + "%";

            var msgIndex = Mathf.Min(
                Mathf.FloorToInt(progress * statusMessages.Length),
                statusMessages.Length - 1
            );
            statusText.text = statusMessages[msgIndex];

            if (progress >= 1f)
            {
                finished = true;
                SceneManager.LoadScene("GameStart");
            }
        }
    }
}