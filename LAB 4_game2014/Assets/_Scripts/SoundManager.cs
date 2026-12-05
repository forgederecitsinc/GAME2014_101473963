using UnityEngine;

// Provides shared audio playback for background music and sound effects.
public class SoundManager : MonoBehaviour
{
    // Shared instance used by gameplay scripts to request sounds.
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources")]
    // Separate sources allow music and effects to play at the same time.
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music")]
    // Background track and its playback volume.
    public AudioClip bgmClip;
    [Range(0f, 1f)] public float musicVolume = 0.35f;

    [Header("Sound Effects")]
    // Clips used for the game's common player and checkpoint events.
    public AudioClip jumpClip;
    public AudioClip hurtClip;
    public AudioClip checkpointClip;
    public AudioClip detectClip;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    // Set up the singleton and configure the audio sources.
    private void Awake()
    {
        // Keep only one sound manager in the scene.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Create audio sources when they were not assigned in the Inspector.
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        // Configure music to loop and effects to play as one-shots.
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;
    }

    // Start the configured background track when the scene starts.
    private void Start()
    {
        Debug.Log($"[SoundManager] Start - AudioListener.pause={AudioListener.pause}, bgmClip={(bgmClip != null ? bgmClip.name : "NULL")}");
        PlayMusic(bgmClip);
    }

    // Play a music clip unless it is missing or already playing.
    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null)
        {
            Debug.LogWarning("[SoundManager] PlayMusic skipped: clip or musicSource is null.");
            return;
        }

        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.volume = musicVolume;
        musicSource.loop = true;
        musicSource.Play();
        Debug.Log($"[SoundManager] Playing music: {clip.name} (volume={musicVolume}, isPlaying={musicSource.isPlaying})");
    }

    // Play a sound effect once, scaled by the supplied volume factor.
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null || sfxSource == null)
        {
            Debug.LogWarning("[SoundManager] PlaySFX skipped: clip or sfxSource is null.");
            return;
        }

        sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
        Debug.Log($"[SoundManager] Playing SFX: {clip.name}");
    }

    // Play the sound assigned to the matching gameplay event.
    public void PlayJump()
    {
        PlaySFX(jumpClip);
    }

    // Play the hurt sound effect.
    public void PlayHurt()
    {
        PlaySFX(hurtClip);
    }

    // Play the checkpoint activation sound effect.
    public void PlayCheckpoint()
    {
        PlaySFX(checkpointClip);
    }

    // Play the detection sound effect.
    public void PlayDetect()
    {
        PlaySFX(detectClip);
    }
}
