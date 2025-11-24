using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletCollision : MonoBehaviour
{
    public float damage = 25f;  // Damage of every bullet
    public float attractionForce = 10f; // Force to attract bullet towards enemy spaceship
    public float lifetime = 5f;  // time after which a bullet will be destroyed

    private void Start()
    {
        // Here we are scheduling that after lifetime seconds bullets will be destroyed
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Checking if bullets hits an enemy
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Bullet hit an enemy!"); 

            // Giving Damage to the Enemy
            EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);  // Give damage
                Debug.Log("Enemy Health: " + enemyHealth.health); 
            }
            else
            {
                Debug.LogWarning("EnemyHealth script not found on the enemy.");
            }

            // If attraction needed it will attract the bullet towards the spaceship
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();
            if (enemyRb != null)
            {
                Vector3 attractionDirection = collision.transform.position - transform.position;
                enemyRb.AddForce(attractionDirection.normalized * attractionForce, ForceMode.Impulse);
            }

            // After Collision bullet will be destroyed
            Destroy(gameObject);
        }
    }
}
