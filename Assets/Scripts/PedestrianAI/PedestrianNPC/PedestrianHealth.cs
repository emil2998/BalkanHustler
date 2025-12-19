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

    [SerializeField] private CanvasGroup healthCanvasGroup;


    private void Awake()
    {
        pedestrianAI = GetComponent<PedestrianAI>();
    }

    private void OnEnable()
    {    
        pedestrianAI.OnStateChanged += HandleAIStateChanged;
        HideHealthUI();
    }

    private void OnDestroy()
    {
        if (pedestrianAI != null)
        {
            pedestrianAI.OnStateChanged -= HandleAIStateChanged;
        }
    }

    void Start()
    {
        InitializeValues();
    }


    private void HandleAIStateChanged(PedestrianAI.PedestrianState state)
    {
        if (state == PedestrianAI.PedestrianState.Panicking)
        {
            ShowHealthUI();
        }
        else
        {
            HideHealthUI();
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
