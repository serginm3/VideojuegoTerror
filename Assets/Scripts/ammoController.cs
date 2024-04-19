using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ammoController : MonoBehaviour
{
    int Munition = 6;
    TextMeshProUGUI AmmoUI;
    // Start is called before the first frame update
    void Start()
    {
        AmmoUI = GetComponent<TMPro.TextMeshProUGUI>();
        AmmoUI.text = Munition + " / 6";
    }

    // Update is called once per frame
    public void UpdateAmmo(int number)
    {
        Munition = Munition + number;

        if (Munition >= 6)
        {
            Munition = 6;
        }

        AmmoUI.text = Munition + " / 6";
        
    }
}
