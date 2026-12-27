using UnityEngine;
using TMPro;

// Put this on the Player. Shows "Read Note [E]" when you're close to a note.
public class NoteReader : MonoBehaviour
{
    [SerializeField] private TMP_Text promptText;   // drag the "Press E" text here

    private bool promptShownLastFrame;

    // LateUpdate runs after PlayerInteract's Update, so this has the final say on the prompt
    private void LateUpdate()
    {
        bool wasShown = promptShownLastFrame;
        promptShownLastFrame = false;

        // Show nothing while reading, or in the frame a note was closed
        if (NoteUI.IsReading || NoteUI.WasClosedThisFrame) return;

        // If a key or door is already showing its own prompt, that one wins
        bool otherPromptShowing = promptText.text != "" && promptText.text != ReadableNote.Prompt;
        if (otherPromptShowing) return;

        ReadableNote note = ReadableNote.GetNearest(transform.position);

        if (note == null)
        {
            // We walked away from the note, so hide the prompt
            if (promptText.text == ReadableNote.Prompt)
                promptText.text = "";
            return;
        }

        promptText.text = ReadableNote.Prompt;
        promptShownLastFrame = true;

        // Only open once the prompt has been showing for a frame.
        // This stops a key pickup in the same frame from also opening a note.
        if (wasShown && Input.GetKeyDown(KeyCode.E))
            note.Interact();
    }
}