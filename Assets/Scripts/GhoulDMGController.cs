using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class GhoulDMGController : MonoBehaviour
{
    public static GhoulDMGController instance;
    public int HP = 3;
    public int fase = 1;
    private Animator anim;
    public bool isKillable = false;
    public AudioSource growlMonster;
    public AudioSource breathMonster;
    private int counterStun = 0;
    private bool isDead = false;
    private GhoulController_version2 GhoulController;

    private void Awake()
    {
        instance = this;
        GhoulController = gameObject.GetComponentInParent<GhoulController_version2>();
    }

    // Update is called once per frame
    private void Start()
    {
        
        anim = GetComponent<Animator>();
    }
    public void TakeDamage(int damage)
    {
        HP = HP - damage;

        Debug.Log("Monster: " + HP);
        if (!isDead && !(HP <= 0))
        {
            playGrowlSound();

        }
        if (HP < 1)
        {
            GetComponent<GhoulController_version2>().Stun();
            if (isKillable)
            {
                fase = fase - 1;
                if (fase < 1)
                {

                    anim.SetTrigger("isDead");

                    isDead = true;

                    GhoulController.Dead();

                }
            }
        }
    }

    public void playGrowlSound ()
    {
        if (!isDead)
        {
            growlMonster.Play();
        }
        

    }

    public void playBreathSound()
    {
        if (!isDead)
        {
            breathMonster.Play();
        }

    }

    public void StunEnemy()
    {
        counterStun++;

        if (counterStun == 4)
        {
            GetComponent<GhoulController_version2>().Stun();
            counterStun = 0;
        }
    }
}
