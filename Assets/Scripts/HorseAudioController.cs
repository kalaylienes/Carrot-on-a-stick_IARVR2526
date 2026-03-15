using UnityEngine;

public class HorseAudioController : MonoBehaviour
{
    [Header("Refs")]
    public HorseLocomotionController horse;   // Matching locomotion controller on the same root
    public AudioSource hoofSlow;
    public AudioSource hoofMid;
    public AudioSource hoofFast;
    public AudioSource oneShots;

    [Header("Footstep crossfade")]
    public float slowStart = 0.1f;   // speed (m/s)
    public float midStart = 2.0f;
    public float fastStart = 5.0f;
    public float fadeSpeed = 8f;     // Volume smoothing speed

    [Header("Jump / Neigh")]
    public AudioClip jumpNeigh;
    public float jumpMinInterval = 0.6f;

    [Header("Random snort")]
    public AudioClip snort;
    public Vector2 snortInterval = new Vector2(8f, 18f);
    [Range(0f, 1f)] public float snortChance = 0.6f;

    float lastJumpSfxTime;
    float nextSnortTime;

    void Start()
    {
        SafeStartLoop(hoofSlow);
        SafeStartLoop(hoofMid);
        SafeStartLoop(hoofFast);

        ScheduleNextSnort();
    }

    void Update()
    {
        if (!horse) return;

        float v = Mathf.Abs(horse.CurrentSpeed);

        // 1) Crossfade between the three footstep loops
        float slowT = Mathf.InverseLerp(0f, midStart, v);
        float midT = Mathf.InverseLerp(slowStart, fastStart, v);
        float fastT = Mathf.InverseLerp(midStart, fastStart, v);

        float slowVol = (v < slowStart) ? 0f : Mathf.Clamp01(1f - slowT);
        float midVol = Mathf.Clamp01(midT) * Mathf.Clamp01(1f - fastT);
        float fastVol = (v < fastStart) ? 0f : Mathf.Clamp01(fastT);

        // Mute hoof loops when movement is disabled
        if (!horse.canMove) { slowVol = midVol = fastVol = 0f; }

        SetVol(hoofSlow, slowVol);
        SetVol(hoofMid, midVol);
        SetVol(hoofFast, fastVol);

        // 2) Play random snorts
        if (Time.time >= nextSnortTime)
        {
            if (snort && oneShots && Random.value <= snortChance)
                oneShots.PlayOneShot(snort, 0.8f);

            ScheduleNextSnort();
        }
    }

    public void PlayJumpNeigh()
    {
        if (!jumpNeigh || !oneShots) return;
        if (Time.time - lastJumpSfxTime < jumpMinInterval) return;

        oneShots.PlayOneShot(jumpNeigh, 1f);
        lastJumpSfxTime = Time.time;
    }

    void ScheduleNextSnort()
    {
        nextSnortTime = Time.time + Random.Range(snortInterval.x, snortInterval.y);
    }

    static void SafeStartLoop(AudioSource src)
    {
        if (!src) return;
        src.loop = true;
        if (!src.isPlaying) src.Play();
        src.volume = 0f;
    }

    void SetVol(AudioSource src, float target)
    {
        if (!src) return;
        src.volume = Mathf.Lerp(src.volume, target, 1f - Mathf.Exp(-fadeSpeed * Time.deltaTime));
    }
}
