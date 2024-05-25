using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class BotonPickupLogic : Interactor
{
    // Start is called before the first frame update
    public GameObject boton;
    public Outline outline;

    void Start()
    {
        outline = this.gameObject.GetComponent<Outline>();
    }
    public override void Looking()
    {
        //Debug.Log("Trapdoor");
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().text = "Pulsa E para recoger";
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;

        outline.enabled = true;

    }

    public override void Use()
    {

        GameObject Inventory = GameObject.Find("Inventory");
        Inventory.GetComponent<InventoryList>().InvList.Add(gameObject);
        gameObject.SetActive(false);
    }

    public override void StoppedLooking()
    {
        
        outline.enabled = false;
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
    }

    // Start is called before the first frame update
    
}