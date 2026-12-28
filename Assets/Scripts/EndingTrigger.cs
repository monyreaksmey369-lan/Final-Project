using UnityEngine;

// Put on an empty object in the last room. Starts the ending when the player
// stands inside the red box in the Scene view. No collider needed.
public class EndingTrigger : MonoBehaviour
{
    [Tooltip("Leave empty to find the EndingSequence on the Canvas automatically.")]
    [SerializeField] private EndingSequence ending;

    [Tooltip("Size of the zone in meters. Its center is this object's position.")]
    [SerializeField] private Vector3 zoneSize = new Vector3(3f, 3f, 3f);

    [Tooltip("Draw the zone as a red box in the Scene view.")]
    [SerializeField] private bool showZone = true;

    private bool triggered;
    private Transform player;

    private void Start()
    {
        if (ending == null)
            ending = FindFirstObjectByType<EndingSequence>();

        if (ending == null)
            Debug.LogError("EndingTrigger: no EndingSequence found. Add it to the Canvas.", this);

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;
        else
            Debug.LogError("EndingTrigger: no object tagged 'Player' found.", this);
    }

    private void Update()
    {
        if (triggered || player == null) return;

        if (IsInsideZone(player.position))
        {
            triggered = true;
            Debug.Log("EndingTrigger: player entered, starting ending.", this);

            if (ending != null)
                ending.Play();
        }
    }

    private bool IsInsideZone(Vector3 worldPosition)
    {
        // Convert the player's position into this object's local space
        Vector3 local = transform.InverseTransformPoint(worldPosition);
        Vector3 half = zoneSize * 0.5f;

        return Mathf.Abs(local.x) <= half.x
            && Mathf.Abs(local.y) <= half.y
            && Mathf.Abs(local.z) <= half.z;
    }

    private void OnDrawGizmos()
    {
        if (!showZone) return;

        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.25f);
        Gizmos.DrawCube(Vector3.zero, zoneSize);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(Vector3.zero, zoneSize);

        Gizmos.matrix = oldMatrix;
    }
}