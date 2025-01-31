using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncePad : MonoBehaviour
{
    public float bounceForce;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerMovement movement = collision.gameObject.GetComponent<PlayerMovement>();
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            Vector2 bounce = transform.up * bounceForce;
            bounce.x += rb.velocity.x;
            if (movement.sliding)
            {
                movement.sliding = false;
            }
            if (movement.groundPounding)
            {
                movement.groundPounding = false;
                bounce += (Vector2)(transform.up * (rb.velocity.magnitude / 3f));
            }
            rb.velocity = bounce;
        }
    }
}
