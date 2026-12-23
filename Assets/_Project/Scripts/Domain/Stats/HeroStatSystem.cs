// Contract: Quản lý trọn bộ 5 chỉ số của Hero (ATK, HP, ASPD, CRIT, Armor), áp dụng luật cân bằng Task Bar Hero (ASPD Soft Cap 4.0/s -> %ATK, Giáp tiệm cận K/(K+Armor)) và bắn sự kiện qua GameEventBus mỗi khi chỉ số thay đổi.
// Design: Class C# thuần (đăng ký vào Bootstrapper.Services), nhận GameEventBus qua Constructor.
using System;
using System.Collections.Generic;

public class HeroStatSystem
{
    Dictionary<StatType, Stat> stats = new Dictionary<StatType, Stat>();
    GameEventBus gameEventBus;

    const double ASPDmax = 4.0; // const là biến khóa cứng giá trị ngay lúc khai báo và không bao giờ thay đổi được khi game chạy.

    public HeroStatSystem(GameEventBus eventBus)
    {
        this.gameEventBus = eventBus;
        stats.Add(StatType.ATK, new Stat(12));
        stats.Add(StatType.HP, new Stat(110));
        stats.Add(StatType.ASPD, new Stat(1.0));
        stats.Add(StatType.CRIT, new Stat(0.05));
        stats.Add(StatType.Armor, new Stat(0));
    }

    public double GetRawStat(StatType type)
    {
        return stats[type].GetValue();
    }

    public void SetBaseStat(StatType type, double newValue)
    {
        stats[type].SetBaseValue(newValue);
        gameEventBus?.HeroStatChanged();
    }

    public void AddModifier(StatType type, StatModifier modifier)
    {
        stats[type].AddModifier(modifier);
        gameEventBus?.HeroStatChanged();
    }

    public void RemoveModifiersBySource(string source)
    {
        bool anyRemoved = false;
        foreach (Stat stat in stats.Values)
        {
            if (stat.RemoveModifiersBySource(source))
                anyRemoved = true;
        }
        if (anyRemoved) gameEventBus?.HeroStatChanged();
    }

    public double GetEffectiveAttackSpeed()
    {
        return Math.Clamp(GetRawStat(StatType.ASPD), 0, ASPDmax);
    }

    public double GetEffectiveAttack()
    {
        double overflow;
        if (GetRawStat(StatType.ASPD) > ASPDmax)
        {
            overflow = (GetRawStat(StatType.ASPD) - ASPDmax) / ASPDmax;

            return GetRawStat(StatType.ATK) * (1 + overflow);
        }

        return GetRawStat(StatType.ATK);
    }

    public double GetEffectiveCritChance()
    {
        return Math.Clamp(GetRawStat(StatType.CRIT), 0, 1);
    }

    public double CalculateDamageTaken(double incomingDamage, double armorConstantK)
    {
        if (incomingDamage <= 0) return 0;
        if (armorConstantK <= 0) return incomingDamage;
        return incomingDamage * (armorConstantK / (armorConstantK + GetRawStat(StatType.Armor)));
    }
}
