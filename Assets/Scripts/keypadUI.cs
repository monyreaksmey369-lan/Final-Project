using System.Collections;
using UnityEngine;
using TMPro;

// Put on the Canvas. The keypad screen used by CodeLock.
public class KeypadUI : MonoBehaviour
{
    public static KeypadUI Instance { get; private set; }
    public static bool IsOpen { get; private set; }

    // True only in the frame the keypad closed (stops the same E press from reopening it)
    public static bool WasClosedThisFrame => closedOnFrame == Time.frameCount;
    private static int closedOnFrame = -1;

    [SerializeField] private GameObject panel;      // KeypadPanel (starts INACTIVE)
    [SerializeField] private TMP_Text displayText;  // Display (shows _ _ _ _)
    [SerializeField] private TMP_Text messageText;  // Message (WRONG CODE, ACCESS GRANTED)

    private CodeLock currentLock;
    private string entered = "";
    private int codeLength;
    private int openedOnFrame = -1;
    private bool busy;

    private void Awake()
    {
        if (panel == null || displayText == null || messageText == null)
        {
            Debug.LogError("KeypadUI: assign Panel, Display Text and Message Text.", this);
            enabled = false;
            return;
        }

        Instance = this;
        IsOpen = false;
        panel.SetActive(false);
    }

    private void Update()
    {
        if (!IsOpen || busy) return;
        if (Time.frameCount == openedOnFrame) return;   // ignore the E that opened it

        // Digits from the top row or the numpad
        for (int digit = 0; digit <= 9; digit++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0 + digit) || Input.GetKeyDown(KeyCode.Keypad0 + digit))
                AddDigit(digit);
        }

        if (Input.GetKeyDown(KeyCode.Backspace)) RemoveDigit();
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) Submit();
        if (Input.GetKeyDown(KeyCode.E)) Close();
    }

    public void Open(CodeLock source)
    {
        currentLock = source;
        codeLength = source.CodeLength;
        entered = "";
        busy = false;
        IsOpen = true;
        openedOnFrame = Time.frameCount;

        panel.SetActive(true);
        ShowMessage("", Color.white);
        UpdateDisplay();

        Time.timeScale = 0f;   // freeze the game while typing
    }

    public void Close()
    {
        if (!IsOpen) return;

        panel.SetActive(false);
        IsOpen = false;
        busy = false;
        currentLock = null;
        closedOnFrame = Time.frameCount;
        Time.timeScale = 1f;
    }

    private void AddDigit(int digit)
    {
        if (entered.Length >= codeLength) return;
        entered += digit.ToString();
        ShowMessage("", Color.white);
        UpdateDisplay();
    }

    private void RemoveDigit()
    {
        if (entered.Length == 0) return;
        entered = entered.Substring(0, entered.Length - 1);
        ShowMessage("", Color.white);
        UpdateDisplay();
    }

    private void Submit()
    {
        if (entered.Length < codeLength)
        {
            ShowMessage("Enter all " + codeLength + " digits", Color.white);
            return;
        }

        if (currentLock.IsCorrect(entered))
        {
            ShowMessage("ACCESS GRANTED", new Color(0.55f, 1f, 0.55f));
            StartCoroutine(UnlockAfterDelay(currentLock));
        }
        else
        {
            ShowMessage("WRONG CODE", new Color(1f, 0.35f, 0.35f));
            entered = "";
            UpdateDisplay();
        }
    }

    // Close the keypad first, THEN unlock, so the door swings in normal time
    private IEnumerator UnlockAfterDelay(CodeLock target)
    {
        busy = true;
        yield return new WaitForSecondsRealtime(1.5f);   // real seconds, works while frozen
        Close();
        target.Unlock();
    }

    private void UpdateDisplay()
    {
        string shown = "";
        for (int i = 0; i < codeLength; i++)
        {
            shown += i < entered.Length ? entered[i].ToString() : "_";
            if (i < codeLength - 1) shown += "  ";
        }
        displayText.text = shown;
    }

    private void ShowMessage(string text, Color color)
    {
        messageText.text = text;
        messageText.color = color;
    }
}