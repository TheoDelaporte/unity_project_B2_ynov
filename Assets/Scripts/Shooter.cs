using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float shootForce = 1000f;

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Vector3 spawnPos = transform.position + transform.forward * 2;
        
        GameObject currentBullet = Instantiate(bulletPrefab, spawnPos, transform.rotation);
        Rigidbody rb = currentBullet.GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * shootForce);
        Destroy(currentBullet, 5f);
    }
}