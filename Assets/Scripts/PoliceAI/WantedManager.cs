using System;
using UnityEngine;

public class WantedManager : MonoBehaviour
{
    public static WantedManager Instance { get; private set; }

    public event Action<Vector3> OnCrimeReported; // police listen to this

    [Header("Wanted settings")]
    public float wantedDuration = 30f;     // how long police stay interested after last crime

    [Header("Reinforcements")]
    public int killsUntilReinforce = 3;    // optional: spawn more police when this reached
    public int policeKilledCount = 0;

    float lastCrimeTime = -999f;
    Vector3 lastCrimePosition;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    public void ReportCrime(Vector3 worldPosition)
    {
        lastCrimeTime = Time.time;
        lastCrimePosition = worldPosition;

        // broadcast
        OnCrimeReported?.Invoke(worldPosition);
    }


    public void ExtendWanted()
    {
        // Called to keep player wanted if police are actively chasing/attacking
        lastCrimeTime = Time.time;
    }

    public bool IsWanted()
    {
        return Time.time - lastCrimeTime <= wantedDuration;
    }

    public Vector3 GetLastCrimePosition() => lastCrimePosition;

    public void ReportPoliceKilled()
    {
        policeKilledCount++;
        if (policeKilledCount >= killsUntilReinforce)
        {
            // let the spawn manager decide to spawn reinforcements via event or direct reference
            // simple immediate reset here
            policeKilledCount = 0;

            // 50% chance to spawn 1-3 reinforcements
            if (UnityEngine.Random.value <= 0.5f)
            {
                int reinforceCount = UnityEngine.Random.Range(1, 4); // 1 to 3 cops
                PoliceSpawnManager.Instance.SpawnReinforcementsNearCrime(reinforceCount);
            }
        }
    }

}
