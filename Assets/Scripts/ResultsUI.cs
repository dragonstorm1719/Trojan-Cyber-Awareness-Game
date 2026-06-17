using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ResultsUI : MonoBehaviour
{
    public LeaderboardSender leaderboardSender;

    private const string TotalCoinsKey = "TotalCoins";
    private const string HealthLostKey = "HealthLost";
    private const string RetriesKey = "Retries";

    [Header("Stats Text")]
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text healthLostText;
    [SerializeField] private TMP_Text retriesText;

    [Header("Name Input")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private TMP_Text warningText;

    [Header("Menu")]
    [SerializeField] private int mainMenuBuildIndex = 0;

    private string savePath;
    private LeaderboardData leaderboardData = new LeaderboardData();
    private bool hasSavedScore = false;

    private void Start()
    {
        savePath = Path.Combine(Application.persistentDataPath, "leaderboard.json");

        int coins = PlayerPrefs.GetInt(TotalCoinsKey, 0);
        int healthLost = PlayerPrefs.GetInt(HealthLostKey, 0);
        int retries = PlayerPrefs.GetInt(RetriesKey, 0);

        if (coinsText != null) coinsText.text = "Total Coins: " + coins;
        if (healthLostText != null) healthLostText.text = "Health Lost: " + healthLost;
        if (retriesText != null) retriesText.text = "Tried Again: " + retries;

        if (warningText != null)
            warningText.text = "";

        if (nameInputField != null)
            nameInputField.text = "";

        LoadLeaderboard();
    }

    public void SaveScore()
    {
        if (hasSavedScore) return;

        string playerName = nameInputField != null ? nameInputField.text.Trim() : "";

        if (string.IsNullOrEmpty(playerName))
        {
            if (warningText != null)
                warningText.text = "Please enter your name";
            return;
        }

        if (warningText != null)
            warningText.text = "";

        hasSavedScore = true;

        int coins = PlayerPrefs.GetInt(TotalCoinsKey, 0);
        int healthLost = PlayerPrefs.GetInt(HealthLostKey, 0);
        int retries = PlayerPrefs.GetInt(RetriesKey, 0);

        LeaderboardEntry newEntry = new LeaderboardEntry(playerName, healthLost, retries, coins);
        leaderboardData.entries.Add(newEntry);

        SortLeaderboard();

        if (leaderboardData.entries.Count > 10)
        {
            leaderboardData.entries.RemoveRange(10, leaderboardData.entries.Count - 10);
        }

        SaveLeaderboard();

        if (leaderboardSender != null)
        {
            leaderboardSender.SendScore(playerName, coins, healthLost, retries);
        }
        else
        {
            Debug.LogWarning("LeaderboardSender is not assigned!");
        }

        Time.timeScale = 1f;
        StartCoroutine(LoadMenuAfterDelay());
    }

    private IEnumerator LoadMenuAfterDelay()
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(mainMenuBuildIndex);
    }

    private void SortLeaderboard()
    {
        leaderboardData.entries.Sort((a, b) =>
        {
            if (a.healthLost != b.healthLost)
                return a.healthLost.CompareTo(b.healthLost);

            if (a.retries != b.retries)
                return a.retries.CompareTo(b.retries);

            return b.coins.CompareTo(a.coins);
        });
    }

    private void SaveLeaderboard()
    {
        string json = JsonUtility.ToJson(leaderboardData, true);
        File.WriteAllText(savePath, json);
    }

    private void LoadLeaderboard()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            leaderboardData = JsonUtility.FromJson<LeaderboardData>(json);

            if (leaderboardData == null)
                leaderboardData = new LeaderboardData();
        }
        else
        {
            leaderboardData = new LeaderboardData();
        }
    }
}