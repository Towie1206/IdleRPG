//Bạn không thể new, không thể gắn lên GameObject, không kế thừa được class/interface.
//Nó giống hệt Mathf hay Debug của Unity — chỉ là một "hộp đồ nghề dùng chung", gọi thẳng tên lớp kiểu Mathf.Abs(...), BigNumberFormatter.Format(...).
//Chỉ dùng cho hàm tính toán/chuyển đổi thuần túy (không lưu trạng thái gameplay) như BigNumberFormatter.
using System;
using System.Globalization;

public static class BigNumberFormatter
{
    private static readonly string[] suffixes = { "", "K", "M", "B", "T" };
    public static string Format(double value)
    {
        int index = 0;
        bool isNegative = false;
        if (double.IsNaN(value) || double.IsInfinity(value) || value == 0)
            return "0";
        if (value < 0)
        {
            value = Math.Abs(value);
            isNegative = true;
        }

        while (value >= 1000 && index < suffixes.Length - 1)
        {
            value = value / 1000;
            index++;
        }

        value = Math.Floor(value * 100) / 100; // math.floor xóa sau dấu ,

        if (value == 0)
            return "0";

        return (isNegative ? "-" : "") + value.ToString("0.##", CultureInfo.InvariantCulture) + suffixes[index]; // format tostring 
    }
}
