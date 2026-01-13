using UnityEngine;

public class Pickup : MonoBehaviour
{
    public enum PickupType { Health, Food, Water, Money }
    public PickupType type;

    [Header("Common")]
    public float amount = 25f;

    [Header("Money")]
    public int minMoney = 100;
    public int maxMoney = 1000;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        AudioManager.Instance.PlaySound("Pickup", transform.position);
        switch (type)
        {
            case PickupType.Health:
                PlayerHealth ph = other.GetComponent<PlayerHealth>();
                if (ph != null)
                    ph.Heal(amount);
                break;

            case PickupType.Food:
                HungerThirstSystem htFood = other.GetComponent<HungerThirstSystem>();
                if (htFood != null)
                    htFood.RestoreHunger(amount / 100f);
                break;

            case PickupType.Water:
                HungerThirstSystem htWater = other.GetComponent<HungerThirstSystem>();
                if (htWater != null)
                    htWater.RestoreThirst(amount / 100f);
                break;

            case PickupType.Money:
                PlayerMoney money = other.GetComponent<PlayerMoney>();
                if (money != null)
                {
                    int moneyAmount = Random.Range(minMoney, maxMoney + 1);
                    money.AddMoney(moneyAmount);
                }
                break;
        }

        Destroy(gameObject);
    }
}
