// Contract: Class C# thuần (không MonoBehaviour, không static Instance) làm trung tâm phát sự kiện giữa Gameplay/Economy và UI/Quest.
// Events V1 dự kiến: thay đổi Gold/Gem, quái chết, đổi Stage, chỉ số nhân vật thay đổi, cập nhật nhiệm vụ.
// Safety: Cung cấp hàm phát sự kiện an toàn (?.Invoke) và hàm dọn sạch toàn bộ event khi reset/reload Scene.
using System;

public class GameEventBus
{
    public event Action<double> OnGoldChanged;
    public event Action<double> OnGemChanged;
    public event Action<bool> OnMonsterDied;
    public event Action<int> OnStageChanged;
    public event Action OnHeroStatChanged;
    public event Action OnMissionChanged;
    public event Action<bool> OnHeroRunningChanged;

    public void Clear() // hủy đăng kí ở tất cả mọi nơi
    {
        OnGoldChanged = null;
        OnGemChanged = null;
        OnMonsterDied = null;
        OnStageChanged = null;
        OnHeroStatChanged = null;
        OnMissionChanged = null;
        OnHeroRunningChanged = null;
    }

    public void GoldChanged(double value)
    {
        OnGoldChanged?.Invoke(value);
    }

    public void GemChanged(double value)
    {
        OnGemChanged?.Invoke(value);
    }

    public void MonsterDied(bool isBoss)
    {
        OnMonsterDied?.Invoke(isBoss);
    }

    public void StageChanged(int stage)
    {
        OnStageChanged?.Invoke(stage);
    }

    public void HeroStatChanged()
    {
        OnHeroStatChanged?.Invoke();
    }

    public void MissionChanged()
    {
        OnMissionChanged?.Invoke();
    }

    public void HeroRunningChanged(bool isRunning)
    {
        OnHeroRunningChanged?.Invoke(isRunning);
    }
}
