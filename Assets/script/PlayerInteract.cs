using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public Camera cam;
    public bool hasKey = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactDistance))
            {
                // 1. Try to pick up a key
                Interactable item = hit.collider.GetComponent<Interactable>();
                if (item != null)
                {
                    Debug.Log("Picked up: " + item.itemName);
                    hasKey = true;
                    hit.collider.gameObject.SetActive(false);
                    return;
                }

                // 2. Try to open a door
                Door door = hit.collider.GetComponent<Door>();
                if (door != null)
                {
                    door.TryOpen(this);
                }
            }
        }
    }
}