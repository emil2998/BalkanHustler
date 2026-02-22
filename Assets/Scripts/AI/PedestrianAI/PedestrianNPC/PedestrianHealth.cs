using System;
using UnityEngine;
using UnityEngine.UI;

public class PedestrianHealth : MonoBehaviour, IHealth
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Image healthImage;
    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }
    public string ID { get; private set; }
    public Action OnHealthChanged;
    public Action OnDeath;
    private PedestrianAI pedestrianAI;

    [SerializeField] private CanvasGroup healthCanvasGroup;
    [SerializeField] private Animator animator;

    [Header("Death Settings")]
    public float despawnDelay = 5f;

    private bool isDead = false;

    private LootDropper lootDropper;

    private void Awake()
    {
        pedestrianAI = GetComponent<PedestrianAI>();
        lootDropper = GetComponent<LootDropper>();

    }

    private void OnEnable()
    {
        ID = "PedestrianHealth";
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
        if (isDead) return;

        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0, MaxHealth);
        OnHealthChanged?.Invoke();
        pedestrianAI.OnAttacked();
        AudioManager.Instance.PlaySound("HitImpact", transform.position);
        RefreshHealthUI();
        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float healAmount)
    {
        if (isDead) return;

        CurrentHealth = Mathf.Clamp(CurrentHealth + healAmount, 0, MaxHealth);
        OnHealthChanged?.Invoke();
        RefreshHealthUI();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        lootDropper.DropLoot();


        OnDeath?.Invoke();
        HideHealthUI();

        // Stop AI
        if (pedestrianAI != null)
        {
            pedestrianAI.enabled = false;
            // optionally disable NavMeshAgent
            if (pedestrianAI.agent != null)
                pedestrianAI.agent.isStopped = true;
        }
            
        // Disable colliders so player can walk through
        foreach (var col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        // Play death animation
        if (animator != null)
        {
            animator.SetFloat("Speed_f", 0f);
            animator.SetInteger("DeathType_int", UnityEngine.Random.Range(1, 3));
            animator.SetBool("Death_b", true);
        }
        // Schedule full destruction after delay
        Destroy(gameObject, despawnDelay);
    }

    private void RefreshHealthUI()
    {
        healthImage.fillAmount = CurrentHealth / maxHealth;
    }

 

}
