using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimulationsController : MonoBehaviour
{
    [Tooltip("Needs to be in correct order")]
    [SerializeField] private GameObject[] levelObjects;
    private bool anySimulations = false;
    // Start is called before the first frame update
    void Start()
    {
        SaveManager.LoadGame();
        EnableLevels();
        if (!anySimulations)
        {
            gameObject.SetActive(false);
        }
    }

    private void EnableLevels()
    {
        print("ran");
        int i = 0;
        GameData currentGameData = SaveManager.gameData;
        foreach (LevelData level in currentGameData.levels.Values)
        {
            if (level.levelCompleted)
            {
                print(i);
                anySimulations = true;
            }
            levelObjects[i].SetActive(level.levelCompleted);
            i++;
        }
    }
}
