using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class TurretBehaviour : MonoBehaviour
{
    [SerializeField] private SceneController sceneController;
    private GameObject player;
    public LayerMask hitMask;
    [SerializeField] private Transform laserPlacement;
    [SerializeField] private GameObject laser;

    public float viewDistance = 20f;
    private float playerDetectTime;
    public float maxPlayerDetectTime = 1f;
    public float shootForce = 25f;
    public float shootInterval = 1f;
    private float currentIntervalTime = 0f;
    // Start is called before the first frame update
    void Start()
    {
        player = sceneController.player;
    }

    // Update is called once per frame
    void Update()
    {
        if (ScanForPlayer())
        {
            playerDetectTime = Mathf.Min(playerDetectTime + Time.deltaTime, maxPlayerDetectTime);
        }
        else
        {
            playerDetectTime = Mathf.Max(    - Time.deltaTime, 0);
        }

        if (playerDetectTime != maxPlayerDetectTime)
        {
            currentIntervalTime = 0;
            return;
        }

        if (currentIntervalTime >= 0)
        {
            currentIntervalTime -= Time.deltaTime;
        }
        else
        {
            currentIntervalTime = shootInterval;
            ShootPlayer();
        }
    }

    private bool ScanForPlayer()
    {
        if (Vector2.Distance(laserPlacement.position, player.transform.position) >= viewDistance)
        {
            return false;
        }

        if (Vector2.Dot((Vector2)transform.right, UtilityClass.GetForward(laserPlacement.position, player.transform.position)) < 0.5f)
        {
            return false;
        }

        RaycastHit2D ray = Physics2D.Raycast(laserPlacement.position, UtilityClass.GetForward(laserPlacement.position, player.transform.position), Vector2.Distance(laserPlacement.position, player.transform.position), hitMask.value);

        if (ray.collider != null)
        {
            return false;
        }

        return true;
    }

    private void ShootPlayer()
    {
        GameObject newLaser = Instantiate(laser, laserPlacement.position, Quaternion.Euler(0, 180, 180 - UtilityClass.GetAngleFromDirection(UtilityClass.GetForward(laserPlacement.position, player.transform.position))));
        Rigidbody2D laserRB = newLaser.GetComponent<Rigidbody2D>();
        laserRB.AddForce(UtilityClass.GetForward(laserPlacement.position, player.transform.position) * shootForce * 100f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.root.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRB = collision.transform.root.gameObject.GetComponent<Rigidbody2D>();
            if (playerRB.velocity.magnitude >= 30f)
            {
                Destroy(gameObject);
            }
            else if (playerRB.velocity.magnitude >= 15f)
            {
                // shake
            }
        }
    }
}
