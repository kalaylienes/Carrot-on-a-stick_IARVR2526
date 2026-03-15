using UnityEngine;

public class ReinHoldAndJump : MonoBehaviour
{
    [Header("References")]
    public HorseLocomotionController horse;   // Horse locomotion controller
    public Transform leftHand;               // Left hand tracking anchor

    [Header("Hold (Reins) - LEFT thumb only")]
    [Range(0f, 1f)] public float thumbThreshold = 0.6f;

    [Header("Jump (down swing left) - only while holding reins")]
    public bool enableJump = true;
    public float minDownVelocity = 1.4f;     // Minimum downward speed in m/s
    public float minDownDistance = 0.12f;    // Minimum downward travel in meters
    public float jumpCooldown = 0.8f;

    [Header("Jump Restriction (ONLY in this zone)")]
    public Collider allowedJumpZone;         // Collider that enables jumping
    public bool requireInsideZone = true;    // Require the horse to stay inside the jump zone

    [Header("Rein Visual")]
    public GameObject reinVisual;

    Vector3 prevPos;
    float lastJumpTime;

    void Start()
    {
        if (leftHand) prevPos = leftHand.position;

        if (reinVisual) reinVisual.SetActive(false);
        if (horse) horse.canMove = false;
    }

    void Update()
    {
        if (!horse || !leftHand) return;

        // Read the left-hand grip input
        float leftThumb = OVRInput.Get(OVRInput.Axis1D.PrimaryHandTrigger, OVRInput.Controller.LTouch);
        bool holdingReins = leftThumb >= thumbThreshold;

        horse.canMove = holdingReins;
        if (reinVisual) reinVisual.SetActive(holdingReins);

        // Check the jump zone against the horse position
        bool insideZone = true;
        if (requireInsideZone)
        {
            if (allowedJumpZone == null) insideZone = false;
            else insideZone = allowedJumpZone.bounds.Contains(horse.transform.position);
        }

        // Jump only while holding reins AND (optionally) inside zone
        if (enableJump && holdingReins && insideZone)
        {
            Vector3 pos = leftHand.position;
            Vector3 vel = (pos - prevPos) / Mathf.Max(Time.deltaTime, 0.0001f);

            float downVel = -vel.y;                   // downward positive
            float downDist = Mathf.Max(0f, prevPos.y - pos.y);

            if (Time.time - lastJumpTime >= jumpCooldown)
            {
                if (downVel >= minDownVelocity && downDist >= minDownDistance)
                {
                    horse.RequestJump();
                    lastJumpTime = Time.time;
                }
            }

            prevPos = pos;
        }
        else
        {
            prevPos = leftHand.position;
        }
    }
}
