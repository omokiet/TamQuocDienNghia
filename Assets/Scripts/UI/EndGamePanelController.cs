using TamQuoc.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TamQuoc.UI
{
    public class EndGamePanelController : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private bool autoShowOnStart;

        [Header("Summary Texts")]
        [SerializeField] private UiTextField titleText;
        [SerializeField] private UiTextField hpSummaryText;
        [SerializeField] private UiTextField scoreSummaryText;
        [SerializeField] private UiTextField killsSummaryText;

        [Header("Buttons")]
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button startMenuButton;

        private void Awake()
        {
            if (panelRoot == null)
            {
                panelRoot = gameObject;
            }

            if (nextLevelButton != null)
            {
                nextLevelButton.onClick.AddListener(OnNextLevelClicked);
                SetButtonLabel(nextLevelButton, "Chơi tiếp");
            }

            if (replayButton != null)
            {
                replayButton.onClick.AddListener(OnReplayClicked);
                SetButtonLabel(replayButton, "Chơi lại");
            }

            if (startMenuButton != null)
            {
                startMenuButton.onClick.AddListener(OnStartMenuClicked);
                SetButtonLabel(startMenuButton, "Bắt đầu");
            }
        }

        private void Start()
        {
            if (autoShowOnStart)
            {
                ShowFromSession();
            }
            else if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        public void ShowFromSession()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }

            bool victory = GameSessionData.IsVictory;
            titleText.SetText(victory ? $"CHIẾN THẮNG! (MÀN {GameSessionData.CurrentStage})" : "THẤT BẠI");
            hpSummaryText.SetText($"HP hiện có: {GameSessionData.LastHp} / {GameSessionData.LastMaxHp}");
            scoreSummaryText.SetText($"Điểm đạt được: {GameSessionData.LastScore} (Xu: {GameSessionData.LastCoins})");
            killsSummaryText.SetText($"Số quái diệt được: {GameSessionData.LastEnemiesKilled}");

            if (nextLevelButton != null)
            {
                nextLevelButton.gameObject.SetActive(victory);
            }
        }

        public void OnNextLevelClicked()
        {
            Time.timeScale = 1f;
            GameSessionData.CurrentStage++;
            GameSessionData.CarryOverStatsOnLoad = true;
            GameManager.RequestDirectPlayOnNextLoad();
            string target = GameSessionData.NextLevelScene;
            if (!string.IsNullOrEmpty(target) && Application.CanStreamedLevelBeLoaded(target))
            {
                SceneManager.LoadScene(target);
            }
            else
            {
                SceneManager.LoadScene(GameSessionData.LastLevelScene);
            }
        }

        public void OnReplayClicked()
        {
            Time.timeScale = 1f;
            GameSessionData.CarryOverStatsOnLoad = false;
            GameManager.RequestDirectPlayOnNextLoad();
            string target = string.IsNullOrEmpty(GameSessionData.LastLevelScene) ? "main" : GameSessionData.LastLevelScene;
            SceneManager.LoadScene(target);
        }

        public void OnStartMenuClicked()
        {
            Time.timeScale = 1f;
            GameSessionData.CurrentStage = 1;
            GameSessionData.CarryOverStatsOnLoad = false;
            GameManager.RequestStartMenuOverlayOnNextLoad();
            string target = string.IsNullOrEmpty(GameSessionData.LastLevelScene) ? "main" : GameSessionData.LastLevelScene;
            SceneManager.LoadScene(target);
        }

        private static void SetButtonLabel(Button button, string text)
        {
            Text legacy = button.GetComponentInChildren<Text>(true);
            if (legacy != null)
            {
                legacy.text = text;
            }
        }
    }
}
