using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CallElevatorLogic : Interactor
{

    public bool openButton;
    public bool isClosed = true;
    private Animation anim;
    private TextMeshProUGUI UIText;

    public override void Looking()
    {

        if (openButton)
        {
            if (isClosed)
            {
                UIText.enabled = true;
                UIText.text = "Pulsar para abrir";

            } else
            {
                UIText.enabled = false;
            }
        }
        else
        {
            if (isClosed)
            {
                UIText.enabled = true;
                UIText.text = "Pulsar para cerrar";

            }
            else
            {
                UIText.enabled = false;
            }
        }
    }

    public override void Use()
    {
        if (openButton)
        {
            if (isClosed)
            {
                anim.Play("ElevatorOpenDoors");
                isClosed = false;
                StartCoroutine(closeDoors());
            }
        } else
        {
            if (!isClosed)
            {
                StartCoroutine(closeDoors());
            }
        }
    }
    private IEnumerator closeDoors()
    {
        yield return new WaitForSeconds(5.0f);

        // Set the invulnerable flag to false
        anim.Play("ElevatorCloseDoors");

        yield return new WaitForSeconds(3.0f);
        isClosed = true;
    }

    public override void StoppedLooking()
    {
        Debug.Log("NotLookingDoor");
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
    }

    // Start is called before the first frame update   
    void Start()
    {
        GameObject parent = transform.parent.gameObject;
        Debug.Log(parent);
        anim = parent.GetComponent<Animation>();
        anim["ElevatorOpenDoors"].layer = 123;

        UIText = GameObject.Find("InteractText").GetComponent<TMPro.TextMeshProUGUI>();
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
