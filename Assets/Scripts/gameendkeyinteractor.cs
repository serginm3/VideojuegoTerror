using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameendkeyinteractor : Interactor
{

    public override void Looking()
    {
        Debug.Log("hola A");
        if (InteractText == null)
        {
            Vector3 pos = new Vector3(0f, 0.5f, 0f);
            InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
            InteractText.text = "Presiona E para recoger";
            InteractText.fontSize = 2;
            Debug.Log("game_end_key");

            
        }

    }

    public override void Use()
    {
        Debug.Log("hola B");
        SceneManager.LoadScene("Menu");

        // Make the pickup object disappear
        gameObject.SetActive(false);
    }

    public override void StoppedLooking()
    {
        Destroy(InteractText.gameObject, 0.3f);
    }
}
