using System;
using UnityEngine;
using UnityEngine.UI;

public class PedestrianHealth : MonoBehaviour, IHealth
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Image healthImage;
    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }

    public Action OnHealthChanged;
    public Action OnDeath;
    private PedestrianAI pedestrianAI;

    private void Awake()
    {
        pedestrianAI = GetComponent<PedestrianAI>();
    }
    void Start()
    {
        InitializeValues();
    }

    private void InitializeValues()
    {
        MaxHealth = maxHealth;
        CurrentHealth = MaxHealth;
        OnHealthChanged?.Invoke();
        RefreshHealthUI();
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0, MaxHealth);
        OnHealthChanged?.Invoke();
        pedestrianAI.OnAttacked();
        RefreshHealthUI();
        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float healAmount)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth + healAmount, 0, MaxHealth);
        OnHealthChanged?.Invoke();
        RefreshHealthUI();
    }

    public void Die()
    {
        OnDeath?.Invoke();
        //TO DO WHEN DEAD
        //temp destroy
        Destroy(gameObject);
    }

    private void RefreshHealthUI()
    {
        healthImage.fillAmount = CurrentHealth / maxHealth;
    }
}
