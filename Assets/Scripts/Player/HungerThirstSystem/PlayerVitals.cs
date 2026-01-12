using UnityEngine;

public class PlayerVitalsManager : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private HungerThirstSystem hungerThirst;

    [Header("Damage Over Time")]
    public float damageInterval = 1f; // seconds
    public float hungerDamage = 2f;
    public float thirstDamage = 3f;

    private float lastDamageTime;


    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        hungerThirst = GetComponent<HungerThirstSystem>();
    }
    void Update()
    {
        if (Time.time - lastDamageTime >= damageInterval)
        {
            ApplyVitalsDamage();
            lastDamageTime = Time.time;
        }
    }

    void ApplyVitalsDamage()
    {
        if (playerHealth == null || hungerThirst == null) return;

        if (hungerThirst.GetHungerPercentage() <= 0f)
        {
            playerHealth.TakeDamage(hungerDamage);
        }

        if (hungerThirst.GetThirstPercentage() <= 0f)
        {
            playerHealth.TakeDamage(thirstDamage);
        }
    }
}
