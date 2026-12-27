using UnityEngine;
using UnityEngine.Events;

public class ReadableNote : MonoBehaviour
{
    [Header("Note Content")]
    [SerializeField] private string title = "Crumpled Note";
    [TextArea(5, 20)]
    [SerializeField] private string noteText = "Write what the note says here...";

    [Header("Events")]
    public UnityEvent onRead;   // optional: paper sound, scare trigger, etc.

    public string GetPrompt() => "Read Note [E]";

    // Called by PlayerInteract when E is pressed while looking at this note.
    // Does NOT destroy the note, so players can read it again.
    public void Interact()
    {
        if (NoteUI.Instance == null)
        {
            Debug.LogError($"Cannot open {name}: no NoteUI is active in the scene.", this);
            return;
        }

        if (NoteUI.IsReading) return;

        NoteUI.Instance.Open(title, noteText, this);
        onRead?.Invoke();
    }
}