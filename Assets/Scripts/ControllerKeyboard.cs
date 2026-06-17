using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class ControllerKeyboard : MonoBehaviour
{
    [Header("Input Target")]
    [SerializeField] private TMP_InputField targetInputField;
    [SerializeField] private TMP_Text warningText;

    [Header("Buttons")]
    [SerializeField] private Button saveButton;
    [SerializeField] private GameObject firstSelectedButton;

    [Header("Settings")]
    [SerializeField] private int maxCharacters = 12;

    private void Start()
    {
        if (targetInputField != null)
        {
            targetInputField.text = "";
            targetInputField.characterLimit = maxCharacters;
        }

        if (warningText != null)
            warningText.text = "";

        RefreshSaveButton();
        StartCoroutine(SelectFirstButtonNextFrame());
    }

    private IEnumerator SelectFirstButtonNextFrame()
    {
        yield return null;

        if (EventSystem.current != null && firstSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }

    public void AddCharacter(string character)
    {
        if (targetInputField == null || string.IsNullOrEmpty(character))
            return;

        if (targetInputField.text.Length >= maxCharacters)
            return;

        targetInputField.text += character;
        targetInputField.caretPosition = targetInputField.text.Length;

        if (warningText != null)
            warningText.text = "";

        RefreshSaveButton();
    }

    public void AddSpace()
    {
        if (targetInputField == null)
            return;

        string current = targetInputField.text;

        if (current.Length == 0 || current.Length >= maxCharacters)
            return;

        if (current.EndsWith(" "))
            return;

        targetInputField.text += " ";
        targetInputField.caretPosition = targetInputField.text.Length;

        RefreshSaveButton();
    }

    public void Backspace()
    {
        if (targetInputField == null)
            return;

        string current = targetInputField.text;

        if (string.IsNullOrEmpty(current))
            return;

        targetInputField.text = current.Substring(0, current.Length - 1);
        targetInputField.caretPosition = targetInputField.text.Length;

        RefreshSaveButton();
    }

    public void ClearName()
    {
        if (targetInputField == null)
            return;

        targetInputField.text = "";
        targetInputField.caretPosition = 0;

        RefreshSaveButton();
    }

    public bool HasValidName()
    {
        if (targetInputField == null)
            return false;

        return !string.IsNullOrWhiteSpace(targetInputField.text);
    }

    public string GetTrimmedName()
    {
        if (targetInputField == null)
            return "";
        return targetInputField.text.Trim();
    }

    public void SelectSaveButton()
    {
        if (EventSystem.current == null || saveButton == null || !saveButton.interactable)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(saveButton.gameObject);
    }

    private void RefreshSaveButton()
    {
        if (saveButton == null)
            return;

        saveButton.interactable = HasValidName();
    }
}