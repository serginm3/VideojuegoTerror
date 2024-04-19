using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ElevatorButton : Interactor
{
    public UnityEvent OnClick;
    public override void Looking()
    {
    }

    public override void StoppedLooking()
    {
    }

    public override void Use()
    {
        OnClick?.Invoke();
    }
}
