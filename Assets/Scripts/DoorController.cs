using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : Interactor
{
    public override void Looking()
    {
        Debug.Log("LookingDoor");
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;
    }

    public override void Use()
    {
        this.gameObject.SetActive(false);
        Debug.Log("a");
        Debug.Log("NotLookingDoor");
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
