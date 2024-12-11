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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject player = collision.transform.root.gameObject;
        if (player.CompareTag("Player"))
        {
            PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
            extractPaths.SetActive(true);
            extractRemove.SetActive(false);
            for (int i = 0; i < breakableFloors.transform.childCount; i++)
            {
                breakableFloors.transform.GetChild(i).AddComponent<BreakableFloor>();
            }
            gameObject.SetActive(false);
            sceneController.BlowCore();

            playerMovement.crouch = false;
        }
    }
}
