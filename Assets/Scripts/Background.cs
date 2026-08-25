using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Background : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform sky, tree;
    private Transform thecam;
    [Range(0f, 1f)]
    public float parallexspeed;

    void Start()
    {
        thecam = Camera.main.transform;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        sky.position = new Vector3(thecam.position.x, thecam.position.y, sky.position.z);
        tree.position = new Vector3(thecam.position.x, thecam.position.y, tree.position.z);
    }
}
