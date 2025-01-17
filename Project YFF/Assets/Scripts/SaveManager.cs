using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LevelData
{
    public bool levelCompleted;
    public string bestTime;
}

public class GameData
{
    public Dictionary<string, LevelData> levels = new Dictionary<string, LevelData>();
}

public class SaveManager : MonoBehaviour
{
    private static string saveFilePath => Path.Combine(Application.persistentDataPath, "gameSave.json");

    public static GameData gameData = new GameData();

    public static void SaveGame()
    {
        print("Saveing");
        string json = JsonConvert.SerializeObject(gameData);
        File.WriteAllText(saveFilePath, json); // Write JSON to file
    }

    public static void LoadGame()
    {
        if (File.Exists(saveFilePath) && !string.IsNullOrEmpty(File.ReadAllText(saveFilePath)))
        {
            string json = File.ReadAllText(saveFilePath); // Read JSON from file
            gameData = JsonConvert.DeserializeObject<GameData>(json);
        }
        else
        {
            gameData = new GameData(); // Initialize with empty data
        }
    }
}
