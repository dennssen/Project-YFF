using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserBehaviour : MonoBehaviour
{
    public float knockbackForce = 50f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerMovement player = collision.gameObject.transform.root.gameObject.GetComponent<PlayerMovement>();
            player.sliding = false;
            Rigidbody2D playerRB = collision.gameObject.transform.root.gameObject.GetComponent<Rigidbody2D>();
            playerRB.AddForce(transform.right * knockbackForce * 100);
        }
        else
        {
            print(collision.gameObject.name);
        }

        Destroy(gameObject);
    }
}
