using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineralManager : MonoBehaviour
{
    private const float SafeZonePadding = 5f;

    [SerializeField] private SpriteRenderer mapBackground;
    [SerializeField] private BoxCollider2D safeZoneCollider;

    // 광물 생성 개수
    [SerializeField, Min(1)] private int mineralCount = 200;
    [SerializeField, Min(1)] private int maxSpawnAttempts = 5000;

    // 광물 사이 최소 거리
    [SerializeField, Min(0f)] private float minSpawnDistance = 2f;
    [SerializeField, Min(0f)] private float minRareSpawnDistance = 8f;

    [SerializeField, Min(0f)] private float mapPadding = 1.5f;

    private readonly List<Vector2> spawnPositions = new List<Vector2>();

    // 광물 프리팹 및 타입
    [SerializeField] private Mineral mineralPrefab;
    [SerializeField] private MineralData[] mineralTypes;

    // 광물 흔적 프리팹
    [SerializeField] private GameObject mineralRemainsPrefab;

    // 광물 흔적 타입별 크기
    [SerializeField, Min(0.01f)] private float commonRemainsScale = 0.8f;
    [SerializeField, Min(0.01f)] private float uncommonRemainsScale = 1f;
    [SerializeField, Min(0.01f)] private float rareRemainsScale = 1.3f;

    private readonly Dictionary<Mineral, Vector2> activeMineralPositions = new Dictionary<Mineral, Vector2>();

    // 광물 아이템 프리팹
    [SerializeField] private MineralDrop mineralDropPrefab;
    [SerializeField, Min(0f)] private float dropRadius = 0.8f;

    // 광물 아이템 드랍 가중치
    [SerializeField, Min(0)] private int singleDropWeight = 60;
    [SerializeField, Min(0)] private int doubleDropWeight = 30;
    [SerializeField, Min(0)] private int tripleDropWeight = 10;

    // 게임 시작 시 최초 광물 배치
    private void Start()
    {
        SpawnInitialMinerals();
    }

    // 최초 광물 배치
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

        MineralData[] spawnData = new MineralData[mineralCount];

        for (int i = 0; i < mineralCount; i++)
        {
            spawnData[i] = GetRandomMineralData();

            if (spawnData[i] == null)
                return;
        }

        if (!GenerateSpawnPositions(spawnData))
            return;

        pool.CreatePool(mineralPrefab.gameObject, spawnPositions.Count, PoolType.Mineral);

        if (mineralDropPrefab != null)
            pool.CreatePool(mineralDropPrefab.gameObject, 0, PoolType.Item);

        if (mineralRemainsPrefab != null)
            pool.CreatePool(mineralRemainsPrefab, 0, PoolType.Mineral);

        for (int i = 0; i < spawnPositions.Count; i++)
        {
            if (!SpawnMineral(pool, spawnPositions[i], spawnData[i]))
                return;
        }
    }

    // 가중치에 따른 광물 생성
    private MineralData GetRandomMineralData()
    {
        int totalWeight = 0;

        foreach (MineralData data in mineralTypes)
        {
            totalWeight += data.spawnWeight;
        }

        if (totalWeight <= 0)
            return null;

        int randomValue = Random.Range(0, totalWeight);

        int cumulativeWeight = 0;

        foreach (MineralData data in mineralTypes)
        {
            cumulativeWeight += data.spawnWeight;

            if (randomValue < cumulativeWeight)
                return data;
        }

        return null;
    }

    // 광물 아이템 드랍 개수 결정
    private int GetRandomDropCount()
    {
        int totalWeight = singleDropWeight + doubleDropWeight + tripleDropWeight;

        if (totalWeight <= 0)
            return 1;

        int randomValue = Random.Range(0, totalWeight);

        if (randomValue < singleDropWeight)
            return 1;

        if (randomValue < singleDropWeight + doubleDropWeight)
            return 2;

        return 3;
    }

    // 광물 등급에 따른 흔적 크기
    private float GetRemainsScale(MineralGrade grade)
    {
        return grade switch
        {
            MineralGrade.Common => commonRemainsScale,
            MineralGrade.Uncommon => uncommonRemainsScale,
            MineralGrade.Rare => rareRemainsScale,
            _ => 1f
        };
    }

    // 생성 (리스폰 포함) 및 초기화
    private bool SpawnMineral(PoolManager pool, Vector2 position, MineralData data)
    {
        if (data == null)
            return false;

        GameObject obj = pool.Get(mineralPrefab.gameObject);

        if (obj == null)
            return false;

        Mineral mineral = obj.GetComponent<Mineral>();

        obj.transform.position = new Vector3(position.x, position.y, 0f);
        mineral.Initialize(data, this);
        activeMineralPositions.Add(mineral, position);
        obj.SetActive(true);

        return true;
    }

    // 드랍 아이템 생성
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

    // 흔적 생성
    private GameObject SpawnMineralRemains(PoolManager pool, Vector2 position, MineralGrade grade)
    {
        if (mineralRemainsPrefab == null)
            return null;

        GameObject obj = pool.Get(mineralRemainsPrefab);

        if (obj == null)
            return null;

        obj.transform.position = new Vector3(position.x, position.y, 0f);
        obj.transform.localScale = Vector3.one * GetRemainsScale(grade);

        obj.SetActive(true);

        return obj;
    }

    // 광물 채취 이후 처리
    public void OnMineralMined(Mineral mineral)
    {
        PoolManager pool = PoolManager.Instance;

        if (pool == null || mineral == null || !activeMineralPositions.TryGetValue(mineral, out Vector2 position))
            return;

        MineralData minedData = mineral.Data;

        activeMineralPositions.Remove(mineral);
        pool.Release(mineral.gameObject);

        GameObject remains = SpawnMineralRemains(pool, position, minedData.grade);

        int dropCount = GetRandomDropCount();

        for (int i = 0; i < dropCount; i++)
        {
            SpawnMineralDrop(pool, minedData, position);
        }

        StartCoroutine(RespawnMineral(pool, position, minedData, remains));
    }

    // 광물 리스폰
    private IEnumerator RespawnMineral(PoolManager pool, Vector2 position, MineralData data, GameObject remains)
    {
        yield return new WaitForSeconds(data.respawnTime);

        if (pool == null)
            yield break;

        if (remains != null)
            pool.Release(remains);

        SpawnMineral(pool, position, data);
    }

    // 광물 생성 위치
    private bool GenerateSpawnPositions(MineralData[] spawnData)
    {
        spawnPositions.Clear();

        if (mapBackground == null || safeZoneCollider == null || mineralCount < 1)
            return false;

        Bounds mapBounds = mapBackground.bounds;

        float minX = mapBounds.min.x + mapPadding;
        float maxX = mapBounds.max.x - mapPadding;
        float minY = mapBounds.min.y + mapPadding;
        float maxY = mapBounds.max.y - mapPadding;

        if (minX >= maxX || minY >= maxY)
            return false;

        for (int attempt = 0; attempt < maxSpawnAttempts && spawnPositions.Count < mineralCount; attempt++)
        {
            Vector2 candidate = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));

            Vector2 closestPoint = safeZoneCollider.ClosestPoint(candidate);

            if (Vector2.Distance(candidate, closestPoint) <= SafeZonePadding)
                continue;

            MineralData currentData = spawnData[spawnPositions.Count];

            bool isTooClose = false;

            for (int i = 0; i < spawnPositions.Count; i++)
            {
                float requiredDistance = minSpawnDistance;

                if (currentData.grade == MineralGrade.Rare && spawnData[i].grade == MineralGrade.Rare)
                    requiredDistance = Mathf.Max(minSpawnDistance, minRareSpawnDistance);

                if (Vector2.Distance(candidate, spawnPositions[i]) < requiredDistance)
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
