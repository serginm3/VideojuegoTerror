using UnityEngine;
using System.Collections;

public class BoxesSpawner : MonoBehaviour
{
    public static BoxesSpawner instance;

    public GameObject objectToSpawn;
    public Transform spawnPoint;
    public float spawnInterval = 5f;
    private bool playerTouched = false;
    private GameObject spawnedObject;

    public Animator anim;


    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        StartCoroutine(SpawnObjectRoutine());
    }

    IEnumerator SpawnObjectRoutine()
    {
        while (true)
        {

            yield return new WaitForSeconds(spawnInterval);

            if (!playerTouched)
            {
                if (spawnedObject != null)
                {
                    Destroy(spawnedObject);
                }

                spawnedObject = Instantiate(objectToSpawn, spawnPoint.position, Quaternion.identity);
                ImanPickUp.instance.ActivatePickUp();
            }


        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerTouched = true;
        }
    }

    public void SetTouched(bool touched)
    {
        playerTouched = touched;
        if (!touched && spawnedObject != null)
        {
            spawnPoint.position = spawnedObject.transform.position;
        }
    }

    public bool GetPlayerTouched()
    {
        return playerTouched;
    }

    public void HasFallen(GameObject box)
    {
        if (box != null)
        {
            Destroy(box, 5f);
            ImanPickUp.instance.ActivatePickUp();
            ImanSpawner.instance.DeactivateDone();
            RespawnBox();
        }
    }

    public void RespawnBox()
    {
        if (spawnedObject != null)
        {
            spawnedObject = Instantiate(objectToSpawn, spawnPoint.position, Quaternion.identity);
            playerTouched = false;
        }
    }
}
