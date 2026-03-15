using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]

public class DynamicFOV : MonoBehaviour
{
    public GameObject player;
    public Material circleEffectMaterial; // Assign a material created from the shader

    public float decaySpeed = 20f; 

    public float minViewValue = .5f;
    public float maxViewValue = 1.5f;
    

    Vector3 lastPosition;
    Vector3 lastOrientation;
    
    Rigidbody rigidbody;
    bool usingRigidbody;

    public float decayRate = -.001f;
    public float angluarSpeedModifier = .1f;
    public float translationSpeedModifier = .1f;
    public float testRad = .5f;
    

    Vector3 angularVelocity;
    Vector3 translationalVelocity;


    // Minimum supported value is 60
    float checkTime = .1f;
    IEnumerator TrackVelocities(){
        Vector3 lastRotation = new Vector3(0,0,0);
        Vector3 lastPosition = transform.position;
        while(true){
            
            Vector3 rotationDelta = transform.localEulerAngles - lastRotation;
            lastRotation = transform.localEulerAngles;
            

            Vector3 translationDelta = transform.position - lastPosition;
            lastPosition = transform.position;

            

            angularVelocity = rotationDelta / checkTime;
            translationalVelocity = translationDelta / checkTime;

            yield return new WaitForSeconds(checkTime);
        }
    }
    

    void Start()
    {

        if(player == null){
            player = this.gameObject;
        }
        if(circleEffectMaterial == null){
            circleEffectMaterial = Resources.Load("GingerVR-master/SicknessReductionTechniques/Materials/CircleEffectMat") as Material;
        }

        lastPosition = player.transform.position;
        lastOrientation = player.transform.eulerAngles;

        rigidbody = player.GetComponent<Rigidbody>();
        if(rigidbody == null){
            usingRigidbody = false;
            StartCoroutine(TrackVelocities());
        }else{
            usingRigidbody = true;
        }
    }



    
    float speed = 0;
    float angularSpeed = 0;
    public float viewRadius = 0f; // Range: 0 to 0.5



    void Update()
    {
        float translationalSpeed;
        float rotationalSpeed;


        translationalSpeed = translationalVelocity.magnitude;
        rotationalSpeed = angularVelocity.magnitude;
     

        float cRate = ((translationalSpeed - decaySpeed) * translationSpeedModifier) + (rotationalSpeed*angluarSpeedModifier);


        
        if(translationalSpeed <= decaySpeed){
            viewRadius -= decayRate;
            
           
        }else{
            viewRadius -= cRate;
            
        }
        if(viewRadius > maxViewValue){
                viewRadius = maxViewValue;
                
            }
        if(viewRadius < minViewValue){
                viewRadius = minViewValue;
        }

        circleEffectMaterial.SetFloat("_viewRadius", viewRadius);

        
        lastPosition = player.transform.position;
        

    }

    void OnRenderImage(RenderTexture src, RenderTexture dst){
    

        RenderTexture renderTexture = RenderTexture.GetTemporary(src.width, src.height);

        Graphics.Blit(src, renderTexture); // Copy the source texture

        // Apply the effect for the configured number of passes

        RenderTexture tempTexture = RenderTexture.GetTemporary(src.width, src.height); // Temporary buffer for the effect pass
        Graphics.Blit(renderTexture, tempTexture, circleEffectMaterial);
        RenderTexture.ReleaseTemporary(renderTexture); // Release the previous temporary texture 
        renderTexture = tempTexture;

        Graphics.Blit(renderTexture, dst);
        RenderTexture.ReleaseTemporary(renderTexture);
    }
}
