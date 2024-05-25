using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ElevatorButton : Interactor
{
    public UnityEvent OnClick;
    public Outline outline;
    public override void Looking()
    {
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().text = "Pulsa E para usar";
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = true;
        outline.enabled = true;
    }

    public override void StoppedLooking()
    {
        outline.enabled = false;
        GameObject InteractText = GameObject.Find("InteractText");
        InteractText.GetComponent<TMPro.TextMeshProUGUI>().enabled = false;
    }
    void Start()
    {
        outline = this.gameObject.GetComponent<Outline>();
    }

    public override void Use()
    {
        OnClick?.Invoke();
    }
}
