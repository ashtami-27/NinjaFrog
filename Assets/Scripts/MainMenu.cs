using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public int startgame, startfruit;
    public GameObject conty;
    public static MainMenu instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }


    void Start()
    {

        Audio.instance.MenuMusic();
        if (PlayerPrefs.HasKey("currentlevel"))
        {
            conty.SetActive(true);
            //callcontinue();
        }
    }

    // Update is called once per frame
    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.C))
        {
            PlayerPrefs.DeleteAll();
        }
#endif

    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void StartGame()
    {
        InfoTracker.instance.collectedhealth = startgame;
        InfoTracker.instance.collectedfruit = startfruit;
        InfoTracker.instance.SaveInfo();
        SceneManager.LoadScene(1);
    }
    public void callcontinue()
    {
        SceneManager.LoadScene(PlayerPrefs.GetInt("currentlevel"));
        Time.timeScale = 1.0f;

    }
}
