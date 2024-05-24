using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleDoorLogic : MonoBehaviour
{
    // Start is called before the first frame update
    private Animation anim;
    public AudioSource doorOpen;
    public AudioSource padlock;
    GameObject Inventory;
    List<GameObject> inv;

    private void Start()
    {
        Inventory = GameObject.Find("Inventory");
        inv = Inventory.GetComponent<InventoryList>().InvList;
    }
    public void abrir()
    {
        GameObject Inventory = GameObject.Find("Inventory");
        List<GameObject> inv = Inventory.GetComponent<InventoryList>().InvList;
        for (int i = 0; i < inv.Count; i++)
        {
            if (inv[i].name == "LlaveDoubleDoor")
            {
                anim = gameObject.GetComponent<Animation>();
                anim.Play("doubledoor");
                padlock.Play();
            }
        }

    }
    
    public void playSound()
    {
        doorOpen.Play();
    }

}
