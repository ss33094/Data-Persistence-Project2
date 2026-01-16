using UnityEngine;
using System.IO;

public static class PlayerData
{
    public static string PlayerName;
    public static string BestScoreName;
    public static int BestScore;


    [System.Serializable]
    private class HighScoreData
    {
        public int BestScore;
        public string BestScoreName;
    }


    public static string filePath => Application.persistentDataPath + "/highscore.json";


    public static void SaveHighScore()
    {
        HighScoreData data = new HighScoreData
        {
            BestScore = BestScore,
            BestScoreName = BestScoreName
        };

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(filePath, json);
    }


    public static void LoadHighScore()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            HighScoreData data = JsonUtility.FromJson<HighScoreData>(json);
            BestScore = data.BestScore;
            BestScoreName = data.BestScoreName;
        }
        else
        {
            BestScore = 0;
            BestScoreName = "";
        }
    }


}
