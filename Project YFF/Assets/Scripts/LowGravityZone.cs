using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LowGravityZone : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GravityController gc = collision.gameObject.GetComponent<GravityController>();
            gc.gravityStrength = 9f;
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GravityController gc = collision.gameObject.GetComponent<GravityController>();
            gc.gravityStrength = 14.53f;
        }
    }
}
