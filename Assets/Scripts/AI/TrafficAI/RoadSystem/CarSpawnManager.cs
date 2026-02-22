using System.Collections.Generic;
using UnityEngine;

public class CarSpawnManager : MonoBehaviour
{
    [Header("Car Prefabs")]
    [SerializeField] private GameObject[] carPrefabs;

    [Header("Spawn Node Parents")]
    [SerializeField] private Transform[] spawnNodeParents;

    [Header("Population")]
    [SerializeField] private int minCars = 20;
    [SerializeField] private int maxCars = 40;

    [Header("Spawn Safety")]
    [SerializeField] private float minDistanceFromCars = 10f;
    [SerializeField] private float nodeCooldown = 3f;
    [SerializeField] private int spawnAttempts = 10;

    [Header("Timing")]
    [SerializeField] private float spawnCheckInterval = 2f;

    [Header("Parent")]
    [SerializeField] private Transform carsParent;

    private readonly List<GameObject> aliveCars = new();
    private readonly List<RoadNode> spawnNodes = new();

    void Awake()
    {
        CacheSpawnNodes();
    }

    void Start()
    {
        InvokeRepeating(nameof(SpawnCheck), 1f, spawnCheckInterval);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        CacheSpawnNodes();
    }
#endif

    void CacheSpawnNodes()
    {
        spawnNodes.Clear();

        foreach (var parent in spawnNodeParents)
        {
            if (!parent) continue;

            spawnNodes.AddRange(parent.GetComponentsInChildren<RoadNode>(true));
        }
    }

    void SpawnCheck()
    {
        Cleanup();

        if (aliveCars.Count >= minCars || aliveCars.Count >= maxCars || spawnNodes.Count == 0)
            return;

        TrySpawnCar();
    }

    void Cleanup()
    {
        aliveCars.RemoveAll(c => c == null);
    }

    void TrySpawnCar()
    {
        for (int i = 0; i < spawnAttempts; i++)
        {
            RoadNode node = spawnNodes[Random.Range(0, spawnNodes.Count)];
            if (!IsValidSpawnNode(node))
                continue;

            SpawnCarAtNode(node);
            return;
        }
    }

    bool IsValidSpawnNode(RoadNode node)
    {
        if (Time.time - node.lastOccupiedTime < nodeCooldown)
            return false;

        foreach (var car in aliveCars)
        {
            if (!car) continue;
            if (Vector3.Distance(node.transform.position, car.transform.position) < minDistanceFromCars)
                return false;
        }

        return true;
    }

    void SpawnCarAtNode(RoadNode node)
    {
        GameObject prefab = carPrefabs[Random.Range(0, carPrefabs.Length)];
        GameObject car = Instantiate(prefab, node.transform.position, node.transform.rotation, carsParent);

        if (car.TryGetComponent(out CarAI ai))
            ai.currentNode = node;

        aliveCars.Add(car);
        node.lastOccupiedTime = Time.time;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        foreach (var node in spawnNodes)
        {
            if (node)
                Gizmos.DrawWireSphere(node.transform.position, 1.2f);
        }
    }
#endif
}
