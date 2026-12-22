using UnityEngine;

public class Door : MonoBehaviour
{
    public bool isLocked = true;
    private bool isOpen = false;

    public void TryOpen(PlayerInteract player)
    {
        if (isOpen) return;

        if (isLocked && !player.hasKey)
        {
            Debug.Log("The door is locked. Find a key!");
            return;
        }

        isLocked = false;
        isOpen = true;
        Debug.Log("Door opened!");
        transform.Rotate(0, 90, 0); // simple swing open
    }
}