using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    public int interactionRadius = 5;
    private GameObject player;
    [HideInInspector] public GameObject levelSelectorScreen;
    [SerializeField] private MothershipManager m_Manager;
    [HideInInspector] public bool inLevelSelector;

    private void Start()
    {
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        float playerDistance = (player.transform.position - transform.position).magnitude;
        if (playerDistance <= interactionRadius && Input.GetKeyDown(KeyCode.E) && !m_Manager.inOptions)
        {
            ToggleLevelSelector();
        }
    }

    public void ToggleLevelSelector()
    {
        if (levelSelectorScreen.activeSelf)
        {
            Time.timeScale = 1f;
            inLevelSelector = false;
            levelSelectorScreen.SetActive(false);
            m_Manager.playerHUD.SetActive(true);
        }
        else
        {
            Time.timeScale = 0f;
            inLevelSelector = true;
            m_Manager.playerHUD.SetActive(false);
            levelSelectorScreen.SetActive(true);
        }
    }

    public void LevelSelectorLoad(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
