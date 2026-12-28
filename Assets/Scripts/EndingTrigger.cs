using UnityEngine;

// Put on an empty object with a Box Collider (Is Trigger ON) in the last room.
public class EndingTrigger : MonoBehaviour
{
    [SerializeField] private EndingSequence ending;

    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        ending.Play();
    }
}