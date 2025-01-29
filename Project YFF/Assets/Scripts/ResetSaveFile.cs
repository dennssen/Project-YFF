using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetSaveFile : MonoBehaviour
{
    public void ResetSave()
    {
        Time.timeScale = 1.0f;
        SaveManager.gameData = new GameData();
        SaveManager.SaveGame();
        SessionData.LevelIndex = -1;
        SceneManager.LoadScene("MainMenu");
    }
}
