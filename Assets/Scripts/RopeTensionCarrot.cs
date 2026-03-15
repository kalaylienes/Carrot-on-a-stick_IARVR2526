using UnityEngine;

public class RopeTensionCarrot : MonoBehaviour
{
    [Header("References")]
    public Transform rodTip;          // Controller-side rope anchor
    public Rigidbody carrotRb;        // Carrot Rigidbody
    public Transform carrotAttach;    // Attachment point on the carrot

    [Header("Rope Length")]
    [Tooltip("If set to 0, the initial distance is used at startup.")]
    public float ropeLength = 0f;

    [Tooltip("Extra slack before the rope starts pulling.")]
    public float slackExtra = 0.12f;

    [Tooltip("Maximum extra stretch before the soft clamp engages.")]
    public float maxExtraStretch = 0.35f;

    [Header("Spring / Damping")]
    public float tensionStrength = 35f;
    public float ropeDamping = 8f;
    public float maxPullForce = 60f;

    [Header("Soft Clamp (anti-jitter)")]
    [Tooltip("Extra force applied when the rope exceeds the hard limit.")]
    public float clampStrength = 120f;

    [Tooltip("Additional damping while the clamp is active.")]
    public float clampDamping = 12f;

    [Header("User Override (optional)")]
    public float userMoveVelThreshold = 1.2f;
    [Range(0f, 1f)] public float reducePullWhenUserMoves = 0.55f;

    [Header("Rotation (natural hanging)")]
    public bool alignRotationToRope = true;

    [Tooltip("Local axis that points along the stem, usually +Y or +Z.")]
    public Vector3 localStemAxis = Vector3.up;

    public float alignTorque = 25f;
    public float angularDamping = 6f;

    float restLength;

    // Cache rod tip motion to avoid Update/FixedUpdate drift
    Vector3 rodPosCached;
    Vector3 rodVelCached;
    Vector3 rodPosPrev;

    void Start()
    {
        if (!rodTip || !carrotRb) return;

        rodPosCached = rodTip.position;
        rodPosPrev = rodPosCached;

        Vector3 attachPos = GetAttachWorldPos();
        float d = Vector3.Distance(rodPosCached, attachPos);
        restLength = (ropeLength <= 0.0001f) ? d : ropeLength;

        // These settings usually reduce jitter
        carrotRb.interpolation = RigidbodyInterpolation.Interpolate;
        carrotRb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    void Update()
    {
        if (!rodTip) return;

        // Sample controller motion in Update
        rodPosCached = rodTip.position;
        rodVelCached = (rodPosCached - rodPosPrev) / Mathf.Max(Time.deltaTime, 0.0001f);
        rodPosPrev = rodPosCached;
    }

    void FixedUpdate()
    {
        if (!rodTip || !carrotRb) return;

        Vector3 attachPos = GetAttachWorldPos();
        Vector3 fromTip = attachPos - rodPosCached;
        float dist = fromTip.magnitude;
        if (dist < 0.0001f) return;

        Vector3 dir = fromTip / dist;

        float freeLen = restLength + slackExtra;
        float hardMax = freeLen + maxExtraStretch;

        // 1) Do not pull while the rope is within the free length
        if (dist <= freeLen)
        {
            if (alignRotationToRope) AlignToRope(dir);
            return;
        }

        float stretch = dist - freeLen;

        // Reduce pull strength during fast user motion
        float pullMul = 1f;
        if (rodVelCached.magnitude > userMoveVelThreshold || carrotRb.linearVelocity.magnitude > userMoveVelThreshold)
            pullMul = 1f - reducePullWhenUserMoves;

        // 2) Apply spring force and damping along the rope
        float pull = Mathf.Min(stretch * tensionStrength * pullMul, maxPullForce);
        Vector3 pullForce = -dir * pull;

        float velAlong = Vector3.Dot(carrotRb.linearVelocity, dir);
        Vector3 dampForce = -dir * (velAlong * ropeDamping);

        Vector3 total = pullForce + dampForce;

        // 3) Pull back with a soft clamp when the hard limit is exceeded
        if (dist > hardMax)
        {
            float over = dist - hardMax;
            // Add extra recovery force for the overshoot distance
            Vector3 clampForce = -dir * (over * clampStrength);
            Vector3 clampDamp = -dir * (velAlong * clampDamping);
            total += clampForce + clampDamp;
        }

        // Apply force at the attachment point for more natural rotation
        carrotRb.AddForceAtPosition(total, attachPos, ForceMode.Acceleration);

        // 4) Align the carrot to the rope direction
        if (alignRotationToRope)
            AlignToRope(dir);
    }

    void AlignToRope(Vector3 dirFromTipToAttach)
    {
        // Keep the stem pointed back toward the rod
        Vector3 desiredStemDir = -dirFromTipToAttach.normalized;

        Vector3 stemWorld = carrotRb.transform.TransformDirection(localStemAxis.normalized);

        Vector3 torqueAxis = Vector3.Cross(stemWorld, desiredStemDir);
        float angle = torqueAxis.magnitude;

        if (angle < 0.0001f) return;

        torqueAxis /= angle;

        // Apply torque with angular damping
        Vector3 torque = torqueAxis * (angle * alignTorque) - carrotRb.angularVelocity * angularDamping;
        carrotRb.AddTorque(torque, ForceMode.Acceleration);
    }

    Vector3 GetAttachWorldPos()
    {
        return carrotAttach ? carrotAttach.position : carrotRb.position;
    }
}
