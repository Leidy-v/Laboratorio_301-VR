using System.Collections;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("Música de Fondo")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip backgroundMusic;
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.25f;
    [SerializeField] private bool playOnStart = true;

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

    public void PlayButtonClick()
    {
        EnsureSfxSource();
        if (buttonClickClip != null)
        {
            sfxSource.PlayOneShot(buttonClickClip, buttonVolume);
        }
    }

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
        musicSource.spatialBlend = 0f; // 2D para que suene parejo en VR
        musicSource.volume = musicVolume;

        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
        }
    }

    private void Start()
    {
        if (playOnStart && musicSource.clip != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void FadeOutAndStop(float duration = 1.5f)
    {
        if (musicSource == null || !musicSource.isPlaying) return;
        StartCoroutine(FadeOutRoutine(duration));
    }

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

    public void PlayVictorySound()
    {
        EnsureSfxSource();
        if (victoryClip != null)
        {
            sfxSource.PlayOneShot(victoryClip, sfxVolume);
        }
    }

    public void PlayLoseSound()
    {
        EnsureSfxSource();
        if (loseClip != null)
        {
            sfxSource.PlayOneShot(loseClip, sfxVolume);
        }
    }
}