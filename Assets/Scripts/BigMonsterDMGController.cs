using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BigMonsterDMGController : MonoBehaviour
{
    int HP = 5;
    private Animator anim;

    // Update is called once per frame
    private void Start()
    {
        
        anim = GetComponent<Animator>();
    }
    public void TakeDamage(int damage)
    {
        
        HP = HP - damage;

        anim.SetTrigger("hit");
        Debug.Log("Monster: " + HP);
        if (HP < 1)
        {
            GetComponent<EnemyController>().Stun();
            HP = 5;
        }
    }
}
