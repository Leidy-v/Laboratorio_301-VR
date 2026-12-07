using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controls the main menu, instructions panel, pause menu, restart, and exit actions.
/// </summary>
public class MenuManager : MonoBehaviour
{
    [Header("Referencias de Flujo")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private GameObject startMenuPanel;
    [SerializeField] private GameObject gameplayContentRoot;

    [Header("Paneles de Menús")]
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject endGamePanel;

    private bool isPaused = false;

    /// <summary>
    /// Shows the start menu first and hides gameplay panels when the scene begins.
    /// </summary>
    private void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (startMenuPanel != null) startMenuPanel.SetActive(true);
        if (gameplayContentRoot != null) gameplayContentRoot.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (endGamePanel != null) endGamePanel.SetActive(false);
    }

    /// <summary>
    /// Opens the how to play panel.
    /// </summary>
    public void OpenHowToPlay()
    {
        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Closes the how to play panel.
    /// </summary>
    public void CloseHowToPlay()
    {
        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Hides the start menu and starts the game in the same scene.
    /// </summary>
    public void StartGameInCurrentScene()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (startMenuPanel != null) startMenuPanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (endGamePanel != null) endGamePanel.SetActive(false);
        if (gameplayContentRoot != null) gameplayContentRoot.SetActive(true);

        if (gameManager != null)
        {
            gameManager.StartGameplay();
        }
    }

    /// <summary>
    /// Closes the application or stops play mode in Unity Editor.
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    /// <summary>
    /// Switches between paused and unpaused states.
    /// </summary>
    public void TogglePause()
    {
        if (isPaused) ResumeGame();
        else PauseGame();
    }

    /// <summary>
    /// Pauses the game and displays the pause menu.
    /// </summary>
    public void PauseGame()
    {
        isPaused = true;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        if (gameManager != null) gameManager.SetTimerPaused(true);
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Resumes the game and hides the pause menu.
    /// </summary>
    public void ResumeGame()
    {
        isPaused = false;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (gameManager != null) gameManager.SetTimerPaused(false);
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Restarts the match directly without returning to the main menu.
    /// </summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (startMenuPanel != null) startMenuPanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (endGamePanel != null) endGamePanel.SetActive(true);
        if (gameplayContentRoot != null) gameplayContentRoot.SetActive(true);

        if (gameManager != null)
        {
            gameManager.ResetMatch();
        }
    }

    /// <summary>
    /// Returns to the start menu panel and plays the menu music.
    /// </summary>
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (endGamePanel != null) endGamePanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (gameplayContentRoot != null) gameplayContentRoot.SetActive(false);
        if (startMenuPanel != null) startMenuPanel.SetActive(true);

        if (gameManager != null)
        {
            gameManager.SetTimerPaused(true);
        }
        if (soundManager != null)
        {
            soundManager.PlayMenuMusic();
        }
    }
}