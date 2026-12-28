using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public Camera cam;
    public TextMeshProUGUI promptText;
    public TextMeshProUGUI keyCounterText;
    public int totalKeys = 5;

    private readonly List<int> keys = new List<int>();
    private Highlightable currentHighlight;

    public bool HasKey(int id) => keys.Contains(id);
    public int KeyCount => keys.Count;

    private void Start() => UpdateKeyUI();

    private void Update()
    {
        if (NoteUI.IsReading || NoteUI.WasClosedThisFrame)
        {
            SetHighlight(null);
            ShowPrompt("");
            return;
        }

        Camera activeCamera = cam != null ? cam : Camera.main;
        if (activeCamera == null)
        {
            SetHighlight(null);
            ShowPrompt("");
            return;
        }

        Ray ray = new Ray(activeCamera.transform.position, activeCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            ReadableNote note = hit.collider.GetComponentInParent<ReadableNote>();
            Interactable item = hit.collider.GetComponentInParent<Interactable>();
            Door door = hit.collider.GetComponentInParent<Door>();
            DoorInteract freeDoor = hit.collider.GetComponentInParent<DoorInteract>();

            SetHighlight(hit.collider.GetComponentInParent<Highlightable>());

            if (note != null)
                ShowPrompt(note.GetPrompt());
            else if (item != null)
                ShowPrompt("Press E to pick up " + item.itemName);
            else if (freeDoor != null)
                ShowPrompt(freeDoor.IsOpen() ? "Press E to close" : "Press E to open");
            else if (door != null)
                ShowPrompt(door.IsOpen ? "Door opened" : "Press E to open");
            else
                ShowPrompt("");

            if (note != null && (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0)))
            {
                note.Interact();
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                if (item != null)
                {
                    keys.Add(item.keyID);
                    UpdateKeyUI();
                    item.gameObject.SetActive(false);
                    ShowPrompt("");
                }
                else if (freeDoor != null)
                {
                    freeDoor.ToggleDoor();
                }
                else if (door != null)
                {
                    string message = door.TryOpen(this);
                    Debug.Log(message);
                }
            }
        }
        else
        {
            SetHighlight(null);
            ShowPrompt("");
        }
    }

    private void SetHighlight(Highlightable highlightable)
    {
        if (highlightable == currentHighlight) return;
        if (currentHighlight != null) currentHighlight.SetLookedAt(false);
        currentHighlight = highlightable;
        if (currentHighlight != null) currentHighlight.SetLookedAt(true);
    }

    private void ShowPrompt(string text)
    {
        if (promptText != null) promptText.text = text;
    }

    private void UpdateKeyUI()
    {
        if (keyCounterText != null)
            keyCounterText.text = "Keys: " + keys.Count + "/" + totalKeys;
    }
}
