using UnityEngine;

public class Weapons : MonoBehaviour
{
    [Header("Gun Settings")]
    [SerializeField] private AudioSource gunFire;
    [SerializeField] private float fireRate = 0.5f;   // time between shots
    [SerializeField] private float bulletForce = 20f; // speed of bullet

    [Header("References")]
    [SerializeField] private GameObject bulletPrefab; // assign Sphere prefab
    [SerializeField] private Transform firePoint;     // where bullets spawn

    [Header("Bullet Damage")]
    [SerializeField] private int bulletDamage = 10;   // damage dealt per shot

    private float nextFireTime = 0f;

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        // play gun sound
        if (gunFire != null)
            gunFire.Play();

        // spawn bullet
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // ensure bullet has rigidbody
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb == null)
            rb = bullet.AddComponent<Rigidbody>();

        // apply force forward
        rb.AddForce(firePoint.forward * bulletForce, ForceMode.Impulse);

        // set bullet damage + lifetime
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.SetDamage(bulletDamage);
            bulletScript.SetLifetime(3f); // bullet auto-destroys after 3s
        }
    }
}
