using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class AscensorController : Interactor
{

    public GameObject positionObject;
    public int NumPiso;
    public bool haveKey = false;
    public bool isClosed = true;
    public GameObject[] butonsList;
    private Animation anim;
    private Animation animParent;
    public Outline outline;


    public override void Looking()
    {

        if (haveKey)
        {
            if (InteractText == null)
            {

                GameObject InteractText = GameObject.Find("InteractText");
                InteractText.GetComponent<TMPro.TextMeshProUGUI>().text = "Presiona E para usar el ascensor";
                InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;


            }
        }
        else
        {
            if (InteractText == null)
            {

                GameObject InteractText = GameObject.Find("InteractText");
                InteractText.GetComponent<TMPro.TextMeshProUGUI>().text = "Presiona E para colocar el boton";
                InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;

            }
        }

        outline.enabled = true;
    }

    public override void Use()
    {
        if (haveKey)
        {
            Debug.Log("Used Ascensor");

            GameObject player = GameObject.Find("FPSPlayer");

            player.GetComponent<CharacterController>().enabled = false;
            player.transform.position = positionObject.transform.position;
            player.GetComponent<CharacterController>().enabled = true;
        }
        else
        {
            GameObject Inventory = GameObject.Find("Inventory");
            List<GameObject> inv = Inventory.GetComponent<InventoryList>().InvList;

            foreach (var Item in inv)
            {
                if (Item.name == "Piso" + NumPiso)
                {
                    haveKey = true;
                    butonsList = GameObject.FindGameObjectsWithTag("Piso" + NumPiso);
                    foreach (var buton in butonsList)
                    {
                        buton.transform.GetChild(1).gameObject.SetActive(true);

                    }

                }
            }

        }
    }

    public override void StoppedLooking()
    {
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
        outline.enabled = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        outline = this.gameObject.GetComponent<Outline>();
    }

    // Update is called once per frame
    void Update()
    {
        if (InteractText != null)
        {
            InteractText.transform.rotation = Camera.main.transform.rotation;
        }

    }
}