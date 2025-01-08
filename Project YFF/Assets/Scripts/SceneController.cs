using System;
using System.Collections;
using System.Collections.Generic;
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
    public string ElapsedTime;
    [HideInInspector]
    public string CoreTimer;
    // Start is called before the first frame update
    void Start()
    {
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

    public void EndLevel(string endText)
    {
        stopwatch.Stop();
        ElapsedTime = endText;
        Time.timeScale = 0f;
        player.SetActive(false);
        PlayerInfoScreen.SetActive(false);
        PostGameScreen.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject playerObject = collision.transform.root.gameObject;

        if (playerObject.CompareTag("Player"))
        {
            // End Level
            EndLevel($"{stopwatch.Elapsed.Minutes}:{stopwatch.Elapsed.Seconds}.{stopwatch.Elapsed.Milliseconds.ToString("3")}");
        }
    }
}
