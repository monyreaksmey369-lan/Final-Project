using UnityEngine;

public class EndRoomTrigger : MonoBehaviour
{
    public string playerTag = "Player";
    public EscapeCutsceneController cutsceneController;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        if (cutsceneController != null)
        {
            cutsceneController.StartEndSequence();
        }
    }
}