using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImanPickUp : Interactor
{
    public static ImanPickUp instance;
    public GameObject door;
    public GameObject doorLight;
    public bool isTaken = false;

    private void Awake()
    {
        instance = this;
    }

    public override void Looking()
    {
        if (InteractText == null)
        {
            Vector3 pos = new Vector3(0f, 0.5f, 0f);
            InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
            InteractText.text = "Presiona E para recoger";
            InteractText.fontSize = 2;
        }
    }

    public override void Use()
    {
        if (door != null)
        {
            door.SetActive(false);
        }

        Pickup();

        if (doorLight != null)
        {
            doorLight.SetActive(true);

        }


    }
    public override void StoppedLooking()
    {
        Destroy(InteractText.gameObject, 0.3f);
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
