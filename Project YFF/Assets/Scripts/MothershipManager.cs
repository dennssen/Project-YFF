using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MothershipManager : MonoBehaviour
{
    [SerializeField]
    private GameObject exitDoor;

    [SerializeField] private GameObject settingsScreen;
    [SerializeField] private GameObject optionsSection;
    [SerializeField] private GameObject pauseSection;
    [SerializeField] private LevelSelector levelSelector;
    public GameObject playerHUD;
    [HideInInspector] public bool inOptions;
    
    public int gameStage = 0;
    public int nextLevel = 1;

    [HideInInspector]
    public string CurrentObjective;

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

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleOptions();
        }
    }

    public void LeaveGame()
    {
        SessionData.LevelIndex = -1;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartMothership()
    {
        SessionData.LevelIndex = -1;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Mothership");
    }

    private void CalculateGameState()
    {
        SaveManager.LoadGame();
        Dictionary<string, LevelData> levels = SaveManager.gameData.levels;
        for (int i = 1; i < levels.Count + 2; i++)
        {
            if (levels.TryGetValue(i.ToString(), out LevelData levelData))
            {
                if (levelData.levelCompleted)
                {
                    continue;
                }
                nextLevel = i;
                break;
            }
            else
            {
                nextLevel = i;
            }
        }
        if (UtilityClass.IsBetween(nextLevel, 1, 3))
        {
            CurrentObjective = "Talk to Pål";
            gameStage = 1;
        }
        else if (UtilityClass.IsBetween(nextLevel, 4, 6))
        {
            CurrentObjective = "Talk to Commander";
            gameStage = 2;
        }
    }
    public void ToggleOptions()
    {
        if (settingsScreen.activeSelf)
        {
            settingsScreen.SetActive(false);
            optionsSection.SetActive(false);
            pauseSection.SetActive(true);
            inOptions = false;
            if (levelSelector.inLevelSelector)
            {
                playerHUD.SetActive(false);
                levelSelector.levelSelectorScreen.SetActive(true);
            }
            else
            {
                playerHUD.SetActive(true);
                Time.timeScale = 1f;
            }
        }
        else
        {
            Time.timeScale = 0f;
            inOptions = true;
            playerHUD.SetActive(false);
            settingsScreen.SetActive(true);
            if (levelSelector.inLevelSelector)
            {
                levelSelector.levelSelectorScreen.SetActive(false);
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
