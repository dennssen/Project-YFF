using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetSaveFile : MonoBehaviour
{
    public void ResetSave()
    {
        SaveManager.LoadGame();
        GameData currentSave = SaveManager.gameData;
        foreach (LevelData level in currentSave.levels.Values)
        {
            level.levelCompleted = false;
        }
        SaveManager.SaveGame();
        SessionData.LevelIndex = -1;
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("MainMenu");
    }
}
