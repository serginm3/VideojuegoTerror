using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BigMonsterDMGController : MonoBehaviour
{
    int HP = 5;


    // Update is called once per frame
    public void TakeDamage(int damage)
    {
        
        HP = HP - damage;
        Debug.Log("Monster: " + HP);
        if (HP < 1)
        {
            GetComponent<EnemyController>().Stun();
            HP = 5;
        }
    }
}
