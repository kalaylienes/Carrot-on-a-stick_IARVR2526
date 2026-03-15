using UnityEngine;

public class MountPointLock : MonoBehaviour
{
    [Header("Assign")]
    public Transform mountPoint;   // MountPoint
    public Transform riderRig;     // OVRCameraRig or OVRPlayer

    [Header("Options")]
    public bool lockRotation = true;        // Disable to lock position only
    public bool lockOnlyYaw = true;         // Usually feels more natural in VR

    Vector3 mountLocalOffset;
    Quaternion mountLocalRotOffset;

    void Start()
    {
        if (!mountPoint) return;

        mountLocalOffset = transform.InverseTransformPoint(mountPoint.position);
        mountLocalRotOffset = Quaternion.Inverse(transform.rotation) * mountPoint.rotation;
    }

    void LateUpdate()
    {
        if (!mountPoint) return;

        // Keep the mount point aligned to the horse root
        mountPoint.position = transform.TransformPoint(mountLocalOffset);

        if (lockRotation)
        {
            if (lockOnlyYaw)
            {
                // Lock yaw only
                Vector3 fwd = transform.forward; fwd.y = 0f;
                if (fwd.sqrMagnitude > 0.0001f)
                    mountPoint.rotation = Quaternion.LookRotation(fwd.normalized, Vector3.up);
            }
            else
            {
                mountPoint.rotation = transform.rotation * mountLocalRotOffset;
            }
        }

        // Lock the rider rig to the mount point
        if (riderRig)
        {
            riderRig.position = mountPoint.position;
            if (lockRotation && !lockOnlyYaw)
                riderRig.rotation = mountPoint.rotation;
        }
    }
}
