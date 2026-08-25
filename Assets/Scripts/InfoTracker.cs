using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoTracker : MonoBehaviour
{
    // Start is called before the first frame update
    public static InfoTracker instance;
    public int collectedhealth, collectedfruit,level;
    
    //public Player pl;
   // public Collectible cb;
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(this.gameObject);
            if (PlayerPrefs.HasKey("lives"))
            {
               collectedhealth= PlayerPrefs.GetInt("lives");
               collectedfruit= PlayerPrefs.GetInt("fruits");
                level = PlayerPrefs.GetInt("currentlevel");
                
            }
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    void Start()
    {
        collectedhealth = 0;
        collectedfruit = 0;
       // level = pl.GetComponent<Player>().level;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GetInfo()
    {
       collectedhealth = Player.instance.lives;
        collectedfruit = Collectible.instance. count;

    }
    public void SaveInfo()
    {

        PlayerPrefs.SetInt("lives", collectedhealth);
        PlayerPrefs.SetInt("fruits", collectedfruit);
        PlayerPrefs.SetInt("currentlevel", level);
    }
}
