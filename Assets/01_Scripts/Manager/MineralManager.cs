using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineralManager : MonoBehaviour
{
    private const float SafeZonePadding = 5f;

    [SerializeField] private SpriteRenderer mapBackground;
    [SerializeField] private BoxCollider2D safeZoneCollider;

    [SerializeField, Min(1)] private int mineralCount = 100;
    [SerializeField, Min(1)] private int maxSpawnAttempts = 5000;
    [SerializeField, Min(0f)] private float minSpawnDistance = 2f;

    private readonly List<Vector2> spawnPositions = new List<Vector2>();

    [SerializeField] private Mineral mineralPrefab;
    [SerializeField] private MineralData[] mineralTypes;

    private void Start()
    {
        SpawnInitialMinerals();
    }

    private void SpawnInitialMinerals()
    {
        PoolManager pool = PoolManager.Instance;

        if (pool == null || mineralPrefab == null || mineralTypes == null || mineralTypes.Length == 0)
            return;

        foreach (MineralData data in mineralTypes)
        {
            if (data == null)
                return;
        }

        if (!GenerateSpawnPositions())
            return;

        pool.CreatePool(mineralPrefab.gameObject, spawnPositions.Count, PoolType.Mineral);

        foreach (Vector2 position in spawnPositions)
        {
            if (!SpawnMineral(pool, position))
                return;
        }
    }

    private bool SpawnMineral(PoolManager pool, Vector2 position)
    {
        GameObject obj = pool.Get(mineralPrefab.gameObject);

        if (obj == null)
            return false;

        MineralData data = mineralTypes[Random.Range(0, mineralTypes.Length)];

        obj.transform.position = new Vector3(position.x, position.y, 0f);
        obj.GetComponent<Mineral>().Initialize(data);
        obj.SetActive(true);

        return true;
    }

    public bool GenerateSpawnPositions()
    {
        spawnPositions.Clear();

        if (mapBackground == null || safeZoneCollider == null || mineralCount < 1)
            return false;

        Bounds mapBounds = mapBackground.bounds;

        for (int attemp = 0; attemp < maxSpawnAttempts && spawnPositions.Count < mineralCount; attemp++)
        {
            Vector2 candidate = new Vector2(Random.Range(mapBounds.min.x, mapBounds.max.x), Random.Range(mapBounds.min.y, mapBounds.max.y));

            Vector2 closestPoint = safeZoneCollider.ClosestPoint(candidate);

            if (Vector2.Distance(candidate, closestPoint) <= SafeZonePadding)
                continue;

            bool isTooClose = false;

            foreach (Vector2 position in spawnPositions)
            {
                if (Vector2.Distance(candidate, position) < minSpawnDistance)
                {
                    isTooClose = true;
                    break;
                }
            }

            if (isTooClose)
                continue;

            spawnPositions.Add(candidate);
        }

        if (spawnPositions.Count == mineralCount)
            return true;

        spawnPositions.Clear();
        return false;
    }
}
