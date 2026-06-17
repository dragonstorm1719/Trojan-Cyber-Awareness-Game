using UnityEngine;

using System.Collections;
using UnityEngine.Networking;

[System.Serializable]
public class ScoreData
{
    public string name;
    public int coins;
    public int healthLost;
    public int retries;
}

public class LeaderboardSender : MonoBehaviour
{
    private string url = "http://localhost:3000/api/scores";

    public void SendScore(string playerName, int coins, int healthLost, int retries)
    {
        ScoreData data = new ScoreData
        {
            name = playerName,
            coins = coins,
            healthLost = healthLost,
            retries = retries
        };

        string json = JsonUtility.ToJson(data);
        StartCoroutine(PostScore(json));
    }

    IEnumerator PostScore(string json)
    {
        UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Score sent successfully!");
        }
        else
        {
            Debug.LogError("Error sending score: " + request.error);
        }
    }
}