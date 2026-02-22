using System;
using UnityEngine;
using UnityEngine.UI;

public class PoliceHealth : MonoBehaviour, IHealth
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Image healthImage;
    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }
    public string ID { get; private set; }
    public Action OnHealthChanged;
    public Action OnDeath;
    private PoliceAI policeAI;

    private LootDropper lootDropper;


    [SerializeField] private Animator animator;
    [SerializeField] private CanvasGroup healthCanvasGroup;

    [Header("Death Settings")]
    public float despawnDelay = 5f;

    private bool isDead = false;
    private void Awake()
    {
        policeAI = GetComponent<PoliceAI>();
        lootDropper = GetComponent<LootDropper>();

    }

    private void OnEnable()
    {
        ID = "PoliceHealth";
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
        if (isDead) return;
        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0, MaxHealth);
        OnHealthChanged?.Invoke();
        policeAI.OnAttacked();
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



        // Disable AI and interaction
        if (policeAI != null)
        {
            policeAI.enabled = false;
            // optionally disable NavMeshAgent
            if (policeAI.agent != null)
                policeAI.agent.isStopped = true;
        }

        // Disable colliders so player can walk through or stop shooting
        foreach (var col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        HideHealthUI();


        if (animator != null)
        {
            
            animator.SetFloat("Speed_f", 0f);
            animator.SetInteger("WeaponType_int", 0);
            animator.SetInteger("DeathType_int", UnityEngine.Random.Range(1, 3));
            animator.SetBool("Death_b", true);
        }

        policeAI.NotifyKilled();
        OnDeath?.Invoke();
 
        Destroy(gameObject, despawnDelay);
    }

    private void RefreshHealthUI()
    {
        healthImage.fillAmount = CurrentHealth / maxHealth;
    }



}
