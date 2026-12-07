using System.Collections;
using UnityEngine;

/// <summary>
/// Controls emergency light flickering and restores normal lighting when the player wins.
/// </summary>
public class EmergencyLightsController : MonoBehaviour
{
    [Header("Luces de Emergencia (Point / Spot Lights)")]
    [SerializeField] private Light[] emergencyLights;

    [Header("Estado de Emergencia (Intermitente)")]
    [SerializeField] private Color emergencyColor = new Color(1f, 0.25f, 0.1f);
    [SerializeField] private float minIntensity = 0.15f;
    [SerializeField] private float maxIntensity = 2.5f;
    [SerializeField] private float flickerSpeed = 12f;
    [Tooltip("True = parpadeo tipo falla/emergencia")]
    [SerializeField] private bool erraticFlicker = true;

    [Header("Estado Normal (Energía Restaurada)")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private float normalIntensity = 3.0f;
    [SerializeField] private float transitionDuration = 0.4f;

    private bool isEmergencyActive = true;
    private float noiseOffset;
    private Coroutine transitionRoutine;

    /// <summary>
    /// Initializes random flicker offset and sets the emergency color.
    /// </summary>
    private void Awake()
    {
        noiseOffset = Random.Range(0f, 100f);
        ApplyEmergencyColor();
    }

    /// <summary>
    /// Updates the flickering intensity of the emergency lights each frame.
    /// </summary>
    private void Update()
    {
        if (!isEmergencyActive || emergencyLights == null) return;

        float factor = GetFlickerFactor();

        for (int i = 0; i < emergencyLights.Length; i++)
        {
            Light lightComp = emergencyLights[i];
            if (lightComp == null) continue;

            lightComp.color = emergencyColor;
            lightComp.intensity = Mathf.Lerp(minIntensity, maxIntensity, factor);
        }
    }

    /// <summary>
    /// Calculates the current flicker intensity factor.
    /// </summary>
    private float GetFlickerFactor()
    {
        float t = Time.unscaledTime * flickerSpeed;

        if (erraticFlicker)
        {
            float noise = Mathf.PerlinNoise(noiseOffset, t);
            float spike = Mathf.Sin(t * 2.7f) * Mathf.Cos(t * 5.1f);
            return Mathf.Clamp01((noise * 0.75f) + ((spike + 1f) * 0.5f * 0.25f));
        }

        return (Mathf.Sin(t) + 1f) * 0.5f;
    }

    /// <summary>
    /// Applies the red emergency color to all lights.
    /// </summary>
    private void ApplyEmergencyColor()
    {
        if (emergencyLights == null) return;

        for (int i = 0; i < emergencyLights.Length; i++)
        {
            if (emergencyLights[i] != null)
            {
                emergencyLights[i].color = emergencyColor;
            }
        }
    }

    /// <summary>
    /// Starts the transition back to normal lighting when the game is won.
    /// </summary>
    public void RestoreNormalLighting()
    {
        if (!isEmergencyActive) return;

        isEmergencyActive = false;

        if (transitionRoutine != null)
        {
            StopCoroutine(transitionRoutine);
        }

        transitionRoutine = StartCoroutine(TransitionToNormalRoutine());
    }

    /// <summary>
    /// Smoothly changes lights from emergency state to normal white lighting.
    /// </summary>
    private IEnumerator TransitionToNormalRoutine()
    {
        if (emergencyLights == null || emergencyLights.Length == 0) yield break;

        Color[] startColors = new Color[emergencyLights.Length];
        float[] startIntensities = new float[emergencyLights.Length];

        for (int i = 0; i < emergencyLights.Length; i++)
        {
            if (emergencyLights[i] != null)
            {
                startColors[i] = emergencyLights[i].color;
                startIntensities[i] = emergencyLights[i].intensity;
            }
        }

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, transitionDuration);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float smoothT = 1f - Mathf.Pow(1f - t, 2f);

            for (int i = 0; i < emergencyLights.Length; i++)
            {
                Light lightComp = emergencyLights[i];
                if (lightComp == null) continue;

                lightComp.color = Color.Lerp(startColors[i], normalColor, smoothT);
                lightComp.intensity = Mathf.Lerp(startIntensities[i], normalIntensity, smoothT);
            }

            yield return null;
        }

        for (int i = 0; i < emergencyLights.Length; i++)
        {
            if (emergencyLights[i] != null)
            {
                emergencyLights[i].color = normalColor;
                emergencyLights[i].intensity = normalIntensity;
            }
        }
    }

    /// <summary>
    /// Resets emergency lights back to flickering emergency mode on match restart.
    /// </summary>
    public void ResetEmergencyLighting()
    {
        if (transitionRoutine != null)
        {
            StopCoroutine(transitionRoutine);
            transitionRoutine = null;
        }

        isEmergencyActive = true;
        noiseOffset = Random.Range(0f, 100f);
        ApplyEmergencyColor();

        if (emergencyLights != null)
        {
            for (int i = 0; i < emergencyLights.Length; i++)
            {
                if (emergencyLights[i] != null)
                {
                    emergencyLights[i].intensity = minIntensity;
                }
            }
        }
    }

    /// <summary>
    /// Turns off emergency lights when the player loses the match.
    /// </summary>
    public void TurnOffLights()
    {
        isEmergencyActive = false;

        if (transitionRoutine != null)
        {
            StopCoroutine(transitionRoutine);
            transitionRoutine = null;
        }

        if (emergencyLights == null) return;

        for (int i = 0; i < emergencyLights.Length; i++)
        {
            if (emergencyLights[i] != null)
            {
                emergencyLights[i].intensity = 0f;
            }
        }
    }
}