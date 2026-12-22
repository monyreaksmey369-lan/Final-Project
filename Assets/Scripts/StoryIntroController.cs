using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StoryIntroController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject storyPanel;
    [SerializeField] private CanvasGroup storyCanvasGroup;

    [Header("Dialogue UI")]
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float displayDuration = 5f;

    [Header("Story Lines")]
    [TextArea(2, 4)]
    [SerializeField]
    private string[] storyLines = new string[]
    {
        "A missing child was last seen in a mansion, abandoned since 1998...",
        "People say something still walks the halls at night.",
        "Investigate the mansion. Find the child. Don't let IT catch you."
    };

    [Header("Scene")]
    [SerializeField] private int gameplaySceneBuildIndex = 1;

    private Coroutine sequenceCoroutine;

    private void Start()
    {
        if (storyPanel != null) storyPanel.SetActive(false);
        if (menuPanel != null) menuPanel.SetActive(true);
    }

    // Hook this to your Start Menu's PLAY button
    public void StartStory()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (storyPanel != null) storyPanel.SetActive(true);

        if (storyCanvasGroup == null && storyPanel != null)
        {
            storyCanvasGroup = storyPanel.GetComponent<CanvasGroup>();
        }

        if (sequenceCoroutine != null) StopCoroutine(sequenceCoroutine);
        sequenceCoroutine = StartCoroutine(PlayStorySequence());
    }

    private IEnumerator PlayStorySequence()
    {
        for (int i = 0; i < storyLines.Length; i++)
        {
            dialogueText.text = storyLines[i];

            // Fade in
            yield return StartCoroutine(FadeCanvasGroup(0f, 1f, fadeDuration));

            // Stay visible for 5 seconds
            yield return new WaitForSeconds(displayDuration);

            // Fade out
            yield return StartCoroutine(FadeCanvasGroup(1f, 0f, fadeDuration));
        }

        LoadGameplay();
    }

    private IEnumerator FadeCanvasGroup(float startAlpha, float endAlpha, float duration)
    {
        if (storyCanvasGroup == null) yield break;

        float elapsed = 0f;
        storyCanvasGroup.alpha = startAlpha;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            storyCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }

        storyCanvasGroup.alpha = endAlpha;
    }

    private void LoadGameplay()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(gameplaySceneBuildIndex);
    }
}