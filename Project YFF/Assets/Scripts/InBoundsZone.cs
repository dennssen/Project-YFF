using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class InBoundsZone : MonoBehaviour
{
    [SerializeField] private SceneController scene;
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !scene.hasFinished)
        {
            print("here");
            scene.LostLevel();
        }
    }
}
