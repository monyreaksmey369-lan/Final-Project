using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public Camera cam;
    public TextMeshProUGUI promptText;   // drag UI text here

    private List<int> keys = new List<int>();   // keys player owns

    public bool HasKey(int id) => keys.Contains(id);

    void Update()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            Interactable item = hit.collider.GetComponent<Interactable>();
            Door door = hit.collider.GetComponent<Door>();

            // ---- SHOW PROMPT WHEN LOOKING ----
            if (item != null)
                ShowPrompt("Press E to pick up " + item.itemName);
            else if (door != null)
                ShowPrompt("Press E to open");
            else
                ShowPrompt("");

            // ---- PRESS E ----
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (item != null)
                {
                    keys.Add(item.keyID);
                    Debug.Log("Picked up: " + item.itemName);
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
        else
        {
            ShowPrompt("");
        }
    }

    void ShowPrompt(string text)
    {
        if (promptText != null)
            promptText.text = text;
    }
}