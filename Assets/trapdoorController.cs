using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class trapdoorController : Interactor
{
    

    public override void Interact()
    {
        //Debug.Log("Trapdoor");
        if (InteractText == null)
        {
            Vector3 pos = new Vector3(0f, 1f, 0f);
            InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
            InteractText.text = "Presiona E para entrar";
            Debug.Log("Trapdoor");
        }

        

    }

    public override void Use()
    {
        Debug.Log("Used Trapdoor");
        GameObject.Find("FPSPlayer").transform.position = new Vector3(0f, 1.26f, -86.13f);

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
