using UnityEngine;

public class VirusTrigger : MonoBehaviour
{
    private Virus virusAI;

    void Start()
    {
        virusAI = GetComponentInParent<Virus>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            virusAI.StartAttack(other.transform);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            virusAI.StopAttack();
        }
    }
}
