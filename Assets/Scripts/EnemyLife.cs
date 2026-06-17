using System;
using UnityEngine;

public class EnemyLife : MonoBehaviour
{
    public float lifeTime = 12f;
    public Action OnDespawn;

    private void Start()
    {
        Invoke(nameof(Despawn), lifeTime);
    }

    public void Despawn()
    {
        OnDespawn?.Invoke();
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        CancelInvoke();
    }
}
