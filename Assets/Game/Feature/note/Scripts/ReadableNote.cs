using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ReadableNote : MonoBehaviour
{
    // The text shown when you're close enough to read
    public const string Prompt = "Read Note [E / Click]";

    // Every note in the scene adds itself to this list
    private static readonly List<ReadableNote> allNotes = new List<ReadableNote>();

    [Header("Note Content")]
    [SerializeField] private string title = "Crumpled Note";
    [TextArea(5, 20)]
    [SerializeField] private string noteText = "Write what the note says here...";

    [Header("Reading Distance")]
    [Tooltip("How close (in meters) the player must be to see the prompt. Bigger = easier.")]
    [SerializeField] private float readRange = 1.5f;

    [Header("Events")]
    public UnityEvent onRead;

    private void OnEnable()  { allNotes.Add(this); }
    private void OnDisable() { allNotes.Remove(this); }

    public string GetPrompt() => Prompt;

    public void Interact()
    {
        if (NoteUI.IsReading) return;
        if (NoteUI.Instance == null)
        {
            Debug.LogError($"Cannot open {name}: no NoteUI is active in the scene.", this);
            return;
        }

        NoteUI.Instance.Open(title, noteText, this);
        onRead?.Invoke();
    }

    // Returns the closest note within reach of 'position', or null if none
    public static ReadableNote GetNearest(Vector3 position)
    {
        ReadableNote best = null;
        float bestDistance = float.MaxValue;

        foreach (ReadableNote note in allNotes)
        {
            float distance = note.DistanceTo(position);

            if (distance <= note.readRange && distance < bestDistance)
            {
                bestDistance = distance;
                best = note;
            }
        }
        return best;
    }

    // Distance along the floor (height ignored). Huge number if on another floor.
    private float DistanceTo(Vector3 position)
    {
        if (Mathf.Abs(transform.position.y - position.y) > 2.5f)
            return float.MaxValue;

        return Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(position.x, position.z));
    }
}