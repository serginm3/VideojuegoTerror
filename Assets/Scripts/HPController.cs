using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HPController : MonoBehaviour
{
    int Hp = 3;
    TextMeshProUGUI HpUI;
    // Start is called before the first frame update
    void Start()
    {
        HpUI = GetComponent<TMPro.TextMeshProUGUI>();
        HpUI.text = "HP: " + Hp;
    }

    // Update is called once per frame
    public void UpdateHealth(int number)
    {
        Hp = Hp + number;
        HpUI.text = "HP: " + Hp;
        switch (Hp)
        {
            case 3:
                // code block
                HpUI.color = Color.green;
                break;
            case 2:
                // code block
                HpUI.color = Color.yellow;
                break;
            case 1:
                // code block
                HpUI.color = Color.red;
                break;
            default:
                // Mueres
                if (Hp <= 0){
                    HpUI.text = "Muerto";
                }
                break;
        }
    }
}
