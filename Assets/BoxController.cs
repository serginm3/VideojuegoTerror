using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxController : MonoBehaviour
{
    public static BoxController instance;
    public Animator anim;
    private bool imanActive = false;

    private void Awake()
    {
        instance = this;
    }

    public void OnTriggerEnter(Collider other)
    {
        BoxesSpawner.instance.SetTouched(true);
        anim.SetBool("isTouched", true);
        anim.enabled = false;
    }

    public void ActivateIman()
    {
        imanActive = true;
    }

    public bool GetIman()
    {
        return imanActive;
    }
}
