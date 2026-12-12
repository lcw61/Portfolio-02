using System.Collections.Generic;
using UnityEngine;

public enum PoolType { Mineral, Item, Effect }

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    private readonly Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();
    private readonly Dictionary<GameObject, GameObject> rentedObjects = new Dictionary<GameObject, GameObject>();
    private readonly Dictionary<GameObject, Transform> poolRoots = new Dictionary<GameObject, Transform>();

    [SerializeField] private Transform mineralRoot;
    [SerializeField] private Transform itemRoot;
    [SerializeField] private Transform effectRoot;

    private Transform inactiveRoot;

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

    public void CreatePool(GameObject prefab, int count, PoolType type)
    {

    }

    private GameObject CreateObject(GameObject prefab)
    {
        GameObject obj = Instantiate(prefab, inactiveRoot);

        obj.SetActive(false);
        obj.transform.SetParent(poolRoots[prefab]);

        return obj;
    }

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
