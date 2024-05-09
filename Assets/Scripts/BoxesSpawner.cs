using UnityEngine;
using System.Collections;

public class BoxesSpawner : MonoBehaviour
{
    public GameObject objectToSpawn;
    public Transform spawnPoint;
    public float spawnInterval = 5f;
    private bool playerTouched = false;
    private GameObject spawnedObject;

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
                    Debug.Log("Holaaa");
                    Destroy(spawnedObject);
                }
                Debug.Log("Adeu");

                spawnedObject = Instantiate(objectToSpawn, spawnPoint.position, Quaternion.identity);
                spawnedObject.transform.localScale = new Vector3(4f, 4f, 4f);
            }
            else
            {
                playerTouched = false;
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
}
