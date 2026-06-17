using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private int fallDamage = 1;

    private Rigidbody2D rb;
    private PlayerHealth health;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<PlayerHealth>();
    }

    public void Respawn(Vector3 respawnPos)
    {
        if (health != null)
        {
            // pass this transform as damage source (works with your TakeDamage signature)
            health.TakeDamage(fallDamage, transform);
        }

        // stop movement then teleport
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        transform.position = respawnPos;
    }
}
