using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Door : MonoBehaviour
{
    [SerializeField]
    private GameObject door;
    public float spacing;

    private bool open = false;

    private void Update()
    {
        if (open)
        {
            door.transform.localPosition = Vector3.Lerp(door.transform.localPosition, door.transform.right * spacing, 25 * Time.deltaTime);
        }
        else
        {
            door.transform.localPosition = Vector3.Lerp(door.transform.localPosition, Vector3.zero, 25 * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            open = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            open = false;
        }
    }
}
