using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ExtraGravity : MonoBehaviour
{
    public float gravityMultiplier = 2f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Add extra downward force on top of Unity gravity
        Vector3 extra = Physics.gravity * (gravityMultiplier - 1f);
        rb.AddForce(extra, ForceMode.Acceleration);
    }
}
