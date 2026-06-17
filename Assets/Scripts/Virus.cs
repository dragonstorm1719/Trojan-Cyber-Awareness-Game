using UnityEngine;

public class Virus : MonoBehaviour
{
    private Transform player;
    private Animator animator;
    private float originalScaleX;

    [Header("Attack")]
    public GameObject spitPrefab;
    public Transform firePoint;
    public float attackCooldown = 2.5f;   // slower attacks
    public float windUpTime = 0.3f;       // small delay before shot (optional)

    private bool playerInRange = false;
    private float nextAttackTime = 0f;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        originalScaleX = transform.localScale.x;
    }

    void Update()
    {
        if (playerInRange && player != null)
        {
            HandleFlip();

            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                animator.SetTrigger("Attack"); // plays attack once

                // Spawn spit slightly into the animation (so it matches the frame)
                // Invoke(nameof(SpawnSpit), windUpTime);
            }
        }
    }

    // Called by trigger
    public void StartAttack(Transform target)
    {
        player = target;
        playerInRange = true;
    }

    public void StopAttack()
    {
        playerInRange = false;
        player = null;
        CancelInvoke(nameof(SpawnSpit));
    }

    private void HandleFlip()
    {
        if (player == null) return;

        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(-originalScaleX, transform.localScale.y, transform.localScale.z);
        else
            transform.localScale = new Vector3(originalScaleX, transform.localScale.y, transform.localScale.z);
    }

    public void SpawnSpit()
    {
        if (spitPrefab == null || firePoint == null || player == null) return;

        GameObject spit = Instantiate(spitPrefab, firePoint.position, Quaternion.identity);

        Vector3 aimPoint = player.position + Vector3.up * 0.5f; // aim at chest
        Vector2 direction = (aimPoint - firePoint.position).normalized;

        VirusSpit spitScript = spit.GetComponent<VirusSpit>();
        if (spitScript != null)
            spitScript.SetDirection(direction);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        spit.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
