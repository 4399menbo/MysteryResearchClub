using System.Collections.Generic;
using UnityEngine;

public class PoolSystem : MonoBehaviour
{
    public List<ObjectPool> pools = new List<ObjectPool>();

    private void Awake()
    {
        // 初始化所有物件池
        for (int i = 0; i < pools.Count; i++)
        {
            ObjectPool pool = pools[i];

            for (int j = 0; j < pool.initialCount; j++)
            {
                CreateObject(i);
            }
        }
    }

    /// <summary>
    /// 建立新的 Pool 物件
    /// </summary>
    private GameObject CreateObject(int poolIndex)
    {
        ObjectPool pool = pools[poolIndex];

        GameObject obj = Instantiate(
            pool.prefab,
            transform
        );

        // 確保物件有 PoolObject
        PoolObject poolObject = obj.GetComponent<PoolObject>();

        if (poolObject == null)
        {
            poolObject = obj.AddComponent<PoolObject>();
        }

        // 告訴物件自己屬於哪個 Pool
        poolObject.Init(poolIndex);

        obj.SetActive(false);

        pool.objects.Enqueue(obj);

        return obj;
    }

    /// <summary>
    /// 從 Pool 取得物件
    /// </summary>
    public GameObject GetObject(
        int poolIndex,
        Vector3 position,
        Quaternion rotation,
        Transform parent = null)
    {
        if (poolIndex < 0 || poolIndex >= pools.Count)
        {
            Debug.LogError("Pool Index 不存在：" + poolIndex);
            return null;
        }

        ObjectPool pool = pools[poolIndex];

        // Pool 空了就自動增加
        if (pool.objects.Count == 0)
        {
            CreateObject(poolIndex);
        }

        GameObject obj = pool.objects.Dequeue();

        obj.transform.SetPositionAndRotation(
            position,
            rotation
        );

        if (parent != null)
        {
            obj.transform.SetParent(parent);
        }

        obj.SetActive(true);

        return obj;
    }

    /// <summary>
    /// 歸還物件
    /// </summary>
    public void ReturnObject(GameObject obj)
    {
        if (obj == null)
            return;

        PoolObject poolObject = obj.GetComponent<PoolObject>();

        if (poolObject == null)
        {
            Debug.LogWarning(obj.name + " 沒有 PoolObject");
            return;
        }

        int poolIndex = poolObject.poolIndex;

        if (poolIndex < 0 || poolIndex >= pools.Count)
        {
            Debug.LogError("Pool Index 不存在：" + poolIndex);
            return;
        }

        obj.SetActive(false);

        obj.transform.SetParent(transform);

        pools[poolIndex].objects.Enqueue(obj);
    }
}


[System.Serializable]
public class ObjectPool
{
    public GameObject prefab;

    [Min(0)]
    public int initialCount = 10;

    [HideInInspector]
    public Queue<GameObject> objects = new Queue<GameObject>();
}