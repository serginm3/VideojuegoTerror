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
    

    public override void Looking()
    {

        if (haveKey)
        {
            if (InteractText == null)
            {
                Vector3 pos = new Vector3(0f, 1f, 0f);
                InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
                InteractText.text = "Presiona E para usar el ascensor";
                Debug.Log("Trapdoor");


            }
        }
        else
        {
            if (InteractText == null)
            {
                Vector3 pos = new Vector3(0f, 1f, 0f);
                InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
                InteractText.text = "Colocar boton del ascensor";
                Debug.Log("Trapdoor");


            }
        }


    }

    public override void Use()
    {
        if (true) { 
            if (isClosed)
            {
                GameObject trapdoor = GameObject.Find("Trapdoor");

                animParent = trapdoor.GetComponent<Animation>();
                animParent["ElevatorDoorROpen"].layer = 123;
                animParent["ElevatorDoorLOpen"].layer = 123;
                animParent.Play("ElevatorDoorROpen");
                animParent.Play("ElevatorDoorLOpen");
                isClosed = false;
            }
            else
            {
                animParent.Play("ElevatorDoorLClose");
                animParent.Play("ElevatorDoorRClose");
                isClosed = true;
            }
        }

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
                        buton.transform.GetChild(0).gameObject.SetActive(true);

                    }

                }
            }

        }
    }

    public override void StoppedLooking()
    {
        Destroy(InteractText.gameObject, 0.3f);

    }

    // Start is called before the first frame update
    void Start()
    {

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