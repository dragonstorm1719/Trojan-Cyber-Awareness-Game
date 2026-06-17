using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // PlayerPrefs keys
    private const string TotalCoinsKey = "TotalCoins";
    private const string LevelCoinsKey = "LevelCoins";
    private const string HealthLostKey = "HealthLost";
    private const string RetriesKey = "Retries";
    private const string RetryRestartKey = "RetryRestart";

    [Header("New Game")]
    [SerializeField] private int storySceneBuildIndex = 1;   // Story scene index
    [SerializeField] private int firstLevelBuildIndex = 2;   // First playable level

    [Header("UI")]
    public GameObject gameOverScreen;

    [Header("Game Over Selection")]
    [SerializeField] private GameObject gameOverFirstSelected;

    [Header("Coins UI")]
    public TMP_Text coinText;

    [SerializeField] private bool showTotalCoinsOnHUD = true;

    private int totalCoins = 0;
    private int levelCoins = 0;

    [Header("Level Complete UI")]
    public GameObject levelCompleteScreen;

    [Header("Level Complete Selection")]
    [SerializeField] private GameObject levelCompleteFirstSelected;

    [Header("SFX")]
    public AudioSource sfxSource;
    public AudioClip coinSfx;

    [Header("Background Music")]
    public AudioSource musicSource;
    public AudioClip backgroundMusic;

    // Stats
    private int healthLost = 0;
    private int retries = 0;

    // Guards
    private bool isGameOver = false;
    private bool isLevelComplete = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (levelCompleteScreen != null) levelCompleteScreen.SetActive(false);

        Time.timeScale = 1f;
        ClearSelectedUI();

        bool restartingFromRetry = PlayerPrefs.GetInt(RetryRestartKey, 0) == 1;

        if (SceneManager.GetActiveScene().buildIndex == storySceneBuildIndex)
        {
            if (restartingFromRetry)
            {
                LoadRun();
                PlayerPrefs.SetInt(RetryRestartKey, 0);
                PlayerPrefs.Save();
            }
            else
            {
                ResetRun();
            }
        }
        else
        {
            LoadRun();
        }

        isGameOver = false;
        isLevelComplete = false;

        UpdateCoinUI();
        PlayBackgroundMusic();
    }

    public void StartNewGame()
    {
        PlayerPrefs.SetInt(RetryRestartKey, 0);
        PlayerPrefs.Save();

        ResetRun();
        Time.timeScale = 1f;
        ClearSelectedUI();

        if (storySceneBuildIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(storySceneBuildIndex);
        else
            Debug.LogError("Story scene build index not in Build Settings!");
    }

    private void ResetRun(bool keepRetries = false, bool keepHealthLost = false)
    {
        totalCoins = 0;
        levelCoins = 0;

        if (!keepRetries)
            retries = 0;

        if (!keepHealthLost)
            healthLost = 0;

        SaveCoins();
        SaveStats();
        UpdateCoinUI();
    }

    private void LoadRun()
    {
        totalCoins = PlayerPrefs.GetInt(TotalCoinsKey, 0);
        levelCoins = PlayerPrefs.GetInt(LevelCoinsKey, 0);
        healthLost = PlayerPrefs.GetInt(HealthLostKey, 0);
        retries = PlayerPrefs.GetInt(RetriesKey, 0);
    }

    private void SaveCoins()
    {
        PlayerPrefs.SetInt(TotalCoinsKey, totalCoins);
        PlayerPrefs.SetInt(LevelCoinsKey, levelCoins);
        PlayerPrefs.Save();
    }

    private void SaveStats()
    {
        PlayerPrefs.SetInt(HealthLostKey, healthLost);
        PlayerPrefs.SetInt(RetriesKey, retries);
        PlayerPrefs.Save();
    }

    private void PlayBackgroundMusic()
    {
        if (musicSource == null || backgroundMusic == null) return;

        if (musicSource.clip != backgroundMusic)
            musicSource.clip = backgroundMusic;

        if (!musicSource.isPlaying)
        {
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void AddCoin(int amount = 1)
    {
        amount = Mathf.Max(0, amount);

        levelCoins += amount;
        totalCoins += amount;

        SaveCoins();
        UpdateCoinUI();
        PlaySfx(coinSfx);
    }

    public void AddHealthLost(int amount = 1)
    {
        amount = Mathf.Max(0, amount);

        healthLost += amount;
        SaveStats();
    }

    public int GetHealthLost()
    {
        return healthLost;
    }

    public int GetRetries()
    {
        return retries;
    }

    private void UpdateCoinUI()
    {
        if (coinText == null) return;
        coinText.text = (showTotalCoinsOnHUD ? totalCoins : levelCoins).ToString();
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        SaveStats();
        SaveCoins();

        if (gameOverScreen != null) gameOverScreen.SetActive(true);

        Time.timeScale = 0f;
        if (musicSource != null) musicSource.Pause();

        SelectUI(gameOverFirstSelected);
    }

    public void LevelComplete()
    {
        if (isLevelComplete) return;
        isLevelComplete = true;

        SaveCoins();
        SaveStats();

        if (levelCompleteScreen != null) levelCompleteScreen.SetActive(true);

        Time.timeScale = 0f;
        if (musicSource != null) musicSource.Pause();

        SelectUI(levelCompleteFirstSelected);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        if (musicSource != null) musicSource.UnPause();

        levelCoins = 0;
        SaveCoins();
        ClearSelectedUI();

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextSceneIndex);
        else
            Debug.Log("No more levels!");
    }

    public void TryAgain()
    {
        retries++;
        SaveStats();

        PlayerPrefs.SetInt(RetryRestartKey, 1);
        PlayerPrefs.Save();

        // Reset run progress, but keep retries and health lost
        ResetRun(true, true);

        isGameOver = false;
        isLevelComplete = false;

        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (levelCompleteScreen != null) levelCompleteScreen.SetActive(false);

        Time.timeScale = 1f;
        if (musicSource != null) musicSource.UnPause();

        ClearSelectedUI();

        // Go straight to first playable level instead of story
        if (firstLevelBuildIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(firstLevelBuildIndex);
        else
            Debug.LogError("First level build index not in Build Settings!");
    }

    public void QuitGame()
    {
        PlayerPrefs.SetInt(RetryRestartKey, 0);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        ClearSelectedUI();
        SceneManager.LoadScene(0);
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