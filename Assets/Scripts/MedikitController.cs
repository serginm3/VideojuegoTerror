using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedikitController : Interactor
{
    // Start is called before the first frame update
    public override void Interact()
    {
        //Debug.Log("Trapdoor");
        if (InteractText == null)
        {
            Vector3 pos = new Vector3(0f, 0.5f, 0f);
            InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
            InteractText.text = "Presiona E para curarte";
            InteractText.fontSize = 2;
            Debug.Log("Medikit");

            Destroy(InteractText.gameObject, 0.3f);
        }



    }

    public override void Use()
    {
        Debug.Log("Used Medikit");

        GameObject.Find("HP").GetComponent<HPController>().UpdateHealth(+1);

    }

    // Start is called before the first frame update
    void Start()
    {

    }
}
