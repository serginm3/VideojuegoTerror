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
        //Debug.Log("Trapdoor");

        GameObject NoteText = GameObject.Find("NoteText");

        NoteText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;
        NoteText.GetComponent<TMPro.TextMeshProUGUI>().text = msg;


    }

    public override void Use()
    {

    }

    public override void StoppedLooking()
    {
  
        GameObject NoteText = GameObject.Find("NoteText");
        NoteText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;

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
