using UnityEngine;
using System.Collections;

public class WormInfoTrigger : MonoBehaviour
{
    public GameObject wormInfoText;

    private void Start()
    {
        wormInfoText.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StopAllCoroutines();
            StartCoroutine(ShowText());
        }
    }

    private IEnumerator ShowText()
    {
        wormInfoText.SetActive(true);
        yield return new WaitForSeconds(3f);
        wormInfoText.SetActive(false);
    }
}