using UnityEngine;
using UnityEngine.Events;

// Put on the office safe. Press E to open the keypad.
public class CodeLock : MonoBehaviour
{
    [Tooltip("The correct code. Its length sets how many digits the keypad asks for.")]
    [SerializeField] private string correctCode = "1987";

    [SerializeField] private string prompt = "Press E to enter code";

    [Tooltip("Runs once after the correct code. Link the last door's SwingDoor > Open here.")]
    public UnityEvent onUnlocked;

    private bool solved;

    public int CodeLength => correctCode.Length;

    public string GetPrompt() => solved ? "" : prompt;

    // Called by PlayerInteract when E is pressed on the safe
    public void Interact()
    {
        if (solved) return;

        if (KeypadUI.Instance == null)
        {
            Debug.LogError("No KeypadUI found. Add the KeypadUI script to the Canvas.", this);
            return;
        }

        KeypadUI.Instance.Open(this);
    }

    // Called by KeypadUI to check what the player typed
    public bool IsCorrect(string attempt) => attempt == correctCode;

    // Called by KeypadUI after the keypad has closed
    public void Unlock()
    {
        if (solved) return;
        solved = true;
        onUnlocked?.Invoke();
    }
}