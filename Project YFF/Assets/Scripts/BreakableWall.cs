using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakableWall : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject playerObject = collision.transform.root.gameObject;
        if (playerObject.CompareTag("Player"))
        {
            PlayerMovement player = playerObject.GetComponent<PlayerMovement>();
            Rigidbody2D rb = playerObject.GetComponent<Rigidbody2D>();
            if (Mathf.Abs(player.previousVelocity.x) < 12f)
            {
                return;
            }

            gameObject.SetActive(false);
            rb.velocity = player.previousVelocity;
        }
    }
}
