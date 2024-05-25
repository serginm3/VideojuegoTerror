using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedikitController : Interactor
{
    // Start is called before the first frame update
    public override void Looking()
    {
        //Debug.Log("Trapdoor");
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().text = "Pulsa E para curarte";
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;



    }

    public override void Use()
    {
        Debug.Log("Used Medikit");

        GameObject.Find("HP").GetComponent<HPController>().UpdateHealth(+1);

        this.gameObject.SetActive(false);

    }

    public override void StoppedLooking()
    {
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;

    }

    // Start is called before the first frame update
    void Start()
    {

    }
}
