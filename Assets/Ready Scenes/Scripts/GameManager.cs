using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverScreen;  // Reference to the Game Over screen UI
    public SpaceshipController player; // Reference to the player's spaceship script

    void Start()
    {
        // Initially hide the Game Over screen
        gameOverScreen.SetActive(false);
    }

    void Update()
    {
        // Check if player's health is 0
        if (player.health <= 0)
        {
            ShowGameOverScreen();
        }
    }

    public void ShowGameOverScreen()
    {
        // Show the Game Over UI and stop the game (pause)
        gameOverScreen.SetActive(true);
        Time.timeScale = 0f;  // Pause the game
    }

    public void RestartGame()
    {
        // Restart the scene by reloading it
        Time.timeScale = 1f; // Unpause the game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
