using UnityEngine;

public class VirusAnimationEvent : MonoBehaviour
{
    private Virus virus;
    private void Awake()
    {
        virus = GetComponentInParent<Virus>();
    }

    private void SpawnSpit()
    {
        virus.SpawnSpit();
    }
}
