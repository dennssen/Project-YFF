using System.Collections.Generic;
using System.Linq;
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
    
    public int nextLevel = 1;

    [Space]
    [Header("Environment")]
    public Transform player;
    public Transform pål;
    public Transform Commander;
    public Transform playerInitialize;
    public Transform[] pålPlaces;
    public Transform[] commanderPlaces;

    [HideInInspector]
    public string CurrentObjective;

    // Start is called before the first frame update
    void Start()
    {
        CalculateGameState();
        PlaceEnvironment();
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
            Character pålCharacter = pål.GetComponent<Character>();
            pålCharacter.missionGiver = true;
            CurrentObjective = "Talk to Pål";
        }
        else if (UtilityClass.IsBetween(nextLevel, 4, 6))
        {
            Character commanderCharacter = Commander.GetComponent<Character>();
            commanderCharacter.missionGiver = true;
            CurrentObjective = "Talk to Commander";
        }
    }

    private void PlaceEnvironment()
    {
        if (nextLevel == 1)
        {
            player.position = playerInitialize.position;
        }

        if (!UtilityClass.IsBetween(nextLevel, 3, 6))
        {
            Commander.gameObject.SetActive(false);
        }

        if (nextLevel - 1 <= pålPlaces.Length && pålPlaces[nextLevel - 1] != null)
        {
            pål.position = pålPlaces[nextLevel - 1].position;
        }

        if (nextLevel - 1 <= commanderPlaces.Length && commanderPlaces[nextLevel - 1] != null)
        {
            Commander.position = commanderPlaces[nextLevel - 1].position;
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
