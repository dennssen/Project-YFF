using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserBehaviour : MonoBehaviour
{
    public float knockbackForce = 50f;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Laser"))
        {
            return;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerMovement player = collision.gameObject.transform.root.gameObject.GetComponent<PlayerMovement>();
            player.sliding = false;
            player.groundPounding = false;
            Rigidbody2D playerRB = collision.gameObject.transform.root.gameObject.GetComponent<Rigidbody2D>();
            playerRB.AddForce(transform.right * knockbackForce * 100);
            playerRB.AddForce(player.transform.up * knockbackForce * 100);
        }
        else if (collision.gameObject.CompareTag("Turret"))
        {
            //Destroy(collision.gameObject);
        }

        Destroy(gameObject);
    }
    public void Parried()
    {
        print("here");
        rb.velocity = -rb.velocity;
        transform.rotation *= Quaternion.Euler(0, 0, 180);
    }
}

