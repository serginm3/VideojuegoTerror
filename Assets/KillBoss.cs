using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillBoss : MonoBehaviour
{

    public RaycastHit rayHit;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Boss"))
        {
            BigMonsterDMGController.instance.TakeDamage(1);
        }
    }
}
