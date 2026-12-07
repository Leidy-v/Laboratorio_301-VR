using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Plays a click sound when the UI button is pressed.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    [SerializeField] private SoundManager soundManager;

    /// <summary>
    /// Finds the SoundManager and connects the button click listener.
    /// </summary>
    private void Awake()
    {
        if (soundManager == null)
        {
            soundManager = FindFirstObjectByType<SoundManager>();
        }

        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (soundManager != null)
            {
                soundManager.PlayButtonClick();
            }
        });
    }
}