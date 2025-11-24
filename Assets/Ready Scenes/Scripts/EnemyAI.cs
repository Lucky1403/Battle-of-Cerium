using System.Collections;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    // Settings for Enemy
    public float patrolRadius = 15f;         // Radius in which the enemy will patrol
    public float detectionRange = 25f;      // Range in which player will be detected
    public float shootingRange = 15f;       // Range in which enemy will start shooting on Player
    public float fireRate = 1f;             // Time Delay between shots
    public float health = 100f;             // Enemy health
    public float speed = 10f;                // Movement speed of Enemy Spaceship

    private Transform player;               // Player's Transform
    private Vector3 spawnPosition;          // Initial spawn position
    private float nextFireTime = 0f;        // Timer for firing

    public GameObject projectilePrefab;     // Enemy projectile prefab
    public Transform firePoint;             // Where projectiles are spawned
    private Rigidbody projectileRb;         // Getting Rigidbody of the projectile

    // State Management
    private enum EnemyState { Patrolling, Chasing, Attacking }
    private EnemyState currentState;

    void Start()
    {
        spawnPosition = transform.position; // Saving spawn position for patrolling

        // Finding the player by tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        currentState = EnemyState.Patrolling; // Start in the Patrolling State

        // Cache the Rigidbody of the projectile if it exists
        if (projectilePrefab != null)
        {
            projectileRb = projectilePrefab.GetComponent<Rigidbody>();
        }
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(player.position, transform.position);
        Debug.Log("Distance to player: " + distanceToPlayer);

        if (distanceToPlayer <= shootingRange)
        {
            currentState = EnemyState.Attacking;
            Debug.Log("State: Attacking");
        }
        else if (distanceToPlayer <= detectionRange)
        {
            currentState = EnemyState.Chasing;
            Debug.Log("State: Chasing");
            RotateToFacePlayer(); // Rotate to face the player
        }
        else
        {
            currentState = EnemyState.Patrolling;
            Debug.Log("State: Patrolling");
        }

        switch (currentState)
        {
            case EnemyState.Patrolling:
                Patrol();
                break;
            case EnemyState.Chasing:
                ChasePlayer();
                break;
            case EnemyState.Attacking:
                AttackPlayer();
                break;
        }
    }

    void RotateToFacePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, direction.y, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
    }

    void Patrol()
    {
        Vector3 randomDirection = Random.insideUnitSphere * patrolRadius + spawnPosition;
        randomDirection.y = transform.position.y; // Ensure the enemy stays on the same height level
        MoveTo(randomDirection);
    }

    void ChasePlayer()
    {
        if (player != null)
        {
            MoveTo(player.position); // Move towards the player
        }
    }

    void AttackPlayer()
    {
        float desiredDistance = 10f; // Desired distance to maintain from the player

        if (player != null)
        {
            float distanceToPlayer = Vector3.Distance(player.position, transform.position);

            // Move towards the player if too far
            if (distanceToPlayer > desiredDistance)
            {
                MoveTo(player.position); // Move towards the player
            }
            // Move away from the player if too close
            else if (distanceToPlayer < desiredDistance)
            {
                Vector3 directionAwayFromPlayer = (transform.position - player.position).normalized;
                Vector3 newTargetPosition = transform.position + directionAwayFromPlayer * (desiredDistance - distanceToPlayer);
                MoveTo(newTargetPosition);
            }
        }

        // Face the player
        Vector3 direction = (player.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, direction.y, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);

        // Shoot at the player
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    void MoveTo(Vector3 targetPosition)
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        Debug.Log("Moving to: " + targetPosition + " with speed: " + speed);
    }

    void Shoot()
    {
        if (firePoint != null && projectilePrefab != null)
        {
            // Spawn the projectile
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            Rigidbody rb = projectile.GetComponent<Rigidbody>();

            if (rb != null)
            {
                // Apply velocity in the firePoint's forward direction
                rb.velocity = firePoint.forward * 200f; // Adjust the speed
                Debug.Log("Projectile Fired in Direction: " + firePoint.forward);
            }
            else
            {
                Debug.LogError("Projectile Rigidbody is missing!");
            }
        }
        else
        {
            Debug.LogError("FirePoint or ProjectilePrefab is not assigned!");
        }
    }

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
        Destroy(gameObject); // Destroy the enemy object
    }
}