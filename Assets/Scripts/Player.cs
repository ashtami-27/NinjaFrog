using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float movespeed;
    public Rigidbody2D rb;
    private float jumpSpeed=18;
    public Transform groundpoint;
    public float circleradius;
    public LayerMask whatiscolliding;
    public bool isGround;
    public bool candoublejump;
    public Animator anim;
    public int health;
    public Manage mg;
    public Color normal, damage;
    public SpriteRenderer spr;
    public bool isdamage = false;
    private float knockoffspeed = 5f;
    public bool canmove;
    public int lives;
    public GameObject effect;
    public int level;
    public static Player instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }



    void Start()
    {
        
        //Manage.instance.Damagehealth(health);
        mg.GetComponent<Manage>().Damagehealth(health);
       // transform.position = new Vector3(-10.86f, 2.1f, 0f);
        mg.GetComponent<Manage>().displaylives(lives);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (canmove == true)
        {


            if (transform.position.x < -14.9f)
            {
                transform.position = new Vector3(-10.86f, 2.1f, 0f);
                lives = lives - 1;
                mg.GetComponent<Manage>().displaylives(lives);

                if (lives <= 0)
                {
                    mg.GetComponent<Manage>().GameStart();
                    gameObject.SetActive(false);

                }

            }

            if (canmove == true)
            {


                isGround = Physics2D.OverlapCircle(groundpoint.position, circleradius, whatiscolliding);

                rb.velocity = new Vector2(Input.GetAxis("Horizontal") * movespeed, rb.velocity.y);

                if (Input.GetButtonDown("Jump"))
                {
                    if (isGround == true)
                    {
                        Jump();
                        candoublejump = true;


                    }
                    else
                    {
                        if (candoublejump == true)
                        {
                            Jump();

                            candoublejump = false;


                        }
                    }

                }
                if (rb.velocity.x >= 0)
                {
                    transform.localScale = Vector3.one;
                }
                if (rb.velocity.x < 0)
                {
                    transform.localScale = new Vector3(-1f, 1f, 1f);
                }
            }
        }
        anim.SetFloat("speed", Mathf.Abs(rb.velocity.x));
        anim.SetFloat("yspeed", rb.velocity.y);
        anim.SetBool("isGrounded", isGround);
        /*if (Input.GetKeyDown(KeyCode.H))
        {
            Addhealth(1);
        }*/


    }
   public void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
        //Audio.instance.Sfxplaying(13);
    }
    public void Damage()
    {
        //Audio.instance.Sfxplaying(12);
        knockoff();
        isdamage = true;
        anim.SetBool("ishit", isdamage);
        isdamage = false;
        StartCoroutine(Hit());
        
        health = health - 1;
        mg.GetComponent<Manage>().Damagehealth(health);
        if (health <= 0)
        {
            mg.GetComponent<Manage>().GameStart();
            gameObject.SetActive(false);


        }
        else
        {
            effect.SetActive(true);
            StartCoroutine(Changes());
          
        }
        
       

    }
    IEnumerator Changes()
    {
        spr.color = damage;
        yield return new WaitForSeconds(0.75f);
        spr.color = normal;

    }
    IEnumerator Hit()
    {
        yield return new WaitForSeconds(0.5f);
        anim.SetBool("ishit", isdamage);
    }
    public void knockoff()
    {
        
        if (canmove == false) return;
        canmove = false;
        if(transform.localScale.x >= 0f)
        {
            rb.velocity = new Vector2(-knockoffspeed, rb.velocity.y);
        }
        else
        {
            rb.velocity = new Vector2(knockoffspeed, rb.velocity.y);
        }
        StartCoroutine(Canknockoff());
    }
    IEnumerator Canknockoff()
    {
        yield return new WaitForSeconds(1f);
        canmove = true;
        
    }
    public void Addhealth(int amt)
    {
       // Audio.instance.Sfxplaying(15);
        health += amt;
        mg.GetComponent<Manage>().Damagehealth(health);

    }

    public void FullHealth()
    {
        //Audio.instance.Sfxplaying(15);
        health = 5;
        mg.GetComponent<Manage>().Damagehealth(health);
    }
    public void AddLives()
    {
        //Audio.instance.Sfxplaying(8);
        //lives = lives + 1;
        mg.GetComponent<Manage>().displaylives(lives);

    }
   
  
    
}
