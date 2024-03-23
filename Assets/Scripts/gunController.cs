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

    public GameObject bulletHoleGraphic, enemyImpact; //muzzleFlash
    public AudioSource shootSound; // Audio source for shooting sound

    private void Start()
    {
        bulletsLeft = magazineSize;
        readyToShoot = true;
    }

    private void Update()
    {
        MyInput();
    }


    private void MyInput()
    {

        shooting = Input.GetKeyDown(KeyCode.Mouse0);

        if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && !reloading) Reload();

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

            GameObject impact = null; //Instantiate(bulletHoleGraphic);
            Debug.Log(rayHit.collider.gameObject.layer);
            if (rayHit.collider.gameObject.layer == 8) //enemy
            {

                Debug.Log("Enemy");
                impact = Instantiate(enemyImpact);
                Debug.Log(rayHit.collider.gameObject.transform.parent.gameObject.name);
                rayHit.collider.gameObject.transform.parent.gameObject.GetComponent<BigMonsterDMGController>().TakeDamage(damage);

            }
            else //not enemy
            {

                impact = Instantiate(bulletHoleGraphic);
            }


            impact.transform.position = rayHit.point;

            impact.transform.forward = rayHit.normal;

            /*
             NO BORRAR
              if (rayHit.collider.CompareTag("Enemy"))
            {
                rayHit.collider.GetComponent<enemy>().TakeDamage(damage);

            } 
             */



        }

        // Play shoot sound
        if (shootSound != null)
        {
            shootSound.Play();
        }

        //transform.forward
        flash.Play();
        //Instantiate(muzzleFlash, attackPoint.position, Quaternion.identity);

        bulletsLeft--;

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

        Debug.Log("Beginning reload");

        Invoke("ReloadFinished", reloadTime);
    }

    private void ReloadFinished()
    {
        bulletsLeft = magazineSize;

        Debug.Log("Reload Finish");
        reloading = false;
    }
}
