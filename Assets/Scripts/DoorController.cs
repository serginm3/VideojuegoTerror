using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : Interactor
{
    public override void Interact()
    {
        
    }

    public override void Use()
    {
        this.gameObject.SetActive(false);
        Debug.Log("a");
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
