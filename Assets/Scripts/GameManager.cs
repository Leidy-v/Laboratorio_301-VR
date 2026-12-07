using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Manages the game timer, gem counter, win/lose sequences, and match resets.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Configuración de Coleccionables")]
    [SerializeField] private int totalGemsToCollect = 3;
    private int collectedGems = 0;

    [Header("Configuración de Tiempo")]
    [SerializeField] private float timeRemaining = 130f; // 2 min 10 sec
    [SerializeField] private bool startTimerImmediately = false;
    private bool timerIsRunning = false;
    private bool isGameOverOrWon = false;
    private float initialTimeRemaining;

    [Header("Referencias de UI (HUD)")]
    [SerializeField] private GameObject hudRoot;
    [SerializeField] private TextMeshProUGUI gemCounterText;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Paneles de Fin de Juego")]
    [SerializeField] private GameObject endPanelParent;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    [Header("Efectos de la última gema")]
    [SerializeField] private ParticleSystem finalParticles;
    [SerializeField] private float particlesDuration = 3f;
    [SerializeField] private AudioClip finalSound;

    [Header("Iluminación")]
    [SerializeField] private EmergencyLightsController lightsController;
    [SerializeField] private float postLightRestoreDelay = 4f;
    [SerializeField] private ScreenFlicker[] screenFlickers;
    [SerializeField] private float loseAmbientIntensity = 0f;
    private float initialAmbientIntensity;

    [Header("Audio de Fondo")]
    [SerializeField] private SoundManager soundManager;
    private AudioSource audioSource;

    /// <summary>
    /// Saves the initial match time before starting.
    /// </summary>
    private void Awake()
    {
        initialTimeRemaining = timeRemaining;
        initialAmbientIntensity = RenderSettings.ambientIntensity;
    }

    /// <summary>
    /// Sets up the initial UI, panels, and audio source.
    /// </summary>
    private void Start()
    {
        Time.timeScale = 1f;
        collectedGems = 0;
        isGameOverOrWon = false;
        timerIsRunning = startTimerImmediately;

        UpdateGemUI();
        UpdateTimerUI(timeRemaining);

        if (hudRoot != null) hudRoot.SetActive(startTimerImmediately);
        if (endPanelParent != null) endPanelParent.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    /// <summary>
    /// Starts the timer, activates the HUD, and plays gameplay music.
    /// </summary>
    public void StartGameplay()
    {
        Time.timeScale = 1f;
        isGameOverOrWon = false;
        timerIsRunning = true;

        if (hudRoot != null) hudRoot.SetActive(true);
        if (endPanelParent != null) endPanelParent.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        if (soundManager != null)
        {
            soundManager.PlayGameplayMusic();
        }
    }

    /// <summary>
    /// Resets gems, timer, panels, and starts a new match.
    /// </summary>
    public void ResetMatch()
    {
        StopAllCoroutines();
        Time.timeScale = 1f;
        collectedGems = 0;
        timeRemaining = initialTimeRemaining;
        isGameOverOrWon = false;

        UpdateGemUI();
        UpdateTimerUI(timeRemaining);

        if (finalParticles != null)
        {
            finalParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            finalParticles.gameObject.SetActive(false);
        }

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        RenderSettings.ambientIntensity = initialAmbientIntensity;

        if (lightsController != null)
        {
            lightsController.ResetEmergencyLighting();
        }

        if (screenFlickers != null)
        {
            foreach (ScreenFlicker flicker in screenFlickers)
            {
                if (flicker != null)
                {
                    flicker.ResetFlicker();
                }
            }
        }

        GemMagnetSnap[] allGems = Object.FindObjectsByType<GemMagnetSnap>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (GemMagnetSnap gem in allGems)
        {
            if (gem != null) gem.ResetGem();
        }

        StartGameplay();
    }

    /// <summary>
    /// Pauses or resumes the countdown timer.
    /// </summary>
    public void SetTimerPaused(bool paused)
    {
        if (isGameOverOrWon) return;
        timerIsRunning = !paused;
    }

    /// <summary>
    /// Updates the countdown timer every frame and triggers lose when time runs out.
    /// </summary>
    private void Update()
    {
        if (timerIsRunning && !isGameOverOrWon)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerUI(timeRemaining);
            }
            else
            {
                timeRemaining = 0;
                timerIsRunning = false;
                StartCoroutine(LoseSequenceRoutine());
            }
        }
    }

    /// <summary>
    /// Adds one collected gem and checks if all gems are placed.
    /// </summary>
    public void AddGem()
    {
        if (isGameOverOrWon) return;

        collectedGems++;
        UpdateGemUI();

        Debug.Log("Gema depositada. Total: " + collectedGems + "/" + totalGemsToCollect);

        if (collectedGems >= totalGemsToCollect)
        {
            TriggerWinCondition();
        }
    }

    /// <summary>
    /// Updates the gem counter text on screen.
    /// </summary>
    private void UpdateGemUI()
    {
        if (gemCounterText != null)
        {
            gemCounterText.text = collectedGems + "/" + totalGemsToCollect;
        }
    }

    /// <summary>
    /// Formats and updates the remaining time text on screen.
    /// </summary>
    private void UpdateTimerUI(float timeToDisplay)
    {
        if (timerText != null)
        {
            timeToDisplay += 1f;
            float minutes = Mathf.FloorToInt(timeToDisplay / 60);
            float seconds = Mathf.FloorToInt(timeToDisplay % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    /// <summary>
    /// Activates the win or lose panel and refreshes the canvas.
    /// </summary>
    private void ShowEndPanel(GameObject targetPanel)
    {
        if (endPanelParent != null && !endPanelParent.activeSelf)
        {
            endPanelParent.SetActive(true);
        }

        if (targetPanel != null)
        {
            targetPanel.SetActive(false);
            targetPanel.SetActive(true);
        }

        Canvas.ForceUpdateCanvases();
    }

    /// <summary>
    /// Starts the win sequence when all gems are collected.
    /// </summary>
    private void TriggerWinCondition()
    {
        isGameOverOrWon = true;
        timerIsRunning = false;
        Debug.Log("¡Victoria! Has reactivado el laboratorio.");

        StartCoroutine(WinSequenceRoutine());
    }

    /// <summary>
    /// Plays final effects, restores lighting and screens, and shows the win panel.
    /// </summary>
    private IEnumerator WinSequenceRoutine()
    {
        if (finalParticles != null)
        {
            if (!finalParticles.gameObject.activeInHierarchy)
            {
                finalParticles.gameObject.SetActive(true);
            }
            finalParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            finalParticles.Play(true);
        }

        if (finalSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(finalSound);
        }

        yield return new WaitForSeconds(4f);

        if (finalParticles != null)
        {
            finalParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            finalParticles.gameObject.SetActive(false);
        }

        if (lightsController != null)
        {
            lightsController.RestoreNormalLighting();
        }

        if (screenFlickers != null)
        {
            foreach (ScreenFlicker flicker in screenFlickers)
            {
                if (flicker != null)
                {
                    flicker.StopFlickerNormalState();
                }
            }
        }

        RenderSettings.ambientIntensity = initialAmbientIntensity;

        yield return new WaitForSeconds(postLightRestoreDelay);

        ShowEndPanel(winPanel);

        if (soundManager != null)
        {
            soundManager.FadeOutAndStop(0.5f);
            soundManager.PlayVictorySound();
        }

        yield return null;
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Plays the lose sound, shows the lose panel, and stops the game.
    /// </summary>
    private IEnumerator LoseSequenceRoutine()
    {
        isGameOverOrWon = true;
        Debug.Log("¡Game Over! Se acabó el tiempo.");

        if (soundManager != null)
        {
            soundManager.StopMusic();
            soundManager.PlayLoseSound();
        }

        if (lightsController != null)
        {
            lightsController.TurnOffLights();
        }

        if (screenFlickers != null)
        {
            foreach (ScreenFlicker flicker in screenFlickers)
            {
                if (flicker != null)
                {
                    flicker.TurnOffScreen();
                }
            }
        }

        RenderSettings.ambientIntensity = loseAmbientIntensity;

        ShowEndPanel(losePanel);

        yield return null;
        Time.timeScale = 0f;
    }
}