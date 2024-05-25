using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class keyalmacenscript : Interactor
{

    public GameObject door; // Reference to the door object
    public GameObject doorLight;
    public Outline outline;
    public UnityEvent OnPickup;
    public AudioSource audio;
    public string TextUse;


    void Start()
    {
       
            outline = this.gameObject.GetComponent<Outline>();
            outline.enabled = false;
        


    }
    void Update()
    {
        
    }

    public override void Looking()
    {
        GameObject InteractText = GameObject.Find("InteractText");
        Debug.Log(TextUse.ToString());
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().SetText("Puesa E para usar");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;

        
        outline.enabled = true;
    }

    public void MakeSound()
    {
        audio.Play();
    }

    public override void Use() {
        

        OnPickup?.Invoke(); // You can replace this with your own door-opening logic


        // Make the pickup object disappear
        


    }

    public override void StoppedLooking()
    {
        outline.enabled = false;
        GameObject InteractText = GameObject.Find("InteractText");

        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
    }

    public void deactivateColider()
    {
        gameObject.GetComponent<BoxCollider>().enabled = false;
    }

    public void dissapear()
    {
        gameObject.SetActive(false);
    }
}
