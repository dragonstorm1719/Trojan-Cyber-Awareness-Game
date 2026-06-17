using UnityEngine;

public class WormTrigger : MonoBehaviour
{
    private Worm wormAI;

    void Start()
    {
        wormAI = GetComponentInParent<Worm>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            wormAI.StartChase(other.transform);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            wormAI.StopChase();
        }
    }
}
