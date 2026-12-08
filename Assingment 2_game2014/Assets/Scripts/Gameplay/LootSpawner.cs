using UnityEngine;

namespace CyberBotEscape.Gameplay
{
    // This script spawns random loot items at chosen points when the level starts
    public class LootSpawner : MonoBehaviour
    {
        [Header("Loot Prefabs")]
        // List of pickup prefabs that can be spawned
        [SerializeField] private GameObject[] lootPrefabs;

        [Header("Spawn Settings")]
        // Positions in the level where loot can appear
        [SerializeField] private Transform[] spawnPoints;
        // How many items to spawn in total
        [SerializeField] private int spawnCount = 4;

        private void Start()
        {
            SpawnRandomLoot();
        }

        // Picks random spawn points and places a random loot prefab at each one
        private void SpawnRandomLoot()
        {
            if (lootPrefabs == null || lootPrefabs.Length == 0) return;
            if (spawnPoints == null || spawnPoints.Length == 0) return;

            int count = Mathf.Min(spawnCount, spawnPoints.Length);

            // Shuffle the spawn point indexes so we do not spawn two items on the same spot
            int[] indices = new int[spawnPoints.Length];
            for (int i = 0; i < indices.Length; i++) indices[i] = i;
            for (int i = 0; i < indices.Length; i++)
            {
                int rand = Random.Range(i, indices.Length);
                (indices[i], indices[rand]) = (indices[rand], indices[i]);
            }

            // Spawn one random prefab at each chosen point
            for (int i = 0; i < count; i++)
            {
                Transform point = spawnPoints[indices[i]];
                if (point == null) continue;

                GameObject prefab = lootPrefabs[Random.Range(0, lootPrefabs.Length)];
                if (prefab != null)
                {
                    Instantiate(prefab, point.position, Quaternion.identity);
                }
            }
        }
    }
}
