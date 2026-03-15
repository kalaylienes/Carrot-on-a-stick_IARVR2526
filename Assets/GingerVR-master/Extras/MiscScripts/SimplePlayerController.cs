using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimplePlayerController : MonoBehaviour
{
    bool canUp, canDown, canLeft, canRight = false;
    Rigidbody rb;
    float speed = 10;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Move(float x, float z){
        rb.linearVelocity = new Vector3(x*speed, x*speed/2, z*speed);
    }

    void Update()
    {
       Move(Input.GetAxis("Horizontal"),Input.GetAxis("Vertical"));
    }
}
