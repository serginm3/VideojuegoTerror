using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuertaInicio : MonoBehaviour
{
    // Start is called before the first frame update
    private Animation anim;
    public AudioSource doorOpen;
    public void abrir()
    {
        anim = gameObject.GetComponent<Animation>();
        anim.Play("DoorSlowOpen");
        doorOpen.Play();

    }

}
