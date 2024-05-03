using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class noteTextMSGController : Interactor
{
    public string msg;

    public override void Looking()
    {

        FindObjectOfType<textView>(true).ShowText(msg);


    }

    public override void Use()
    {

    }

    public override void StoppedLooking()
    {

        FindObjectOfType<textView>(true).HideText();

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
