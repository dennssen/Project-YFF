using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionController : MonoBehaviour
{
    public int trigEnters = 0;

    public bool colAny = false;
    public bool trigAny = false;

    public bool colFloor = false;
    public bool colWall = false;

    public bool trigFloor = false;
    public bool trigWall = false;

    public void Update()
    {
        if (trigEnters <= 0 && trigAny)
        {
            trigEnters = 0;
            trigAny = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            colFloor = true;
        }

        if (collision.gameObject.CompareTag("Wall"))
        {
            colWall = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        colAny = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            colFloor = false;
        }

        if (collision.gameObject.CompareTag("Wall"))
        {
            colWall = false;
        }

        colAny = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            trigFloor = true;
        }

        if (collision.gameObject.CompareTag("Wall"))
        {
            trigWall = true;
        }

        if (collision.gameObject.layer != 6) return;

        trigAny = true;
        trigEnters++;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            trigFloor = true;
        }

        if (collision.gameObject.CompareTag("Wall"))
        {
            trigWall = true;
        }

        if (collision.gameObject.layer != 6) return;

        trigAny = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            trigFloor = false;
        }

        if (collision.gameObject.CompareTag("Wall"))
        {
            trigWall = false;
        }

        if (collision.gameObject.layer != 6) return;

        if (trigEnters >= 1)
        {
            trigEnters--;
        }

        if (trigEnters == 0)
        {
            trigAny = false;
        }
    }
}
