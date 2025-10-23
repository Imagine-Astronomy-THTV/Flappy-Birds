using System.Collections.Generic;
using UnityEngine;

public class Spawner : VanMonoBeha
{
    public GameObject prefab;
    [SerializeField] float spawnRate = 1f;
    [SerializeField] float minHight = -1f;
    [SerializeField] float maxHight = 1f;

    private List<GameObject> spawnedPipes = new List<GameObject>();

    void OnEnable()
    {
        InvokeRepeating(nameof(Spawn), spawnRate, spawnRate);
    }

    void OnDisable()
    {
        CancelInvoke(nameof(Spawn));
    }

    void Spawn()
    {
        GameObject pipes = Instantiate(prefab, transform.position, Quaternion.identity);
        pipes.transform.position += Vector3.up * Random.Range(minHight, maxHight); // min & max b? ng??c trong code c?
        spawnedPipes.Add(pipes);
    }

    public void ClearAllPipes()
    {
        foreach (var pipe in spawnedPipes)
        {
            if (pipe != null)
                Destroy(pipe);
        }
        spawnedPipes.Clear();
    }
}
