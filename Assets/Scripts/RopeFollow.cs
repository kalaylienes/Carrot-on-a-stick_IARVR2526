using UnityEngine;

/// <summary>
/// Simple rope visual using LineRenderer:
/// draws a straight line from rod tip to carrot.
/// (You can add sag/curve later, but start simple and stable.)
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class RopeFollow : MonoBehaviour
{
    public Transform rodTip;
    public Transform carrot;

    [Header("Visual")]
    public int segments = 2;         // 2 = straight line
    public float sagAmount = 0.2f;   // only used if segments > 2

    private LineRenderer _lr;

    void Awake()
    {
        _lr = GetComponent<LineRenderer>();
        _lr.positionCount = Mathf.Max(2, segments);
    }

    void LateUpdate()
    {
        if (rodTip == null || carrot == null) return;

        int seg = Mathf.Max(2, segments);
        if (_lr.positionCount != seg) _lr.positionCount = seg;

        Vector3 a = rodTip.position;
        Vector3 b = carrot.position;

        // Straight line
        if (seg == 2)
        {
            _lr.SetPosition(0, a);
            _lr.SetPosition(1, b);
            return;
        }

        // Curved line with sag (parabola-ish)
        for (int i = 0; i < seg; i++)
        {
            float t = (float)i / (seg - 1);
            Vector3 p = Vector3.Lerp(a, b, t);

            // sag in the middle
            float sag = Mathf.Sin(t * Mathf.PI) * sagAmount;
            p += Vector3.down * sag;

            _lr.SetPosition(i, p);
        }
    }
}
