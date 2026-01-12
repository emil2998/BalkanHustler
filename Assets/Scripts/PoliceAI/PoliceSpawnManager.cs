using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PoliceSpawnManager : MonoBehaviour
{
    public static PoliceSpawnManager Instance { get; private set; }

    [SerializeField] GameObject policePrefab;
    [SerializeField] Transform spawnsParent;
    [SerializeField] Transform policeParent;
    private PedestriansNode[] allNodes;

    private List<Transform> spawnPoints = new();

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    void Start()
    {
        if (spawnsParent)
        {
            foreach (Transform t in spawnsParent) spawnPoints.Add(t);
        }

        if (allNodes == null || allNodes.Length == 0)
            allNodes = FindObjectsByType<PedestriansNode>(FindObjectsSortMode.None);

     
            SpawnReinforcements(150);
        
    }

    public void SpawnPoliceAtRandom(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Transform spawn = spawnPoints.Count > 0 ? spawnPoints[Random.Range(0, spawnPoints.Count)] : null;
            Vector3 pos = spawn ? spawn.position : Vector3.zero;
            var go = Instantiate(policePrefab, pos, Quaternion.identity, policeParent);
            InitPolice(go);
        }
    }

    public void SpawnReinforcements(int count)
    {
        SpawnPoliceAtRandom(count);
    }

    void InitPolice(GameObject go)
    {
        var p = go.GetComponent<PoliceAI>();
        if (p == null) return;

        p.SetAllNodes(allNodes);

        PedestriansNode closest = FindClosestNode(go.transform.position);
        p.SetCurrentNode(closest);

        if (closest != null)
            p.GetComponent<NavMeshAgent>()
             .SetDestination(closest.transform.position);

        if (p.player == null && GameObject.FindWithTag("Player"))
            p.player = GameObject.FindWithTag("Player").transform;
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
