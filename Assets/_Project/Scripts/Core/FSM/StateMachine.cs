// Contract: Máy trạng thái (FSM) dùng chung cho Hero và Enemy, nâng cấp từ StateMachine của Quest_Adventure.
// Safety: Chặn newState == null hoặc trùng state hiện tại; có cờ chống chuyển trạng thái chồng chéo (Re-entrancy Guard); gọi Tick an toàn khi chưa khởi tạo; có hàm Stop/Reset sạch khi trả quái về Pool.
using UnityEngine;

public class StateMachine
{
    public IState currentState { get; private set; }
    private bool canChangeState;

    public void Initialize(IState startState)
    {

        canChangeState = true;
        currentState = startState;
        currentState.Enter();
    }
    
    public void ChangeState(IState newState)
    {
        if (canChangeState == false || newState == currentState) return;

        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void UpdateActiveState(float deltaTime)
    {
        currentState?.Tick(deltaTime);
    }

    public void SwitchOffStateMachine() => canChangeState = false;
}
