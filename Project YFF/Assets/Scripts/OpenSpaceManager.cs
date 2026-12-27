using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenSpaceManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsScreen;
    [SerializeField] private GameObject optionsSection;
    [SerializeField] private GameObject pauseSection;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleOptions();
        }
    }

    public void LeaveSpace()
    {
        Time.timeScale = 1.0f;
        SessionData.LevelIndex = -1;
        SceneManager.LoadScene("Mothership");
    }

    public void LeaveGame()
    {
        Time.timeScale = 1.0f;
        SessionData.LevelIndex = -1;
        SceneManager.LoadScene("MainMenu");
    }
    public void ToggleOptions()
    {
        if (settingsScreen.activeSelf)
        {
            Time.timeScale = 1f;
            settingsScreen.SetActive(false);
            optionsSection.SetActive(false);
            pauseSection.SetActive(true);
        }
        else
        {
            Time.timeScale = 0f;
            settingsScreen.SetActive(true);
        }
    }
}
