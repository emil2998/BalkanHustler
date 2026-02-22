using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PoliceSpawnManager : MonoBehaviour
{
    public static PoliceSpawnManager Instance { get; private set; }

    [Header("Prefabs")]
    [SerializeField] private GameObject[] policePrefabs;

    [Header("Spawning")]
    [SerializeField] private Transform spawnsParent;
    [SerializeField] private Transform policeParent;

    [Header("Population Control")]
    [SerializeField] private int minPolice = 10;
    [SerializeField] private int maxPolice = 25;
    [SerializeField] private float spawnCheckInterval = 2f;

    private readonly List<Transform> spawnPoints = new();
    private readonly List<GameObject> alivePolice = new();

    private PedestriansNode[] allNodes;
    private Transform player;
    private Transform lastUsedSpawn;

    [Header("Reinforcement Spawning")]
    [SerializeField] private float crimeSpawnRadius = 20f;
    [SerializeField] private int crimeSpawnAttempts = 6;




    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        CacheSpawnPoints();
        CacheNodes();
        player = GameObject.FindWithTag("Player")?.transform;

        InvokeRepeating(nameof(PopulationSpawnCheck), 10f, spawnCheckInterval);
    }

    /* =========================
       POPULATION CONTROL
       ========================= */

    void PopulationSpawnCheck()
    {
        CleanupDeadPolice();

        if (alivePolice.Count >= minPolice)
            return;

        int needed = minPolice - alivePolice.Count;
        SpawnReinforcements(needed);
    }
    public void SpawnReinforcements(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (alivePolice.Count >= maxPolice) break;
            SpawnSinglePolice();
        }
    }

    void CleanupDeadPolice()
    {
        alivePolice.RemoveAll(p => p == null);
    }

    /* =========================
       REINFORCEMENTS (PUBLIC API)
       ========================= */


    public void SpawnReinforcementsNearCrime(int count)
    {
        CleanupDeadPolice();

        if (alivePolice.Count >= maxPolice) return;

        if (WantedManager.Instance == null || !WantedManager.Instance.IsWanted()) return;

        Vector3 crimePos = WantedManager.Instance.GetLastCrimePosition();

        for (int i = 0; i < count; i++)
        {
            if (alivePolice.Count >= maxPolice)
                break;

            SpawnOnCrimeEdge(crimePos);
        }
    }

    private void SpawnOnCrimeEdge(Vector3 crimePosition)
    {
        for (int i = 0; i < crimeSpawnAttempts; i++)
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector3 candidate = crimePosition + new Vector3(
                Mathf.Cos(angle) * crimeSpawnRadius,
                0f,
                Mathf.Sin(angle) * crimeSpawnRadius
            );

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                GameObject prefab = policePrefabs[Random.Range(0, policePrefabs.Length)];
                GameObject go = Instantiate(prefab, hit.position, Quaternion.identity, policeParent);
                InitPolice(go);
                alivePolice.Add(go);
                return;
            }
        }

        // fallback if no valid spot
        SpawnSinglePolice();
    }




    /* =========================
       SPAWNING CORE
       ========================= */

    void SpawnSinglePolice()
    {
        if (spawnPoints.Count == 0 || policePrefabs.Length == 0)
            return;

        Transform spawn = GetRandomSpawn();
        GameObject prefab = policePrefabs[Random.Range(0, policePrefabs.Length)];

        GameObject go = Instantiate(
            prefab,
            spawn.position,
            spawn.rotation,
            policeParent
        );

        InitPolice(go);
        alivePolice.Add(go);
        lastUsedSpawn = spawn;
    }

    Transform GetRandomSpawn()
    {
        if (spawnPoints.Count == 1)
            return spawnPoints[0];

        Transform spawn;
        do
        {
            spawn = spawnPoints[Random.Range(0, spawnPoints.Count)];
        }
        while (spawn == lastUsedSpawn);

        return spawn;
    }

    void CacheSpawnPoints()
    {
        spawnPoints.Clear();
        if (!spawnsParent) return;

        foreach (Transform t in spawnsParent)
            spawnPoints.Add(t);
    }

    void CacheNodes()
    {
        allNodes = FindObjectsByType<PedestriansNode>(FindObjectsSortMode.None);
    }

    void InitPolice(GameObject go)
    {
        if (!go.TryGetComponent(out PoliceAI police))
            return;

        police.SetAllNodes(allNodes);
        police.player = player;

        PedestriansNode closest = FindClosestNode(go.transform.position);
        police.SetCurrentNode(closest);

        if (closest != null && go.TryGetComponent(out NavMeshAgent agent))
            agent.SetDestination(closest.transform.position);
    }

    PedestriansNode FindClosestNode(Vector3 pos)
    {
        PedestriansNode closest = null;
        float minDist = float.MaxValue;

        foreach (var node in allNodes)
        {
            float d = (node.transform.position - pos).sqrMagnitude;
            if (d < minDist)
            {
                minDist = d;
                closest = node;
            }
        }
        return closest;
    }
}
