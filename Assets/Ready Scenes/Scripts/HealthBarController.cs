using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    public Slider healthSlider;
    public float maxHealth = 100f; // Assuming 100 is the maximum health

    private SpaceshipController player;

    void Start()
    {
        // Find the player object in the scene
        player = FindObjectOfType<SpaceshipController>();

        if (healthSlider == null)
        {
            Debug.LogError("Health Slider not assigned!");
            return;
        }

        if (player == null)
        {
            Debug.LogError("Player not found!");
            return;
        }

        // Set the Slider's maximum value to match the player's maximum health
        healthSlider.maxValue = maxHealth;
        // Initialize the Slider's value to the player's current health
        healthSlider.value = maxHealth;
    }

    void Update()
    {
        if (player != null && healthSlider != null)
        {
            // Update the Slider value to match the player's health
            healthSlider.value = player.health;
        }
    }
}


