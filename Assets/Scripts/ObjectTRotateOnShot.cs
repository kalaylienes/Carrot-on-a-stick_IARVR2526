using UnityEngine;

public class ObjectTRotateOnShot : MonoBehaviour
{
    [Header("Rotate impulse per shot")]
    public float torqueImpulse = 2.0f;     // Start with a small value, usually 1-3
    public float maxAngularVel = 8f;       // Clamp the spin rate

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Called by RevolverShooter with the hit point
    public void RotateFromHit(Vector3 hitPointWorld)
    {
        if (!rb) return;
        if (rb.isKinematic) return; // Ignore frozen objects

        // Pick the rotation direction from the local hit side
        Vector3 localHit = transform.InverseTransformPoint(hitPointWorld);
        float dir = (localHit.x >= 0f) ? 1f : -1f;

        // Rotate around the world up axis
        Vector3 axis = Vector3.up;

        rb.maxAngularVelocity = maxAngularVel;
        rb.AddTorque(axis * dir * torqueImpulse, ForceMode.Impulse);
    }
}
