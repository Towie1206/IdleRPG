// Contract: MonoBehaviour điều khiển Hero đứng bên trái màn hình (kế thừa IDamageable), lấy chỉ số từ Bootstrapper.Services.Get<HeroStatSystem>().
// Combat: Bắn Physics2D.Raycast sang PHẢI tìm Enemy theo LayerMask; chém theo 1/ASPD có Crit x2; nhận sát thương đi qua HeroStatSystem.CalculateDamageTaken(dmg, K).
using UnityEngine;

public class HeroController : MonoBehaviour, IDamageable
{
    [SerializeField] private float atkRange = 1.6f;
    [SerializeField] private double stageArmorK = 100;
    [SerializeField] private LayerMask targetLayer;


    private double currentHp;

    public bool IsAlive => currentHp > 0;
    public bool HasValidTarget => currentTarget != null && currentTarget.IsAlive;
    public Animator anim { get; private set; }
    private static readonly int AttackSpeedHash = Animator.StringToHash("attackSpeedMultiplier");

    private IDamageable currentTarget;
    private StateMachine stateMachine;
    private HeroStatSystem statSystem;

    private HeroAttackState attackState;
    private HeroMoveState moveState;



    private void Awake()
    {
        anim = GetComponent<Animator>();
        stateMachine = new StateMachine();
        moveState = new HeroMoveState(this, "move");
        attackState = new HeroAttackState(this, "attack");
    }

    private void Start()
    {
        statSystem = Bootstrapper.Services?.Get<HeroStatSystem>();
        currentHp = statSystem.GetRawStat(StatType.HP);
        stateMachine.Initialize(moveState);
    }

    public void DetectTarget()
    {
        Vector2 orgin = (Vector2)transform.position;

        RaycastHit2D hit = Physics2D.Raycast(orgin, Vector2.right, atkRange, targetLayer);

        if (hit.collider != null && hit.collider.TryGetComponent(out IDamageable target) && target.IsAlive)
            currentTarget = target;
        else
            currentTarget = null;

    }

    public float GetAttackInterval()
    {
        double aspd = statSystem.GetEffectiveAttackSpeed();
        if (aspd <= 0) return 1f;
        else return (float)(1f / aspd); //(ví dụ tốc đánh 2.0/s → mỗi 0.5s chém 1 nhát).
    }


    public virtual void AttackTarget()
    {
        double dmg = statSystem.GetEffectiveAttack();
        double crit = statSystem.GetEffectiveCritChance();
        if (HasValidTarget)
        {
            if (Random.value < crit)
            {
                currentTarget.TakeDamage(dmg * 2);
                Debug.Log("Crit");
            }
            else
                currentTarget.TakeDamage(dmg);
        }
    }

    public void TakeDamage(double damage)
    {
        if (!IsAlive || damage <= 0) return;

        double damageaTaken = statSystem.CalculateDamageTaken(damage, stageArmorK);

        currentHp -= damageaTaken;

        if (currentHp <= 0)
        {
            currentHp = 0;
            Die();
        }
    }

    private void Die()
    {
        stateMachine.SwitchOffStateMachine();

        gameObject.SetActive(false);

        SetRunning(false);
    }

    private void Update()
    {
        stateMachine.UpdateActiveState(Time.deltaTime);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * atkRange);
    }


    public void SyncAttackSpeed()
    {
        anim?.SetFloat(AttackSpeedHash, (float)statSystem.GetEffectiveAttackSpeed());
    }
    public void ChangeToMoveState()
    {
        stateMachine.ChangeState(moveState);
    }

    public void ChangeToAttackState()
    {
        stateMachine.ChangeState(attackState);
    }

    public void SetRunning(bool isRunning)
    {
        Bootstrapper.Services?.Get<GameEventBus>()?.HeroRunningChanged(isRunning);
    }    
}
