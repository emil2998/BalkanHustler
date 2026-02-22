using System.Collections.Generic;
using UnityEngine;

public class PedestrianSpawnManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject[] pedestrianPrefabs; // multiple looks

    [Header("Spawning")]
    [SerializeField] private GameObject spawnsParent;
    [SerializeField] private Transform player;

    [Header("Population Control")]
    [SerializeField] private int minPedestrians = 50;
    [SerializeField] private int maxPedestrians = 75;
    [SerializeField] private float spawnCheckInterval = 2f;

    private readonly List<PedestrianSpawn> pedestrianSpawns = new();
    private readonly List<GameObject> alivePedestrians = new();

    private PedestriansNode[] allNodes;
    private PedestrianSpawn lastUsedSpawn;

    void Start()
    {
        InitializeSpawns();
        InitializeNodes();

        InvokeRepeating(nameof(SpawnCheck), 1f, spawnCheckInterval);
    }
    void SpawnCheck()
    {
        CleanupDead();

        if (alivePedestrians.Count >= minPedestrians)
            return;

        int toSpawn = Random.Range(
            minPedestrians - alivePedestrians.Count,
            (maxPedestrians - alivePedestrians.Count) + 1
        );

        for (int i = 0; i < toSpawn; i++)
        {
            if (alivePedestrians.Count >= maxPedestrians)
                break;

            SpawnPedestrian();
        }
    }

    void CleanupDead()
    {
        alivePedestrians.RemoveAll(p => p == null);
    }

    void InitializeSpawns()
    {
        pedestrianSpawns.Clear();

        if (spawnsParent == null)
        {
            Debug.LogWarning("Spawns Parent not assigned!");
            return;
        }

        pedestrianSpawns.AddRange(spawnsParent.GetComponentsInChildren<PedestrianSpawn>());
    }

    void InitializeNodes()
    {
        allNodes = FindObjectsByType<PedestriansNode>(FindObjectsSortMode.None);
    }

    PedestriansNode GetClosestNode(Vector3 position)
    {
        PedestriansNode closest = null;
        float minDist = float.MaxValue;

        foreach (var node in allNodes)
        {
            float d = (node.transform.position - position).sqrMagnitude;
            if (d < minDist)
            {
                minDist = d;
                closest = node;
            }
        }
        return closest;
    }

    void SpawnPedestrian()
    {
        if (pedestrianSpawns.Count == 0 || pedestrianPrefabs.Length == 0)
            return;

        PedestrianSpawn spawn = GetRandomSpawn();
        GameObject prefab = pedestrianPrefabs[Random.Range(0, pedestrianPrefabs.Length)];

        Transform parent = GameObject.Find("PedestrianAI_Parent")?.transform;

        GameObject ped = Instantiate(
            prefab,
            spawn.transform.position,
            spawn.transform.rotation,
            parent
        );

        if (!ped.TryGetComponent(out PedestrianAI ai))
        {
            Destroy(ped);
            return;
        }

        PedestriansNode node = GetClosestNode(ped.transform.position);
        ai.SetCurrentNode(node);
        ai.SetAllNodes(allNodes);
        ai.SetPlayer(player);

        alivePedestrians.Add(ped);
        lastUsedSpawn = spawn;
    }

    PedestrianSpawn GetRandomSpawn()
    {
        if (pedestrianSpawns.Count == 1)
            return pedestrianSpawns[0];

        PedestrianSpawn spawn;
        do
        {
            spawn = pedestrianSpawns[Random.Range(0, pedestrianSpawns.Count)];
        }
        while (spawn == lastUsedSpawn);

        return spawn;
    }
}
