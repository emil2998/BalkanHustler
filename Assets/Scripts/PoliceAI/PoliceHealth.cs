using System;
using UnityEngine;
using UnityEngine.UI;

public class PoliceHealth : MonoBehaviour, IHealth
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Image healthImage;
    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }

    public Action OnHealthChanged;
    public Action OnDeath;
    private PoliceAI policeAI;

    [SerializeField] private CanvasGroup healthCanvasGroup;


    private void Awake()
    {
        policeAI = GetComponent<PoliceAI>();
    }

    private void OnEnable()
    {    
        policeAI.OnStateChanged += HandleAIStateChanged;
        HideHealthUI();
    }

    private void OnDestroy()
    {
        if (policeAI != null)
        {
            policeAI.OnStateChanged -= HandleAIStateChanged;
        }
    }

    void Start()
    {
        InitializeValues();
    }


    private void HandleAIStateChanged(PoliceAI.PoliceState state)
    {
        if (state == PoliceAI.PoliceState.Patrol)
        {
            HideHealthUI();
            return;
        }
        else
        {
            ShowHealthUI();
        }

    }

    private void ShowHealthUI()
    {
        healthCanvasGroup.alpha = 1f;
        healthCanvasGroup.blocksRaycasts = false;
        healthCanvasGroup.interactable = false;
    }

    private void HideHealthUI()
    {
        healthCanvasGroup.alpha = 0f;
        healthCanvasGroup.blocksRaycasts = false;
        healthCanvasGroup.interactable = false;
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
        policeAI.OnAttacked();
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

        policeAI.NotifyKilled();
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
