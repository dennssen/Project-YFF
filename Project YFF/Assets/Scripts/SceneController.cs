using NUnit.Framework;
using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    private float stopwatchSeconds = 0f;
    public GameObject player;
    private bool extractSection = false;
    public bool hasStarted = false;
    public bool hasFinished = false;
    private bool isPaused = false;
    private AudioSource backgroundMusic;
    private float transformedPitch = 1.15f;
    private float maxTransformTime = 4f;
    private float transformTime = 0f;
    [SerializeField] private GameObject unplayableShip;
    public Transform extractLocation;
    private MusicController musicController;
    [SerializeField] private AudioClip extractMusic;
    [SerializeField] private GameObject settingsScreen;
    [SerializeField] private GameObject optionsSection;
    [SerializeField] private GameObject pauseSection;
    [SerializeField] private GameObject currentTimeHUD;

    [Space]
    [Tooltip("The time in seconds for the ship to explode after destorying the core")]
    public float CoreTime;
    [Space]

    // Canvas
    public GameObject PreStartScreen;
    public GameObject PlayerInfoScreen;
    public GameObject PostGameScreen;
    public GameObject LostGameScreen;

    [HideInInspector]
    public string BestTime;
    [HideInInspector]
    public string ElapsedTime;
    [HideInInspector]
    public string CoreTimer;
    [HideInInspector]
    public string CurrentObjective;
    [HideInInspector]
    public string currentTime;
    public string LevelName;

    private void CheckForPreviousSave()
    {
        string currentLevel = SceneManager.GetActiveScene().buildIndex.ToString();
        if (!SaveManager.gameData.levels.ContainsKey(currentLevel))
        {
            SaveManager.gameData.levels[currentLevel] = new LevelData();
            SaveManager.gameData.levels[currentLevel].levelCompleted = false;
            SaveManager.gameData.levels[currentLevel].bestTime = string.Empty;
            SaveManager.SaveGame();
        }
        else
        {
            currentTimeHUD.SetActive(SaveManager.gameData.levels[currentLevel].levelCompleted);
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        musicController = GetComponent<MusicController>();
        backgroundMusic = GetComponent<AudioSource>();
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

        if (Input.anyKeyDown && !hasStarted)
        {
            StartLevel();
        }

        if (Input.GetKeyDown(KeyCode.Escape) && hasStarted && !hasFinished)
        {
            ToggleOptions();
            isPaused = !isPaused;
        }

        if (hasStarted && !isPaused && !hasFinished)
        {
            stopwatchSeconds += Time.deltaTime;
        }
        TimeSpan stopwatch = TimeSpan.FromSeconds(stopwatchSeconds);
        currentTime = String.Format("{0:00}:{1:00}.{2:000}", Mathf.FloorToInt((float)stopwatch.TotalMinutes), stopwatch.Seconds, stopwatch.Milliseconds);

        if (!extractSection)
        {
            return;
        }

        CoreTime -= Time.deltaTime;
        TimeSpan coreTimeSpan = TimeSpan.FromSeconds(CoreTime);
        CoreTimer = coreTimeSpan.ToString(@"ss\.fff");

        if (CoreTime < 0 && !hasFinished)
        {
            LostLevel();
        }
    }

    private void StartLevel()
    {
        if (player != null)
        {
            hasStarted = true;
            CurrentObjective = "Blow The Core";
            Time.timeScale = 1f;
            player.SetActive(true);
            PreStartScreen.SetActive(false);
            PlayerInfoScreen.SetActive(true);
        }
    }

    public void BlowCore()
    {
        extractSection = true;
        CurrentObjective = "Get The Fuck Out";

        if (extractLocation != null && unplayableShip != null)
        {
            unplayableShip.transform.position = extractLocation.position;
        }

        StartCoroutine(TransformMusic());
    }

    IEnumerator TransformMusic()
    {
        while (transformTime / maxTransformTime < 1f)
        {
            backgroundMusic.pitch = Mathf.Lerp(1f, transformedPitch, transformTime / maxTransformTime);
            transformTime += Time.deltaTime / 4f;
            yield return null;
        }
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
        if (settingsScreen.activeSelf)
        {
            Time.timeScale = 1f;
            settingsScreen.SetActive(false);
            pauseSection.SetActive(true);
            optionsSection.SetActive(false);
            PlayerInfoScreen.SetActive(true);
        }
        else
        {
            Time.timeScale = 0f;
            settingsScreen.SetActive(true);
            PlayerInfoScreen.SetActive(false);
        }
    }

    public void LeaveLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Mothership");
        SessionData.LevelIndex = -1;
    }
    public void LeaveGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
        SessionData.LevelIndex = -1;
    }

    public void LostLevel()
    {
        hasFinished = true;
        if (musicController)
        {
            musicController.startExit = true;
        }
        player.SetActive(false);
        Time.timeScale = 0f;
        PlayerInfoScreen.SetActive(false);
        LostGameScreen.SetActive(true);
    }

    private void EndLevel(string endText)
    {
        hasFinished = true;
        if (musicController)
        {
            musicController.startExit = true;
        }
        ElapsedTime = endText;
        Time.timeScale = 0f;
        player.SetActive(false);
        PlayerInfoScreen.SetActive(false);
        PostGameScreen.SetActive(true);

        bool save = false;
        string currentLevelName = SceneManager.GetActiveScene().buildIndex.ToString();
        LevelData currentLevelData = SaveManager.gameData.levels[currentLevelName];
        if (!currentLevelData.levelCompleted)
        {
            currentLevelData.levelCompleted = true;
            save = true;
        }

        if (string.IsNullOrEmpty(currentLevelData.bestTime))
        {
            TimeSpan stopwatch = TimeSpan.FromSeconds(stopwatchSeconds);
            currentLevelData.bestTime = stopwatch.ToString();
            save = true;
        }
        else if (TimeSpan.TryParse(currentLevelData.bestTime, out TimeSpan duration))
        {
            TimeSpan stopwatch = TimeSpan.FromSeconds(stopwatchSeconds);
            if (stopwatch < duration)
            {
                currentLevelData.bestTime = stopwatch.ToString();
                save = true;
            }
        }

        if (save)
        {
            SaveManager.gameData.levels[currentLevelName] = currentLevelData;
            SaveManager.SaveGame();
        }

        SaveManager.LoadGame();

        if (TimeSpan.TryParse(SaveManager.gameData.levels[currentLevelName].bestTime, out TimeSpan bestTime))
        {
            BestTime = String.Format("{0:00}:{1:00}.{2:000}", Mathf.FloorToInt((float)bestTime.TotalMinutes), bestTime.Seconds, bestTime.Milliseconds);
        }
        else
        {
            BestTime = "??:??.???";
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject playerObject = collision.transform.root.gameObject;

        if (playerObject.CompareTag("Player"))
        {
            // End Level
            TimeSpan stopwatch = TimeSpan.FromSeconds(stopwatchSeconds);
            EndLevel(String.Format("{0:00}:{1:00}.{2:000}", Mathf.FloorToInt((float)stopwatch.TotalMinutes), stopwatch.Seconds, stopwatch.Milliseconds));
        }
    }
}
