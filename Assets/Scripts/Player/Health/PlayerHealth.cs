using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour, IHealth
{

    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private GameObject deathPanel;
    public string ID {  get; private set; }
    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }

    public Action OnHealthChanged;
    public Action OnDeath;

    [Header("Critical Settings")]
    public float criticalThreshold = 25f; // below this health will flash
    [SerializeField] private float flashSpeed = 4f;

    [Header("UI Elements")]
    public Slider healthSlider;
    public Image fillImage;   // Slider fill image

    [Header("Colors")]
    public Color fullHealthColor = Color.green;
    public Color midHealthColor = Color.yellow;
    public Color lowHealthColor = Color.red;
    private Coroutine flashCoroutine;

    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private string dialogueInteractActionName = "Interact";
    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        EnableInput();
    }
    void Start()
    {
        ID = "PlayerHealth";
        InitializeValues();
    }
    public void DisableInput()
    {
        // Disable all action maps except Interact
        foreach (var map in playerInput.actions.actionMaps)
        {
            map.Disable();
        }

        // Enable only the interact action
        playerInput.actions[dialogueInteractActionName].Enable();
    }

    public void EnableInput()
    {
        // Re-enable all player action maps
        foreach (var map in playerInput.actions.actionMaps)
        {
            map.Enable();
        }
    }
    private void InitializeValues()
    {
        MaxHealth = maxHealth;
        CurrentHealth = MaxHealth;
        OnHealthChanged?.Invoke();
        UpdateUI();
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0, MaxHealth);
        OnHealthChanged?.Invoke();
        UpdateUI();
        AudioManager.Instance.PlaySound("HitImpact", transform.position);
        if (CurrentHealth <= 0)
        {
            Die();
        }
        
    }

    public void Heal(float healAmount)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth + healAmount, 0, MaxHealth);
        OnHealthChanged?.Invoke();
        UpdateUI();
    }

    public void Die()
    {
        PlayerMoney money = GetComponent<PlayerMoney>();
        if (money != null)
            money.OnPlayerDeath();

        DisableInput();
        WantedManager.Instance.ClearWanted();
        deathPanel.SetActive(true);
        OnDeath?.Invoke();
    }

    public float GetHealthPercentage()
    {
        return CurrentHealth / MaxHealth;
    }

    private void UpdateUI()
    {
        // Update slider
        if (healthSlider != null)
            healthSlider.value = CurrentHealth / MaxHealth;

        // Determine gradient color
        if (fillImage != null)
        {
            if (CurrentHealth > criticalThreshold)
            {
                // Stop flashing if it was running
                if (flashCoroutine != null)
                {
                    StopCoroutine(flashCoroutine);
                    flashCoroutine = null;
                }

                // Gradient: full  mid  low
                float t = Mathf.InverseLerp(criticalThreshold, MaxHealth, CurrentHealth);
                fillImage.color = Color.Lerp(midHealthColor, fullHealthColor, t);
            }
            else
            {
                // Start flashing if not already
                if (flashCoroutine == null)
                    flashCoroutine = StartCoroutine(FlashLowHealth());
            }
        }
    }

    private IEnumerator FlashLowHealth()
    {
        while (CurrentHealth <= criticalThreshold)
        {
            if (fillImage != null)
            {
                // Ping-pong between low color and white
                fillImage.color = Color.Lerp(lowHealthColor, Color.white, Mathf.PingPong(Time.time * flashSpeed, 1f));
            }
            yield return null;
        }

        // Reset after flashing
        if (fillImage != null)
            fillImage.color = lowHealthColor;

        flashCoroutine = null;
    }
}
