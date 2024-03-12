using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class AscensorController : Interactor
{

    public GameObject positionObject;
    public override void Looking()
    {
        //Debug.Log("Trapdoor");
        if (InteractText == null)
        {
            Vector3 pos = new Vector3(0f, 1f, 0f);
            InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
            InteractText.text = "Presiona E para usar el ascensor";
            Debug.Log("Trapdoor");

            
        }

        

    }

    public override void Use()
    {
        Debug.Log("Used Ascensor");

        GameObject player = GameObject.Find("FPSPlayer");

        player.GetComponent<CharacterController>().enabled = false;
        player.transform.position = positionObject.transform.position;
        player.GetComponent<CharacterController>().enabled = true;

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
