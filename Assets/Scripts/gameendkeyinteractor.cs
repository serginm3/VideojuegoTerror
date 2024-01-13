using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameendkeyinteractor : Interactor
{

    // Update is called once per frame
    void Update()
    {
        
    }
    public override void Interact()
    {
        Debug.Log("hola A");
        if (InteractText == null)
        {
            Vector3 pos = new Vector3(0f, 0.5f, 0f);
            InteractText = Instantiate(InteractPrefab, transform.position + pos, Camera.main.transform.rotation);
            InteractText.text = "Presiona E para recoger";
            InteractText.fontSize = 2;
            Debug.Log("game_end_key");

            Destroy(InteractText.gameObject, 0.3f);
        }

    }

    public override void Use()
    {
        Debug.Log("hola B");
        SceneManager.LoadScene("Menu");

        // Make the pickup object disappear
        gameObject.SetActive(false);
    }
}
