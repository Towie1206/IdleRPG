// Contract: Hợp đồng chung cho mọi đối tượng có thể nhận sát thương (HeroController và EnemyController).
// Capabilities: Kiểm tra còn sống (IsAlive) và nhận sát thương (TakeDamage kiểu double).
public interface IDamageable
{
    bool IsAlive { get; }
    void TakeDamage(double damage);
}
