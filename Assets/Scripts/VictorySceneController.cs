using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class VictorySceneController : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text statusText;
    public GameObject nextButton;

    [Header("Visuals")]
    public GameObject[] virusObjects;
    public GameObject firewallLocked;
    public GameObject firewallUnlocked;

    private void Start()
    {
        if (nextButton != null)
            nextButton.SetActive(false);

        if (firewallUnlocked != null)
            firewallUnlocked.SetActive(false);

        ClearSelectedUI();

        if (statusText != null)
            statusText.text = "Unlocking Firewall...";

        Invoke(nameof(WipeViruses), 3f);
    }

    private void WipeViruses()
    {
        foreach (GameObject virus in virusObjects)
        {
            if (virus != null)
                Destroy(virus);
        }

        if (firewallLocked != null)
            firewallLocked.SetActive(false);

        if (firewallUnlocked != null)
            firewallUnlocked.SetActive(true);

        if (statusText != null)
            statusText.text = "System Secured";

        Invoke(nameof(ShowNextButton), 2f);
    }

    private void ShowNextButton()
    {
        if (nextButton != null)
        {
            nextButton.SetActive(true);
            StartCoroutine(SelectButtonNextFrame());
        }
    }

    private IEnumerator SelectButtonNextFrame()
    {
        yield return null;

        if (EventSystem.current != null && nextButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(nextButton);
        }
    }

    private void ClearSelectedUI()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }
}