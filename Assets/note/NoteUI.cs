using UnityEngine;
using TMPro;

public class NoteUI : MonoBehaviour
{
    public static NoteUI Instance { get; private set; }
    public static bool IsReading { get; private set; }

    // True only during the frame the note was closed
    public static bool WasClosedThisFrame => closedOnFrame == Time.frameCount;
    private static int closedOnFrame = -1;

    [SerializeField] private GameObject panel;     // NotePanel (starts INACTIVE)
    [SerializeField] private TMP_Text titleText;   // TitleText
    [SerializeField] private TMP_Text bodyText;    // BodyText

    private int openedOnFrame = -1;

    private void Awake()
    {
        if (panel == null || titleText == null || bodyText == null)
        {
            Debug.LogError("Assign the note panel, title text, and body text in the Inspector.", this);
            enabled = false;
            return;
        }

        Instance = this;
        IsReading = false;
        panel.SetActive(false);
    }

    private void Update()
    {
        if (!IsReading) return;
        if (Time.frameCount == openedOnFrame) return;   // ignore the E that opened it

        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape))
            Close();
    }

    public void Open(string title, string body, ReadableNote source)
    {
        titleText.text = title;
        bodyText.text = body;
        panel.SetActive(true);

        IsReading = true;
        openedOnFrame = Time.frameCount;
        Time.timeScale = 0f;   // freeze the game while reading
    }

    public void Close()
    {
        panel.SetActive(false);
        IsReading = false;
        closedOnFrame = Time.frameCount;
        Time.timeScale = 1f;
    }
}