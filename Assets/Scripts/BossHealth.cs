using System;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public int Phase { get; private set; } = 1;

    // Fires when damage is taken (amount, newHealth)
    public event Action<int, int> OnDamaged;

    // Fires when boss dies
    public event Action OnDied;

    private void Awake()
    {
        currentHealth = maxHealth;
        UpdatePhase();
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;
        if (amount <= 0) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnDamaged?.Invoke(amount, currentHealth);

        UpdatePhase();

        if (currentHealth <= 0)
        {
            Debug.Log("Boss defeated!");
            OnDied?.Invoke();
            GameManager.Instance.LevelComplete();
        }
    }

    private void UpdatePhase()
    {
        float hp = (float)currentHealth / maxHealth;

        if (hp <= 0.3f) Phase = 3;
        else if (hp <= 0.7f) Phase = 2;
        else Phase = 1;
    }
}
