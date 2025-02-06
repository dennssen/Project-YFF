using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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
        int i = 0;
        GameData currentGameData = SaveManager.gameData;
        foreach (KeyValuePair<string, LevelData> level in currentGameData.levels)
        {
            if (level.Value.levelCompleted && int.TryParse(level.Key, out i))
            {
                i--;
                anySimulations = true;
                Button levelButton = levelObjects[i].transform.GetChild(0).GetComponent<Button>();
                levelButton.interactable = true;
            }
            i++;
        }
    }
}
