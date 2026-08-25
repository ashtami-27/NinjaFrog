using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform[] points;
    public int current;
    public float maxspeed;
    public float timeatpoints = 1f;
    public float waitatpoints;
    public Animator anim;
    void Start()
    {
        waitatpoints = timeatpoints;
        anim.SetBool("isRunning", true);
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, points[current].position, maxspeed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, points[current].position) < 0.01f)
        {
            waitatpoints -= Time.deltaTime;
            anim.SetBool("isRunning", false);

            if (waitatpoints <= 0f)
            {
                current++;
                anim.SetBool("isRunning", true);


                if (current >= points.Length)
                {
                    current = 0;
                }

                waitatpoints = timeatpoints;
            }
        }
        if(transform.position.x < points[current].position.x)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else
        {
            transform.localScale = Vector3.one;

        }

    }
}
