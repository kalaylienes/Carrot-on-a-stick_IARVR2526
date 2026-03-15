using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class ReinVisual : MonoBehaviour
{
    public Transform reinStart; // Rein anchor at the horse head
    public Transform reinEnd;   // Rein anchor at the left hand
    public int segments = 12;
    public float sag = 0.25f;   // Visual sag amount

    LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = segments;
    }

    void LateUpdate()
    {
        if (!reinStart || !reinEnd) return;

        Vector3 a = reinStart.position;
        Vector3 b = reinEnd.position;

        for (int i = 0; i < segments; i++)
        {
            float t = i / (float)(segments - 1);
            Vector3 p = Vector3.Lerp(a, b, t);

            // Simple sag parabola
            float s = 4f * t * (1f - t); // 0..1..0
            p += Vector3.down * (sag * s);

            lr.SetPosition(i, p);
        }
    }
}
