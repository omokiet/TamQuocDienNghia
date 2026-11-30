using TamQuoc.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TamQuoc.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Clips")]
        [SerializeField] private AudioClip bgmClip;
        [SerializeField] private AudioClip coinClip;
        [SerializeField] private AudioClip attackClip;
        [SerializeField] private AudioClip hitEnemyClip;
        [SerializeField] private AudioClip playerHurtClip;
        [SerializeField] private AudioClip healClip;
        [SerializeField] private AudioClip gameOverClip;
        [SerializeField] private AudioClip victoryClip;

        [Header("Volumes")]
        [SerializeField, Range(0f, 1f)] private float bgmVolume = 0.35f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.75f;

        private AudioSource bgmSource;
        private AudioSource sfxSource;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
            bgmSource.volume = bgmVolume;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
            GameEvents.CoinCollected += HandleCoinCollected;
            GameEvents.PlayerAttacked += HandlePlayerAttacked;
            GameEvents.EnemyKilled += HandleEnemyKilled;
            GameEvents.PlayerDamaged += HandlePlayerDamaged;
            GameEvents.PlayerHealed += HandlePlayerHealed;
            GameEvents.PlayerDied += HandlePlayerDied;
            GameEvents.VictoryReached += HandleVictoryReached;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            GameEvents.CoinCollected -= HandleCoinCollected;
            GameEvents.PlayerAttacked -= HandlePlayerAttacked;
            GameEvents.EnemyKilled -= HandleEnemyKilled;
            GameEvents.PlayerDamaged -= HandlePlayerDamaged;
            GameEvents.PlayerHealed -= HandlePlayerHealed;
            GameEvents.PlayerDied -= HandlePlayerDied;
            GameEvents.VictoryReached -= HandleVictoryReached;
        }

        private void Start()
        {
            PlayBgmForScene(SceneManager.GetActiveScene().name);
        }

        public void PlayBgm()
        {
            if (bgmClip == null)
            {
                return;
            }

            if (bgmSource.clip != bgmClip)
            {
                bgmSource.clip = bgmClip;
            }

            bgmSource.volume = bgmVolume;
            if (!bgmSource.isPlaying)
            {
                bgmSource.Play();
            }
        }

        public void StopBgm()
        {
            if (bgmSource != null && bgmSource.isPlaying)
            {
                bgmSource.Stop();
            }
        }

        public void PlaySfx(AudioClip clip)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, sfxVolume);
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode _)
        {
            PlayBgmForScene(scene.name);
        }

        private void PlayBgmForScene(string sceneName)
        {
            if (sceneName.Equals("Victory", System.StringComparison.OrdinalIgnoreCase))
            {
                StopBgm();
                return;
            }

            PlayBgm();
        }

        private void HandleCoinCollected(int _, Vector3 __) => PlaySfx(coinClip);
        private void HandlePlayerAttacked(Vector3 _) => PlaySfx(attackClip);
        private void HandleEnemyKilled(Vector3 _) => PlaySfx(hitEnemyClip);
        private void HandlePlayerDamaged(Vector3 _) => PlaySfx(playerHurtClip);
        private void HandlePlayerHealed(Vector3 _) => PlaySfx(healClip);

        private void HandlePlayerDied()
        {
            StopBgm();
            PlaySfx(gameOverClip);
        }

        private void HandleVictoryReached()
        {
            StopBgm();
            PlaySfx(victoryClip);
        }
    }
}
