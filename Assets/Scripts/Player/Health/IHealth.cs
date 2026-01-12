public interface IHealth
{
    float MaxHealth { get; }

    string ID {  get; }
    float CurrentHealth { get; }
    void TakeDamage(float amount);
    void Heal(float amount);
    void Die();
}
