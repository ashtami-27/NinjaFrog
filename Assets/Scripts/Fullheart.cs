using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fullheart : MonoBehaviour
{
    public Player pl;
    public GameObject fh;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (pl.GetComponent<Player>().health != 5)
        {
            if (other.CompareTag("Player"))
            {
                pl.GetComponent<Player>().FullHealth();
                Destroy(this.gameObject);
                Instantiate(fh, transform.position, transform.rotation);
            }

        }

    }
}
