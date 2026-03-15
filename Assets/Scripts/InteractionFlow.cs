using UnityEngine;

public class InteractionFlow : MonoBehaviour
{
    [Header("World Groups")]
    public GameObject parkourGroup;     // Main parkour world
    public GameObject lassoGroup;       // Interaction world group

    [Header("Optional")]
    public HorseLocomotionController horse;
    public bool freezeHorseInLasso = true;

    [Header("Carrot/Hook swap")]
    public CarrotHookMode carrotHookMode;

    [Header("Interaction Objects (show only in interaction mode)")]
    public GameObject interactionObjectsRoot;   // Parent for interaction-only objects

    [Header("Start button visual toggle (optional)")]
    public GameObject labelStart; // Label_Start
    public GameObject labelDone;  // Label_Done

    [Header("State (read-only)")]
    [SerializeField] bool inInteractionMode;

    void Start()
    {
        // Start in parkour mode
        if (parkourGroup) parkourGroup.SetActive(true);
        if (lassoGroup) lassoGroup.SetActive(false);

        if (interactionObjectsRoot) interactionObjectsRoot.SetActive(false);

        // Start with carrot mode enabled
        if (carrotHookMode) carrotHookMode.SetHookMode(false);

        ApplyButtonLabel(false);
    }

    // Call this from the Start object's ShootTarget.OnShot event
    public void ToggleInteraction()
    {
        if (!inInteractionMode) EnterInteractionMode();
        else ExitInteractionMode();
    }

    public void EnterInteractionMode()
    {
        inInteractionMode = true;

        if (parkourGroup) parkourGroup.SetActive(false);
        if (lassoGroup) lassoGroup.SetActive(true);

        if (interactionObjectsRoot) interactionObjectsRoot.SetActive(true);

        // Switch from carrot mode to hook mode
        if (carrotHookMode) carrotHookMode.SetHookMode(true);

        if (horse && freezeHorseInLasso)
            horse.canMove = false;

        ApplyButtonLabel(true);

        Debug.Log("[InteractionFlow] Interaction Mode ENTER ✅", this);
    }

    public void ExitInteractionMode()
    {
        inInteractionMode = false;

        if (lassoGroup) lassoGroup.SetActive(false);
        if (parkourGroup) parkourGroup.SetActive(true);

        if (interactionObjectsRoot) interactionObjectsRoot.SetActive(false);

        // Switch from hook mode back to carrot mode
        if (carrotHookMode) carrotHookMode.SetHookMode(false);

        ApplyButtonLabel(false);

        Debug.Log("[InteractionFlow] Interaction Mode EXIT ✅", this);
    }

    void ApplyButtonLabel(bool showDone)
    {
        if (labelStart) labelStart.SetActive(!showDone);
        if (labelDone) labelDone.SetActive(showDone);
    }
}
