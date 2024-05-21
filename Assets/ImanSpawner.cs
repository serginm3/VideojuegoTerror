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
            if (InteractText == null)
            {
                Vector3 pos = new Vector3(0f, 0.5f, 0f);
                InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
                InteractText.text = "Presiona E para imantar";
                InteractText.fontSize = 2;
            }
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
        if (InteractText != null)
        {
            Destroy(InteractText.gameObject, 0.3f);
        }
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

