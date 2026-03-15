using UnityEngine;

public class WindCarrotZone : MonoBehaviour
{
    [Header("What should trigger the wind? (optional filter)")]
    public Transform requiredRoot;     // Usually the horse root or mount point
    public bool useTagFilter = false;
    public string requiredTag = "Player";

    [Header("Carrot Visual (PHYSICS)")]
    public Rigidbody carrotRb;         // Optional Rigidbody on the carrot
    public float windForce = 18f;
    [Range(0f, 1f)] public float sidewaysOnly = 1f;

    [Header("Wind Direction (world)")]
    public Vector3 windDirection = new Vector3(-1, 0, 0);

    [Header("Gust")]
    public float gustSpeed = 3f;
    public float gustMin = 0.35f;
    public float gustMax = 1.0f;
    public float forceSmooth = 6f;     // Smoothing for wind ramp-in and ramp-out

    [Header("Optional: CarrotTarget offset (steering target)")]
    public Transform carrotTarget;     // Optional steering target
    public float targetMaxOffset = 0.25f;
    public float targetSmooth = 8f;

    [Header("Optional FX")]
    public ParticleSystem windParticles;
    public AudioSource windAudio;
    [Range(0f, 1f)] public float windVolume = 0.7f;

    bool inside;
    float wind01;                 // Smoothed zone influence in the 0..1 range
    float wind01Vel;              // Reserved smoothing helper
    Vector3 targetBaseLocalPos;
    bool targetCaptured;
    Vector3 targetOffset;

    void Start()
    {
        if (windParticles) windParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (windAudio)
        {
            windAudio.playOnAwake = false;
            windAudio.loop = true;
            windAudio.volume = 0f;
        }
    }

    void Update()
    {
        // 1) Smooth the zone influence
        float targetWind01 = inside ? 1f : 0f;
        // Exponential smoothing for stable transitions
        wind01 = Mathf.Lerp(wind01, targetWind01, 1f - Mathf.Exp(-forceSmooth * Time.deltaTime));

        // 2) Offset the steering target
        if (carrotTarget)
        {
            if (!targetCaptured)
            {
                targetBaseLocalPos = carrotTarget.localPosition;
                targetCaptured = true;
            }

            float gust = Gust01();
            Vector3 dir = windDirection.sqrMagnitude > 0.0001f ? windDirection.normalized : Vector3.right;

            // Restrict the offset to the horizontal plane
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) dir = Vector3.right;
            dir.Normalize();

            Vector3 desiredOffset = dir * (targetMaxOffset * gust * wind01);
            targetOffset = Vector3.Lerp(targetOffset, desiredOffset, 1f - Mathf.Exp(-targetSmooth * Time.deltaTime));
            carrotTarget.localPosition = targetBaseLocalPos + targetOffset;
        }

        // 3) Update visual and audio feedback
        UpdateFX(wind01);
    }

    void FixedUpdate()
    {
        // Apply wind forces in FixedUpdate to reduce jitter
        if (!carrotRb) return;

        if (wind01 <= 0.001f) return;

        Vector3 dir = windDirection.sqrMagnitude > 0.0001f ? windDirection.normalized : Vector3.right;

        // Blend between full wind direction and horizontal-only wind
        Vector3 horiz = new Vector3(dir.x, 0f, dir.z);
        if (horiz.sqrMagnitude < 0.0001f) horiz = Vector3.right;
        horiz.Normalize();
        dir = Vector3.Lerp(dir, horiz, sidewaysOnly).normalized;

        float gust = Gust01();

        // Acceleration mode is frame-rate independent
        Vector3 force = dir * (windForce * gust * wind01);
        carrotRb.AddForce(force, ForceMode.Acceleration);
    }

    float Gust01()
    {
        float s = Mathf.Sin(Time.time * gustSpeed) * 0.5f + 0.5f; // 0..1
        return Mathf.Lerp(gustMin, gustMax, s);
    }

    void UpdateFX(float a01)
    {
        if (windParticles)
        {
            if (a01 > 0.05f)
            {
                if (!windParticles.isPlaying) windParticles.Play();
            }
            else
            {
                if (windParticles.isPlaying) windParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        if (windAudio)
        {
            if (a01 > 0.05f)
            {
                if (!windAudio.isPlaying) windAudio.Play();
            }
            else
            {
                if (windAudio.isPlaying) windAudio.Stop();
            }

            float targetVol = windVolume * a01;
            windAudio.volume = Mathf.Lerp(windAudio.volume, targetVol, 1f - Mathf.Exp(-8f * Time.deltaTime));
        }
    }

    bool PassesFilter(Collider other)
    {
        if (useTagFilter && !other.CompareTag(requiredTag)) return false;

        if (requiredRoot == null) return true;

        Transform t = other.transform;
        return t == requiredRoot || t.IsChildOf(requiredRoot);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!PassesFilter(other)) return;
        inside = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (!PassesFilter(other)) return;
        inside = false;
    }
}

