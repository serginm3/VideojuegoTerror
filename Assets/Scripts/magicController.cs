using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class magicController : Interactor
{

    public AudioSource magicSound;
    public override void Looking()
    {
        GameObject MagicText = GameObject.Find("MagicText");
        MagicText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;

    }

    public override void Use()
    {
        Debug.Log("hola CUM");
        magicSound.Play();

    }

    public override void StoppedLooking()
    {
        GameObject MagicText = GameObject.Find("MagicText");
        MagicText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
    }
}
