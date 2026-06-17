using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class FinalSceneUI : MonoBehaviour
{
    [Header("UI Selection")]
    [SerializeField] private GameObject firstSelectedButton;

    private void Start()
    {
        SelectUI(firstSelectedButton);
    }

    public void NextScene()
    {
        ClearSelectedUI();

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("No next scene found.");
        }
    }

    private void SelectUI(GameObject buttonToSelect)
    {
        if (EventSystem.current == null || buttonToSelect == null) return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(buttonToSelect);
    }

    private void ClearSelectedUI()
    {
        if (EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
    }
}