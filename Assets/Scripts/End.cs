using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class End : MonoBehaviour
{

    public bool hasreached;
    public Animator anim;
    public GameObject block;
    public Manage mg;
    public int level;
    public static End instance;
    // Start is called before the first frame update\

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
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(hasreached == false)
        {
            if (other.CompareTag("Player"))
            {
                hasreached = true;
                block.SetActive(true);
               StartCoroutine(wait());

                anim.SetTrigger("isActivated");


            }

        }
    }
    IEnumerator wait()
    {
        yield return new WaitForSeconds(2f);

        InfoTracker.instance.GetInfo();
        InfoTracker.instance.SaveInfo();

        int nextLevel = level + 1;
        PlayerPrefs.SetInt("currentlevel", nextLevel);

        mg.GetComponent<Manage>().Faded();

        if (level == 2)
            SceneManager.LoadScene(1);
        else
            SceneManager.LoadScene(nextLevel);
    }
}
