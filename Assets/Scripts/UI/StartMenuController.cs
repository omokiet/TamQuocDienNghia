using System;
using TamQuoc.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TamQuoc.UI
{
    public class StartMenuController : MonoBehaviour
    {
        [SerializeField] private string firstLevelSceneName = "main";
        [SerializeField] private UiTextField selectedCharacterText;
        [SerializeField] private Button samuraiButton;
        [SerializeField] private Button shinobiButton;
        [SerializeField] private Button fighterButton;
        [SerializeField] private Button startGameButton;

        private void Awake()
        {
            if (samuraiButton != null)
            {
                samuraiButton.onClick.AddListener(() => SelectCharacter("Samurai"));
                SetButtonLabel(samuraiButton, "Kiếm sĩ");
            }

            if (shinobiButton != null)
            {
                shinobiButton.onClick.AddListener(() => SelectCharacter("Shinobi"));
                SetButtonLabel(shinobiButton, "Nhẫn giả");
            }

            if (fighterButton != null)
            {
                fighterButton.onClick.AddListener(() => SelectCharacter("Fighter"));
                SetButtonLabel(fighterButton, "Võ giả");
            }

            if (startGameButton != null)
            {
                startGameButton.onClick.AddListener(StartGame);
                SetButtonLabel(startGameButton, "Bắt đầu");
            }
        }

        private void Start()
        {
            RefreshLabel();
        }

        public void SelectCharacter(string characterName)
        {
            GameSessionData.SelectedCharacter = characterName;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SelectHeroAndRefresh(characterName);
            }
            RefreshLabel();
        }

        public void StartGame()
        {
            if (GameManager.Instance != null && SceneManager.GetActiveScene().name == firstLevelSceneName)
            {
                GameManager.Instance.BeginGameplayFromOverlay();
                return;
            }

            Time.timeScale = 1f;
            GameManager.RequestDirectPlayOnNextLoad();
            SceneManager.LoadScene(firstLevelSceneName);
        }

        private void RefreshLabel()
        {
            string hero = GetVietnameseHeroName(GameSessionData.SelectedCharacter);
            selectedCharacterText.SetText(
                $"Anh hùng đang chọn: {hero}\n<size=20><color=#CCCCCC>[A/D, ◄/►] Di chuyển   [Shift] Chạy   [Space] Nhảy   [J/Z] Đánh   [K/X] Khiên</color></size>"
            );
        }

        public static string GetVietnameseHeroName(string characterName)
        {
            if (string.Equals(characterName, "Shinobi", StringComparison.OrdinalIgnoreCase))
            {
                return "Nhẫn giả";
            }

            if (string.Equals(characterName, "Fighter", StringComparison.OrdinalIgnoreCase))
            {
                return "Võ giả";
            }

            return "Kiếm sĩ";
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
