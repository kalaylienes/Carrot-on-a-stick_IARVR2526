using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReverseMesh : MonoBehaviour
{
    void Start()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        System.Array.Reverse(mesh.triangles);
    }

    void Update()
    {
        
    }
}
