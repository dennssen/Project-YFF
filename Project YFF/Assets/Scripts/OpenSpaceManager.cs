using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenSpaceManager : MonoBehaviour
{
    [SerializeField] private GameObject optionsScreen;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleOptions();
        }
    }
    public void ToggleOptions()
    {
        if (optionsScreen.activeSelf)
        {
            Time.timeScale = 1f;
            optionsScreen.SetActive(false);
        }
        else
        {
            Time.timeScale = 0f;
            optionsScreen.SetActive(true);
        }
    }
}
