using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class BigMonsterDMGController : MonoBehaviour
{
    public static BigMonsterDMGController instance;
    public int HP = 1;
    private Animator anim;
    public bool isKillable = false;
    public AudioSource growlMonster;
    public AudioSource breathMonster;
    private int counterStun = 0;

    private void Awake()
    {
        instance = this;
        Debug.Log("[BUG] HOLA");
    }

    [ContextMenu("Test")]
    public void testSiRula ()
    {

        TakeDamage(1);
    }

    // Update is called once per frame
    private void Start()
    {
        
        anim = GetComponent<Animator>();
    }
    public void TakeDamage(int damage)
    {
        HP = HP - damage;

        anim.SetTrigger("hit");
        Debug.Log("[BUG] Monster: " + HP);
        if (HP < 1)
        {
            Debug.Log(GetComponent<EnemyController_version2>() == null);
            GetComponent<EnemyController_version2>().Stun();
            Debug.Log("[BUG] isKillable " + isKillable);
            if (isKillable)
            {
                Debug.Log("[BUG] Hello there");
                gameObject.SetActive(false);
                    Time.timeScale = 1f;
                    SceneManager.LoadScene("Outro");
                    //SceneManager.LoadScene("Menu");
                    Cursor.lockState = CursorLockMode.None;
            }
        }else
            Debug.Log("[BUG] nope");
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
        counterStun++;

        if (counterStun == 4)
        {
            GetComponent<EnemyController_version2>().Stun();
            counterStun = 0;
        }
    }
}
