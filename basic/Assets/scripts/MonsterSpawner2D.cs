using System;
using UnityEngine;

public class MonsterSpawner2D : MonoBehaviour
{
    [Serializable]
    public struct WeightedMonsterPrefab
    {
        public GameObject prefab;
        [Min(0f)] public float weight;
    }

    [Header("Monster Prefabs (4 Types with Weights)")]
    [SerializeField] private WeightedMonsterPrefab[] monsterPrefabs = new WeightedMonsterPrefab[4]
    {
        new WeightedMonsterPrefab { weight = 40f },
        new WeightedMonsterPrefab { weight = 30f },
        new WeightedMonsterPrefab { weight = 20f },
        new WeightedMonsterPrefab { weight = 10f }
    };

    [Header("Spawn Timing & Limit")]
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxAliveMonsters = 20;

    [Header("Spawn Area & Empty Space Check")]
    [SerializeField] private Vector2 spawnAreaCenter = Vector2.zero;
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(16f, 10f);
    [SerializeField] private float checkRadius = 0.6f;
    [SerializeField] private LayerMask obstacleLayer = ~0;
    [SerializeField] private int maxFindAttempts = 30;

    [Header("Player Safe Distance")]
    [SerializeField] private Transform player;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float minDistanceFromPlayer = 2.5f;

    private float spawnTimer;

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    private void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer < spawnInterval)
        {
            return;
        }

        spawnTimer = 0f;

        if (maxAliveMonsters > 0 && transform.childCount >= maxAliveMonsters)
        {
            return;
        }

        TrySpawnWeightedMonster();
    }

    private void TrySpawnWeightedMonster()
    {
        GameObject prefab = PickWeightedPrefab();
        if (prefab == null)
        {
            return;
        }

        if (TryFindEmptyPosition(out Vector2 spawnPosition))
        {
            Instantiate(prefab, spawnPosition, Quaternion.identity, transform);
        }
    }

    private GameObject PickWeightedPrefab()
    {
        if (monsterPrefabs == null || monsterPrefabs.Length == 0)
        {
            return null;
        }

        float totalWeight = 0f;
        for (int i = 0; i < monsterPrefabs.Length; i++)
        {
            if (monsterPrefabs[i].prefab != null && monsterPrefabs[i].weight > 0f)
            {
                totalWeight += monsterPrefabs[i].weight;
            }
        }

        if (totalWeight <= 0f)
        {
            return null;
        }

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        float cumulative = 0f;
        GameObject lastValid = null;

        for (int i = 0; i < monsterPrefabs.Length; i++)
        {
            if (monsterPrefabs[i].prefab == null || monsterPrefabs[i].weight <= 0f)
            {
                continue;
            }

            lastValid = monsterPrefabs[i].prefab;
            cumulative += monsterPrefabs[i].weight;
            if (roll < cumulative)
            {
                return lastValid;
            }
        }

        return lastValid;
    }

    private bool TryFindEmptyPosition(out Vector2 result)
    {
        Vector2 halfSize = spawnAreaSize * 0.5f;

        for (int i = 0; i < maxFindAttempts; i++)
        {
            float x = UnityEngine.Random.Range(spawnAreaCenter.x - halfSize.x, spawnAreaCenter.x + halfSize.x);
            float y = UnityEngine.Random.Range(spawnAreaCenter.y - halfSize.y, spawnAreaCenter.y + halfSize.y);
            Vector2 candidate = new Vector2(x, y);

            if (player != null && Vector2.Distance(candidate, player.position) < minDistanceFromPlayer)
            {
                continue;
            }

            Collider2D hit = Physics2D.OverlapCircle(candidate, checkRadius, obstacleLayer);
            if (hit == null)
            {
                result = candidate;
                return true;
            }
        }

        result = Vector2.zero;
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(spawnAreaCenter, spawnAreaSize);
    }
}
