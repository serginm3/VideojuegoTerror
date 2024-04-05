using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    public GameObject Light;
    public bool toggle = true;
    Transform camera;
    void Start()
    {
        camera = Camera.main.transform; 
   
       Light.SetActive(false);

        
    }

    void Update()
    {

        transform.forward = Vector3.Lerp(transform.forward, camera.forward, Time.deltaTime*5);


        if (Input.GetKeyDown(KeyCode.F))
        {

            Light.SetActive(!Light.activeInHierarchy);
            /*
            toggle = !toggle;

            if (toggle == false)
            {
                Light.SetActive(false); 

            }

            if (toggle == true)
            {
                Light.SetActive(true);

            }*/

        }
        
    }
}
