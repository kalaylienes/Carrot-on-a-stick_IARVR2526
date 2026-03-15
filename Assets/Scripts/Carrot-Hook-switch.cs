using UnityEngine;

public class CarrotHookMode : MonoBehaviour
{
    [Header("Carrot visuals to hide")]
    public GameObject layer1;
    public GameObject layer2;

    [Header("Hook visuals to show (usually under CarrotAttachPoint)")]
    public GameObject hookVisual; // Parent object for the hook visuals

    [Header("Optional: keep these always ON (usually no need)")]
    public Transform carrotAttachPoint;


    [SerializeField] bool hookMode;

    void Awake()
    {
        Apply();
    }

    public void SetHookMode(bool enabled)
    {
        hookMode = enabled;
        Apply();
    }

    void Apply()
    {
        // Hide the carrot visuals
        if (layer1) layer1.SetActive(!hookMode);
        if (layer2) layer2.SetActive(!hookMode);

        // Show the hook visuals
        if (hookVisual) hookVisual.SetActive(hookMode);

        // Keep rope anchors and physics components active
        if (carrotAttachPoint) carrotAttachPoint.gameObject.SetActive(true);
    }
}
