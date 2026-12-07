using System.Collections;
using UnityEngine;

/// <summary>
/// Manages menu music, gameplay music, fade out, and UI/result sound effects.
/// </summary>
public class SoundManager : MonoBehaviour
{
    [Header("Música de Fondo")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameplayMusic;
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.25f;
    [SerializeField] private bool playMenuMusicOnStart = true;

    [Header("Sonidos de Resultado")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip victoryClip;
    [SerializeField] private AudioClip loseClip;
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 0.8f;

    [Header("Sonido de Botones")]
    [SerializeField] private AudioClip buttonClickClip;
    [Range(0f, 1f)]
    [SerializeField] private float buttonVolume = 0.7f;
    private Coroutine fadeRoutine;

    /// <summary>
    /// Plays the button click sound effect.
    /// </summary>
    public void PlayButtonClick()
    {
        EnsureSfxSource();
        if (buttonClickClip != null)
        {
            sfxSource.PlayOneShot(buttonClickClip, buttonVolume);
        }
    }

    /// <summary>
    /// Configures the background music AudioSource.
    /// </summary>
    private void Awake()
    {
        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
            }
        }

        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.volume = musicVolume;
    }

    /// <summary>
    /// Starts the menu music automatically if enabled.
    /// </summary>
    private void Start()
    {
        if (playMenuMusicOnStart)
        {
            PlayMenuMusic();
        }
    }

    /// <summary>
    /// Plays the main menu music track.
    /// </summary>
    public void PlayMenuMusic()
    {
        PlayTrack(menuMusic);
    }

    /// <summary>
    /// Plays the gameplay music track.
    /// </summary>
    public void PlayGameplayMusic()
    {
        PlayTrack(gameplayMusic);
    }

    /// <summary>
    /// Switches to the selected music clip and restores the configured volume.
    /// </summary>
    private void PlayTrack(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;

        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        if (musicSource.clip == clip && musicSource.isPlaying)
        {
            musicSource.volume = musicVolume;
            return;
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    /// <summary>
    /// Stops the background music immediately.
    /// </summary>
    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    /// <summary>
    /// Smoothly lowers the music volume and stops playback.
    /// </summary>
    public void FadeOutAndStop(float duration = 1.5f)
    {
        if (musicSource == null || !musicSource.isPlaying) return;

        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(FadeOutRoutine(duration));
    }

    /// <summary>
    /// Coroutine that reduces the music volume over time.
    /// </summary>
    private IEnumerator FadeOutRoutine(float duration)
    {
        float startVolume = musicSource.volume;
        float elapsed = 0f;
        float safeDuration = Mathf.Max(0.01f, duration);

        while (elapsed < safeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / safeDuration);
            musicSource.volume = Mathf.Lerp(startVolume, 0f, t);
            yield return null;
        }

        musicSource.volume = 0f;
        musicSource.Stop();
    }

    /// <summary>
    /// Creates or configures the AudioSource used for sound effects.
    /// </summary>
    private void EnsureSfxSource()
    {
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.spatialBlend = 0f;
            sfxSource.ignoreListenerPause = true;
        }
        sfxSource.volume = sfxVolume;
    }

    /// <summary>
    /// Plays the victory sound effect.
    /// </summary>
    public void PlayVictorySound()
    {
        EnsureSfxSource();
        if (victoryClip != null)
        {
            sfxSource.PlayOneShot(victoryClip, sfxVolume);
        }
    }

    /// <summary>
    /// Plays the game over sound effect.
    /// </summary>
    public void PlayLoseSound()
    {
        EnsureSfxSource();
        if (loseClip != null)
        {
            sfxSource.PlayOneShot(loseClip, sfxVolume);
        }
    }
}