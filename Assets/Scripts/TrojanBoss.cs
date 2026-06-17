using UnityEngine;
using System.Collections.Generic;

public class TrojanBoss : MonoBehaviour
{
    [Header("Refs")]
    private BossHealth bossHealth;

    [Header("Prefabs")]
    public GameObject wormPrefab;
    public GameObject virusPrefab;

    [Header("Spawn Points")]
    public Transform[] wormSpawnPoints;
    public Transform[] virusSpawnPoints;

    [Header("Spawn Control")]
    public int maxEnemiesAlive = 3;

    [Header("Anti-Overlap")]
    public float spawnCheckRadius = 0.6f;
    public LayerMask enemyLayer;
    public int attemptsPerSpawn = 10;
    public float pointReserveTime = 0.25f;

    [Header("Audio")]
    public AudioSource audioSource;          // drag an AudioSource here (on boss)
    public AudioClip bossHurtClip;           // drag your hurt sound here
    public float hurtSoundCooldown = 0.08f;  // prevents spam if multiple hits quickly

    private float nextHurtSoundTime = 0f;

    private int enemiesAlive = 0;
    private float nextSpawnTime = 0f;

    private readonly Dictionary<Transform, float> reservedUntil = new Dictionary<Transform, float>();

    private void Awake()
    {
        bossHealth = GetComponent<BossHealth>();

        // if you forget to assign, try to grab one from the boss
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if (bossHealth != null)
            bossHealth.OnDamaged += HandleBossDamaged;
    }

    private void OnDisable()
    {
        if (bossHealth != null)
            bossHealth.OnDamaged -= HandleBossDamaged;
    }

    private void HandleBossDamaged(int damage, int newHealth)
    {
        if (bossHurtClip == null || audioSource == null) return;

        if (Time.time < nextHurtSoundTime) return;
        nextHurtSoundTime = Time.time + hurtSoundCooldown;

        audioSource.PlayOneShot(bossHurtClip);
    }

    void Update()
    {
        if (bossHealth == null) return;

        float spawnInterval = GetSpawnIntervalByPhase(bossHealth.Phase);

        if (Time.time >= nextSpawnTime)
        {
            nextSpawnTime = Time.time + spawnInterval;
            TrySpawn();
        }
    }

    float GetSpawnIntervalByPhase(int phase)
    {
        if (phase == 1) return 5f;
        if (phase == 2) return 3.5f;
        return 2.5f;
    }

    void TrySpawn()
    {
        if (enemiesAlive >= maxEnemiesAlive) return;

        int phase = bossHealth.Phase;

        if (phase == 1)
        {
            SpawnEnemy(wormPrefab, wormSpawnPoints, 12f);
        }
        else if (phase == 2)
        {
            if (Random.value < 0.6f) SpawnEnemy(wormPrefab, wormSpawnPoints, 12f);
            else SpawnEnemy(virusPrefab, virusSpawnPoints, 10f);
        }
        else
        {
            if (Random.value < 0.5f) SpawnEnemy(wormPrefab, wormSpawnPoints, 10f);
            else SpawnEnemy(virusPrefab, virusSpawnPoints, 8f);
        }
    }

    void SpawnEnemy(GameObject prefab, Transform[] points, float lifetime)
    {
        if (prefab == null || points == null || points.Length == 0) return;

        Transform chosen = null;

        for (int i = 0; i < attemptsPerSpawn; i++)
        {
            Transform p = points[Random.Range(0, points.Length)];
            if (IsPointFree(p))
            {
                chosen = p;
                break;
            }
        }

        if (chosen == null) return;

        ReservePoint(chosen);

        GameObject enemy = Instantiate(prefab, chosen.position, Quaternion.identity);
        enemiesAlive++;

        EnemyLife life = enemy.GetComponent<EnemyLife>();
        if (life == null) life = enemy.AddComponent<EnemyLife>();

        life.lifeTime = lifetime;
        life.OnDespawn += () => enemiesAlive--;
    }

    bool IsPointFree(Transform point)
    {
        if (point == null) return false;

        if (reservedUntil.TryGetValue(point, out float until) && Time.time < until)
            return false;

        Collider2D hit = Physics2D.OverlapCircle(point.position, spawnCheckRadius, enemyLayer);
        return hit == null;
    }

    void ReservePoint(Transform point)
    {
        reservedUntil[point] = Time.time + pointReserveTime;
    }
}
