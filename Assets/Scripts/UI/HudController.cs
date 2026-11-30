using TamQuoc.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TamQuoc.UI
{
    public class HudController : MonoBehaviour
    {
        [Header("Top-Left HP UI")]
        [SerializeField] private UiTextField hpText;
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Image hpFillImage;

        [Header("Top-Right Coin/Score UI")]
        [SerializeField] private UiTextField coinScoreText;

        private void OnEnable()
        {
            GameEvents.PlayerHealthChanged += HandleHealthChanged;
            GameEvents.ScoreChanged += HandleScoreChanged;
        }

        private void OnDisable()
        {
            GameEvents.PlayerHealthChanged -= HandleHealthChanged;
            GameEvents.ScoreChanged -= HandleScoreChanged;
        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                HandleHealthChanged(GameManager.Instance.CurrentHp, GameManager.Instance.MaxHp);
                HandleScoreChanged(GameManager.Instance.Coins, GameManager.Instance.Score);
            }
            else
            {
                HandleHealthChanged(10, 10);
                HandleScoreChanged(0, 0);
            }
        }

        private void HandleHealthChanged(int current, int max)
        {
            hpText.SetText($"HP: {current}/{max}");
            float ratio = max > 0 ? (float)current / max : 0f;

            if (hpSlider != null)
            {
                hpSlider.minValue = 0f;
                hpSlider.maxValue = max;
                hpSlider.value = current;
            }

            if (hpFillImage != null)
            {
                hpFillImage.fillAmount = ratio;
                hpFillImage.color = Color.Lerp(new Color(0.85f, 0.15f, 0.15f), new Color(0.2f, 0.85f, 0.3f), ratio);
            }
        }

        private void HandleScoreChanged(int coins, int score)
        {
            coinScoreText.SetText($"Màn: {GameSessionData.CurrentStage}  |  Xu: {coins}  |  Điểm: {score}");
        }
    }
}
