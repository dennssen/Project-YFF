using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    private bool dead = false;
    private Rigidbody2D rb;
    public float boostForce;
    private float boostBreakForce;
    [SerializeField] private Animator flameAnimator;
    private AudioSource source;
    [SerializeField] private AudioClip thrusterSound;
    private bool playingSound = false;

    private float maxDeadTime = 1.5f;
    private float deadTime = 0;

    // Start is called before the first frame update
    void Start()
    {
        source = GetComponent<AudioSource>();
        source.clip = thrusterSound;
        source.volume = 0.25f;
        source.playOnAwake = true;
        source.loop = true;
        boostBreakForce = boostForce * 3f;
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (dead)
        {
            if (playingSound)
            {
                playingSound = false;
                source.Stop();
            }
            rb.velocity = Vector2.zero;
            deadTime += Time.deltaTime;
            if (deadTime >= maxDeadTime)
            {
                dead = false;
                ToggleShip(true);
                transform.position = transform.position + (-transform.right * 25f);
            }
            return;
        }
        deadTime = 0;
        RotatePlayer();
        if (Input.GetMouseButton(1))
        {
            if (!playingSound)
            {
                playingSound = true;
                source.Play();
            }
            flameAnimator.SetBool("Boosting", true);
            RocketBoost();
        }
        else
        {
            if (playingSound)
            {
                playingSound = false;
                source.Stop();
            }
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

    private void ToggleShip(bool show)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(show);
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (rb.velocity.magnitude >= 100)
        {
            dead = true;
            ToggleShip(false);
        }
    }
}
