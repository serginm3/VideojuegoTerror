using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : Interactor
{
    private Animation anim;
    public bool isClosed = true;
    public override void Looking()
    {
        
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;
    }

    public override void Use()
    {
        if (isClosed)
        {
            anim.Play("DoorAnimation");
            Debug.Log("a");
            Debug.Log("NotLookingDoor");
            GameObject InteractText = GameObject.Find("InteractText");
            InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
            isClosed = false;

        } else
        {
            anim.Play("DoorClose");
            isClosed = true;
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
        anim["DoorAnimation"].layer = 123;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
