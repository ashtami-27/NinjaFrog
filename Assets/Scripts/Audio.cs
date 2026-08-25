using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio : MonoBehaviour
{
    public static Audio instance;
    // Start is called before the first frame update

    public AudioSource mainmenu, bossbattle, levelcomplete;
    public AudioSource[] ads;
    //public AudioSource[] sfx;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else{
            Destroy(this.gameObject);
        }
    }
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StopMusic()
    {
        mainmenu.Stop();
        bossbattle.Stop();
        levelcomplete.Stop();
        foreach(AudioSource asd in ads)
        {
            asd.Stop();
        }

    }
    public void MenuMusic()
    {
        StopMusic();
        mainmenu.Play();
    }

    public void BattleMusic()
    {
        StopMusic();
        bossbattle.Play();
    }

   public void LevelMusic()
    {
        StopMusic();
        levelcomplete.Play();
    }

    public void LevelDone(int track)
    {
        StopMusic();
        ads[track].Play();
    }

    /*public void Sfxplaying(int sfxtoplay)
    {
        sfx[sfxtoplay].Stop();
        sfx[sfxtoplay].pitch = Random.Range(0.75f, 1.25f);
        sfx[sfxtoplay].Play();


    }*/
    
}
