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

    [SerializeField] private Vector2 commonRespawnSeconds = new Vector2(3f, 5f);
    [SerializeField] private Vector2 uncommonRespawnSeconds = new Vector2(5f, 8f);
    [SerializeField] private Vector2 rareRespawnSeconds = new Vector2(8f, 12f);

    private readonly Dictionary<Mineral, Vector2> activeMineralPositions = new Dictionary<Mineral, Vector2>();

    [SerializeField] private MineralDrop mineralDropPrefab;
    [SerializeField, Min(0f)] private float dropRadius = 0.8f;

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

        if (mineralDropPrefab != null)
            pool.CreatePool(mineralDropPrefab.gameObject, 0, PoolType.Item);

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

        Mineral mineral = obj.GetComponent<Mineral>();

        obj.transform.position = new Vector3(position.x, position.y, 0f);
        mineral.Initialize(data, this);
        activeMineralPositions.Add(mineral, position);
        obj.SetActive(true);

        return true;
    }

    private void SpawnMineralDrop(PoolManager pool, MineralData data, Vector2 origin)
    {
        if (mineralDropPrefab == null)
            return;

        GameObject obj = pool.Get(mineralDropPrefab.gameObject);

        if (obj == null)
            return;

        Vector2 dropPosition = origin + Random.insideUnitCircle * dropRadius;

        obj.transform.position = new Vector3(dropPosition.x, dropPosition.y, 0f);
        obj.GetComponent<MineralDrop>().Initialize(data);
        obj.SetActive(true);
    }

    public void OnMineralMined(Mineral mineral)
    {
        PoolManager pool = PoolManager.Instance;

        if (pool == null || mineral == null || !activeMineralPositions.TryGetValue(mineral, out Vector2 position))
            return;

        MineralData minedData = mineral.Data;
        float delay = GetRespawnDelay(mineral.Grade);

        activeMineralPositions.Remove(mineral);
        pool.Release(mineral.gameObject);

        SpawnMineralDrop(pool, minedData, position);
        StartCoroutine(RespawnMineral(pool, position, delay));
    }

    private IEnumerator RespawnMineral(PoolManager pool, Vector2 position, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (pool != null)
            SpawnMineral(pool, position);
    }

    private float GetRespawnDelay(MineralGrade grade)
    {
        Vector2 range = grade switch
        {
            MineralGrade.Uncommon => uncommonRespawnSeconds,
            MineralGrade.Rare => rareRespawnSeconds,
            _ => commonRespawnSeconds
        };

        float min = Mathf.Max(0f, Mathf.Min(range.x, range.y));
        float max = Mathf.Max(min, Mathf.Max(range.x, range.y));

        return Random.Range(min, max);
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
