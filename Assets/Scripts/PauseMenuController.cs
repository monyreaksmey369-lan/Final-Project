using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject pausePanel;

    [Header("Optional Scripts to Disable While Paused")]
    [SerializeField] private Behaviour[] disableWhilePaused;

    [Header("Scenes")]
    [SerializeField] private int startMenuBuildIndex = 0;

    private bool isPaused;

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (GameOverController.Instance != null && GameOverController.Instance.IsGameOver)
            return;

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (GameOverController.Instance != null && GameOverController.Instance.IsGameOver)
            return;

        if (isPaused) return;

        isPaused = true;
        SetScriptsEnabled(false);

        if (pausePanel != null) pausePanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);

        Time.timeScale = 1f;
        SetScriptsEnabled(true);

        // Lock cursor back for FPS gameplay if your look script expects it
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToStartMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(startMenuBuildIndex);
    }

    private void SetScriptsEnabled(bool enabled)
    {
        if (disableWhilePaused == null) return;

        foreach (Behaviour script in disableWhilePaused)
        {
            if (script != null) script.enabled = enabled;
        }
    }
}