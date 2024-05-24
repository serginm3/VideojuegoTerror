using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TriggerBox : MonoBehaviour
{
    // Start is called before the first frame update
    public UnityEvent OnEnter;
    public BoxCollider colider;
    void Start()
    {
        colider = this.gameObject.GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider collision)
    {
        Debug.Log("eeee");
        OnEnter?.Invoke();
    }

    public void DeactivateSelf()
    {
        colider.enabled = false;
    }

    public void ActivateSelf()
    {
       
        colider.enabled = true;
    }
}
