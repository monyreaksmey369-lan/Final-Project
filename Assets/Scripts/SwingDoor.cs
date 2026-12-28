using System.Collections;
using UnityEngine;

// Put on the hinge: the empty object the door is attached to, placed at the door's edge.
// CodeLock's On Unlocked calls Open().
public class SwingDoor : MonoBehaviour
{
    [Tooltip("Degrees to swing. Use -90 if the door swings into the wall.")]
    [SerializeField] private float openAngle = 90f;

    [SerializeField] private float speed = 1.2f;

    private bool isOpen;

    public void Open()
    {
        Debug.Log("[SwingDoor] Open() called on '" + name + "'", this);

        if (isOpen) return;

        if (!gameObject.activeInHierarchy)
        {
            Debug.LogError("[SwingDoor] '" + name + "' is inactive, so it can't swing. Turn it on.", this);
            return;
        }

        isOpen = true;
        StartCoroutine(Swing());
    }

    private IEnumerator Swing()
    {
        // Turn around the world's up direction, so the door opens
        // correctly even if the hinge object is rotated
        Quaternion start = transform.rotation;
        Quaternion end = Quaternion.AngleAxis(openAngle, Vector3.up) * start;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * speed;
            transform.rotation = Quaternion.Slerp(start, end, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.rotation = end;
    }
}