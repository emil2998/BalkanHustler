using System.Collections.Generic;
using UnityEngine;

public class MissionPoliceSpawner : MonoBehaviour
{
    [Header("Police Prefabs")]
    [SerializeField] private GameObject[] policePrefabs;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Parent")]
    [SerializeField] private Transform policeParent;

    [Header("Player")]
    [SerializeField] private Transform player;

    private readonly List<GameObject> spawnedPolice = new();
    [SerializeField] private DialogueSystem questNemanja;
    [SerializeField] private int targetQuestID = 3;
    private void OnEnable()
    {
        if (questNemanja != null)
            questNemanja.OnQuestCompleted += HandleQuestCompleted;
    }

    private void HandleQuestCompleted(int questID)
    {
        if (questID != targetQuestID) return; // only react to this quest
        SpawnMissionPolice();
    }
    private void OnDisable()
    {
        if (questNemanja != null)
            questNemanja.OnQuestCompleted -= HandleQuestCompleted;
    }
    /// <summary>
    /// Call this method to spawn all police at their predefined points
    /// and report the crime at the player's position.
    /// </summary>
    public void SpawnMissionPolice()
    {
        if (policePrefabs.Length == 0 || spawnPoints.Length == 0 || player == null)
        {
            Debug.LogWarning("MissionPoliceSpawner: Missing prefabs, spawn points, or player!");
            return;
        }

        // Spawn a police at each spawn point
        foreach (var spawn in spawnPoints)
        {
            if (spawn == null) continue;

            GameObject prefab = policePrefabs[Random.Range(0, policePrefabs.Length)];
            GameObject police = Instantiate(prefab, spawn.position, spawn.rotation, policeParent);
            spawnedPolice.Add(police);
        }

        // Report crime at player's position
        WantedManager.Instance?.ReportCrime(player.position);

        Debug.Log($"Spawned {spawnedPolice.Count} mission police and reported crime at player.");
    }

    /// <summary>
    /// Optional: Clear all spawned police (e.g., at mission end)
    /// </summary>
    public void ClearMissionPolice()
    {
        foreach (var p in spawnedPolice)
        {
            if (p != null) Destroy(p);
        }
        spawnedPolice.Clear();
    }
}
