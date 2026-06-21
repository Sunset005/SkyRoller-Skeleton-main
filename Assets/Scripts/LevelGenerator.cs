using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Prefabs & Tuning")]
    public GameObject[] levelPrefabs;
    public Transform playerTransform;
    public int initialLevels = 4;
    public float levelLength = 21f;

    private Queue<GameObject> activeLevels = new Queue<GameObject>();
    private float nextSpawnZ = 0f;

    void Start()
    {
        for (int i = 0; i < initialLevels; i++)
        {
            int index = (i < 2) ? 0 : Random.Range(0, levelPrefabs.Length);
            SpawnLevel(index);
        }
    }

    void Update()
    {
        if (playerTransform.position.z > nextSpawnZ - (initialLevels * levelLength))
        {
            SpawnLevel(Random.Range(0, levelPrefabs.Length));
            RecycleOldestLevel();
        }
    }

    void SpawnLevel(int prefabIndex)
    {
        GameObject nextLevel = Instantiate(levelPrefabs[prefabIndex]);
        nextLevel.transform.position = new Vector3(0, 0, nextSpawnZ);
        activeLevels.Enqueue(nextLevel);
        nextSpawnZ += levelLength;
    }

    void RecycleOldestLevel()
    {
        if (activeLevels.Count > initialLevels)
        {
            GameObject oldestLevel = activeLevels.Peek();
        
            if (playerTransform.position.z > oldestLevel.transform.position.z + levelLength + 30f)
            {
                activeLevels.Dequeue(); // Remove from tracking
                Destroy(oldestLevel);   // Delete from world
            }
        }
    }
}