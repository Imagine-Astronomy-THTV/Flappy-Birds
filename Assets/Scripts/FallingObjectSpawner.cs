using System.Collections.Generic;
using UnityEngine;

public class FallingObjectSpawner : MonoBehaviour
{
    public GameObject prefab;
    public int poolSize = 10;
    public float spawnTime = 1.5f;
    public float spawnXMin = -3f;
    public float spawnXMax = 3f;
    public float spawnY = 6f;

    private List<GameObject> pool = new List<GameObject>();
    private float timer = 1.5f;

    void Start()
    {
        // Khởi tạo pool
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            pool.Add(obj);
        }
    }

    void Update()
    {
        Timer();
    }
    void Timer()
    {
        timer += Time.deltaTime;
        if (timer >= spawnTime)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        GameObject obj = GetFromPool();
        if (obj != null)
        {
            float x = Random.Range(spawnXMin, spawnXMax);
            obj.transform.position = new Vector3(x, spawnY, 0f);
            obj.SetActive(true);
        }
    }

    GameObject GetFromPool()
    {
        foreach (var obj in pool)
        {
            if (!obj.activeInHierarchy)
                return obj;
        }
        return null;
    }
}
