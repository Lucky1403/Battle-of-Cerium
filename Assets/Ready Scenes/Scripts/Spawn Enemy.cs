using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Add this to manage scene transitions

public class SpawnEnemy : MonoBehaviour
{
    public GameObject theEnemy; // Enemy Prefab
    public int enemyCount = 0;  // no of enemies spawned so far
    public int maxEnemies = 33; // Maximum number of enemies 
    public int currentWaveCount = 3; // Enemies per wave (starts at 3)
    public int waveIncrement = 2; // Number of enemies added per wave

    // Define the 4 vertices of the spawn polygon
    public Vector3 vertex1 = new Vector3(-50, 40, -50);
    public Vector3 vertex2 = new Vector3(50, 40, -50);
    public Vector3 vertex3 = new Vector3(50, 40, 50);
    public Vector3 vertex4 = new Vector3(-50, 40, 50);

    private int destroyedEnemies = 0; // Track destroyed enemies in current wave

    void Start()
    {
        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        while (enemyCount < maxEnemies)
        {
            for (int i = 0; i < currentWaveCount; i++)
            {
                if (enemyCount >= maxEnemies)
                    break;

                // Generating a random position inside the specified polygon for deploying the enemies
                Vector3 spawnPosition = GetRandomPointInPolygon();

                GameObject enemy = Instantiate(theEnemy, spawnPosition, Quaternion.identity);
                enemy.GetComponent<EnemyHealth>().spawnEnemy = this; // Link to the SpawnEnemy script
                enemyCount++;
            }

            destroyedEnemies = 0;
            // Wait until all enemies in the current wave are destroyed
            while (destroyedEnemies < currentWaveCount)
            {
                yield return null;
            }

            currentWaveCount += waveIncrement;
            currentWaveCount = Mathf.Min(currentWaveCount, maxEnemies - enemyCount);
        }

        // Check if all enemies have been spawned and destroyed
        if (enemyCount >= maxEnemies && destroyedEnemies >= currentWaveCount)
        {
            yield return new WaitForSeconds(2f); // Wait for 2 seconds
            LoadNextScene();
        }
    }

    public void EnemyDestroyed()
    {
        destroyedEnemies++;
    }

    Vector3 GetRandomPointInPolygon()
    {
        float t1 = Random.value;
        float t2 = Random.value;

        Vector3 edge1 = Vector3.Lerp(vertex1, vertex2, t1);
        Vector3 edge2 = Vector3.Lerp(vertex3, vertex4, t2);

        return Vector3.Lerp(edge1, edge2, Random.value);
    }

    void LoadNextScene()
    {
        // Replace "NextSceneName" with the actual name of the next scene you want to load
        SceneManager.LoadScene("Last CutScene");
    }
}
