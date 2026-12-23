// Contract: Định nghĩa các kiểu dữ liệu nền cho hệ thống chỉ số V1 (không MonoBehaviour, không giữ state).
// Includes: Enum danh sách 5 chỉ số nhân vật (ATK, HP, ASPD, CRIT, Armor), Enum 3 loại modifier (Flat, PercentAdd, PercentMult), và struct StatModifier (Value kiểu double, Type, Source).

public enum StatType
{
    ATK,
    HP,
    ASPD, // attack speed
    CRIT,
    Armor
}

public enum ModifierType
{
    Flat, // công thẳng vào chỉ số
    PercentAdd, // đồ cùng 1 xô Trang bị (Kiếm +60% atk + Nhẫn +10% atk = +70% atk, nhân 1.7).
    PercentMult // nhân từng cái 1 
}

public struct StatModifier  // struct = gói dữ liệu nhỏ, gán là copy ra bản riêng
{
    public readonly double value;
    public readonly ModifierType mod;
    public readonly string source; //Nguồn gây ra modifier

    public StatModifier(double value, ModifierType mod, string source)
    {
        this.value = value;
        this.mod = mod;
        this.source = source;
    }
}