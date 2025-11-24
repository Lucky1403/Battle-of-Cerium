using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBulletDamage : MonoBehaviour
{
    public GameObject bulletPrefab;    // Bullet prefab to spawn
    public Transform firePoint;        // Point from where bullets are fired
    public float bulletSpeed = 200f;   // Speed of the bullet
    public float fireRate = 0.5f;      // Time between shots
    private float nextFireTime = 0f;   // Timer to manage shooting delay

    void Update()
    {
        // Check if fire button is pressed and enough time has passed since last shot
        if (Input.GetButton("Fire1") && Time.time > nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate; // Set the next time the player can shoot
        }
    }

    // Method to handle shooting logic
    void Shoot()
    {
        // Instantiate the bullet at the fire point
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Get the Rigidbody component of the instantiated bullet
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
        if (bulletRb != null)
        {
            // Set the bullet's velocity to make it move forward
            bulletRb.velocity = firePoint.forward * bulletSpeed;
        }
        else
        {
            Debug.LogError("Bullet Rigidbody missing!");
        }
    }
}
