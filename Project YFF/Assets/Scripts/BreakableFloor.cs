using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakableFloor : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject playerObject = collision.transform.root.gameObject;
        if (playerObject.CompareTag("Player"))
        {
            PlayerMovement player = playerObject.GetComponent<PlayerMovement>();
            Rigidbody2D rb = playerObject.GetComponent<Rigidbody2D>();

            if (!player.groundPounding && Mathf.Abs(player.previousVelocity.y) < 9f)
            {
                return;
            }

            if (player.crouching && !player.groundPounding && player.crouchCheck.trigEnters > 0)
            {
                player.crouchCheck.trigEnters--;
            }
            if (player.crouching && !player.groundPounding && player.groundCheck.trigEnters > 0)
            {
                player.groundCheck.trigEnters--;
            }

            gameObject.SetActive(false);
            player.sliding = false;
            player.crouching = false;
            rb.velocity = player.previousVelocity;
        }
    }
}
