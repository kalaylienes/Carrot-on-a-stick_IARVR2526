using UnityEngine;

public class RevolverEquip : MonoBehaviour
{
    [Header("Refs")]
    public Transform leftHandAttach;
    public GameObject revolverPrefab;

    [Header("Pose in hand")]
    public Vector3 localPos;
    public Vector3 localEuler;

    [Header("OVR Input")]
    public OVRInput.Controller controller = OVRInput.Controller.LTouch;
    public OVRInput.Button toggleButton = OVRInput.Button.Three; // Left X maps to Button.Three

    [Header("Optional SFX")]
    public AudioSource sfxSource;
    public AudioClip equipClip;

    private GameObject spawned;
    private RevolverShooter shooter;

    void Update()
    {
        // Use multiple checks to support different controller backends
        bool toggle =
            OVRInput.GetDown(OVRInput.Button.Three) || // Active controller path
            OVRInput.GetDown(OVRInput.Button.Three, controller) ||
            OVRInput.GetDown(OVRInput.RawButton.X);    // Raw X

        // Editor fallback
        if (!toggle && Input.GetKeyDown(KeyCode.Alpha3)) toggle = true;

        if (!toggle) return;

        if (spawned == null) Equip();
        else Unequip();
    }


    void Equip()
    {
        if (!leftHandAttach || !revolverPrefab) return;

        spawned = Instantiate(revolverPrefab, leftHandAttach);
        spawned.transform.localPosition = localPos;
        spawned.transform.localRotation = Quaternion.Euler(localEuler);

        shooter = spawned.GetComponentInChildren<RevolverShooter>(true);
        if (shooter)
        {
            shooter.firingController = controller; // Fire from the left-hand controller
        }

        if (sfxSource && equipClip)
        {
            sfxSource.PlayOneShot(equipClip, 1f);
        }
    }

    void Unequip()
    {
        if (spawned) Destroy(spawned);
        spawned = null;
        shooter = null;
    }
}
