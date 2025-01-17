using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    private Stopwatch stopwatch = new Stopwatch();
    public GameObject player;
    private bool extractSection = false;

    [Space]
    [Tooltip("The time in seconds for the ship to explode after destorying the core")]
    public float CoreTime;
    [Space]

    // Canvas
    public GameObject PreStartScreen;
    public GameObject PlayerInfoScreen;
    public GameObject PostGameScreen;

    [HideInInspector]
    public string BestTime;
    [HideInInspector]
    public string ElapsedTime;
    [HideInInspector]
    public string CoreTimer;

    private void CheckForPreviousSave()
    {
        string currentLevel = SceneManager.GetActiveScene().name;
        if (!SaveManager.gameData.levels.ContainsKey(currentLevel))
        {
            SaveManager.gameData.levels[currentLevel] = new LevelData();
            SaveManager.gameData.levels[currentLevel].levelCompleted = false;
            SaveManager.gameData.levels[currentLevel].bestTime = string.Empty;
            SaveManager.SaveGame();
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        SaveManager.LoadGame();
        CheckForPreviousSave();
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {
            RestartLevel();
            return;
        }

        if (!extractSection)
        {
            return;
        }

        CoreTime -= Time.deltaTime;
        TimeSpan coreTimeSpan = TimeSpan.FromSeconds(CoreTime);
        CoreTimer = coreTimeSpan.ToString(@"ss\.fff");

        if (CoreTime < 0)
        {
            EndLevel("What The Fuck Is Wrong With You");
        }
    }

    public void StartLevel()
    {
        if (player != null)
        {
            Time.timeScale = 1f;
            player.SetActive(true);
            PreStartScreen.SetActive(false);
            PlayerInfoScreen.SetActive(true);
            stopwatch.Start();
        }
    }

    public void BlowCore()
    {
        extractSection = true;
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LeaveLevel()
    {
        Time.timeScale = 1f;
        SessionData.LevelIndex = -1;
        SceneManager.LoadScene("OpenSpace");
    }

    public void EndLevel(string endText)
    {
        stopwatch.Stop();
        ElapsedTime = endText;
        Time.timeScale = 0f;
        player.SetActive(false);
        PlayerInfoScreen.SetActive(false);
        PostGameScreen.SetActive(true);

        bool save = false;
        string currentLevelName = SceneManager.GetActiveScene().name;
        LevelData currentLevelData = SaveManager.gameData.levels[currentLevelName];
        if (!currentLevelData.levelCompleted)
        {
            currentLevelData.levelCompleted = true;
            save = true;
        }

        if (string.IsNullOrEmpty(currentLevelData.bestTime))
        {
            currentLevelData.bestTime = $"{stopwatch.Elapsed.Minutes}:{stopwatch.Elapsed.Seconds}.{stopwatch.Elapsed.Milliseconds:.}";
            save = true;
        }
        else if (TimeSpan.TryParse(currentLevelData.bestTime, out TimeSpan duration))
        {
            if (stopwatch.Elapsed < duration)
            {
                print("faster time");
                currentLevelData.bestTime = $"{stopwatch.Elapsed.Minutes}:{stopwatch.Elapsed.Seconds}.{stopwatch.Elapsed.Milliseconds:.}";
                save = true;
            }
        }

        if (save)
        {
            SaveManager.gameData.levels[currentLevelName] = currentLevelData;
            SaveManager.SaveGame();
        }

        SaveManager.LoadGame();

        BestTime = SaveManager.gameData.levels[currentLevelName].bestTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject playerObject = collision.transform.root.gameObject;

        if (playerObject.CompareTag("Player"))
        {
            // End Level
            EndLevel($"{stopwatch.Elapsed.Minutes}:{stopwatch.Elapsed.Seconds}.{stopwatch.Elapsed.Milliseconds:.}");
        }
    }
}
