using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    private Stopwatch stopwatch = new Stopwatch();
    public GameObject player;
    private bool extractSection = false;
    private bool hasStarted = false;
    private bool hasFinished = false;
    private AudioSource backgroundMusic;
    [SerializeField] private AudioClip extractMusic;
    [SerializeField] private GameObject optionsScreen;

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
    [HideInInspector]
    public string CurrentObjective;
    public string LevelName;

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
        backgroundMusic = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {
            RestartLevel();
            return;
        }

        if (Input.anyKeyDown && !hasStarted)
        {
            hasStarted = true;
            StartLevel();
        }

        if (Input.GetKeyDown(KeyCode.Escape) && hasStarted && !hasFinished)
        {
            ToggleOptions();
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

    private void StartLevel()
    {
        if (player != null)
        {
            CurrentObjective = "Blow The Core";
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
        CurrentObjective = "Get The Fuck Out";
        StartCoroutine(PlayExtractMusic());
    }

    IEnumerator PlayExtractMusic()
    {
        extractMusic.LoadAudioData();
        backgroundMusic.clip = extractMusic;
        backgroundMusic.Play();
        yield return null;
    }

    public void RestartLevel()
    {
        if (hasStarted)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void ToggleOptions()
    {
        if (optionsScreen.activeSelf)
        {
            Time.timeScale = 1f;
            optionsScreen.SetActive(false);
            PlayerInfoScreen.SetActive(true);
        }
        else
        {
            Time.timeScale = 0f;
            optionsScreen.SetActive(true);
            PlayerInfoScreen.SetActive(false);
        }
    }

    public void LeaveLevel()
    {
        Time.timeScale = 1f;
        if (SessionData.LevelIndex == -1)
        {
            SceneManager.LoadScene("Mothership"); // Level was a "simulation"
        }
        else
        {
            SessionData.LevelIndex = -1;
            SceneManager.LoadScene("OpenSpace");
        }
    }

    public void EndLevel(string endText)
    {
        hasFinished = true;
        backgroundMusic.Stop();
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
            currentLevelData.bestTime = stopwatch.Elapsed.ToString();
            save = true;
        }
        else if (TimeSpan.TryParse(currentLevelData.bestTime, out TimeSpan duration))
        {
            if (stopwatch.Elapsed < duration)
            {
                print("faster time");
                currentLevelData.bestTime = stopwatch.Elapsed.ToString();
                save = true;
            }
        }
        else
        {
            print("Can't parse");
        }

        if (save)
        {
            SaveManager.gameData.levels[currentLevelName] = currentLevelData;
            SaveManager.SaveGame();
        }

        SaveManager.LoadGame();

        if (TimeSpan.TryParse(SaveManager.gameData.levels[currentLevelName].bestTime, out TimeSpan bestTime))
        {
            BestTime = $"{bestTime.Minutes}:{bestTime.Seconds}.{bestTime.Milliseconds:.}";
        }
        else
        {
            BestTime = "Out of this world";
        }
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
