using UnityEngine;

public class LootDropper : MonoBehaviour
{
    [Header("Guaranteed Drop")]
    [SerializeField] private GameObject moneyPickupPrefab;

    [Header("Optional Drops (15% total chance)")]
    [Range(0f, 1f)]
    [SerializeField] private float bonusDropChance = 0.15f;

    [SerializeField] private GameObject healthPickupPrefab;
    [SerializeField] private GameObject foodPickupPrefab;
    [SerializeField] private GameObject waterPickupPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0.3f, 0f);
    [SerializeField] private float randomScatterRadius = 0.5f;

    public void DropLoot()
    {
        // Always drop money
        SpawnPickup(moneyPickupPrefab);

        // Roll bonus drop
        if (Random.value <= bonusDropChance)
        {
            SpawnRandomBonusPickup();
        }
    }

    private void SpawnRandomBonusPickup()
    {
        GameObject chosenPrefab = null;

        int roll = Random.Range(0, 3);
        switch (roll)
        {
            case 0: chosenPrefab = healthPickupPrefab; break;
            case 1: chosenPrefab = foodPickupPrefab; break;
            case 2: chosenPrefab = waterPickupPrefab; break;
        }

        SpawnPickup(chosenPrefab);
    }

    private void SpawnPickup(GameObject prefab)
    {
        if (prefab == null) return;

        Vector3 randomOffset = new Vector3(
            Random.Range(-randomScatterRadius, randomScatterRadius),
            0f,
            Random.Range(-randomScatterRadius, randomScatterRadius)
        );

        Instantiate(
            prefab,
            transform.position + spawnOffset + randomOffset,
            Quaternion.identity
        );
    }
}
