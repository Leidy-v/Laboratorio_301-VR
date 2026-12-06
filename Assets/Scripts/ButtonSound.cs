using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    [SerializeField] private SoundManager soundManager;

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