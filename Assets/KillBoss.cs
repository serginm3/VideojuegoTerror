using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillBoss : MonoBehaviour
{
    public static KillBoss instance;
    public RaycastHit rayHit;
    public BoxCollider collider;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        collider.enabled = false;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Boss"))
        {
            BigMonsterDMGController.instance.TakeDamage(1);
        }
    }

    public void ActivateKill()
    {
        collider.enabled = true;
    }
}
