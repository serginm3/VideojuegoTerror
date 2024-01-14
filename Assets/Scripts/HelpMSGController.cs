using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class HelpMSGController : Interactor
{
    public string msg;

    public override void Looking()
    {
        //Debug.Log("Trapdoor");


        GameObject HelpText = GameObject.Find("HelpText");
        HelpText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;
        HelpText.GetComponent<TMPro.TextMeshProUGUI>().text = msg;

    }

    public override void Use()
    {
        
    }

    public override void StoppedLooking()
    {
        GameObject HelpText = GameObject.Find("HelpText");
        HelpText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (InteractText != null)
        {
            InteractText.transform.rotation = Camera.main.transform.rotation;
        }

    }
}
