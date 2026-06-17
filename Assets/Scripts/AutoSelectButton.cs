using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class AutoSelectButton : MonoBehaviour
{
    [SerializeField] private GameObject buttonToSelect;

    private void OnEnable()
    {
        StartCoroutine(SelectButtonNextFrame());
    }

    private IEnumerator SelectButtonNextFrame()
    {
        yield return null;

        if (EventSystem.current != null && buttonToSelect != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(buttonToSelect);
        }
    }
}