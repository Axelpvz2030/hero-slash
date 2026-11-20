using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DemonSpawnEntry
{
    public GameObject prefab;
    [Tooltip("Spawn weight at the start of the game (slowest spawn rate).")]
    public float startWeight = 50f;
    [Tooltip("Spawn weight once the spawner reaches its fastest spawn rate.")]
    public float endWeight = 50f;
    [Tooltip("Maximum of this demon alive at once. Leave at 0 for unlimited.")]
    public int maxActive = 0;

    private readonly List<GameObject> activeInstances = new List<GameObject>();

    public bool CanSpawn()
    {
        if (prefab == null) return false;
        if (maxActive <= 0) return true; // 0 or less = unlimited

        // Remove any demons that have been slashed/destroyed
        activeInstances.RemoveAll(demon => demon == null);
        return activeInstances.Count < maxActive;
    }

    public void RegisterInstance(GameObject demonObj)
    {
        if (maxActive > 0)
        {
            activeInstances.Add(demonObj);
        }
    }
}

public class DemonSpawner : MonoBehaviour
{
    [Header("References")]
    public DemonSpawnEntry[] demonTypes;
    public Transform heroTransform;
    public Transform leftSpawnPoint;
    public Transform rightSpawnPoint;

    [Header("Difficulty Progression (Spawn Rate)")]
    public float initialSpawnInterval = 2.0f;
    public float minSpawnInterval = 0.35f;
    public float difficultyRampRate = 0.03f;

    [Header("Difficulty Progression (Demon Speed)")]
    public float speedMultiplierRampRate = 0.015f;
    public float maxSpeedMultiplier = 3.0f;

    private float currentSpawnInterval;
    private float spawnTimer;
    private float currentSpeedMultiplier = 1.0f;
    public float survivalTime { get; private set; }

    void Start()
    {
        currentSpawnInterval = initialSpawnInterval;
        spawnTimer = currentSpawnInterval;
    }

    void Update()
    {
        if (heroTransform == null) return;

        survivalTime += Time.deltaTime;

        currentSpawnInterval = Mathf.Max(
            minSpawnInterval,
            initialSpawnInterval - (survivalTime * difficultyRampRate)
        );

        currentSpeedMultiplier = Mathf.Min(
            maxSpeedMultiplier,
            1.0f + (survivalTime * speedMultiplierRampRate)
        );

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnDemon();
            spawnTimer = currentSpawnInterval;
        }
    }

    private void SpawnDemon()
    {
        if (demonTypes == null || demonTypes.Length == 0) return;

        DemonSpawnEntry chosenEntry = PickWeightedDemon();
        if (chosenEntry == null) return; // All demon types are currently at their cap

        Transform chosenPoint = (Random.value < 0.5f) ? leftSpawnPoint : rightSpawnPoint;
        GameObject demonObj = Instantiate(chosenEntry.prefab, chosenPoint.position, Quaternion.identity);
        chosenEntry.RegisterInstance(demonObj);

        DemonController demon = demonObj.GetComponent<DemonController>();
        if (demon != null)
        {
            demon.Initialize(heroTransform, currentSpeedMultiplier);
        }
    }

    private DemonSpawnEntry PickWeightedDemon()
    {
        float spawnProgress = Mathf.InverseLerp(initialSpawnInterval, minSpawnInterval, currentSpawnInterval);

        float totalWeight = 0f;
        for (int i = 0; i < demonTypes.Length; i++)
        {
            if (!demonTypes[i].CanSpawn()) continue;
            totalWeight += Mathf.Max(0f, Mathf.Lerp(demonTypes[i].startWeight, demonTypes[i].endWeight, spawnProgress));
        }

        // If no eligible demons can spawn (or all eligible have 0 weight), skip this spawn
        if (totalWeight <= 0f) return null;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < demonTypes.Length; i++)
        {
            if (!demonTypes[i].CanSpawn()) continue;
            cumulative += Mathf.Max(0f, Mathf.Lerp(demonTypes[i].startWeight, demonTypes[i].endWeight, spawnProgress));
            if (roll <= cumulative)
            {
                return demonTypes[i];
            }
        }

        return null;
    }
}