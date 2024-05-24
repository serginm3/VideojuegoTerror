using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonPusher : Interactor
{
    public static ButtonPusher instance;
    public GameObject door;
    public GameObject doorLight;
    private bool buttonPushed = false;
    private bool deactivateButton = false;
    private int pushedCounter = 0;
    private bool playerTouched = false;
    public bool done = true;
    public AudioSource audio;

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
            InteractText.text = "Presiona E para activar imán";
            InteractText.fontSize = 2;
        }
    }

    public override void Use()
    {

        audio.Play();

        if (door != null)
        {
            door.SetActive(false);
        }

        playerTouched = BoxesSpawner.instance.GetPlayerTouched();
        done = ImanSpawner.instance.GetDone();

        if (playerTouched && done)
        {
            pushedCounter++;

            if (pushedCounter <= 1)
            {
                deactivateButton = false;
                buttonPushed = true;
            }
            else if (pushedCounter >= 2)
            {
                buttonPushed = false;
                deactivateButton = true;
                pushedCounter = 0;
            }
        }


        if (doorLight != null)
        {
            doorLight.SetActive(true);

        }


    }
    public override void StoppedLooking()
    {
        Destroy(InteractText.gameObject, 0.3f);
    }

    public bool GetPushed()
    {
        return buttonPushed;
    }

    public bool GetDeactivate()
    {
        return deactivateButton;
    }

    public void Deactivate()
    {
        deactivateButton = false;
    }
}
