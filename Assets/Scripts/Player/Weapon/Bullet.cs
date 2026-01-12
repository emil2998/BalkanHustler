using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float bulletSpeed = 80f;
    public string shooterType;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        rb.linearVelocity = transform.forward * bulletSpeed;
        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (shooterType == "Player")
        {
            if (collision.gameObject.TryGetComponent(out IHealth damageableHealth))
            {
                if (damageableHealth.ID == "PoliceHealth" || damageableHealth.ID == "PedestrianHealth")
                {
                    damageableHealth.TakeDamage(damage);
                }
            }
        }
        else if (shooterType == "Police")
        {
            if (collision.gameObject.TryGetComponent(out IHealth damageableHealth))
            {
                if (damageableHealth.ID == "PlayerHealth")
                {
                    damageableHealth.TakeDamage(damage);
                }
            }
        }
        Destroy(gameObject);
  
    }

    public void SetDamage(float dmg)
    {
        damage = dmg;
    }

}
