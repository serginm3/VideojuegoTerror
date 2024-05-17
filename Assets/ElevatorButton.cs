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
        outline.enabled = true;
    }

    public override void StoppedLooking()
    {
        outline.enabled = false;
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
