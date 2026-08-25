using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hit : MonoBehaviour
{
    public Player pl;
    public Animator anim;
    public bool hascontact;
    // Start is called before the first frame update
    void Start()
    {
        hascontact = false; 
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (hascontact == false)
            {
                pl.GetComponent<Player>().Damage();
                //Audio.instance.Sfxplaying(11);
            }


        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //Audio.instance.Sfxplaying(5);
            hascontact = true;
            anim.SetBool("hasdied", true);
            StartCoroutine(Isnotalive());

        }
    }
    IEnumerator Isnotalive()
    {
        yield return new WaitForSeconds(1f);
        anim.SetBool("hasdied", false);
       // Audio.instance.Sfxplaying(4);
        Destroy(this.gameObject);
       

        hascontact = false;
    }
}
