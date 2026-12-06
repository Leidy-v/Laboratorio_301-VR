using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Configuración de Coleccionables")]
    [SerializeField] private int totalGemsToCollect = 3;
    private int collectedGems = 0;

    [Header("Configuración de Tiempo")]
    [SerializeField] private float timeRemaining = 130f; // 2 min 10 seg
    private bool timerIsRunning = true;

    [Header("Referencias de UI (HUD)")]
    [SerializeField] private TextMeshProUGUI gemCounterText;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Paneles de Fin de Juego")]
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

    [Header("Audio de Fondo")]
    [SerializeField] private SoundManager soundManager;
    private AudioSource audioSource;

    private void Start()
    {
        Time.timeScale = 1f;

        // Inicializar valores al arrancar la escena
        collectedGems = 0;
        UpdateGemUI();

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        // Configurar el AudioSource automáticamente
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (timerIsRunning)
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
                TriggerLoseCondition();
            }
        }
    }

    // Método que se llama cada vez que deposit una gema en el Snap Zone del Núcleo
    public void AddGem()
    {
        collectedGems++;
        UpdateGemUI();

        Debug.Log("Gema depositada. Total: " + collectedGems + "/" + totalGemsToCollect);

        if (collectedGems >= totalGemsToCollect)
        {
            TriggerWinCondition();
        }
    }

    private void UpdateGemUI()
    {
        if (gemCounterText != null)
        {
            gemCounterText.text = collectedGems + "/" + totalGemsToCollect;
        }
    }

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

    private void TriggerWinCondition()
    {
        timerIsRunning = false;
        Debug.Log("¡Victoria! Has reactivado el laboratorio.");

        // En lugar de congelar el juego y abrir el panel de golpe, 
        StartCoroutine(WinSequenceRoutine());
    }

    // Corrutina para manejar los segundos
    IEnumerator WinSequenceRoutine()
    {
        //Activa las partículas 
        if (finalParticles != null)
        {
            if (!finalParticles.gameObject.activeInHierarchy)
            {
                finalParticles.gameObject.SetActive(true);
            }
            finalParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            finalParticles.Play(true);
        }

        //Reproduce sonido 
        if (finalSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(finalSound);
        }

        // Espera 5 segundos sin congelar el juego (para que las partículas corran bien)
        yield return new WaitForSeconds(4f);

        // Apaga y limpia las partículas al cumplirse los segundos
        if (finalParticles != null)
        {
            finalParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            finalParticles.gameObject.SetActive(false);
        }

        // Restaura la iluminación normal al reunirse todas las gemas
        if (lightsController != null)
        {
            lightsController.RestoreNormalLighting();
        }

        // Detiene el parpadeo de las pantallas al ganar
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

        // Espera + segundos tras restaurar la iluminación
        yield return new WaitForSeconds(postLightRestoreDelay);

        // Muestra el panel de victoria
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
        // Baja y detiene la música de fondo y reproduce el sonido de victoria
        if (soundManager != null)
        {
            soundManager.FadeOutAndStop(0.5f);
            soundManager.PlayVictorySound();
        }



        // Congela el juego al final de todo
        Time.timeScale = 0f;
    }

    private void TriggerLoseCondition()
    {
        Debug.Log("¡Game Over! Se acabó el tiempo.");

        if (soundManager != null)
        {
            soundManager.StopMusic();
            soundManager.PlayLoseSound();
        }

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }

        Time.timeScale = 0f; // Congela el juego
    }
}