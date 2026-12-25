// Contract: MonoBehaviour điều khiển 1 con Quái/Boss (kế thừa IDamageable). KHÔNG giữ reference Transform của Player.
// Design: Tự di chuyển sang trái; phát hiện Hero qua OnTriggerEnter2D (Tag "Player" + TryGetComponent<IDamageable>); điều phối StateMachine; reset HP trong OnEnable và cho phép Setup(hp, atk, boss) ghi đè theo Stage.
using UnityEngine;

public class EnemyController : MonoBehaviour, IDamageable
{
    [SerializeField] private double maxHp = 20;
    [SerializeField] private double attackDamage = 2;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float attackInterval = 1.5f;
    [SerializeField] private bool isBoss = false;
    [SerializeField] private float atkRange = 1.5f;
    [SerializeField] private LayerMask targetLayer;


    private double currentHp;

    public bool IsAlive => currentHp > 0;
    public float AttackInterval => attackInterval;
    public bool HasValidTarget => currentTarget != null && currentTarget.IsAlive;
    private IDamageable currentTarget;
    private StateMachine stateMachine;

    private EnemyMoveState moveState;
    private EnemyAttackState attackState;

    public Animator anim { get; private set; }


    private void Awake()
    {
        anim = GetComponent<Animator>();
        stateMachine = new StateMachine();
        moveState = new EnemyMoveState(this, "move");
        attackState = new EnemyAttackState(this, "attack");
    }

    private void OnEnable()
    {
        currentHp = maxHp;
        currentTarget = null;
        stateMachine.Initialize(moveState);
    }

    public void SetUp(double hp, double atk, bool boss)
    {
        maxHp = hp;
        currentHp = maxHp;
        attackDamage = atk;
        isBoss = boss;
    }

    public void MoveLeft(float deltaTime)
    {
        transform.position += Vector3.left * moveSpeed * deltaTime;
    }

    public void DetectTarget()
    {
        Vector2 orgin = (Vector2)transform.position;

        RaycastHit2D hit = Physics2D.Raycast(orgin, Vector2.left, atkRange, targetLayer);

        if (hit.collider != null && hit.collider.TryGetComponent(out IDamageable target) && target.IsAlive)
            currentTarget = target;
        else
            currentTarget = null;

    }

    public virtual void AttackTarget()
    {
        if (HasValidTarget) currentTarget.TakeDamage(attackDamage);
    }

    public void TakeDamage(double damage)
    {
        if (!IsAlive || damage <= 0) return;

        currentHp -= damage;

        if (currentHp <= 0)
        {
            currentHp = 0;
            Die();
        }
    }

    private void Die()
    {
        stateMachine.SwitchOffStateMachine();

        Bootstrapper.Services?.Get<GameEventBus>()?.MonsterDied(isBoss);

        gameObject.SetActive(false);
    }

    private void Update()
    {
        stateMachine.UpdateActiveState(Time.deltaTime);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.left * atkRange);
    }

    public void ChangeToMoveState()
    {
        stateMachine.ChangeState(moveState);
    }    
    public void ChangeToAttackState()
    {
        stateMachine.ChangeState(attackState);
    }    
}
