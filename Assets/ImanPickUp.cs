using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImanPickUp : Interactor
{
    public static ImanPickUp instance;
    public bool isTaken = false;
    public Outline outline;


    private void Awake()
    {
        instance = this;
        outline = this.gameObject.GetComponent<Outline>();
        outline.enabled = false;
    }

    public override void Looking()
    {
        if (InteractText == null)
        {
            Vector3 pos = new Vector3(0f, 0.5f, 0f);
            InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
            InteractText.text = "Presiona E para recoger";
            InteractText.fontSize = 2;
            outline.enabled = true;
        }
    }

    public override void Use()
    {
        Pickup();
    }

    public override void StoppedLooking()
    {
        Destroy(InteractText.gameObject, 0.3f);
        outline.enabled = false;
    }

    void Pickup()
    {
        gameObject.SetActive(false);
        BoxController.instance.ActivateIman();
        isTaken = true;
    }

    public void ActivatePickUp()
    {
        gameObject.SetActive(true);
        isTaken = false;
    }
    
    public bool IsTaken()
    {
        return isTaken;
    }
}
