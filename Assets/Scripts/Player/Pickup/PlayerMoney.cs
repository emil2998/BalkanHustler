using System;
using UnityEngine;

public class PlayerMoney : MonoBehaviour
{
    [SerializeField] private int startMoney = 0;

    [Header("Loss Settings")]
    [Range(0f, 1f)] public float deathLossPercent = 0.3f;
    [Range(0f, 1f)] public float arrestLossPercent = 0.5f;

    public int CurrentMoney { get; private set; }

    public event Action<int> OnMoneyChanged;

    private void Awake()
    {
        CurrentMoney = Mathf.Max(0, startMoney);
        OnMoneyChanged?.Invoke(CurrentMoney);
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        CurrentMoney += amount;
        OnMoneyChanged?.Invoke(CurrentMoney);
    }

    public bool SpendMoney(int amount)
    {
        if (amount <= 0 || CurrentMoney < amount) return false;
        CurrentMoney -= amount;
        OnMoneyChanged?.Invoke(CurrentMoney);
        return true;
    }

    public void LoseMoneyByPercent(float percent)
    {
        if (percent <= 0f) return;

        int loss = Mathf.RoundToInt(CurrentMoney * percent);
        CurrentMoney = Mathf.Max(0, CurrentMoney - loss);
        OnMoneyChanged?.Invoke(CurrentMoney);
    }

    public void OnPlayerDeath() => LoseMoneyByPercent(deathLossPercent);
    public void OnPlayerArrested() => LoseMoneyByPercent(arrestLossPercent);
}
