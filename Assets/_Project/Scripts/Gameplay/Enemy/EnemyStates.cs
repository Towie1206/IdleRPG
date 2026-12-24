// Contract: Chứa 2 trạng thái hoạt động gọn nhẹ cho EnemyController (kế thừa IState): EnemyMoveState (đi sang trái tìm mục tiêu) và EnemyAttackState (đứng đánh theo nhịp AttackInterval).
// Flow: Move -> thấy HasValidTarget -> Attack; Attack -> mất HasValidTarget -> quay lại Move.
public class EnemyMoveState : IState
{
    private readonly EnemyController currentEnemy;
    public EnemyMoveState(EnemyController enemy )
    {
        currentEnemy = enemy;
    }
    public void Enter()
    {
        
    }

    public void Exit()
    {
        
    }

    public void Tick(float deltaTime)
    {
        currentEnemy.DetectTarget();

        if(currentEnemy.HasValidTarget)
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
    private readonly EnemyController currentEnemy;
    public EnemyAttackState(EnemyController enemy)
    {
        currentEnemy = enemy;
    }
    public void Enter()
    {
        attackTimer = 0f;
    }

    public void Exit()
    {
        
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