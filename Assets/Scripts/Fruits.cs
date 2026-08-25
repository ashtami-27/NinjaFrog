using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruits : MonoBehaviour
{
    // Start is called before the first frame update
    public Collectible cb;
    public int amt;
    public Player pl;

    void Start()
    {
         
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
           // pl.GetComponent<Player>().AddLives();
            cb.GetComponent<Collectible>().Collected(amt);
            Destroy(this.gameObject);
            

        }
    }
}
