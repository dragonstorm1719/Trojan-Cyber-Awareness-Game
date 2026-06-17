using UnityEngine;

public class BossTerminal : MonoBehaviour, IInteractable
{
    [Header("Boss")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private int damage = 10;

    [Header("Cooldown")]
    [SerializeField] private float cooldownTime = 30f;

    [Header("Visuals")]
    [SerializeField] private Color inactiveColor = Color.gray;
    [SerializeField] private Color activeColor = Color.green;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;   // add AudioSource on terminal
    [SerializeField] private AudioClip zapClip;         // terminal zap sound

    private SpriteRenderer spriteRenderer;
    private bool canUse;
    private float cooldownTimer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        if (spriteRenderer == null)
            Debug.LogError("BossTerminal: No SpriteRenderer found.");
    }

    private void Start()
    {
        ActivateTerminal();
    }

    private void Update()
    {
        if (!canUse)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f) ActivateTerminal();
        }
    }

    public void Interact()
    {
        if (!canUse) return;

        if (bossHealth == null)
        {
            Debug.LogError("BossTerminal: BossHealth not assigned!");
            return;
        }

        // Play zap immediately (feels responsive)
        if (audioSource != null && zapClip != null)
            audioSource.PlayOneShot(zapClip);

        bossHealth.TakeDamage(damage);
        DeactivateTerminal();
    }

    private void ActivateTerminal()
    {
        canUse = true;
        spriteRenderer.color = activeColor;
    }

    private void DeactivateTerminal()
    {
        canUse = false;
        cooldownTimer = cooldownTime;
        spriteRenderer.color = inactiveColor;
    }
}
