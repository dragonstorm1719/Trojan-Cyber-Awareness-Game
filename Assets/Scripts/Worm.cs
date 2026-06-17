using UnityEngine;

public class Worm : MonoBehaviour
{
    public float moveSpeed = 2f;

    private Transform player;
    private Animator animator;
    private bool chasing = false;
    private bool isMoving;

    private float originalScaleX;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        originalScaleX = transform.localScale.x;
    }

    void Update()
    {
        HandleAnimations();

        if (!chasing || player == null) return;

        // Direction to player
        Vector2 direction = (player.position - transform.position).normalized;

        // Move
        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);

        // Flip depending on player position
        HandleFlip();
    }

    public void StartChase(Transform target)
    {
        isMoving = true;
        player = target;
        chasing = true;
    }

    public void StopChase()
    {
        isMoving = false;
        chasing = false;
        player = null;
    }

    private void HandleAnimations()
    {
        animator.SetBool("isMoving", isMoving);
    }

    private void HandleFlip()
    {
        if (player == null) return;

        // Player on the left
        if (player.position.x > transform.position.x)
        {
            transform.localScale = new Vector3(-originalScaleX, transform.localScale.y, transform.localScale.z);
        }
        // Player on the right
        else
        {
            transform.localScale = new Vector3(originalScaleX, transform.localScale.y, transform.localScale.z);
        }
    }
}
