using System;
using UnityEngine;

public class WantedManager : MonoBehaviour
{
    public static WantedManager Instance { get; private set; }

    public event Action<Vector3> OnCrimeReported;
    public event Action OnWantedCleared;

    [Header("Wanted settings")]
    public float wantedDuration = 30f;

    [Header("Reinforcements")]
    public int killsUntilReinforce = 3;
    public int policeKilledCount = 0;

    float lastCrimeTime = -999f;
    Vector3 lastCrimePosition;
    bool wantedActive = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (wantedActive && Time.time - lastCrimeTime > wantedDuration)
        {
            ClearWanted();
        }
    }

    public void ReportCrime(Vector3 worldPosition)
    {
        Debug.Log("ReportCrime called at time: " + Time.time);
        lastCrimeTime = Time.time;
        lastCrimePosition = worldPosition;
        wantedActive = true;
        
        AudioManager.Instance.PlaySound("PoliceSiren", transform.position);
        OnCrimeReported?.Invoke(worldPosition);
    }

    public void ExtendWanted()
    {
        if (!wantedActive) return;
        lastCrimeTime = Time.time;
    }

    public void ClearWanted()
    {
        wantedActive = false;
        lastCrimeTime = -999f;
        lastCrimePosition = Vector3.zero;
        policeKilledCount = 0;

        OnWantedCleared?.Invoke();
    }

    public bool IsWanted()
    {
        return wantedActive;
    }

    public Vector3 GetLastCrimePosition()
    {
        return lastCrimePosition;
    }

    public void ReportPoliceKilled()
    {
        policeKilledCount++;

        if (policeKilledCount < killsUntilReinforce)
            return;

        policeKilledCount = 0;

        if (UnityEngine.Random.value <= 0.5f && lastCrimePosition != Vector3.zero)
        {
            int count = UnityEngine.Random.Range(1, 4);
            PoliceSpawnManager.Instance.SpawnReinforcementsNearCrime(count);
        }
    }
}
