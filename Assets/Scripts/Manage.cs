using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Manage : MonoBehaviour
{
    // Start is called before the first frame update
    //public static Manage instance;
    // private void Awake()
    // {
    // instance = this;
    // }
    //public Player player;
    public Image[] hearticon;
    public Sprite heartfull, heartempty;
    public TMP_Text livess;
    public GameObject gameover;
    public GameObject gamePause;
    public TMP_Text Fruits;
    public Image fadescene;
    public GameObject cont;
    void Start()
    {
        // Scene reload hone ke baad pehla kaam
        // InfoTracker se purana data le aao
        Fruits.text = InfoTracker.instance.collectedfruit.ToString();
        livess.text = InfoTracker.instance.collectedhealth.ToString();
            // ✅
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Pause();
        }

    }
    public void Damagehealth(int health)
    {
        for (int i = 0; i < hearticon.Length; i++)
        {
            hearticon[i].enabled = true;
            /*if (health <= i)
            {
                hearticon[i].enabled = false;
        }*/
            if (health > i)
            {
                hearticon[i].sprite = heartfull;
            } else
            {
                hearticon[i].sprite = heartempty;
            }
        }

    }
    public void displaylives(int lives)
    {
        InfoTracker.instance.collectedhealth = lives;

        livess.text = InfoTracker.instance.collectedhealth.ToString();
    }

    public void GameStart()
    {
        gameover.SetActive(true);

    }

    public void Restartt()
    {
        PlayerPrefs.HasKey("cuurentlevel");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
        //Debug.Log("Restart");
    }
    public void Pause()
    {
        Time.timeScale = 0f;
        gamePause.SetActive(true);


    }
    public void Resume()
    {
        Debug.Log("restart");
        Time.timeScale = 1f;
        gamePause.SetActive(false);

    }
    public void AddAmount(int amt)
    {
        
        // Pehle InfoTracker mein save karo
        InfoTracker.instance.collectedfruit += amt; // ✅ save

        // Phir UI update karo
        Fruits.text = InfoTracker.instance.collectedfruit.ToString(); // ✅ show
    }

    public void Main()
    {
        SceneManager.LoadScene(0);
    }

    public void Faded()
    {
        StartCoroutine(loadafterfade());
    }

    IEnumerator loadafterfade()
    {
        // Fade IN (alpha 0 → 1)
        while (fadescene.color.a < 1f)
        {
            fadescene.color = new Color(fadescene.color.r, fadescene.color.g, fadescene.color.b, Mathf.MoveTowards(fadescene.color.a, 1f, 2 * Time.deltaTime));
            yield return null;
        }

        yield return new WaitForSeconds(0.75f);

        // Fade OUT (alpha 1 → 0)
        while (fadescene.color.a > 0f)
        {
            fadescene.color = new Color(fadescene.color.r, fadescene.color.g, fadescene.color.b, Mathf.MoveTowards(fadescene.color.a, 0f, 2 * Time.deltaTime));
            yield return null;
        }

        Restartt();
    }
    public void Continue()
    {
        PlayerPrefs.GetInt("currentlevel");
    }

}
