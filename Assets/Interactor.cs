using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public abstract class Interactor : MonoBehaviour
{
    public TextMeshPro InteractPrefab;
    public TextMeshPro InteractText;
    public string Interacttext = "Pulsa E para interactuar.";
    public bool showtext;
    public string errorInteraction;
    public virtual void HoverStart()
    {
        if (showtext == true)
        {
            Vector3 pos = new Vector3(0f, 1f, 0f);
            InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
            InteractText.text = Interacttext;
            Debug.Log("[Interactor] " + gameObject.name);

        }

    }
    public virtual void HoverEnd()
    {
        Destroy(InteractText.gameObject);
    }
    public abstract void Use();


    public void Update()
    {
        
    }
}
