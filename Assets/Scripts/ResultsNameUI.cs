using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ResultsNameUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button saveButton;
    [SerializeField] private TMP_Text warningText;

    private void Start()
    {
        if (nameInputField != null)
            nameInputField.onValueChanged.AddListener(OnNameChanged);

        RefreshButtonState();
    }

    private void OnDestroy()
    {
        if (nameInputField != null)
            nameInputField.onValueChanged.RemoveListener(OnNameChanged);
    }

    private void OnNameChanged(string value)
    {
        RefreshButtonState();
    }

    private void RefreshButtonState()
    {
        if (nameInputField == null || saveButton == null) return;

        bool hasName = !string.IsNullOrWhiteSpace(nameInputField.text);
        saveButton.interactable = hasName;

        if (warningText != null && hasName)
            warningText.text = "";
    }

    public void SelectSaveButton()
    {
        if (EventSystem.current == null || saveButton == null || !saveButton.interactable)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(saveButton.gameObject);
    }
}