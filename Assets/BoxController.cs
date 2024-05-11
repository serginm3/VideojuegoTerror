using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxController : MonoBehaviour
{
    public Animator anim;


    public void OnTriggerEnter(Collider other)
    {
        BoxesSpawner.instance.SetTouched(true);
        anim.SetBool("isTouched", true);
        anim.enabled = false;
    }
}
