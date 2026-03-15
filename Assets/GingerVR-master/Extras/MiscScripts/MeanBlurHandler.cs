using UnityEngine;

[ExecuteInEditMode]
public class MeanBlurHandler : MonoBehaviour
{
    public Material meanBlurMaterial; // Assign a material created from the shader

    [Range(0, 40)]
    public int intensity;

    void OnRenderImage(RenderTexture src, RenderTexture dst)
    {

        RenderTexture renderTexture = RenderTexture.GetTemporary(src.width, src.height);

        Graphics.Blit(src, renderTexture); // Copy the source texture

        // Apply the effect for the configured number of passes
        for (int i = 0; i < intensity; i++)
        {
            RenderTexture tempTexture = RenderTexture.GetTemporary(src.width, src.height); // Temporary buffer for the effect pass
            Graphics.Blit(renderTexture, tempTexture, meanBlurMaterial);
            RenderTexture.ReleaseTemporary(renderTexture); // Release the previous temporary texture 
            renderTexture = tempTexture;
        }

        Graphics.Blit(renderTexture, dst);
        RenderTexture.ReleaseTemporary(renderTexture);
    }
}