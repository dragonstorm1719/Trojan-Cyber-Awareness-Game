using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    [Header("UI Hearts (left to right)")]
    public Image[] hearts; // size = 3

    [Header("Damage Feedback")]
    public float invincibilityTime = 1f;
    public float knockbackForce = 6f;
    public int blinkCount = 4;

    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    private void Awake()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        UpdateHeartsUI();
    }

    public void TakeDamage(int amount, Transform damageSource)
    {
        if (isInvincible) return;

        int oldHealth = currentHealth;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        int actualHealthLost = oldHealth - currentHealth;

        if (actualHealthLost > 0 && GameManager.Instance != null)
        {
            GameManager.Instance.AddHealthLost(actualHealthLost);
        }

        UpdateHeartsUI();

        // Knockback
        ApplyKnockback(damageSource);

        // Visual feedback
        StartCoroutine(DamageFlash());

        if (currentHealth <= 0)
        {
            GameManager.Instance.GameOver();
        }
    }

    public void TakeDamage(int amount)
    {
        TakeDamage(amount, transform);
    }

    private void ApplyKnockback(Transform source)
    {
        Vector2 direction = (transform.position - source.position).normalized;
        rb.linearVelocity = Vector2.zero; // reset existing movement
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
    }

    private IEnumerator DamageFlash()
    {
        isInvincible = true;

        for (int i = 0; i < blinkCount; i++)
        {
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(invincibilityTime / (blinkCount * 2));

            spriteRenderer.color = Color.clear;
            yield return new WaitForSeconds(invincibilityTime / (blinkCount * 2));
        }

        spriteRenderer.color = Color.white;
        isInvincible = false;
    }

    private void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = i < currentHealth;
        }
    }
}