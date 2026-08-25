using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{

    public Player pl;
    public int healthtoaddd;
    public GameObject pickupeffect;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")){
            if (pl.GetComponent<Player>().health != 5)
            {



                pl.GetComponent<Player>().Addhealth(healthtoaddd);
                Destroy(this.gameObject);
                Instantiate(pickupeffect, transform.position, Quaternion.identity);
            }

        }
       
    }
}
