using UnityEngine;
using UnityEngine.SceneManagement;

namespace CyberBotEscape.Core
{
    /// <summary>
    /// Persistent audio manager that plays per-screen looping music,
    /// provides volume controls for the theme song, and plays gameplay SFX.
    /// </summary>
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        private const string MusicVolumePrefKey = "MusicVolume";

        [Header("Volume Controls")]
        [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.45f;
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.8f;

        [Header("Music Clips (Optional Override)")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip instructionsMusic;
        [SerializeField] private AudioClip level1Music;
        [SerializeField] private AudioClip level2Music;
        [SerializeField] private AudioClip level3Music;
        [SerializeField] private AudioClip gameOverMusic;
        [SerializeField] private AudioClip gameWinMusic;

        [Header("SFX Clips (Optional Override)")]
        [SerializeField] private AudioClip clickClip;
        [SerializeField] private AudioClip jumpClip;
        [SerializeField] private AudioClip shootClip;
        [SerializeField] private AudioClip enemyShootClip;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private AudioClip explosionClip;
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] private AudioClip bounceClip;
        [SerializeField] private AudioClip collapseClip;
        [SerializeField] private AudioClip winClip;

        private AudioSource musicSource;
        private AudioSource sfxSource;

        public float MusicVolume => musicVolume;
        public float SfxVolume => sfxVolume;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;

            musicVolume = PlayerPrefs.GetFloat(MusicVolumePrefKey, musicVolume);
            musicSource.volume = musicVolume;
            sfxSource.volume = sfxVolume;
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start()
        {
            PlayMusicForScene(SceneManager.GetActiveScene().name);
        }

        private void OnValidate()
        {
            if (musicSource != null)
            {
                musicSource.volume = musicVolume;
            }
            if (sfxSource != null)
            {
                sfxSource.volume = sfxVolume;
            }
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null)
            {
                musicSource.volume = musicVolume;
            }
            PlayerPrefs.SetFloat(MusicVolumePrefKey, musicVolume);
        }

        public void IncreaseMusicVolume(float step = 0.1f) => SetMusicVolume(musicVolume + step);

        public void DecreaseMusicVolume(float step = 0.1f) => SetMusicVolume(musicVolume - step);

        public void SetSfxVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            if (sfxSource != null)
            {
                sfxSource.volume = sfxVolume;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            PlayMusicForScene(scene.name);
        }

        private void PlayMusicForScene(string sceneName)
        {
            AudioClip target = sceneName switch
            {
                "MainMenu" => menuMusic,
                "Instructions" => instructionsMusic,
                "Level1" => level1Music,
                "TestLevel" => level1Music,
                "Level2" => level2Music,
                "Level3" => level3Music,
                "GameOver" => gameOverMusic,
                "GameWin" => gameWinMusic,
                _ => menuMusic
            };

            if (target == null || musicSource == null) return;
            if (musicSource.clip == target && musicSource.isPlaying) return;

            musicSource.clip = target;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }

        public void PlaySFX(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * volumeScale));
        }

        public void PlayClick() => PlaySFX(clickClip);
        public void PlayJump() => PlaySFX(jumpClip);
        public void PlayShoot() => PlaySFX(shootClip);
        public void PlayEnemyShoot() => PlaySFX(enemyShootClip, 0.75f);
        public void PlayHit() => PlaySFX(hitClip);
        public void PlayExplosion() => PlaySFX(explosionClip);
        public void PlayPickup() => PlaySFX(pickupClip);
        public void PlayBounce() => PlaySFX(bounceClip);
        public void PlayCollapse() => PlaySFX(collapseClip);
        public void PlayWin() => PlaySFX(winClip);
    }
}
