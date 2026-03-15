using UnityEngine;

public class LockLocalTransform : MonoBehaviour
{
    Vector3 initialPos;
    Quaternion initialRot;
    Vector3 initialScale;

    void Awake()
    {
        initialPos = transform.localPosition;
        initialRot = transform.localRotation;
        initialScale = transform.localScale;
    }

    void LateUpdate()
    {
        transform.localPosition = initialPos;
        transform.localRotation = initialRot;
        transform.localScale = initialScale;
    }
}
