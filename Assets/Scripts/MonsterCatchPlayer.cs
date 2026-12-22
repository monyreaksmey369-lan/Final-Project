using UnityEngine;

public class MonsterCatchPlayer : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    private bool caughtPlayer;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[Catch] Trigger with: {other.name} (tag: {other.tag})");
        TryCatch(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"[Catch] Collision with: {collision.gameObject.name} (tag: {collision.gameObject.tag})");
        TryCatch(collision.gameObject);
    }

    private void TryCatch(GameObject target)
    {
        if (caughtPlayer) return;

        if (target.CompareTag(playerTag) || target.GetComponentInParent<Transform>()?.CompareTag(playerTag) == true)
        {
            caughtPlayer = true;
            if (GameOverController.Instance != null)
            {
                GameOverController.Instance.TriggerGameOver();
            }
        }
    }
}