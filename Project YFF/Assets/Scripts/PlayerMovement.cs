using System;
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public HitStop hitStop;
    private RaycastHit2D middleWallRightHit;
    private RaycastHit2D middleWallLeftHit;
    private RaycastHit2D lowWallRightHit;
    private RaycastHit2D lowWallLeftHit;
    private PlayerSounds playerSounds;

    public Transform floorHitPosition;
    public Transform middleWallHitPosition;
    public Transform lowWallHitPosition;

    public CollisionController crouchCheck;
    public CollisionController groundCheck;
    public GravityController gravityController;

    private Vector3 normalScale = Vector3.one;
    private Vector3 crouchScale = new Vector3(1f, 0.55f, 1f);
    private Vector3 crouchOffset = new Vector3(0f, 0.545f, 0f);
    private Vector3 groundCheckCrouchOffset = new Vector3(0f, 0.35f, 0f);
    private Vector3 rightMoveDirection;
    private float keptVerticalMomentum = 0;
    private Vector2 slideVelocity = Vector2.zero;
    private Vector2 entryVelocity = Vector2.zero;

    public Vector2 dashVelocity;
    public Vector2 groundPoundVelocity;

    private Vector3 rayPosition;
    private Vector3 leftRayPosition;
    private Vector3 rightRayPosition;
    public LayerMask walkMask;
    private RaycastHit2D leftHit;
    private RaycastHit2D rightHit;
    private float alignToPlatformAngle;
    private float alignToPlatformAngleUnLerped;
    private Vector2 alignToPlatformNormal;
    public float rotationSpeed;

    private Rigidbody2D rb;
    private float lastXDirection = 1f;

    public bool crouch = false;
    [HideInInspector]
    public bool crouching = false;
    [HideInInspector]
    public bool sliding = false;
    [HideInInspector]
    public bool groundPounding = false;
    private bool isFirstSlide = true;
    public bool grounded = false;
    private bool walled = false;
    private bool perfectWalled = false;

    private bool leftPerfectWalled = false;
    private bool rightPerfectWalled = false;

    private bool isJumping = false;
    private bool isWalling = false;
    private float jumpTime;
    public float initialJumpForce;
    private float maxJumpForce;
    private float jumpTimeLimit = 2f;
    private float perfectWallInitialForce = 12f;
    private float perfectWallForce;
    private float perfectWallItterator = 1.5f;
    private bool canDash = true;
    private bool readyToWallJump = false;
    private float upwardsWallKickHorizontalSpeed = 20f;
    private float increasedUpwardsWallKickHorizontalSpeed = 0f;

    private float xNormalized = 0f;

    private float horizontal;
    public float moveSpeed;
    private float slideSpeed = 10f;
    private float slideTime = 0f;

    [HideInInspector]
    public string speed;
    [HideInInspector] 
    public string horizontalSpeed;
    [HideInInspector] 
    public string verticalSpeed;
    [HideInInspector]
    public Vector2 previousVelocity;

    // Start is called before the first frame update
    void Start()
    {
        playerSounds = GetComponent<PlayerSounds>();
        rb = GetComponent<Rigidbody2D>();
        maxJumpForce = initialJumpForce + 2f;
        perfectWallForce = perfectWallInitialForce;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            horizontal = 1;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            horizontal = -1;
        }
        else
        {
            horizontal = 0;
        }

        if (Input.GetButtonDown("Jump") && grounded)
        {
            playerSounds.Jump();
            if (crouching && !crouchCheck.trigAny)
            {
                crouch = false;
                sliding = false;
            }

            if ((rb.rotation < -1 || rb.rotation > 1) && Mathf.Sign(rb.rotation) == lastXDirection)
            {
                Vector2 jumpVelocity = gravityController.gravityUpDirection.normalized + (Vector2)rightMoveDirection;
                jumpVelocity *= initialJumpForce;

                Debug.DrawLine(rb.position, jumpVelocity);

                float slopeAngle = Vector2.Angle(alignToPlatformNormal, Vector2.up);
                float horizontalBoost = Mathf.Cos(slopeAngle * Mathf.Deg2Rad) * rb.velocity.x;
                jumpVelocity.x += horizontalBoost;

                if (crouching && !crouchCheck.trigAny)
                {
                    float slopeFactor = Vector2.Dot(alignToPlatformNormal, Vector2.up);
                    jumpVelocity.y += Mathf.Abs(rb.velocity.x) * slopeFactor / 4f;
                }

                rb.velocity = jumpVelocity;
            }
            else
            {
                Vector2 jumpVelocity = gravityController.gravityUpDirection.normalized * initialJumpForce;
                jumpVelocity.x += rb.velocity.x;
                rb.velocity = jumpVelocity;
            }
            
            isJumping = true;
            jumpTime = 0f;
        }

        if (Input.GetButton("Jump") && (isJumping || isWalling))
        {
            jumpTime += Time.deltaTime;

            if (jumpTime < jumpTimeLimit)
            {
                JumpPlayer();
            }
        }

        if (Input.GetButtonUp("Jump"))
        {
            isJumping = false;
        }

        if (Input.GetButtonDown("Jump") && !grounded)
        {
            readyToWallJump = true;
            StartCoroutine(NotReadyToWallJump());
        }

        if (readyToWallJump && walled && !isJumping && !crouching && !groundPounding)
        {
            readyToWallJump = false;
            StopCoroutine(NotReadyToWallJump());
            WallJumpPlayer();
            
        }
        else if (readyToWallJump && perfectWalled && !isJumping && !crouching)
        {
            readyToWallJump = false;
            StopCoroutine(NotReadyToWallJump());
            PerfectWallJumpPlayer();
        }
        

        if (Input.GetButtonUp("Jump"))
        {
            isWalling = false;
        }

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            if (grounded)
            {
                entryVelocity = rb.velocity;
                crouch = true;
                sliding = true;
            }
            else if (!groundPounding)
            {
                groundPounding = true;
                rb.velocity = groundPoundVelocity;
            }
        }

        if (Input.GetKey(KeyCode.LeftControl) && groundPounding && grounded)
        {
            entryVelocity = rb.velocity;
            crouch = true;
            sliding = true;
            groundPounding = false;
        }

        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            entryVelocity = Vector2.zero;
            sliding = false;
            crouch = false;
            slideTime = 0f;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            DashPlayer();
        }

        if (grounded && (!isJumping && !sliding && !crouching) && UtilityClass.IsBetween(horizontal, -0.1f, 0.1f))
        {
            rb.velocity = Vector2.Lerp(rb.velocity, Vector2.zero, 12f * Time.deltaTime);
        }


        CrouchPlayer();

        crouchCheck.gameObject.SetActive(crouching);

        speed = rb.velocity.magnitude.ToString("0.0");
        horizontalSpeed = Mathf.Abs(rb.velocity.x).ToString("0.0");
        verticalSpeed = Mathf.Abs(rb.velocity.y).ToString("0.0");
        previousVelocity = rb.velocity;
    }

    private void FixedUpdate()
    {
        if (sliding && grounded)
        {
            if (isFirstSlide)
            {
                InitialSlide(); 
                isFirstSlide = false;
                slideTime = 0f;
            }

            SlidePlayer();
        }
        else if (!sliding)
        {
            isFirstSlide = true;
            lastXDirection = MovePlayer(250);
            normalScale.x = lastXDirection;
            crouchScale.x = lastXDirection;
        }
        else if (crouching && !sliding && grounded)
        {
            lastXDirection = MovePlayer(250);
            normalScale.x = lastXDirection;
            crouchScale.x = lastXDirection;
        }

        rightMoveDirection = transform.right * lastXDirection;

        RotatePlayer();
        CheckCollisions();
        DrawRays();
    }

    private void DrawRays()
    {
        rayPosition = floorHitPosition.position + new Vector3(0f, 0.25f, 0f);
        leftRayPosition = rayPosition + -rightMoveDirection * ((transform.localScale.x / 2) * 0.9f);
        rightRayPosition = rayPosition + rightMoveDirection * ((transform.localScale.x / 2) * 0.9f);

        rightHit = Physics2D.Raycast(rightRayPosition, -transform.up, 1f, walkMask.value);
        Debug.DrawRay(rightRayPosition, -transform.up, Color.green);
        leftHit = Physics2D.Raycast(leftRayPosition, -transform.up, 1f, walkMask.value);
        Debug.DrawRay(leftRayPosition, -transform.up, Color.magenta);


        Debug.DrawRay(leftHit.point, leftHit.normal * 2f, Color.red);
        Debug.DrawRay(rightHit.point, rightHit.normal * 2f, Color.blue);

        if (!groundCheck.trigAny || !(leftHit && rightHit))
        {
            alignToPlatformAngle = 0f;
            return;
        }
        alignToPlatformAngleUnLerped = Mathf.Atan2(((leftHit.normal + rightHit.normal) * 2f).normalized.x, ((leftHit.normal + rightHit.normal) * 2f).normalized.y) * Mathf.Rad2Deg;
        alignToPlatformAngle = Mathf.LerpAngle(alignToPlatformAngle, alignToPlatformAngleUnLerped, 5f * Time.deltaTime);

        alignToPlatformNormal = (leftHit.normal + rightHit.normal).normalized;
        Debug.DrawRay((leftRayPosition + rightRayPosition) / 2, (leftHit.normal + rightHit.normal) * 2f, Color.black);
    }

    private float MovePlayer(float force)
    {
        if (groundPounding)
        {
            if (horizontal != 0)
            {
                return horizontal;
            }
            return lastXDirection;
        }

        xNormalized = MathF.Sign(rb.velocity.x);

        if (Mathf.Abs(rb.velocity.x) >= 10f && xNormalized == horizontal)
        {
            if (grounded)
            {
                rb.AddForce(-rightMoveDirection * 200f); // friction force
            }
            if (horizontal != 0)
            {
                return horizontal;
            }

            return lastXDirection;
        }

        if (horizontal < 0)
        {
            if (xNormalized >= 0)
            {
                force += 100f;
            }

            rb.AddForce(rightMoveDirection * force);
        }
        else if (horizontal > 0) 
        {
            if (xNormalized <= 0)
            {
                force += 100f;
            }

            rb.AddForce(rightMoveDirection * force);
        }

        if (horizontal != 0)
        {
            return horizontal;
        }

        return lastXDirection;
    }

    private void RotatePlayer()
    {
        if (lastXDirection == 0 || Time.timeScale == 0)
        {
            return;
        }

        if (crouching)
        {
            transform.localScale = crouchScale;
        }
        else
        {
            transform.localScale = normalScale;
        }

        if (!grounded)
        {
            gravityController.gravityUpDirection = Vector2.up;
            rb.rotation = Mathf.LerpAngle(rb.rotation, 0f, rotationSpeed * Time.deltaTime);
        }
        else
        {
            rb.rotation = Mathf.LerpAngle(rb.rotation, -alignToPlatformAngle, rotationSpeed * Time.deltaTime);
            if (rb.rotation != 0f)
            {
                gravityController.gravityUpDirection = Vector2.Lerp(gravityController.gravityUpDirection, alignToPlatformNormal, rb.rotation / -alignToPlatformAngle);
                Debug.DrawRay(transform.position, gravityController.gravityUpDirection, Color.black);
            }
        }
    }

    private void DashPlayer()
    {
        groundPounding = false;
        playerSounds.Dash();
        Vector2 dashDirection = rightMoveDirection * dashVelocity.x;
        if (grounded)
        {
            dashDirection += gravityController.gravityUpDirection * dashVelocity.y;
        }
        rb.velocity = dashDirection;
        canDash = false;
    }

    private void InitialSlide()
    {
        // We check to see if the player is facing down the slope
        // afterwards we add movement directly to the right direction because it feels better then following the slope downwards
        if (Mathf.Abs(((Vector2)rightMoveDirection + alignToPlatformNormal).x) >= 1)
        {
            entryVelocity += (Mathf.Abs(keptVerticalMomentum) * (Vector2)rightMoveDirection) / 2f;
        }
        else
        {
            Vector2 direction = (Vector2)rightMoveDirection - Vector2.Dot((Vector2)rightMoveDirection, alignToPlatformNormal) * alignToPlatformNormal;
            Vector2 projection = Vector2.Dot(direction * (Mathf.Abs(keptVerticalMomentum) / 2f), alignToPlatformNormal) / alignToPlatformNormal.sqrMagnitude * alignToPlatformNormal;

            entryVelocity = direction * (Mathf.Abs(keptVerticalMomentum) / 2f);
            entryVelocity.x = (Mathf.Abs(keptVerticalMomentum) / 2f) * Mathf.Sign(direction.x);
            Debug.DrawRay(transform.position, direction * 10f, Color.blue);
        }

        if (Mathf.Abs(((Vector2)rightMoveDirection + alignToPlatformNormal).x) > 1)
        {
            rb.velocity = entryVelocity;
        }
        else
        {
            Vector2 projection = Vector2.Dot(entryVelocity, alignToPlatformNormal) / alignToPlatformNormal.sqrMagnitude * alignToPlatformNormal;
            Vector2 alignedSlideVelocity = entryVelocity - projection;

            Debug.DrawRay(transform.position, alignedSlideVelocity.normalized * 100f, Color.red);

            rb.velocity = alignedSlideVelocity.normalized * entryVelocity.magnitude;
        }

        keptVerticalMomentum = 0f;
    }

    private void SlidePlayer()
    {
        if (Math.Abs(rb.velocity.x) <= 0.01f)
        {
            sliding = false;
        }

        if (Mathf.Abs(entryVelocity.magnitude) > slideSpeed)
        {
            slideVelocity = Vector2.Lerp(entryVelocity, slideSpeed * rightMoveDirection, slideTime);
            slideTime += 0.25f * Time.deltaTime;
        }
        else
        {
            slideVelocity = slideSpeed * rightMoveDirection;
        }

        if (Mathf.Abs(((Vector2)rightMoveDirection + alignToPlatformNormal).x) > 1)
        {
            rb.velocity = slideVelocity;
        }
        else
        {
            Vector2 projection = Vector2.Dot(slideVelocity, alignToPlatformNormal) / alignToPlatformNormal.sqrMagnitude * alignToPlatformNormal;
            Vector2 alignedSlideVelocity = slideVelocity - projection;

            Debug.DrawRay(transform.position, alignedSlideVelocity.normalized * 100f, Color.red);

            rb.velocity = alignedSlideVelocity.normalized * slideVelocity.magnitude;
        }
    }

    private void CrouchPlayer()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }
        if (!crouch && !crouchCheck.trigAny)
        {
            if (crouching)
            {
                transform.localScale = normalScale;
                groundCheck.transform.localPosition -= groundCheckCrouchOffset;
            }
            crouching = false;
            return;
        }
        if (!crouching)
        {
            transform.localScale = crouchScale;
            transform.position = transform.position - (transform.up * crouchOffset.y);
            groundCheck.transform.localPosition += groundCheckCrouchOffset;
            crouching = true;
        }
    }

    private void JumpPlayer()
    {
        rb.AddForce(transform.up * Mathf.Lerp(initialJumpForce, maxJumpForce, jumpTime / jumpTimeLimit) * Time.deltaTime);
    }

    private void WallJumpPlayer()
    {
        if (groundPounding)
        {
            groundPounding = false;
        }
        playerSounds.Jump();
        walled = false;
        isWalling = true;
        jumpTime = 0f;
        canDash = true;
        float direction = 0f;

        if (middleWallRightHit)
        {
            direction = -lastXDirection;
        }
        else
        {
            direction = lastXDirection;
        }

        perfectWallForce = perfectWallInitialForce;
        rb.velocity = new Vector2(direction * 7f, initialJumpForce);
    }

    private void PerfectWallJumpPlayer()
    {
        if (groundPounding)
        {
            groundPounding = false;
        }
        playerSounds.WallKick();
        perfectWalled = false;
        isWalling = true;
        jumpTime = 0;
        canDash = true;

        float direction = 0f;

        if (lowWallRightHit)
        {
            rightPerfectWalled = true;
            direction = -lastXDirection;
        }
        else
        {
            leftPerfectWalled = true;
            direction = lastXDirection;
        }

        float force = Mathf.Max(12f, (Mathf.Abs(rb.velocity.x) + 2.5f)) + (Mathf.Abs(rb.velocity.y) / 2f);
        float upwardsForce = rb.velocity.y + initialJumpForce;

        hitStop.Stop(0.1f);

        if (Input.GetKey(KeyCode.W))
        {
            force = Mathf.Clamp(Mathf.Max(10f, (Mathf.Abs(rb.velocity.x) + 0.5f)), 10f, upwardsWallKickHorizontalSpeed + increasedUpwardsWallKickHorizontalSpeed);
            if (Mathf.Abs(rb.velocity.x) >= upwardsWallKickHorizontalSpeed + increasedUpwardsWallKickHorizontalSpeed - 0.5f)
            {
                increasedUpwardsWallKickHorizontalSpeed += 0.5f;
            }
            if (Mathf.Abs(rb.velocity.y) < initialJumpForce)
            {
                upwardsForce = initialJumpForce + 10f;
            }
            else
            {
                upwardsForce = Mathf.Abs(rb.velocity.y) + 4f;
            }

            upwardsForce += Mathf.Abs(rb.velocity.x) / 4f;
        }

        rb.velocity = new Vector2(direction * force, upwardsForce);
        perfectWallForce += perfectWallItterator;
    }

    private void CheckCollisions()
    {
        middleWallLeftHit = Physics2D.Raycast(middleWallHitPosition.position, -rightMoveDirection, 0.6f, walkMask.value);
        middleWallRightHit = Physics2D.Raycast(middleWallHitPosition.position, rightMoveDirection, 0.6f, walkMask.value);
        lowWallLeftHit = Physics2D.Raycast(lowWallHitPosition.position, -rightMoveDirection, 2f, walkMask.value);
        lowWallRightHit = Physics2D.Raycast(lowWallHitPosition.position, rightMoveDirection, 2f, walkMask.value);

        Debug.DrawLine(middleWallHitPosition.position, middleWallHitPosition.position + (rightMoveDirection * 0.6f), Color.gray);
        Debug.DrawLine(lowWallHitPosition.position, lowWallHitPosition.position + (rightMoveDirection * 2f), Color.gray);

        if ((rightHit || leftHit) && groundCheck.trigAny && Mathf.Abs(alignToPlatformAngle) < 45)
        {
            grounded = true;
            canDash = true;
            increasedUpwardsWallKickHorizontalSpeed = 0;
            if (MathF.Abs(previousVelocity.y) > 25 || groundPounding)
            {
                playerSounds.GroundPound();
            }
            if (!Input.GetKey(KeyCode.LeftControl))
            {
                groundPounding = false;
            }

        }
        else
        {
            grounded = false;
            keptVerticalMomentum = previousVelocity.y;
        }

        if (!sliding || (sliding && !grounded))
        {
            playerSounds.StopClips(playerSounds.slidingAudio.name);
        }
        else if (sliding)
        {
            playerSounds.Sliding();
        }

        if ((middleWallLeftHit && UtilityClass.IsBetween(UtilityClass.AngleBetweenTwoDirections(Vector2.up, middleWallLeftHit.normal), 45, 135)) ||
            (middleWallRightHit && UtilityClass.IsBetween(UtilityClass.AngleBetweenTwoDirections(Vector2.up, middleWallRightHit.normal), 45, 135)))
        {
            walled = true;
        }
        else
        {
            walled = false;
        }

        if ((lowWallLeftHit && UtilityClass.IsBetween(UtilityClass.AngleBetweenTwoDirections(Vector2.up, lowWallLeftHit.normal), 45, 135) && !leftPerfectWalled))
        {
            perfectWalled = true;
        }
        else if (lowWallRightHit && UtilityClass.IsBetween(UtilityClass.AngleBetweenTwoDirections(Vector2.up, lowWallRightHit.normal), 45, 135) && !rightPerfectWalled)
        {
            perfectWalled = true;
        }
        else
        {
            perfectWalled = false;
        }

        if (!lowWallLeftHit || grounded)
        {
            leftPerfectWalled = false;
        }
        if (!lowWallRightHit || grounded)
        {
            rightPerfectWalled = false;
        }

        if (!crouching && grounded)
        {
            if (perfectWallForce > perfectWallInitialForce)
            {
                perfectWallForce = perfectWallInitialForce;
            }
        }
    }

    IEnumerator NotReadyToWallJump()
    {
        yield return new WaitForSecondsRealtime(0.1f);
        readyToWallJump = false;
    }
}
