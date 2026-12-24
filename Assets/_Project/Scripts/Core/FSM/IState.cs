// Contract: Khuôn mẫu chung cho mọi trạng thái (State) của Hero và Enemy (Run, Attack, Dead...).
// Capabilities: 3 hàm vòng đời cơ bản — vào trạng thái (Enter), cập nhật mỗi khung hình nhận deltaTime (Tick), và dọn dẹp khi thoát trạng thái (Exit).
public interface IState
{
    void Enter();
    void Tick(float deltaTime);
    void Exit();
}
