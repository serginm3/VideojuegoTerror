using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImanSpawner : Interactor
{
    public static ImanSpawner instance;
    public GameObject door;
    public GameObject doorLight;
    private bool imanActive = false;
    public GameObject iman;
    public bool done;
    public bool isInside = false;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        iman.SetActive(false);
        done = false;
    }

    public override void Looking()
    {
        lookForIman();

        if (imanActive == true && done == false)
        {
            GameObject InteractText = GameObject.Find("InteractText");
            InteractText.GetComponent<TMPro.TextMeshProUGUI>().text = "Presiona E para imantar";
            InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;

        }
    }

    public override void Use()
    {
        if (door != null)
        {
            door.SetActive(false);
        }

        isInside = ImanPickUp.instance.IsTaken();

        if (isInside)
        {
            ImanOn();
            BoxController.instance.StopBox();
            done = true;
            isInside = false;
        }

        if (doorLight != null)
        {
            doorLight.SetActive(true);

        }


    }
    public override void StoppedLooking()
    {
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
    }

    void ImanOn()
    {
        iman.SetActive(true);
    }

    public void lookForIman()
    {
        imanActive = BoxController.instance.GetIman();
    }

    public bool GetDone()
    {
        return done;
    }

    public void DeactivateDone()
    {
        done = false;
    }


}

