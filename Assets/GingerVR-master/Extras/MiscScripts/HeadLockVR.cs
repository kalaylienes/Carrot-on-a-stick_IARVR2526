using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeadLockVR : MonoBehaviour
{
    public string lockAxis = "Jump";
    bool cameraLocked = false;
    Quaternion lockedRotation;
    public GameObject parent;
    void Start()
    {
        
    }

    void Update(){
    }

    void LateUpdate()
    {
        Vector3 cameraAngles = Camera.main.transform.localEulerAngles;
        Vector3 parentAngles = new Vector3(cameraAngles.x-90, cameraAngles.y-90, cameraAngles.z-90);

        parent.transform.eulerAngles = parentAngles;
        if(Input.GetAxisRaw(lockAxis) != 0){
            Debug.Log("Locked Camera");
            if(!cameraLocked){
                cameraLocked = true;
                lockedRotation = Quaternion.identity;
            }
            Camera.main.transform.rotation = lockedRotation;
        }else if(Input.GetAxisRaw(lockAxis) == 0){
            cameraLocked = false;
        }
    }
}
