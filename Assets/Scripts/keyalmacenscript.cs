using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class keyalmacenscript : Interactor
{

    public GameObject door; // Reference to the door object
    public GameObject doorLight;
    public Outline outline;
    
    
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
        Debug.Log("hola A");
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

    public override void Use() {
        Debug.Log("hola B");
        if (door != null)
        {
            door.SetActive(false); // You can replace this with your own door-opening logic
        }

        // Make the pickup object disappear
        gameObject.SetActive(false);

        if (doorLight != null)
        {
            doorLight.SetActive(true);

        }


    }

    public override void StoppedLooking()
    {
        outline.enabled = false;
        Destroy(InteractText.gameObject, 0.3f);
    }
}
