using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackController : MonoBehaviour
{
    public Transform target;

    void OnTriggerEnter(Collider player)
    {
        if (player.tag == "Player")
        {
            Debug.Log("-1 HP");

        }
    }
    
}


