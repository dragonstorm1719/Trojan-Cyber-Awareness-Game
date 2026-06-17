using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject howToPlayScreen;
    public GameObject creditScreen;
    public GameObject leaderboardScreen;

    [Header("Main Menu Buttons")]
    public GameObject playButton;
    public GameObject howToPlayButton;
    public GameObject creditsButton;
    public GameObject leaderboardButton;
    public GameObject quitButton;

    [Header("Panel Back Buttons")]
    public GameObject howToPlayBackButton;
    public GameObject creditsBackButton;
    public GameObject leaderboardBackButton;

    [Header("Start Scene")]
    [SerializeField] private int storySceneBuildIndex = 1;

    private const string TotalCoinsKey = "TotalCoins";
    private const string LevelCoinsKey = "LevelCoins";
    private const string HealthLostKey = "HealthLost";
    private const string RetriesKey = "Retries";
    private const string RetryRestartKey = "RetryRestart";

    private void Start()
    {
        SelectButton(playButton);
    }

    private void Update()
    {
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null)
        {
            if (leaderboardScreen != null && leaderboardScreen.activeSelf && leaderboardBackButton != null)
            {
                SelectButton(leaderboardBackButton);
            }
            else if (creditScreen != null && creditScreen.activeSelf && creditsBackButton != null)
            {
                SelectButton(creditsBackButton);
            }
            else if (howToPlayScreen != null && howToPlayScreen.activeSelf && howToPlayBackButton != null)
            {
                SelectButton(howToPlayBackButton);
            }
            else if (playButton != null)
            {
                SelectButton(playButton);
            }
        }
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt(TotalCoinsKey, 0);
        PlayerPrefs.SetInt(LevelCoinsKey, 0);
        PlayerPrefs.SetInt(HealthLostKey, 0);
        PlayerPrefs.SetInt(RetriesKey, 0);
        PlayerPrefs.SetInt(RetryRestartKey, 0);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene(storySceneBuildIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ShowHowToPlay()
    {
        if (howToPlayScreen != null)
            howToPlayScreen.SetActive(true);

        SelectButton(howToPlayBackButton);
    }

    public void HideHowToPlay()
    {
        if (howToPlayScreen != null)
            howToPlayScreen.SetActive(false);

        SelectButton(howToPlayButton);
    }

    public void ShowCredits()
    {
        if (creditScreen != null)
            creditScreen.SetActive(true);

        SelectButton(creditsBackButton);
    }

    public void HideCredits()
    {
        if (creditScreen != null)
            creditScreen.SetActive(false);

        SelectButton(creditsButton);
    }

    public void ShowLeaderboard()
    {
        if (leaderboardScreen != null)
            leaderboardScreen.SetActive(true);

        SelectButton(leaderboardBackButton);
    }

    public void HideLeaderboard()
    {
        if (leaderboardScreen != null)
            leaderboardScreen.SetActive(false);

        SelectButton(leaderboardButton);
    }

    private void SelectButton(GameObject button)
    {
        if (button == null || EventSystem.current == null) return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }
}