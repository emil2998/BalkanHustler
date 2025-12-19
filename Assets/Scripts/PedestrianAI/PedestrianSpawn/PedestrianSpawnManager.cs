using System.Collections.Generic;
using UnityEngine;

public class PedestrianSpawnManager : MonoBehaviour
{

    [SerializeField] private GameObject pedestrianAI_prefab;
    [SerializeField] private GameObject spawnsParent;
    [SerializeField] private Transform player;

    private List<PedestrianSpawn> pedestrianSpawns = new();
    private PedestriansNode[] allNodes;
    void Start()
    {
        InitializeSpawns();
        InitializeNodes();
        InvokeRepeating(nameof(SpawnPedestrian), 2f, 5f);
    }

    private void InitializeSpawns()
    {
        pedestrianSpawns.Clear();

        if (spawnsParent == null)
        {
            Debug.LogWarning("Spawns Parent is not assigned!");
            return;
        }

        // Get all PedestrianSpawn components in children
        pedestrianSpawns.AddRange(spawnsParent.GetComponentsInChildren<PedestrianSpawn>());

        if (pedestrianSpawns.Count == 0)
        {
            Debug.LogWarning("No PedestrianSpawn points found!");
        }
    }

    private void InitializeNodes()
    {
        // Finds ALL nodes in the scene
        allNodes = FindObjectsByType<PedestriansNode>(FindObjectsSortMode.None);

        if (allNodes.Length == 0)
        {
            Debug.LogWarning("No PedestriansNode found in scene!");
        }
    }

    private PedestriansNode GetClosestNode(Vector3 position)
    {
        PedestriansNode closestNode = null;
        float closestDistance = float.MaxValue;

        foreach (var node in allNodes)
        {
            float dist = Vector3.SqrMagnitude(node.transform.position - position);

            if (dist < closestDistance)
            {
                closestDistance = dist;
                closestNode = node;
            }
        }
        return closestNode;
    }

    private void SpawnPedestrian()
    {
        if (pedestrianSpawns.Count == 0 || allNodes.Length == 0) return;

        // Pick a random spawn point
        PedestrianSpawn spawn = pedestrianSpawns[Random.Range(0, pedestrianSpawns.Count)];

        GameObject parentObject = GameObject.Find("PedestrianAI_Parent"); // replace with your object's name
        if (parentObject == null)
        {
            Debug.LogWarning("Parent object not found, spawning at root.");
        }
        GameObject spawnedPedestrian;
        if (parentObject != null)
        {
            spawnedPedestrian = Instantiate(pedestrianAI_prefab, spawn.transform.position, spawn.transform.rotation, parentObject.transform);

        }
        else
        {
            spawnedPedestrian = Instantiate(pedestrianAI_prefab, spawn.transform.position, spawn.transform.rotation);
        }


        if (!spawnedPedestrian.TryGetComponent(out PedestrianAI spawnedPedestrianAI))
        {
            Debug.LogError("Pedestrian prefab is missing PedestrianAI component!", spawnedPedestrian);
            Destroy(spawnedPedestrian);
            return;
        }
        PedestriansNode closestNode = GetClosestNode(spawnedPedestrian.transform.position);
        spawnedPedestrianAI.SetCurrentNode(closestNode);
        spawnedPedestrianAI.SetAllNodes(allNodes);
        spawnedPedestrianAI.SetPlayer(player);
    }
}