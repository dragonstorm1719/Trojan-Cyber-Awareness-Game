using UnityEngine;

public class LevelCompleteTrigger : MonoBehaviour
{
    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        if (GameManager.Instance != null)
            GameManager.Instance.LevelComplete();
    }
}
