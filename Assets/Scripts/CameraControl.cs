using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform player;
    public Vector3 pos;
    public bool freezeVertical, freezeHorizontal;
    public bool canclamp;
    public Transform clampmin, clampmax;
    public Camera cam;
    public float halfheight, haldwidth;
    void Start()
    {
        pos = transform.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        clampmin.SetParent(null);
        clampmax.SetParent(null);
        halfheight = cam.orthographicSize;
        haldwidth = cam.orthographicSize * cam.aspect;
        transform.position = new Vector3(player.position.x, player.position.y, transform.position.z);
        if(freezeVertical == true)
        {
            transform.position = new Vector3(transform.position.x, pos.y, transform.position.z);
        }
        if (freezeHorizontal == true) {

            transform.position = new Vector3(pos.x,transform.position.y, transform.position.z);
        }
        if (canclamp == true)
        {
                         transform.position = new Vector3(Mathf.Clamp(transform.position.x, clampmin.position.x + haldwidth , clampmax.position.x - haldwidth), Mathf.Clamp(transform.position.y, clampmin.position.y + halfheight, clampmax.position.y - halfheight), transform.position.z);
        }

    }
    private void OnDrawGizmos()
    {
        if (canclamp == true)
        {
            Gizmos.color = Color.black;
            Gizmos.DrawLine(clampmin.position, new Vector3(clampmin.position.x,clampmax.position.y,0f));
            Gizmos.DrawLine(clampmin.position, new Vector3(clampmax.position.x, clampmin.position.y, 0f));

            Gizmos.DrawLine(clampmax.position, new Vector3(clampmin.position.x, clampmax.position.y, 0f));
            Gizmos.DrawLine(clampmax.position, new Vector3(clampmax.position.x, clampmin.position.y, 0f));


        }
    }
}
