using UnityEngine;

/// <summary>
/// Makes monitor screens flicker during emergency mode and restores them on win.
/// </summary>
public class ScreenFlicker : MonoBehaviour
{
    [SerializeField] private Renderer screenRenderer;
    [SerializeField] private int materialIndex = 0;
    [Range(0.05f, 1f)]
    [SerializeField] private float minBrightness = 0.35f;
    [Range(0.1f, 1.5f)]
    [SerializeField] private float maxBrightness = 1.0f;
    [SerializeField] private float flickerSpeed = 12f;

    private Material targetMaterial;
    private Color originalBaseColor;
    private bool isFlickering = true;

    /// <summary>
    /// Gets the screen material and stores its original base color.
    /// </summary>
    private void Awake()
    {
        if (screenRenderer == null) screenRenderer = GetComponent<Renderer>();
        if (screenRenderer != null && screenRenderer.materials.Length > materialIndex)
        {
            targetMaterial = screenRenderer.materials[materialIndex];

            if (targetMaterial.HasProperty("_BaseColor"))
            {
                originalBaseColor = targetMaterial.GetColor("_BaseColor");
            }
            else if (targetMaterial.HasProperty("_Color"))
            {
                originalBaseColor = targetMaterial.GetColor("_Color");
            }
            else
            {
                originalBaseColor = Color.white;
            }
        }
    }

    /// <summary>
    /// Updates the screen brightness flicker every frame while active.
    /// </summary>
    private void Update()
    {
        if (!isFlickering || targetMaterial == null) return;

        float noise = Mathf.PerlinNoise(Time.unscaledTime * flickerSpeed, 0f);
        float factor = Mathf.Lerp(minBrightness, maxBrightness, noise);
        ApplyColorFactor(factor);
    }

    /// <summary>
    /// Stops the flicker effect and restores the original screen brightness.
    /// </summary>
    public void StopFlickerNormalState()
    {
        isFlickering = false;
        ApplyColorFactor(1f);
    }

    /// <summary>
    /// Restarts screen flickering for a new match.
    /// </summary>
    public void ResetFlicker()
    {
        isFlickering = true;
    }

    /// <summary>
    /// Turns off the screen brightness when the player loses the match.
    /// </summary>
    public void TurnOffScreen()
    {
        isFlickering = false;
        ApplyColorFactor(0f);
    }

    /// <summary>
    /// Multiplies the original screen color by the given brightness factor.
    /// </summary>
    private void ApplyColorFactor(float factor)
    {
        Color finalColor = originalBaseColor * factor;
        finalColor.a = originalBaseColor.a;

        if (targetMaterial.HasProperty("_BaseColor"))
        {
            targetMaterial.SetColor("_BaseColor", finalColor);
        }
        else if (targetMaterial.HasProperty("_Color"))
        {
            targetMaterial.SetColor("_Color", finalColor);
        }
    }
}