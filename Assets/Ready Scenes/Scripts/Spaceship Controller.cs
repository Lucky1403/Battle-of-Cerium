using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpaceshipController : MonoBehaviour
{
    public float forwardSpeed = 70f, strafeSpeed = 7.5f, hoverSpeed = 5f;

    private float activeForwardSpeed, activeStrafeSpeed, activeHoverSpeed;

    private float forwardAcceleration = 2.5f, strafeAcceleration = 2f, hoverAcceleration = 2f;

    public float lookRateSpeed = 90f;
    private Vector2 lookInput, screenCenter, mouseDistance;

    private float rollInput;
    public float rollSpeed = 90f, rollAcceleration = 3.5f;

    // Thrust-related variables
    public ParticleSystem[] jetParticles;
    private float thrustLevel = 0f;
    public float maxThrustLevel = 1f;
    public float thrustChangeSpeed = 1f;
    public Rigidbody spaceshipRigidbody;

    // Shooting-related variables
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 20f;

    public float health = 100f; // Spaceship's health

    void Start()
    {
        screenCenter.x = Screen.width * .5f;
        screenCenter.y = Screen.height * .5f;

        Cursor.lockState = CursorLockMode.Confined;

        // Ensure Rigidbody is configured correctly
        spaceshipRigidbody = GetComponent<Rigidbody>();
        spaceshipRigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;
        spaceshipRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        spaceshipRigidbody.drag = 1f; // Adjust these values as needed
        spaceshipRigidbody.angularDrag = 2f; // Adjust these values as needed
    }

    void Update()
    {
        // Get mouse input
        lookInput.x = Input.mousePosition.x;
        lookInput.y = Input.mousePosition.y;

        mouseDistance.x = (lookInput.x - screenCenter.x) / screenCenter.y;
        mouseDistance.y = (lookInput.y - screenCenter.y) / screenCenter.y;

        mouseDistance = Vector2.ClampMagnitude(mouseDistance, 1f);

        rollInput = Mathf.Lerp(rollInput, Input.GetAxisRaw("Roll"), rollAcceleration * Time.deltaTime);

        // Rotate the spaceship
        transform.Rotate(-mouseDistance.y * lookRateSpeed * Time.deltaTime, mouseDistance.x * lookRateSpeed * Time.deltaTime, rollInput * rollSpeed * Time.deltaTime, Space.Self);

        // Check for shooting input
        if (Input.GetMouseButtonDown(0)) // Left mouse button click
        {
            Shoot();
        }
    }

    void FixedUpdate()
    {
        // Calculate movement speeds
        activeForwardSpeed = Mathf.Lerp(activeForwardSpeed, Input.GetAxisRaw("Vertical") * forwardSpeed, forwardAcceleration * Time.fixedDeltaTime);
        activeStrafeSpeed = Mathf.Lerp(activeStrafeSpeed, Input.GetAxisRaw("Horizontal") * strafeSpeed, strafeAcceleration * Time.fixedDeltaTime);
        activeHoverSpeed = Mathf.Lerp(activeHoverSpeed, Input.GetAxisRaw("Hover") * hoverSpeed, hoverAcceleration * Time.fixedDeltaTime);

        // Apply movement using Rigidbody's MovePosition for smoother physics interaction
        Vector3 movement = (transform.forward * activeForwardSpeed * Time.fixedDeltaTime) +
                           (transform.right * activeStrafeSpeed * Time.fixedDeltaTime) +
                           (transform.up * activeHoverSpeed * Time.fixedDeltaTime);
        spaceshipRigidbody.MovePosition(spaceshipRigidbody.position + movement);

        // Update thrust level based on velocity
        UpdateThrustLevel();

        // Update particle systems
        UpdateJetParticles();
    }

    void UpdateThrustLevel()
    {
        // Use Rigidbody velocity magnitude to calculate thrust
        if (spaceshipRigidbody != null)
        {
            float currentSpeed = spaceshipRigidbody.velocity.magnitude;
            thrustLevel = Mathf.Clamp01(currentSpeed / forwardSpeed); // Normalize thrust level based on max speed
        }
        else
        {
            // Fallback to manual thrust calculation if Rigidbody is missing
            float movementMagnitude = new Vector3(activeForwardSpeed, activeHoverSpeed, activeStrafeSpeed).magnitude;
            thrustLevel = Mathf.Clamp01(movementMagnitude / forwardSpeed);
        }
    }

    void UpdateJetParticles()
    {
        // Update all assigned particle systems
        foreach (var particleSystem in jetParticles)
        {
            if (particleSystem != null)
            {
                var emission = particleSystem.emission;
                emission.rateOverTime = Mathf.Lerp(10, 100, thrustLevel); // Adjust rate for your needs
            }
        }
    }

    void Shoot()
    {
        // Instantiate the bullet at the fire point and ensure it faces the correct direction
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.velocity = firePoint.forward * bulletSpeed; // Adjust speed as needed

        // Set bullet tag for identifying collisions
        bullet.tag = "Bullet";
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check if the collision is with an enemy bullet
        if (collision.gameObject.CompareTag("EnemyBullet"))
        {
            TakeDamage(20f); // Example damage value
            Debug.Log("Player hit by enemy bullet! Health reduced.");
            Destroy(collision.gameObject); // Destroy the bullet
        }

        // Check if the collision is with the terrain
        if (collision.gameObject.CompareTag("Terrain"))
        {
            Debug.Log("Player spaceship collided with the terrain!");
            Die();
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        Debug.Log("Player Health: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player's spaceship has been destroyed.");
        // Call the Game Over logic here
        FindObjectOfType<GameManager>().ShowGameOverScreen();  // Assuming GameManager is in the scene
        Destroy(gameObject); // Destroy the player's spaceship
    }
}
