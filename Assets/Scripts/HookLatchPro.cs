using UnityEngine;

public class HookLatchPro : MonoBehaviour
{
    [Header("Hook / Rope RB (the thing that holds)")]
    public Rigidbody hookRb;
    public Collider hookTipTrigger;

    [Header("Target")]
    public string grabbableTag = "objectT";

    [Header("Input")]
    public OVRInput.Controller controller = OVRInput.Controller.RTouch;
    [Range(0f, 1f)] public float latchThreshold = 0.75f;
    [Range(0f, 1f)] public float releaseThreshold = 0.2f;

    [Header("Joint Tuning")]
    public float breakForce = 2000f;
    public float breakTorque = 2000f;
    public float angularLimitDeg = 80f;
    public float connectedMassScale = 5f;

    [Header("Freeze-on-release (IMPORTANT)")]
    public bool freezeOnRelease = true;  // Freeze the latched object after release
    public bool freezeUseKinematic = true;

    [Header("State")]
    public bool latched;

    ConfigurableJoint joint;
    Rigidbody latchedRb;

    void Reset()
    {
        hookTipTrigger = GetComponent<Collider>();
        hookRb = GetComponentInParent<Rigidbody>();
    }

    void Update()
    {
        float trig = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, controller);
        if (latched && trig < releaseThreshold)
            Release();
    }

    void OnTriggerStay(Collider other)
    {
        if (latched) return;
        if (!other.CompareTag(grabbableTag)) return;

        float trig = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, controller);
        if (trig < latchThreshold) return;

        Rigidbody targetRb = other.attachedRigidbody;
        if (!targetRb) return;

        Latch(targetRb, other);
    }

    void Latch(Rigidbody targetRb, Collider otherCol)
    {
        // Re-enable physics so the suspended object can swing naturally
        targetRb.useGravity = true;
        targetRb.isKinematic = false;
        targetRb.interpolation = RigidbodyInterpolation.Interpolate;

        Vector3 contactWorld = otherCol.ClosestPoint(hookTipTrigger.transform.position);

        joint = targetRb.gameObject.AddComponent<ConfigurableJoint>();
        joint.connectedBody = hookRb;

        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = targetRb.transform.InverseTransformPoint(contactWorld);
        joint.connectedAnchor = hookRb.transform.InverseTransformPoint(hookTipTrigger.transform.position);

        joint.xMotion = ConfigurableJointMotion.Locked;
        joint.yMotion = ConfigurableJointMotion.Locked;
        joint.zMotion = ConfigurableJointMotion.Locked;

        joint.angularXMotion = ConfigurableJointMotion.Limited;
        joint.angularYMotion = ConfigurableJointMotion.Limited;
        joint.angularZMotion = ConfigurableJointMotion.Limited;

        SoftJointLimit lim = new SoftJointLimit { limit = angularLimitDeg };
        joint.lowAngularXLimit = lim;
        joint.highAngularXLimit = lim;
        joint.angularYLimit = lim;
        joint.angularZLimit = lim;

        joint.breakForce = breakForce;
        joint.breakTorque = breakTorque;

        joint.massScale = 1f;
        joint.connectedMassScale = connectedMassScale;

        latchedRb = targetRb;
        latched = true;

        Debug.Log($"[HookLatchPro] Latched -> {targetRb.name}", targetRb);
    }

    public void Release()
    {
        // Remove the joint
        if (joint) Destroy(joint);
        joint = null;

        // Freeze position and rotation after release
        if (freezeOnRelease && latchedRb)
        {
            latchedRb.linearVelocity = Vector3.zero;
            latchedRb.angularVelocity = Vector3.zero;

            latchedRb.useGravity = false;

            if (freezeUseKinematic)
                latchedRb.isKinematic = true;
        }

        latchedRb = null;
        latched = false;

        Debug.Log("[HookLatchPro] Released (freezeOnRelease applied)");
    }
}
