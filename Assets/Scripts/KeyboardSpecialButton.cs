using UnityEngine;

public class KeyboardSpecialButton : MonoBehaviour
{
    public enum SpecialKeyType
    {
        Space,
        Backspace,
        Clear,
        SaveSelect
    }

    [SerializeField] private ControllerKeyboard keyboard;
    [SerializeField] private SpecialKeyType keyType;

    public void PressSpecialKey()
    {
        if (keyboard == null)
            return;

        switch (keyType)
        {
            case SpecialKeyType.Space:
                keyboard.AddSpace();
                break;

            case SpecialKeyType.Backspace:
                keyboard.Backspace();
                break;

            case SpecialKeyType.Clear:
                keyboard.ClearName();
                break;

            case SpecialKeyType.SaveSelect:
                keyboard.SelectSaveButton();
                break;
        }
    }
}