using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject powerupPrefab;

    private float spawnRangeX = 10;
    private float spawnZMin = 15; // min Z spawn
    private float spawnZMax = 25; // max Z spawn

    public int enemyCount;
    public int waveCount = 1;

    public static float enemySpeed = 0.5f;  // base speed
    public float speedIncrement = 0.5f;     // speed increase per wave

    public static bool isPaused = false;

    void Start()
    {
        SpawnEnemyWave(waveCount);
        SpawnPowerup();
    }

    void Update()
    {
        // Count all enemies in the scene using the new API
        enemyCount = Object.FindObjectsByType<EnemyX>(FindObjectsSortMode.None).Length;

        // If all enemies are gone, spawn next wave
        if (enemyCount == 0)
        {
            waveCount++;
            enemySpeed += speedIncrement;   // increase speed
            SpawnEnemyWave(waveCount);
            SpawnPowerup();
        }
    }

    // Spawn enemies for the current wave
    void SpawnEnemyWave(int enemiesToSpawn)
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Vector3 spawnLocation = GenerateSpawnPosition();
            Instantiate(enemyPrefab, spawnLocation, enemyPrefab.transform.rotation);
        }
    }

    // Spawn a powerup at a random location
    void SpawnPowerup()
    {
        Vector3 spawnLocation = GenerateSpawnPosition();
        Instantiate(powerupPrefab, spawnLocation, powerupPrefab.transform.rotation);
    }

    // Generate random spawn position for enemies and powerups
    Vector3 GenerateSpawnPosition()
    {
        float xPos = Random.Range(-spawnRangeX, spawnRangeX);
        float zPos = Random.Range(spawnZMin, spawnZMax);
        return new Vector3(xPos, 0, zPos);
    }

    // Example pause toggle method
    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0 : 1;
    }
}
