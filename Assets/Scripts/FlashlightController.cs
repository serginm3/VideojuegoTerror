using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    public GameObject Light;
    public bool toggle = true;

    void Start()
    {
      
   
       Light.SetActive(false);

        
    }

    void Update()
    {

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
