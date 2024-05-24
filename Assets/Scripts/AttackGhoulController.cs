using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class AttackGhoulController : MonoBehaviour
{
    public Transform target;
    bool invulnerable = false;
    public Animator anim;

    private void Start()
    {
       
        anim = gameObject.GetComponentInParent<Animator>();
    }
    void OnTriggerStay(Collider player)
    {
        if (player.tag == "Player")
        {

            if (invulnerable) return;

            // Set the invulnerable flag to true
            invulnerable = true;
            anim.SetTrigger("Hit");
            Debug.Log("-1 HP");
            GameObject.Find("HP").GetComponent<HPController>().UpdateHealth(-1);

            // Start the damage delay Coroutine
            StartCoroutine(damage());
        }

        // This Coroutine will wait for the specified amount of time before setting the invulnerable flag to false
       
    }


    private IEnumerator damage()
    {
        yield return new WaitForSeconds(1.0f);

        // Set the invulnerable flag to false
        invulnerable = false;
        
    }
    
}


