using UnityEngine;

public class RevolverShooter : MonoBehaviour
{
    [Header("Refs")]
    public Transform muzzle;
    public float range = 60f;

    [Header("Input")]
    public OVRInput.Controller firingController = OVRInput.Controller.LTouch;
    [Range(0f, 1f)] public float fireThreshold = 0.75f;
    public float fireCooldown = 0.25f;

    [Header("FX")]
    public AudioSource audioSource;
    public AudioClip fireClip;

    [Tooltip("Optional. If null, one will be created at runtime.")]
    public LineRenderer tracer;
    public float tracerTime = 0.03f;

    [Header("Tracer look")]
    public float tracerWidth = 0.01f;

    [Header("Hit")]
    public LayerMask hitMask = ~0;
    public bool debugDraw = false;

    float lastFireTime;

    void Awake()
    {
        EnsureTracer();
    }

    void Update()
    {
        if (!muzzle) return;

        float trig = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, firingController);

        if (trig >= fireThreshold && Time.time - lastFireTime >= fireCooldown)
        {
            Fire();
            lastFireTime = Time.time;
        }
    }

    void Fire()
    {
        // Play the shot sound
        if (audioSource && fireClip)
            audioSource.PlayOneShot(fireClip, 1f);

        Ray ray = new Ray(muzzle.position, muzzle.forward);

        if (debugDraw)
            Debug.DrawRay(ray.origin, ray.direction * range, Color.red, 0.2f);

        bool hitSomething = Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Collide);

        Vector3 endPoint = hitSomething ? hit.point : (muzzle.position + muzzle.forward * range);

        // Draw the tracer
        EnsureTracer();
        DrawTracer(muzzle.position, endPoint);

        if (hitSomething)
        {
            var target = hit.collider.GetComponentInParent<ShootTarget>();
            if (target != null)
            {
                target.Shot(); // Shared entry point used by ShootTarget
            }

            var rot = hit.collider.GetComponentInParent<ObjectTRotateOnShot>();
            if (rot != null)
                rot.RotateFromHit(hit.point);

            else if (debugDraw)
            {
                Debug.Log($"[RevolverShooter] Hit {hit.collider.name} but no ShootTarget in parents.", hit.collider);
            }
        }
    }

    void EnsureTracer()
    {
        if (tracer) return;

        var go = new GameObject("Tracer");
        go.transform.SetParent(transform, false);

        tracer = go.AddComponent<LineRenderer>();
        tracer.useWorldSpace = true;
        tracer.positionCount = 2;
        tracer.enabled = false;

        // Use a simple built-in material
        tracer.material = new Material(Shader.Find("Sprites/Default"));
        tracer.startWidth = tracerWidth;
        tracer.endWidth = tracerWidth;
        tracer.numCapVertices = 4;
    }

    void DrawTracer(Vector3 a, Vector3 b)
    {
        if (!tracer) return;

        tracer.positionCount = 2;
        tracer.SetPosition(0, a);
        tracer.SetPosition(1, b);
        tracer.enabled = true;

        CancelInvoke(nameof(HideTracer));
        Invoke(nameof(HideTracer), tracerTime);
    }

    void HideTracer()
    {
        if (tracer) tracer.enabled = false;
    }
}
