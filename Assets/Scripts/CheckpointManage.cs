using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointManage : MonoBehaviour
{
    public Checkpoint[] allcp;
    void Start()
    {
        allcp = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void DeactivateAp()
    {
        foreach(Checkpoint cp in allcp)
        {
            cp.Deacticate();
        }
    }
}
