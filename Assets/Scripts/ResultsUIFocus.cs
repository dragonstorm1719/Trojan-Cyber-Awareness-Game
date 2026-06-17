using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class ResultsUIFocus : MonoBehaviour
{
    [Header("First Selected")]
    [SerializeField] private TMP_InputField nameInputField;

    private void OnEnable()
    {
        StartCoroutine(SelectInputNextFrame());
    }

    private IEnumerator SelectInputNextFrame()
    {
        yield return null;

        if (EventSystem.current == null || nameInputField == null)
            yield break;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(nameInputField.gameObject);
        nameInputField.ActivateInputField();
    }
}