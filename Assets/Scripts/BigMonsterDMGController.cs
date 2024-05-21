using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class BigMonsterDMGController : MonoBehaviour
{
    public static BigMonsterDMGController instance;
    public int HP = 5;
    public int fase = 3;
    private Animator anim;
    public bool isKillable = false;
    public AudioSource growlMonster;
    public AudioSource breathMonster;

    private void Awake()
    {
        instance = this;
    }

    // Update is called once per frame
    private void Start()
    {
        
        anim = GetComponent<Animator>();
    }
    public void TakeDamage(int damage)
    {
        Debug.Log("NOOO DAÑITO");
        HP = HP - damage;

        anim.SetTrigger("hit");
        Debug.Log("Monster: " + HP);
        if (HP < 1)
        {
            GetComponent<EnemyController_version2>().Stun();
            HP = 5;
            if (isKillable)
            {
                fase = fase - 1;
                if (fase < 1)
                {
                    gameObject.SetActive(false);
                    Time.timeScale = 1f;
                    SceneManager.LoadScene("Menu");
                    Cursor.lockState = CursorLockMode.None;
                }
            }
        }
    }

    public void playGrowlSound ()
    {

        growlMonster.Play();

    }

    public void playBreathSound()
    {

        breathMonster.Play();

    }

    public void StunEnemy()
    {
        anim.SetTrigger("hit");

        GetComponent<EnemyController_version2>().Stun();
    }
}
