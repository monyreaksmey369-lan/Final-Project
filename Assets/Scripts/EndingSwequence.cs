using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Put on the Canvas. EndingTrigger calls Play().
public class EndingSequence : MonoBehaviour
{
    [Header("Screen")]
    [SerializeField] private CanvasGroup fadeGroup;   // EndingPanel (black, full screen)
    [SerializeField] private TMP_Text lineText;       // EndingText

    [Header("Story (edit these in the Inspector)")]
    [SerializeField] private string[] lines =
    {
        "The room is cold. Someone is sitting in the corner.",
        "She looks up. She has been waiting here a very long time.",
        "She whispers: \"You came back for me.\"",
        "Behind you, the door closes by itself.\nThe lights never came back on by themselves."
    };

    [Header("Timing (seconds)")]
    [SerializeField] private float fadeTime = 2f;
    [SerializeField] private float lineTime = 3.5f;

    [Header("After the text")]
    [Tooltip("Scene to load after the ending. Leave empty to show THE END and quit on a key press.")]
    [SerializeField] private string nextScene = "";

    private bool playing;

    private void Awake()
    {
        if (fadeGroup == null || lineText == null)
        {
            Debug.LogError("EndingSequence: assign Fade Group and Line Text.", this);
            enabled = false;
            return;
        }

        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = false;
        lineText.text = "";
    }

    public void Play()
    {
        if (playing) return;
        playing = true;
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        Time.timeScale = 0f;   // freeze the world; this coroutine uses real time

        fadeGroup.blocksRaycasts = true;
        yield return Fade(0f, 1f, fadeTime);

        foreach (string line in lines)
        {
            lineText.text = line;
            yield return new WaitForSecondsRealtime(lineTime);
        }

        if (!string.IsNullOrEmpty(nextScene))
        {
            Time.timeScale = 1f;   // the next scene must not start frozen
            SceneManager.LoadScene(nextScene);
            yield break;
        }

        lineText.text = "THE END\n\nPress any key to quit";
        yield return new WaitForSecondsRealtime(3f);
        while (!Input.anyKeyDown) yield return null;

        Quit();
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        fadeGroup.alpha = to;
    }

    private void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}