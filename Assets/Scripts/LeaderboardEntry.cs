[System.Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public int healthLost;
    public int retries;
    public int coins;

    public LeaderboardEntry(string playerName, int healthLost, int retries, int coins)
    {
        this.playerName = playerName;
        this.healthLost = healthLost;
        this.retries = retries;
        this.coins = coins;
    }
}