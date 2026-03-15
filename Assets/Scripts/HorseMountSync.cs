using UnityEngine;

public class MountFollow : MonoBehaviour
{
    public Transform mountPoint; // at üzerindeki MountPoint
    public bool followRotation = true;

    void LateUpdate()
    {
        if (!mountPoint) return;

        transform.position = mountPoint.position;

        if (followRotation)
            transform.rotation = mountPoint.rotation;
    }
}
