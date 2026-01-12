using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IHealth
{

    [SerializeField] private float maxHealth = 100f;

    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }

    public Action OnHealthChanged;
    public Action OnDeath;

    void Start()
    {
        InitializeValues();
    }

    private void InitializeValues()
    {
        MaxHealth = maxHealth;
        CurrentHealth = MaxHealth;
        OnHealthChanged?.Invoke();
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0, MaxHealth);
        OnHealthChanged?.Invoke();
        Debug.Log(CurrentHealth);
        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float healAmount)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth + healAmount, 0, MaxHealth);
        OnHealthChanged?.Invoke();
    }

    public void Die()
    {
        OnDeath?.Invoke();
    }
}
