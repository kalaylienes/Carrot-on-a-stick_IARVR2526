using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateTester : MonoBehaviour
{
    public GameObject subject;
    public bool locking = false;
    public bool lockX;
    public bool lockY;
    public bool lockZ;
    Vector3 savedRotation;
    bool needToSave = true;
    void Start()
    {
        
    }

    void Update()
    {
        
        if(locking){
            if(needToSave){
                savedRotation = subject.transform.localEulerAngles;
                needToSave = false;
            }


            Vector3 inverseRot = Quaternion.Inverse(subject.transform.localRotation).eulerAngles;
            
            transform.rotation = Quaternion.identity;
            transform.position = new Vector3(0,0,0);


            transform.RotateAround(subject.transform.position, new Vector3(0,1,0), inverseRot.y);

            transform.RotateAround(subject.transform.position, new Vector3(0,1,0), savedRotation.y);
        }
        
    }
}
