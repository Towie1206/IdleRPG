// Contract: Chứa 2 trạng thái hoạt động gọn nhẹ cho EnemyController (kế thừa IState): EnemyMoveState (đi sang trái tìm mục tiêu) và EnemyAttackState (đứng đánh theo nhịp AttackInterval).
// Flow: Move -> thấy HasValidTarget -> Attack; Attack -> mất HasValidTarget -> quay lại Move.
using UnityEngine;

public class EnemyMoveState : IState
{
    private readonly EnemyController currentEnemy;
    private readonly int animBoolHash;
    public EnemyMoveState(EnemyController enemy, string animBoolName)
    {
        currentEnemy = enemy;
        animBoolHash = Animator.StringToHash(animBoolName);
    }
    public void Enter()
    {
        currentEnemy.anim?.SetBool(animBoolHash, true);
    }

    public void Exit()
    {
        currentEnemy.anim?.SetBool(animBoolHash, false);
    }

    public void Tick(float deltaTime)
    {
        currentEnemy.DetectTarget();

        if (currentEnemy.HasValidTarget)
        {
            currentEnemy.ChangeToAttackState();
        }
        else
            currentEnemy.MoveLeft(deltaTime);
    }
}

public class EnemyAttackState : IState
{
    private float attackTimer;
    private readonly int animBoolHash;
    private readonly EnemyController currentEnemy;
    public EnemyAttackState(EnemyController enemy, string animBoolName)
    {
        currentEnemy = enemy;
        animBoolHash = Animator.StringToHash(animBoolName);
    }
    public void Enter()
    {
        attackTimer = 0f;
        currentEnemy.anim?.SetBool(animBoolHash, true);
    }

    public void Exit()
    {
        currentEnemy.anim?.SetBool(animBoolHash, false);
    }

    public void Tick(float deltaTime)
    {
        currentEnemy.DetectTarget();
        if (!currentEnemy.HasValidTarget)
            currentEnemy.ChangeToMoveState();
        else
        {
            attackTimer += deltaTime;
            if (attackTimer >= currentEnemy.AttackInterval)
            {
                currentEnemy.AttackTarget();
                attackTimer = 0;
            }
        }
    }
}