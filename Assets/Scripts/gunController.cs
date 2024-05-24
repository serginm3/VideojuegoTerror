using Unity.VisualScripting;
using UnityEngine;

public class gunController : MonoBehaviour
{
    public int damage;
    public float timeBetweenShooting, spread, range, reloadTime, timeBetweenShots;
    public int magazineSize, bulletsPerTap;
    int bulletsLeft, bulletsShot;

    bool shooting, readyToShoot, reloading;

    public Camera fpsCam;
    public Transform attackPoint;
    public RaycastHit rayHit;
    public LayerMask enemy;
    public ParticleSystem flash;

    public GameObject bulletHoleGraphic, enemyImpact;
    public GameObject soundGameObject;
    public AudioSource[] shootSound;
    private int audioIndex = 0;
    public AudioSource reloadSound;

    private void Start()
    {
        bulletsLeft = magazineSize;
        readyToShoot = true;
        shootSound = soundGameObject.GetComponents<AudioSource>();
    }

    private void Update()
    {
        MyInput();
    }

    private void MyInput()
    {
        shooting = Input.GetKeyDown(KeyCode.Mouse0);

        if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && !reloading)
        {
            Reload();
        }

        if (readyToShoot && shooting && !reloading && bulletsLeft > 0)
        {
            Shoot();
        }
    }

    public LayerMask shootAt;
    private void Shoot()
    {
        readyToShoot = false;

        float x = Random.Range(-spread, spread);
        float y = Random.Range(-spread, spread);

        Vector3 direction = fpsCam.transform.forward + new Vector3(x, y, 0);

        if (Physics.Raycast(fpsCam.transform.position, direction, out rayHit, range, shootAt))
        {
            Debug.Log(rayHit.collider.name);

            GameObject impact = null;

            if (rayHit.collider.gameObject.layer == LayerMask.NameToLayer("enemy"))
            {
                Debug.Log("Enemy hit: " + rayHit.collider.gameObject.name);
                impact = Instantiate(enemyImpact);

                var parentObject = rayHit.collider.gameObject.transform.parent;
                if (parentObject != null)
                {
                    Debug.Log("Parent object: " + parentObject.name);
                    var bigMonsterDmgController = parentObject.GetComponentInChildren<BigMonsterDMGController>();
                    var GhoulDmgController = parentObject.GetComponentInChildren<GhoulDMGController>();
                    if (bigMonsterDmgController != null)
                    {
                        bigMonsterDmgController.StunEnemy();
                    }
                    else if (GhoulDmgController != null){
                        GhoulDmgController.TakeDamage(1);
                    }
                    else
                    {
                        Debug.LogError("BigMonsterDMGController not found on parent object.");
                    }
                }
                else
                {
                    Debug.LogError("Parent object is null.");
                }
            }
            else
            {
                impact = Instantiate(bulletHoleGraphic);
            }

            if (impact != null)
            {
                impact.transform.position = rayHit.point;
                impact.transform.forward = rayHit.normal;
            }
        }

        if (shootSound != null)
        {
            Debug.Log(audioIndex);
            shootSound[audioIndex].Play();
            audioIndex++;

            if (audioIndex >= shootSound.Length)
            {
                audioIndex = 0;
            }
        }

        flash.Play();
        bulletsLeft--;
        GameObject.Find("AMMO").GetComponent<ammoController>().UpdateAmmo(-1);

        Debug.Log("Fire!");

        Invoke("ResetShot", timeBetweenShooting);
    }

    private void ResetShot()
    {
        readyToShoot = true;
    }

    private void Reload()
    {
        reloading = true;

        reloadSound.Play();

        Debug.Log("Beginning reload");

        Invoke("ReloadFinished", reloadTime);
    }

    private void ReloadFinished()
    {
        bulletsLeft = magazineSize;

        GameObject.Find("AMMO").GetComponent<ammoController>().UpdateAmmo(6);

        Debug.Log("Reload Finish");
        reloading = false;
    }
}