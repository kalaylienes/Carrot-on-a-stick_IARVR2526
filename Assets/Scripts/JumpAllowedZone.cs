using UnityEngine;

public class JumpAllowedZone : MonoBehaviour
{
    public static int InsideCount = 0;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            InsideCount++;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            InsideCount = Mathf.Max(0, InsideCount - 1);
    }

    public static bool IsAllowed => InsideCount > 0;
}
