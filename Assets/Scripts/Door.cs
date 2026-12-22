using UnityEngine;

public class Door : MonoBehaviour
{
    public int requiredKeyID = 1;   // which key opens this door
    public string doorName = "Storage Door";
    public bool isLocked = true;
    private bool isOpen = false;

    // returns message to show the player
    public string TryOpen(PlayerInteract player)
    {
        if (isOpen) return "";

        if (isLocked && !player.HasKey(requiredKeyID))
        {
            return "Locked. You need a key.";
        }

        isLocked = false;
        isOpen = true;
        transform.Rotate(0, 90, 0);   // swing open

        // remove collider so player can walk through
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        return "Door opened!";
    }
}