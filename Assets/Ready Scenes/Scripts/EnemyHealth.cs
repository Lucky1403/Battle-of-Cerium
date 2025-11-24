using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 100f;
    public SpawnEnemy spawnEnemy; // Reference to the SpawnEnemy script

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        spawnEnemy.EnemyDestroyed();
        Destroy(gameObject); // Destroy the enemy object
    }
}
