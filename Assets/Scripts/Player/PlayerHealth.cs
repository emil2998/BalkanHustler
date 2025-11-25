using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    //[SerializeField] private Image healthFill;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }
    
    private void UpdateUI()
    {
       // healthFill.fillAmount = currentHealth / maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if(currentHealth <= 0)
        {
            currentHealth = 0;
        }
        UpdateUI();
    }

    public void Heal(float healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth >= maxHealth)
        {
            currentHealth = maxHealth;
        }
        UpdateUI();
    }

}
