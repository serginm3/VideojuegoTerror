using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedikitController : Interactor
{
    // Start is called before the first frame update
    public override void Looking()
    {
        //Debug.Log("Trapdoor");
        if (InteractText == null)
        {
            Vector3 pos = new Vector3(0f, 0.5f, 0f);
            InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
            InteractText.text = "Presiona E para curarte";
            InteractText.fontSize = 2;
            Debug.Log("Medikit");

        }



    }

    public override void Use()
    {
        Debug.Log("Used Medikit");

        GameObject.Find("HP").GetComponent<HPController>().UpdateHealth(+1);

        this.gameObject.SetActive(false);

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
