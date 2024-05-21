using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillBoss : MonoBehaviour
{

    public RaycastHit rayHit;

    public void OnTriggerEnter(Collider other)
    {

        Debug.Log("iiiiii");
        if (other.CompareTag("Boss"))
        {
            Debug.Log("Hola");
            BigMonsterDMGController.instance.TakeDamage(1);
        }
    }
}
