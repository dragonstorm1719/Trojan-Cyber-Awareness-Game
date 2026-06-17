using UnityEngine;
using UnityEngine.EventSystems;

public class GamePad : MonoBehaviour
{
    public GameObject firstButton;

    private void OnEnable()
    {
        StartCoroutine(SelectFirstButton());
    }

    private System.Collections.IEnumerator SelectFirstButton()
    {
        yield return null;
        yield return null;

        if (EventSystem.current != null && firstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstButton);
        }
    }

    private void Update()
    {
        if (EventSystem.current != null &&
            EventSystem.current.currentSelectedGameObject == null &&
            firstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(firstButton);
        }
    }
}