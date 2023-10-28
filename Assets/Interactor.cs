using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public abstract class Interactor : MonoBehaviour
{
    public TextMeshPro InteractPrefab;
    public TextMeshPro InteractText;
    public abstract void Interact();
    public abstract void Use();

    public void Update()
    {
        
    }
}
