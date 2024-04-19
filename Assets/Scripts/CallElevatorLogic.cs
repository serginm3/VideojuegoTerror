using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class CallElevatorLogic : MonoBehaviour
{
    Animator animator;
    bool isOpen;
    public float TimeToAutoClose = 3f;
    private float currentOpenTime = 0;
    private void Start()
    {
        
        animator = GetComponent<Animator>();    
    }

    private void Update()
    {
        if (isOpen)
        {
            currentOpenTime -= Time.deltaTime;
        }

        if (currentOpenTime <= 0)
        {
            SetOpenDoor(false);
        }
    }

    public void SetOpenDoor(bool isOpen)
    {
        this.isOpen = isOpen;
        animator.SetBool("openDoors", isOpen);
        if (isOpen)
        {
            currentOpenTime = TimeToAutoClose;
        }
    }

}
