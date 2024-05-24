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

        if (InteractText == null)
        {
            Vector3 pos = new Vector3(0f, 0.5f, 0f);
            InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
            InteractText.text = "Presiona E para recoger";
            InteractText.fontSize = 2;
            Debug.Log("Key");

            
        }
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
        Destroy(InteractText.gameObject, 0.3f);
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
