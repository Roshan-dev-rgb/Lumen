using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject platformPrefab;
    public GameObject spikePlatformPrefab;
    public GameObject[] movingPlatforms;
    public GameObject breakablePlatform;

    [SerializeField] private float platformSpawnTimer = 2f;
    private float currentPlatformSpawnTimer;
    private int platformSpawnCount;

    public float minX = -2f, maxX = 2f;
    public float spawnY = -6f; // Fixed Y spawn position (off-screen bottom)

    void Start()
    {
        currentPlatformSpawnTimer = platformSpawnTimer;

        // Optionally, make sure the spawner is at correct Y
        Vector3 pos = transform.position;
        pos.y = spawnY;
        transform.position = pos;
    }

    void Update()
    {
        SpawnPlatform();
    }

    void SpawnPlatform()
    {
        currentPlatformSpawnTimer += Time.deltaTime;

        if (currentPlatformSpawnTimer >= platformSpawnTimer)
        {
            platformSpawnCount++;

            Vector3 spawnPosition = new Vector3(
                Random.Range(minX, maxX),
                spawnY, // Always spawn at fixed Y (e.g., off-screen)
                0f
            );

            GameObject newPlatform = ChoosePlatform();

            Instantiate(newPlatform, spawnPosition, Quaternion.identity, transform);

            currentPlatformSpawnTimer = 0f;
        }
    }

    GameObject ChoosePlatform()
    {
        if (platformSpawnCount < 2)
        {
            return platformPrefab;
        }
        else if (platformSpawnCount == 2)
        {
            return Random.value > 0.5f
                ? platformPrefab
                : movingPlatforms[Random.Range(0, movingPlatforms.Length)];
        }
        else if (platformSpawnCount == 3)
        {
            return Random.value > 0.5f
                ? platformPrefab
                : spikePlatformPrefab;
        }
        else
        {
            platformSpawnCount = 0;
            return Random.value > 0.5f
                ? platformPrefab
                : breakablePlatform;
        }
    }
}

