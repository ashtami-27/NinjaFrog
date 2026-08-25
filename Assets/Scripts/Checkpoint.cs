using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public bool ischecked;
    public Animator anim;
    public CheckpointManage cm;
   
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && ischecked == false)
        {
            //Audio.instance.Sfxplaying(3);
            cm.DeactivateAp();
            anim.SetBool("isActive", true);
            ischecked = true;
          
           

        }
    }
    public void Deacticate()
    {
        anim.SetBool("isActive", false);
        ischecked = false;
    }

}
