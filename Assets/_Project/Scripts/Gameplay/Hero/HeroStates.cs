// Contract: Chứa 2 trạng thái hoạt động gọn nhẹ cho HeroController (kế thừa IState): HeroRunState (chạy tại chỗ quét quái) và HeroAttackState (đứng chém theo GetAttackInterval()).
// Flow: Run -> thấy HasValidTarget -> Attack; Attack -> mất HasValidTarget -> quay lại Run.
public class HeroMoveState : IState
{
    private readonly HeroController currentHero;
    public HeroMoveState(HeroController Hero)
    {
        currentHero = Hero;
    }
    public void Enter()
    {

    }

    public void Exit()
    {

    }

    public void Tick(float deltaTime)
    {
        currentHero.DetectTarget();

        if (currentHero.HasValidTarget)
        {
            currentHero.ChangeToAttackState();
        }
    }
}

public class HeroAttackState : IState
{
    private float attackTimer;
    private readonly HeroController currentHero;
    public HeroAttackState(HeroController Hero)
    {
        currentHero = Hero;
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
        currentHero.DetectTarget();
        if (!currentHero.HasValidTarget)
            currentHero.ChangeToMoveState();
        else
        {
            attackTimer += deltaTime;
            if (attackTimer >= currentHero.GetAttackInterval())
            {
                currentHero.AttackTarget();
                attackTimer = 0;
            }
        }
    }
}