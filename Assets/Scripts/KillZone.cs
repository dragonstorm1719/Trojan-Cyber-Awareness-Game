using UnityEngine;

public class KillZone : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerRespawn pr = other.GetComponent<PlayerRespawn>();
        if (pr != null)
        {
            pr.Respawn(respawnPoint.position);
        }
    }
}
