using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class textView : MonoBehaviour
{

     TextMeshProUGUI textComponent;

    private void Start()
    {
        textComponent = GetComponentInChildren<TextMeshProUGUI>();
        HideText();
    }

    public void ShowText(string text) { 

        textComponent.text = text;
        gameObject.SetActive(true);
    }

    public void HideText() {
        gameObject.SetActive(false);
    }


}
