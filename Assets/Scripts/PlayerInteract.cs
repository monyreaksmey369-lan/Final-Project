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
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            Interactable item = hit.collider.GetComponent<Interactable>();
            Door door = hit.collider.GetComponent<Door>();

            if (item != null)
                ShowPrompt("Press E to pick up " + item.itemName);
            else if (door != null)
                ShowPrompt("Press E to open");
            else
                ShowPrompt("");

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (item != null)
                {
                    keys.Add(item.keyID);
                    UpdateKeyUI();   // ← update counter
                    hit.collider.gameObject.SetActive(false);
                    ShowPrompt("");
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