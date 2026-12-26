using System.Collections.Generic;
using UnityEngine;

public class PlayerMineralPickup : MonoBehaviour
{
    private readonly Dictionary<MineralData, int> mineralCounts = new Dictionary<MineralData, int>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<MineralDrop>(out var drop))
            TryCollect(drop);
    }

    private void TryCollect(MineralDrop drop)
    {
        PoolManager pool = PoolManager.Instance;

        if (pool == null || !drop.isActiveAndEnabled || drop.Data == null)
            return;

        MineralData data = drop.Data;

        mineralCounts.TryGetValue(data, out int currentCount);
        int newCount = currentCount + 1;
        mineralCounts[data] = newCount;

        pool.Release(drop.gameObject);
    }
}
