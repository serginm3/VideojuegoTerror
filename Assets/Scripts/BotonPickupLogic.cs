using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class BotonPickupLogic : Interactor
{
    // Start is called before the first frame update
    public GameObject boton;
    public override void Looking()
    {
        //Debug.Log("Trapdoor");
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

        GameObject Inventory = GameObject.Find("Inventory");
        Inventory.GetComponent<InventoryList>().InvList.Add(gameObject);
        gameObject.SetActive(false);
    }

    public override void StoppedLooking()
    {
        Destroy(InteractText.gameObject, 0.3f);

    }

    // Start is called before the first frame update
    void Start()
    {

    }
}