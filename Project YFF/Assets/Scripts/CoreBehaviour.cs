using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CoreBehaviour : MonoBehaviour
{
    [SerializeField]
    private SceneController sceneController;

    public GameObject extractPaths;
    public GameObject extractRemove;
    public GameObject breakableFloors;
    public GameObject breakableWalls;

    private void Start()
    {
        if (sceneController == null)
        {
            throw new System.Exception("sceneController is missing from Core");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject player = collision.transform.root.gameObject;
        if (player.CompareTag("Player"))
        {
            PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
            if (extractPaths != null) extractPaths.SetActive(true);
            if (extractRemove != null) extractRemove.SetActive(false);

            EnableBreakables();
            
            gameObject.SetActive(false);
            sceneController.BlowCore();

            playerMovement.crouch = false;
        }
    }

    private void EnableBreakables()
    {
        if (breakableFloors != null)
        {
            EnableFloors();
        }

        if (breakableWalls != null)
        {
            EnableWalls();
        }
    }

    private void EnableFloors()
    {
        for (int i = 0; i < breakableFloors.transform.childCount; i++)
        {
            breakableFloors.transform.GetChild(i).AddComponent<BreakableFloor>();
        }
    }
    private void EnableWalls()
    {
        for (int i = 0; i < breakableWalls.transform.childCount; i++)
        {
            breakableWalls.transform.GetChild(i).AddComponent<BreakableWall>();
        }
    }
}
