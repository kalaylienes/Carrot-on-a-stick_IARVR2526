using UnityEngine;
using UnityEngine.Events;

public class ShootTarget : MonoBehaviour
{
    [Header("Called when this object is shot")]
    public UnityEvent OnShot;

    [Header("Debug")]
    public bool logWhenShot = true;

    // Shared entry point called by RevolverShooter
    public void Shot()
    {
        if (logWhenShot)
            Debug.Log($"[ShootTarget] Shot() hit on: {name}", this);

        OnShot?.Invoke();
    }
}
