using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class DoorController : Interactor
{
    private Animation anim;
    private Animation animParent;
    public bool isClosed = true;
    public bool isTrapdoor = false;
    public AudioSource doorOpen;
    public AudioSource doorClose;
    public override void Looking()
    {
        
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().text = "Pulsa E para abrir";
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;
    }

    public override void Use()
    {
        if (isTrapdoor)
        {
            if (isClosed)
            {
                GameObject trapdoor = GameObject.Find("Trapdoor");

                animParent = trapdoor.GetComponent<Animation>();
                animParent["TrapDoorOpen"].layer = 123;
                animParent.Play("TrapDoorOpen");
                doorOpen.Play();
                isClosed = false;
            } else
            {
                animParent.Play("TrapDoorClose");
                doorClose.Play();
                isClosed = true;
            }
        } else
        {
            if (isClosed)
            {
                anim.Play("DoorAnimation");
                doorOpen.Play();
                Debug.Log("a");
                Debug.Log("NotLookingDoor");
                GameObject InteractText = GameObject.Find("InteractText");
                InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
                isClosed = false;

            }
            else
            {
                anim.Play("DoorClose");
                doorClose.Play();
                isClosed = true;
            }
        }
        
        
    }

    public override void StoppedLooking()
    {
        Debug.Log("NotLookingDoor");
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        anim = gameObject.GetComponent<Animation>();

        if (!isTrapdoor)
        {
            anim["DoorAnimation"].layer = 123;

        }
       
    
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
