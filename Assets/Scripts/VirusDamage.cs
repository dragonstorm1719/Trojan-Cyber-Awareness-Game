using System.Collections;
using UnityEngine;

public class VirusDamage : MonoBehaviour
{
    public int damage = 1;
    public float damageCooldown = 1f;

    private bool canDamage = true;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamage(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision.collider);
    }

    private void TryDamage(Collider2D other)
    {
        if (!canDamage) return;
        if (!other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null) return;

        health.TakeDamage(damage, transform);
        StartCoroutine(Cooldown());
    }

    private IEnumerator Cooldown()
    {
        canDamage = false;
        yield return new WaitForSeconds(damageCooldown);
        canDamage = true;
    }
}
