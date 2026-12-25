// Contract: Chứa 2 trạng thái hoạt động gọn nhẹ cho HeroController (kế thừa IState): HeroRunState (chạy tại chỗ quét quái) và HeroAttackState (đứng chém theo GetAttackInterval()).
// Flow: Run -> thấy HasValidTarget -> Attack; Attack -> mất HasValidTarget -> quay lại Run.
using UnityEngine;

public class HeroMoveState : IState
{
    private readonly HeroController currentHero;
    private readonly int animBoolHash;
    public HeroMoveState(HeroController Hero, string animBoolName)
    {
        currentHero = Hero;
        animBoolHash = Animator.StringToHash(animBoolName);
    }
    public void Enter()
    {
        currentHero.anim?.SetBool(animBoolHash, true);
        currentHero.SetRunning(true);
    }

    public void Exit()
    {
        currentHero.anim?.SetBool(animBoolHash, false);
        currentHero.SetRunning(false);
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
    private readonly int animBoolHash;
    public HeroAttackState(HeroController Hero, string animBoolName)
    {
        currentHero = Hero;
        animBoolHash = Animator.StringToHash(animBoolName);
    }
    public void Enter()
    {
        attackTimer = 0f;
        currentHero.anim?.SetBool(animBoolHash, true);
        currentHero.SyncAttackSpeed();
    }

    public void Exit()
    {
        currentHero.anim?.SetBool(animBoolHash, false);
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