using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LeaderboardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text leaderboardText;
    [SerializeField] private int mainMenuBuildIndex = 0;

    private string savePath;
    private LeaderboardData leaderboardData = new LeaderboardData();

    private void Start()
    {
        savePath = Path.Combine(Application.persistentDataPath, "leaderboard.json");
        LoadLeaderboard();
        SortLeaderboard();
        DisplayLeaderboard();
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

    private void SortLeaderboard()
    {
        leaderboardData.entries.Sort((a, b) =>
        {
            if (a.healthLost != b.healthLost)
                return a.healthLost.CompareTo(b.healthLost); // lower is better

            if (a.retries != b.retries)
                return a.retries.CompareTo(b.retries); // lower is better

            return b.coins.CompareTo(a.coins); // higher is better
        });
    }

    private void DisplayLeaderboard()
    {
        if (leaderboardText == null) return;

        if (leaderboardData.entries == null || leaderboardData.entries.Count == 0)
        {
            leaderboardText.text = "Leaderboard\n\nNo scores yet.";
            return;
        }

        leaderboardText.text = "Leaderboard\n\n";

        int maxToShow = Mathf.Min(10, leaderboardData.entries.Count);

        for (int i = 0; i < maxToShow; i++)
        {
            LeaderboardEntry entry = leaderboardData.entries[i];

            leaderboardText.text +=
                $"{i + 1}. {entry.playerName} | Health Lost: {entry.healthLost} | Retries: {entry.retries} | Coins: {entry.coins}\n";
        }
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuBuildIndex);
    }
}