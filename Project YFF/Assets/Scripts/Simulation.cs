using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Simulation : MonoBehaviour
{
    [HideInInspector] public int levelIndex;
    [HideInInspector] public string levelPB;

    public string levelName;
    [SerializeField] private TextMeshProUGUI levelNameText;
    [SerializeField] private TextMeshProUGUI levelPBText;
    
    public void SetText()
    {
        levelNameText.text = levelName;
        if (TimeSpan.TryParse(levelPB, out TimeSpan bestTime))
        {
            levelPBText.text = String.Format("{0:00}:{1:00}:{2:000}", Mathf.FloorToInt((float)bestTime.TotalMinutes), bestTime.Seconds, bestTime.Milliseconds);
        }
        else
        {
            levelPBText.text = "??:??.???";
        }
    }

    public void LoadLevel()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(levelIndex);
    }
}
