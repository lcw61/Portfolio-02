using System.Collections.Generic;
using UnityEngine;

public enum PoolType { Mineral, Item, Effect } // 풀 타입

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }
    
    // Key : 원본 프리팹, Value : 해당 프리팹의 대기 Queue
    private readonly Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>(); // 대기중인 풀

    // Key : 대여중인 프리팹, Value : 원본 프리팹
    private readonly Dictionary<GameObject, GameObject> rentedObjects = new Dictionary<GameObject, GameObject>(); // 빌린 풀 (맵에 생성된)

    // Key : 원본 프리팹, Value : 부모 Transform
    private readonly Dictionary<GameObject, Transform> poolRoots = new Dictionary<GameObject, Transform>(); // 부모

    [SerializeField] private Transform mineralRoot;
    [SerializeField] private Transform itemRoot;
    [SerializeField] private Transform effectRoot;

    private Transform inactiveRoot; // 임시 부모

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        GameObject root = new GameObject("InactiveRoot");

        root.transform.SetParent(transform);
        root.SetActive(false);

        inactiveRoot = root.transform;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // 풀 생성
    public void CreatePool(GameObject prefab, int count, PoolType type)
    {
        // 프리팹 또는 생성 수에 이상이 있으면 리턴
        if (prefab == null || count < 0)
            return;

        // 해당 프리팹의 root 가져오기
        Transform root = GetRoot(type);

        // 루트에 이상이 있으면 리턴
        if (root == null)
            return;

        // 처음 보는 프리팹일 경우 새로운 큐 생성 및 루트 등록
        if (!pools.TryGetValue(prefab, out Queue<GameObject> pool))
        {
            pool = new Queue<GameObject>();
            pools.Add(prefab, pool);
            poolRoots.Add(prefab, root);
        }
        else if (poolRoots[prefab] != root) // 이미 등록된 프리팹을 다른 root 로 등록하려고 할 때 리턴
            return;

        // 프리팹을 count 만큼 생성
        while (pool.Count < count)
        {
            GameObject obj = CreateObject(prefab);
            pool.Enqueue(obj);
        }
    }

    // 루트 반환
    private Transform GetRoot(PoolType type)
    {
        switch (type)
        {
            case PoolType.Mineral:
                return mineralRoot;

            case PoolType.Item:
                return itemRoot;

            case PoolType.Effect:
                return effectRoot;

            default:
                return null;
        }
    }

    // 오브젝트 생성
    private GameObject CreateObject(GameObject prefab)
    {
        GameObject obj = Instantiate(prefab, inactiveRoot);

        obj.SetActive(false); // 활성화는 미네랄 매니저에서
        obj.transform.SetParent(poolRoots[prefab]);

        return obj;
    }

    // 오브젝트 대여
    public GameObject Get(GameObject prefab)
    {
        if (prefab == null || !pools.TryGetValue(prefab, out Queue<GameObject> pool))
            return null;

        GameObject obj = null;

        while (pool.Count > 0 && obj == null)
        {
            obj = pool.Dequeue();
        }

        if (obj == null)
            obj = CreateObject(prefab);

        rentedObjects.Add(obj, prefab);

        return obj;
    }

    // 풀 반환
    public void Release(GameObject obj)
    {
        if (obj == null || !rentedObjects.TryGetValue(obj, out GameObject prefab))
            return;

        rentedObjects.Remove(obj);

        obj.SetActive(false);
        obj.transform.SetParent(poolRoots[prefab]);

        pools[prefab].Enqueue(obj);
    }
}
