using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public Manage mg;
    // Start is called before the first frame update
    public int count;
    public static Collectible instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Collected(int amt)
    {
        count += amt;
        mg.GetComponent<Manage>().AddAmount(amt); // ✅ amt — sahi hai
    }
}
