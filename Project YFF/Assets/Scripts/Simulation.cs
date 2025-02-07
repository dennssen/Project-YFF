using System.Collections;
using System.Collections.Generic;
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
        levelPBText.text = levelPB;
    }

    public void LoadLevel()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(levelIndex);
    }
}
