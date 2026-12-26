using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public Camera cam;
    public TextMeshProUGUI promptText;     // "Press E" text
    public TextMeshProUGUI keyCounterText; // "Keys: 0/5" text
    public int totalKeys = 5;              // how many keys in the game

    private List<int> keys = new List<int>();

    public bool HasKey(int id) => keys.Contains(id);
    public int KeyCount => keys.Count;

    void Start() => UpdateKeyUI();

    void Update()
    {
        Camera activeCamera = cam != null ? cam : Camera.main;
        if (activeCamera == null)
        {
            ShowPrompt("");
            return;
        }

        Ray ray = new Ray(activeCamera.transform.position, activeCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            Interactable item = hit.collider.GetComponentInParent<Interactable>();
            Door door = hit.collider.GetComponentInParent<Door>();
            DoorInteract freeDoor = hit.collider.GetComponentInParent<DoorInteract>();

            if (item != null)
                ShowPrompt("Press E to pick up " + item.itemName);
            else if (freeDoor != null)
                ShowPrompt(freeDoor.IsOpen() ? "Press E to close" : "Press E to open");
            else if (door != null)
                ShowPrompt(door.IsOpen ? "Door opened" : "Press E to open");
            else
                ShowPrompt("");

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (item != null)
                {
                    keys.Add(item.keyID);
                    UpdateKeyUI();   // ← update counter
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
        else ShowPrompt("");
    }

    void ShowPrompt(string text)
    {
        if (promptText != null) promptText.text = text;
    }

    void UpdateKeyUI()
    {
        if (keyCounterText != null)
            keyCounterText.text = "Keys: " + keys.Count + "/" + totalKeys;
    }
}