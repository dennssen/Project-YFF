using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float boostForce;
    private float boostBreakForce;
    [SerializeField] private Animator flameAnimator;
    // Start is called before the first frame update
    void Start()
    {
        boostBreakForce = boostForce * 3f;
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        RotatePlayer();
        if (Input.GetMouseButton(1))
        {
            flameAnimator.SetBool("Boosting", true);
            RocketBoost();
        }
        else
        {
            flameAnimator.SetBool("Boosting", false);
        }
    }

    private void RotatePlayer()
    {
        float angle = UtilityClass.AngleBetweenTwoPoints(Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position);
        transform.rotation = Quaternion.AngleAxis(angle + 180, Vector3.forward);
    }

    private void RocketBoost()
    {
        Vector2 force = Vector2.zero;

        if (((Vector2)transform.right - rb.velocity.normalized).magnitude > 1.5f)
        {
            force = transform.right * boostBreakForce;
        }
        else
        {
            force = transform.right * new Vector2(Mathf.Max(boostForce, boostBreakForce - Mathf.Abs(rb.velocity.x)), Mathf.Max(boostForce, boostBreakForce - Mathf.Abs(rb.velocity.y)));
        }

        rb.AddForce(force);
    }
}
