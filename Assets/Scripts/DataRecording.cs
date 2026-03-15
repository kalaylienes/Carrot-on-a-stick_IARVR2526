using System.Collections.Generic;
using UnityEngine;

public class DataRecording : MonoBehaviour
{
    public struct ObjectInteractionData
    {
        public string round;
        public int number;
        public float taskTime;
        public Vector3 error; // Distance error between the matching marker cubes

        public ObjectInteractionData(string round, int number, float taskTime, Vector3 error)
        {
            this.round = round;
            this.number = number;
            this.taskTime = taskTime;
            this.error = error;
        }
    }
    
    public List<ObjectInteractionData> dataList = new();


    public void AddOneData(string round, int number, float taskTime, Vector3 error)
    {
        dataList.Add(new ObjectInteractionData(round, number, taskTime, error));
    }


    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
