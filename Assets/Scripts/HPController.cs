using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class HPController : MonoBehaviour
{
    int Hp = 5;
    TextMeshProUGUI HpUI;
    // Start is called before the first frame update
    void Start()
    {
        HpUI = GetComponent<TMPro.TextMeshProUGUI>();
        HpUI.text = "HP: " + Hp;
        HpUI.color = Color.green;
    }

    // Update is called once per frame
    public void UpdateHealth(int number)
    {
        Hp = Hp + number;

        if (Hp == 6)
        {
            Hp = 5;
        }

        HpUI.text = "HP: " + Hp;
        switch (Hp)
        {
            case 5:
                // code block
                HpUI.color = Color.green;
                break;
            case 4:
                // code block
                HpUI.color = Color.green;
                break;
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
                    Time.timeScale = 1f;
                    SceneManager.LoadScene("Menu");
                    Cursor.lockState = CursorLockMode.None;
                }
                break;
        }
    }
}
