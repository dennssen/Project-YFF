using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsNavbar : MonoBehaviour
{
    [SerializeField] private Button generalButton;
    [SerializeField] private Button graphicsButton;
    [SerializeField] private Button audioButton;
    [SerializeField] private GameObject generalPage;
    [SerializeField] private GameObject graphicsPage;
    [SerializeField] private GameObject audioPage;
    // Start is called before the first frame update
    void Start()
    {
        generalButton.onClick.AddListener(() => { generalPress(); });
        graphicsButton.onClick.AddListener(() => { graphicsPress(); });
        audioButton.onClick.AddListener(() => { audioPress(); });
    }
    
    private void generalPress()
    {
        generalPage.SetActive(true);
        graphicsPage.SetActive(false);
        audioPage.SetActive(false);
        generalButton.interactable = false;
        graphicsButton.interactable = true;
        audioButton.interactable = true;
    }

    private void graphicsPress()
    {
        generalPage.SetActive(false);
        graphicsPage.SetActive(true);
        audioPage.SetActive(false);
        generalButton.interactable = true;
        graphicsButton.interactable = false;
        audioButton.interactable = true;
    }

    private void audioPress()
    {
        generalPage.SetActive(false);
        graphicsPage.SetActive(false);
        audioPage.SetActive(true);
        generalButton.interactable = true;
        graphicsButton.interactable = true;
        audioButton.interactable = false;
    }
}
