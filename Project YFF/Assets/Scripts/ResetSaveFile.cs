using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetSaveFile : MonoBehaviour
{
    public void ResetSave()
    {
        SaveManager.gameData = new GameData();
        SaveManager.SaveGame();
        SceneManager.LoadScene("MainMenu");
    }
}
