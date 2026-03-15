using UnityEngine;

public class HorseLocomotionController : MonoBehaviour
{
    [Header("References")]
    public Transform carrot;
    public Animator horseAnimator;
    public string speedParam = "Speed"; // BlendTree parameter in the 0..1 range

    [Header("Speed Settings (world)")]
    public float maxSpeed = 8f;
    public float acceleration = 5f;
    public float deceleration = 10f;

    [Header("Steering Settings")]
    public float turnSpeed = 90f;
    public float turnSpeedAtMax = 55f;

    [Header("Carrot Follow Rules")]
    public float stopDistance = 1.0f;
    public float maxCarrotDistance = 6f;
    public float overshootBrake = 20f;

    [Header("Animator Sync")]
    public float animMaxSpeed = 8f;   // Keep this aligned with maxSpeed
    public float animSmooth = 10f;

    [Header("Ground Follow")]
    public bool groundFollow = true;
    public float groundRayHeight = 1.0f;
    public float groundRayLength = 3.0f;
    public float groundOffset = 0.05f;
    public LayerMask groundMask = ~0;

    [Header("Reins / Idle behavior")]
    public bool allowIdleCreep = false;   // Allow a slow walk when the reins are released
    public float idleCreepSpeed = 0.4f;   // Idle creep speed in m/s
    public float brakeSmooth = 0.25f;     // Smoothing time for braking

    [Header("Jump (simple)")]
    public bool enableJump = true;
    public float jumpUp = 2.2f;           // Initial upward velocity
    public float jumpForward = 1.0f;      // Forward impulse while airborne
    public float jumpGravity = 10f;       // Extra gravity added on top of Physics.gravity
    public float jumpCooldown = 0.8f;
    public float minAirTime = 0.10f;      // Minimum airborne time before landing

    [Header("Strafe (rein lateral move)")]
    public bool enableStrafe = true;
    public float strafeMaxSpeed = 2.0f;   // Maximum strafe speed in m/s
    public float strafeSmooth = 10f;

    [HideInInspector] public bool canMove = false;
    public float CurrentSpeed => currentSpeed;

    // Internal state
    float currentSpeed = 0f;
    float animSpeed01 = 0f;

    float speedVel = 0f;                 // SmoothDamp velocity cache
    float strafeSpeed = 0f;
    float strafeTarget = 0f;             // Desired strafe input in the -1..+1 range

    bool isJumping = false;
    float jumpVelY = 0f;
    float nextJumpTime = 0f;
    float airTimer = 0f;

    public HorseAudioController audioCtrl; // Optional audio controller reference
    public void RequestJump()
    {
        TriggerJump();
        if (audioCtrl) audioCtrl.PlayJumpNeigh();
    }


