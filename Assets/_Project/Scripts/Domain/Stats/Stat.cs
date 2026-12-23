// Contract: Đại diện cho 1 chỉ số cụ thể (ví dụ ATK hoặc Armor) 
using System.Collections.Generic;
using UnityEngine;

public class Stat
{
    [SerializeField] private double baseValue;
    [SerializeField] private List<StatModifier> modifiers = new List<StatModifier>(); //ghi rõ từng món đang cộng vào eg:(+0.6, PercentAdd, "Weapon")

    private bool needToCalculate;
    private double finalValue;

    public Stat(double baseValue = 0) //nạp baseValue ban đầu, bật cờ  = true
    {
        this.baseValue = baseValue;
        needToCalculate = true;
    }

    public void SetBaseValue(double newValue) //Đổi chỉ số gốc (lúc bấm Upgrade Gold)
    {
        if (baseValue != newValue)
        {
            baseValue = newValue;

            needToCalculate = true;
        }
    }

    public void AddModifier(StatModifier modifier) //Thêm đồ / buff
    {
        modifiers.Add(modifier);
        needToCalculate = true;
    }

    public bool RemoveModifiersBySource(string source) // Gỡ đồ / hết giờ skill
    {
        bool isRemoved = false;

        for (int i = modifiers.Count - 1; i >= 0; i--) // PHẢI CHẠY NGƯỢC KHÔNG SẼ BỊ SÓT
        {
            if (modifiers[i].source == source)
            {
                modifiers.RemoveAt(i);
                needToCalculate = true; // Đánh dấu để tính lại stat
                isRemoved = true;
            }
        }

        return isRemoved;
    }

    public void ClearModifiers() //Xóa sạch buf
    {
        if (modifiers.Count != 0)
        {
            modifiers.Clear();
            needToCalculate = true;
        }
    }

    public double GetValue() //Lấy số cuối cùng
    {
        if (needToCalculate)
        {
            finalValue = CalculateFinalValue();
            needToCalculate = !needToCalculate;
            return finalValue;
        }

        return finalValue;
    }

    private double CalculateFinalValue()
    {
        double flatSum = 0;
        double percentAddSum = 0;
        double percentMult = 1;
        for (int i = 0; i < modifiers.Count; i++)
        {
            if (modifiers[i].mod == ModifierType.Flat)
                flatSum += modifiers[i].value;
            else if (modifiers[i].mod == ModifierType.PercentAdd)
                percentAddSum += modifiers[i].value;
            else if (modifiers[i].mod == ModifierType.PercentMult)
                percentMult *= (1 + modifiers[i].value);
        }

        finalValue = (baseValue + flatSum) * (1 + percentAddSum) * percentMult;

        return (finalValue < 0) ? 0 : finalValue;
    }
}
