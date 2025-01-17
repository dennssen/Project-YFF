using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MothershipManager : MonoBehaviour
{
    [SerializeField]
    private GameObject exitDoor;

    
    public int gameStage = 0;
    public int nextLevel = 1;

    // Start is called before the first frame update
    void Start()
    {
        CalculateGameState();
    }

    // Update is called once per frame
    void Update()
    {
        if (SessionData.LevelIndex != -1)
        {
            exitDoor.SetActive(false);
        }
    }

    private void CalculateGameState()
    {
        SaveManager.LoadGame();
        Dictionary<string, LevelData> levels = SaveManager.gameData.levels;
        if (UtilityClass.IsBetween(levels.Count, 0, 3))
        {
            gameStage = 1;
        }
        else if (UtilityClass.IsBetween(levels.Count, 4, 6))
        {
            gameStage = 2;
        }
        foreach (LevelData level in levels.Values)
        {
            if (level.levelCompleted)
            {
                nextLevel += 1;
            }
            else
            {
                break;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("OpenSpace");
        }
    }
}