    void Update()
    {
        // Keep animator playback speed fixed
        if (horseAnimator) horseAnimator.speed = 1f;

        // ---------------------------------------------------
        // No rein input: smooth braking with optional idle creep
        // ---------------------------------------------------
        if (!canMove)
        {
            float target = allowIdleCreep ? idleCreepSpeed : 0f;
            currentSpeed = Mathf.SmoothDamp(currentSpeed, target, ref speedVel, brakeSmooth);

            // Ease the strafe input back to zero
            strafeTarget = 0f;
            strafeSpeed = Mathf.Lerp(strafeSpeed, 0f, 1f - Mathf.Exp(-strafeSmooth * Time.deltaTime));

            // Continue airborne motion if a jump is active
            HandleJumpPhysics();

            // Snap back to the ground when not jumping
            if (!isJumping && groundFollow) GroundSnap();

            DriveAnimatorFromWorldSpeed(currentSpeed);
            return;
        }

        // Fail safe if movement is enabled without a carrot target
        if (!carrot)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * Time.deltaTime);
            DriveAnimatorFromWorldSpeed(currentSpeed);
            HandleJumpPhysics();
            if (!isJumping && groundFollow) GroundSnap();
            return;
        }

        // ---------------------------------------------------
        // 1) Carrot direction (horizontal)
        // ---------------------------------------------------
        Vector3 toCarrot = carrot.position - transform.position;
        toCarrot.y = 0f;
        float distance = toCarrot.magnitude;

        // ---------------------------------------------------
        // 2) Stop zone
        // ---------------------------------------------------
        if (distance <= stopDistance)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * Time.deltaTime);

            // Allow strafe movement inside the stop zone
            float strafeStepStop = 0f;
            if (enableStrafe)
            {
                float target = strafeTarget * strafeMaxSpeed;
                strafeSpeed = Mathf.Lerp(strafeSpeed, target, 1f - Mathf.Exp(-strafeSmooth * Time.deltaTime));
                strafeStepStop = strafeSpeed * Time.deltaTime;
            }

            ApplyMovement(0f, strafeStepStop);
            DriveAnimatorFromWorldSpeed(currentSpeed);

            HandleJumpPhysics();
            if (!isJumping && groundFollow) GroundSnap();
            return;
        }

        // ---------------------------------------------------
        // 3) Target speed from distance
        // ---------------------------------------------------
        float effectiveDist = Mathf.Max(0f, distance - stopDistance);
        float t = Mathf.InverseLerp(0f, maxCarrotDistance, effectiveDist);
        float targetSpeed = Mathf.Lerp(0f, maxSpeed, t);

        float rate = (targetSpeed > currentSpeed) ? acceleration : (deceleration + overshootBrake * (1f - t));
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, 1f - Mathf.Exp(-rate * Time.deltaTime));

        // ---------------------------------------------------
        // 4) Steering
        // ---------------------------------------------------
        if (toCarrot.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(toCarrot.normalized);
            float speed01 = (maxSpeed <= 0.001f) ? 0f : Mathf.Clamp01(currentSpeed / maxSpeed);
            float turnNow = Mathf.Lerp(turnSpeed, turnSpeedAtMax, speed01);

            // Reduce turn responsiveness when the carrot is very close
            float near01 = Mathf.InverseLerp(stopDistance, stopDistance + 1.0f, distance); // 0..1
            float nearTurnMul = Mathf.Lerp(0.35f, 1f, near01); // Lower when close, full value at range

            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, (turnNow * nearTurnMul) * Time.deltaTime);
        }

        // ---------------------------------------------------
        // 5) Forward step (clamp so it cannot pass carrot)
        // ---------------------------------------------------
        float step = currentSpeed * Time.deltaTime;
        float maxAllowedStep = Mathf.Max(0f, distance - stopDistance);
        step = Mathf.Min(step, maxAllowedStep);

        // ---------------------------------------------------
        // 6) Strafe step (rein lateral move)
        // ---------------------------------------------------
        float strafeStep = 0f;
        if (enableStrafe)
        {
            float target = strafeTarget * strafeMaxSpeed;
            strafeSpeed = Mathf.Lerp(strafeSpeed, target, 1f - Mathf.Exp(-strafeSmooth * Time.deltaTime));
            strafeStep = strafeSpeed * Time.deltaTime;
        }

        ApplyMovement(step, strafeStep);

        // ---------------------------------------------------
        // 7) Apply jump physics first
        // ---------------------------------------------------
        HandleJumpPhysics();

        // ---------------------------------------------------
        // 8) Follow the ground when not jumping
        // ---------------------------------------------------
        if (!isJumping && groundFollow)
            GroundSnap();

        // ---------------------------------------------------
        // 9) Animator
        // ---------------------------------------------------
        DriveAnimatorFromWorldSpeed(currentSpeed);
    }

    void ApplyMovement(float forwardStep, float rightStep)
    {
        if (forwardStep != 0f)
            transform.position += transform.forward * forwardStep;

        if (rightStep != 0f)
            transform.position += transform.right * rightStep;
    }

    void DriveAnimatorFromWorldSpeed(float worldSpeed)
    {
        if (!horseAnimator) return;

        float target01 = (animMaxSpeed <= 0.001f) ? 0f : Mathf.Clamp01(worldSpeed / animMaxSpeed);
        animSpeed01 = Mathf.Lerp(animSpeed01, target01, 1f - Mathf.Exp(-animSmooth * Time.deltaTime));
        horseAnimator.SetFloat(speedParam, animSpeed01);
    }

    void GroundSnap()
    {
        Vector3 rayStart = transform.position + Vector3.up * groundRayHeight;
        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, groundRayLength, groundMask, QueryTriggerInteraction.Ignore))
        {
            Vector3 p = transform.position;
            p.y = hit.point.y + groundOffset;
            transform.position = p;
        }
    }

    // =====================================================
    // Public API used by ReinHoldAndJump
    // =====================================================

    /// <summary>Accepts strafe input in the -1..+1 range.</summary>
    public void SetStrafeInput(float inputMinus1To1)
    {
        strafeTarget = Mathf.Clamp(inputMinus1To1, -1f, 1f);
    }

    public void TriggerJump()
    {
        if (!enableJump) return;
        if (Time.time < nextJumpTime) return;

        isJumping = true;
        airTimer = 0f;
        jumpVelY = jumpUp;
        nextJumpTime = Time.time + jumpCooldown;
    }

    // =====================================================
    // Jump physics
    // =====================================================
    void HandleJumpPhysics()
    {
        if (!isJumping) return;

        airTimer += Time.deltaTime;

        // Apply gravity on top of Physics.gravity
        float g = Physics.gravity.magnitude + jumpGravity;
        jumpVelY -= g * Time.deltaTime;

        // Apply vertical movement
        transform.position += Vector3.up * (jumpVelY * Time.deltaTime);

        // Add a small forward impulse while airborne
        if (jumpForward != 0f)
            transform.position += transform.forward * (jumpForward * Time.deltaTime);

        // Do not land before the minimum air time elapses
        if (airTimer < minAirTime) return;

        Vector3 rayStart = transform.position + Vector3.up * groundRayHeight;
        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, groundRayLength, groundMask, QueryTriggerInteraction.Ignore))
        {
            float groundY = hit.point.y + groundOffset;
            if (transform.position.y <= groundY && jumpVelY <= 0f)
            {
                Vector3 p = transform.position;
                p.y = groundY;
                transform.position = p;

                isJumping = false;
                jumpVelY = 0f;
                airTimer = 0f;
            }
        }
    }
}
