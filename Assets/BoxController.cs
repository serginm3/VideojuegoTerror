using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxController : MonoBehaviour
{
    public static BoxController instance;
    public Animator anim;
    public Rigidbody rb;

    private bool imanActive = false;
    private bool buttonPushed = false;
    private bool deactivateButton = false;
    public List<Transform> destinationPoints;
    private int currentDestinationIndex = 0;
    public int moveSpeed = 5;

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {

        buttonPushed = ButtonPusher.instance.GetPushed();
        deactivateButton = ButtonPusher.instance.GetDeactivate();
       
        if (buttonPushed)
        {
            rb.isKinematic = true;
            if (destinationPoints != null && destinationPoints.Count > 0)
            {
                Transform currentDestination = destinationPoints[currentDestinationIndex];
                transform.position = Vector3.MoveTowards(transform.position, currentDestination.position, Time.deltaTime * moveSpeed);

                if (Vector3.Distance(transform.position, currentDestination.position) < 0.1f)
                {
                    currentDestinationIndex = (currentDestinationIndex + 1) % destinationPoints.Count;
                }
            }
        }
        else if (deactivateButton)
        {
            rb.isKinematic = false;
            SetFalling();
            ButtonPusher.instance.Deactivate();
        }

    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            BoxesSpawner.instance.SetTouched(true);
            anim.SetBool("isTouched", true);
            anim.enabled = false;
        }

        else if (other.CompareTag("Boss"))
        {
            BigMonsterDMGController.instance.TakeDamage(1);
        }
    }

    public void ActivateIman()
    {
        imanActive = true;
    }

    public bool GetIman()
    {
        return imanActive;
    }

    public void SetFalling()
    {
        BoxesSpawner.instance.HasFallen(gameObject);
    }
}
