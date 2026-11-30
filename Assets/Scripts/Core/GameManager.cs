using System;
using System.Collections;
using TamQuoc.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TamQuoc.Core
{
    public enum GamePlayState
    {
        Playing,
        Victory,
        GameOver
    }

    [Serializable]
    public struct CharacterSkinPreset
    {
        public string characterName;
        public RuntimeAnimatorController animatorController;
        public Sprite defaultSprite;
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Scoring")]
        [SerializeField] private int coinScoreValue = 10;
        [SerializeField] private int enemyKillScoreValue = 50;

        [Header("Scenes & Flow")]
        [SerializeField] private string victorySceneName = "Victory";
        [SerializeField] private string nextLevelSceneName = "main";
        [SerializeField] private string startMenuSceneName = "StartMenu";
        [SerializeField] private float gameOverDelay = 0.75f;
        [SerializeField] private float victoryTransitionDelay = 0.35f;

        [Header("References")]
        [SerializeField] private EndGamePanelController endGamePanel;
        [SerializeField] private GameObject startGameOverlayPanel;
        [SerializeField] private bool showStartOverlayOnLoad = true;
        [SerializeField] private CharacterSkinPreset[] characterPresets;

        private static bool skipStartOverlayNextLoad;

        public GamePlayState State { get; private set; } = GamePlayState.Playing;
        public bool IsGameplayBlocked => Time.timeScale <= 0f || State != GamePlayState.Playing || (startGameOverlayPanel != null && startGameOverlayPanel.activeInHierarchy);
        public int Coins { get; private set; }
        public int Score { get; private set; }
        public int EnemiesKilled { get; private set; }
        public int CurrentHp { get; private set; } = 10;
        public int MaxHp { get; private set; } = 10;

        private void Awake()
        {
            Instance = this;
            GameSessionData.LastLevelScene = SceneManager.GetActiveScene().name;
            GameSessionData.NextLevelScene = nextLevelSceneName;
            GameSessionData.StartMenuScene = startMenuSceneName;

            if (showStartOverlayOnLoad && !skipStartOverlayNextLoad && startGameOverlayPanel != null)
            {
                GameSessionData.CurrentStage = 1;
                GameSessionData.CarryOverStatsOnLoad = false;
                startGameOverlayPanel.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                if (startGameOverlayPanel != null)
                {
                    startGameOverlayPanel.SetActive(false);
                }
                Time.timeScale = 1f;
            }

            if (GameSessionData.CarryOverStatsOnLoad)
            {
                Coins = GameSessionData.LastCoins;
                Score = GameSessionData.LastScore;
                EnemiesKilled = GameSessionData.LastEnemiesKilled;
                GameSessionData.CarryOverStatsOnLoad = false;
            }

            skipStartOverlayNextLoad = false;
        }

        public static void RequestDirectPlayOnNextLoad()
        {
            skipStartOverlayNextLoad = true;
        }

        public static void RequestStartMenuOverlayOnNextLoad()
        {
            skipStartOverlayNextLoad = false;
        }

        public void BeginGameplayFromOverlay()
        {
            ApplySelectedCharacterSkin();
            if (startGameOverlayPanel != null)
            {
                startGameOverlayPanel.SetActive(false);
            }
            Time.timeScale = 1f;
        }

        public void SelectHeroAndRefresh(string heroName)
        {
            GameSessionData.SelectedCharacter = heroName;
            ApplySelectedCharacterSkin();
        }

        private void Start()
        {
            ApplySelectedCharacterSkin();
            GameEvents.RaiseScoreChanged(Coins, Score);
        }

        private void OnEnable()
        {
            GameEvents.CoinCollected += HandleCoinCollected;
            GameEvents.EnemyKilled += HandleEnemyKilled;
            GameEvents.PlayerHealthChanged += HandleHealthChanged;
            GameEvents.PlayerDied += HandlePlayerDied;
            GameEvents.VictoryReached += HandleVictoryReached;
        }

        private void OnDisable()
        {
            GameEvents.CoinCollected -= HandleCoinCollected;
            GameEvents.EnemyKilled -= HandleEnemyKilled;
            GameEvents.PlayerHealthChanged -= HandleHealthChanged;
            GameEvents.PlayerDied -= HandlePlayerDied;
            GameEvents.VictoryReached -= HandleVictoryReached;
        }

        private void HandleCoinCollected(int amount, Vector3 _)
        {
            if (State != GamePlayState.Playing)
            {
                return;
            }

            Coins += amount;
            Score += amount * coinScoreValue;
            Debug.Log("Coins: " + Coins);
            GameEvents.RaiseScoreChanged(Coins, Score);
        }

        private void HandleEnemyKilled(Vector3 _)
        {
            if (State != GamePlayState.Playing)
            {
                return;
            }

            EnemiesKilled++;
            Score += enemyKillScoreValue;
            GameEvents.RaiseScoreChanged(Coins, Score);
        }

        private void HandleHealthChanged(int current, int max)
        {
            CurrentHp = current;
            MaxHp = max;
        }

        private void HandlePlayerDied()
        {
            if (State != GamePlayState.Playing)
            {
                return;
            }

            State = GamePlayState.GameOver;
            SaveSessionSnapshot(false);
            StartCoroutine(ShowGameOverRoutine());
        }

        private void HandleVictoryReached()
        {
            if (State != GamePlayState.Playing)
            {
                return;
            }

            State = GamePlayState.Victory;
            SaveSessionSnapshot(true);
            StartCoroutine(HandleVictoryRoutine());
        }

        private IEnumerator ShowGameOverRoutine()
        {
            yield return new WaitForSecondsRealtime(gameOverDelay);
            Time.timeScale = 0f;

            if (endGamePanel == null)
            {
                endGamePanel = FindFirstObjectByType<EndGamePanelController>(FindObjectsInactive.Include);
            }

            if (endGamePanel != null)
            {
                endGamePanel.ShowFromSession();
            }
        }

        private IEnumerator HandleVictoryRoutine()
        {
            yield return new WaitForSecondsRealtime(victoryTransitionDelay);

            if (!string.IsNullOrEmpty(victorySceneName) && Application.CanStreamedLevelBeLoaded(victorySceneName))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(victorySceneName);
                yield break;
            }

            Time.timeScale = 0f;
            if (endGamePanel == null)
            {
                endGamePanel = FindFirstObjectByType<EndGamePanelController>(FindObjectsInactive.Include);
            }

            if (endGamePanel != null)
            {
                endGamePanel.ShowFromSession();
            }
        }

        private void SaveSessionSnapshot(bool isVictory)
        {
            GameSessionData.IsVictory = isVictory;
            GameSessionData.LastHp = CurrentHp;
            GameSessionData.LastMaxHp = MaxHp;
            GameSessionData.LastCoins = Coins;
            GameSessionData.LastScore = Score;
            GameSessionData.LastEnemiesKilled = EnemiesKilled;
        }

        private void ApplySelectedCharacterSkin()
        {
            if (characterPresets == null || characterPresets.Length == 0)
            {
                return;
            }

            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj == null)
            {
                return;
            }

            foreach (CharacterSkinPreset preset in characterPresets)
            {
                if (!string.Equals(preset.characterName, GameSessionData.SelectedCharacter, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Animator anim = playerObj.GetComponent<Animator>();
                if (anim != null && preset.animatorController != null)
                {
                    anim.runtimeAnimatorController = preset.animatorController;
                }

                SpriteRenderer sr = playerObj.GetComponent<SpriteRenderer>();
                if (sr != null && preset.defaultSprite != null)
                {
                    sr.sprite = preset.defaultSprite;
                }
                break;
            }
        }
    }
}
