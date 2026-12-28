using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EscapeCutsceneController : MonoBehaviour
{
    [Header("Timing")]
    public float delayBeforeFade = 5f;
    public float fadeDuration = 1.5f;
    public float lineDisplayTime = 3f;
    public float lineFadeDuration = 0.6f;

    [Header("UI References")]
    public Image fadeImage;
    public TMP_Text cutsceneText;
    public GameObject endButtonsPanel;

    [Header("Cutscene Lines")]
    [TextArea(2, 4)]
    public string[] cutsceneLines =
    {
        "You pushed open the final door...",
        "The footsteps behind you finally stopped.",
        "You made it out of the asylum."
    };

    [Header("Scenes")]
    public string gameplaySceneName = "Main_hornor";
    public string mainMenuSceneName = "StartMenu";

    [Header("Optional Gameplay Lock")]
    public Behaviour[] componentsToDisableOnEnd; // e.g., player movement, look, MonsterTracker

    private bool isTriggered;

    private void Awake()
    {
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
            fadeImage.gameObject.SetActive(false);
        }

        if (cutsceneText != null)
        {
            cutsceneText.alpha = 0f;
            cutsceneText.gameObject.SetActive(false);
        }

        if (endButtonsPanel != null)
        {
            endButtonsPanel.SetActive(false);
        }
    }

    public void StartEndSequence()
    {
        if (isTriggered) return;
        isTriggered = true;
        StartCoroutine(EndSequenceRoutine());
    }

    private IEnumerator EndSequenceRoutine()
    {
        // 1. Wait 5 seconds in the end room
        yield return new WaitForSecondsRealtime(delayBeforeFade);

        // Lock player/monster controls if assigned
        foreach (Behaviour comp in componentsToDisableOnEnd)
        {
            if (comp != null) comp.enabled = false;
        }

        // 2. Fade screen to black
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);
            yield return StartCoroutine(FadeImageAlpha(0f, 1f, fadeDuration));
        }

        // 3. Text-only cutscene
        if (cutsceneText != null && cutsceneLines.Length > 0)
        {
            cutsceneText.gameObject.SetActive(true);

            foreach (string line in cutsceneLines)
            {
                cutsceneText.text = line;
                yield return StartCoroutine(FadeTextAlpha(0f, 1f, lineFadeDuration));
                yield return new WaitForSecondsRealtime(lineDisplayTime);
                yield return StartCoroutine(FadeTextAlpha(1f, 0f, lineFadeDuration));
            }

            cutsceneText.gameObject.SetActive(false);
        }

        // 4. Show Play Again / Main Menu and unlock cursor
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (endButtonsPanel != null)
        {
            endButtonsPanel.SetActive(true);
        }
    }

    private IEnumerator FadeImageAlpha(float from, float to, float duration)
    {
        float elapsed = 0f;
        Color color = fadeImage.color;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(from, to, elapsed / duration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = to;
        fadeImage.color = color;
    }

    private IEnumerator FadeTextAlpha(float from, float to, float duration)
    {
        float elapsed = 0f;
        cutsceneText.alpha = from;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            cutsceneText.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        cutsceneText.alpha = to;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}