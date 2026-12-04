// ===== 09 - 枚举 =====
// 运行: 取消注释 Program.cs 中 EnumDemo.Run()

using System.Reflection;

namespace CSharp.Syntax;

public static class EnumDemo
{
    public static void Run()
    {
        Console.WriteLine("=== 09 - 枚举 =====\n");

        // ===== 1. 基本枚举 =====
        Console.WriteLine("--- 基本枚举 ---");
        var color = Color.Blue;
        Console.WriteLine($"颜色: {color}");
        Console.WriteLine($"整数值: {(int)color}");

        // 字符串转枚举
        if (Enum.TryParse<Color>("Green", out var parsed))
            Console.WriteLine($"解析成功: {parsed}");

        // 遍历所有值
        Console.WriteLine("所有颜色:");
        foreach (var c in Enum.GetValues<Color>())
            Console.WriteLine($"  {c} = {(int)c}");

        // ===== 2. Flags 枚举（位标志，可组合）=====
        Console.WriteLine("\n--- Flags 枚举 ---");
        var permissions = Permissions.Read | Permissions.Write;   // 组合
        Console.WriteLine($"权限: {permissions}");
        Console.WriteLine($"有读权限? {(permissions & Permissions.Read) != 0}");
        Console.WriteLine($"有执行权限? {(permissions & Permissions.Execute) != 0}");

        permissions |= Permissions.Execute;   // 添加执行权限
        Console.WriteLine($"添加执行后: {permissions}");

        // ===== 3. 带描述的枚举 =====
        Console.WriteLine("\n--- 带描述的枚举 ---");
        var status = OrderStatus.Paid;
        Console.WriteLine($"订单状态: {status.GetDescription()}");
    }
}

public enum Color
{
    Red = 1,
    Green = 2,
    Blue = 3
}

[Flags]
public enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4,
    All = Read | Write | Execute
}

public enum OrderStatus
{
    [System.ComponentModel.Description("待付款")]
    Pending = 0,
    [System.ComponentModel.Description("已付款")]
    Paid = 1,
    [System.ComponentModel.Description("已发货")]
    Shipped = 2,
    [System.ComponentModel.Description("已完成")]
    Completed = 3
}

// 扩展方法：取枚举的 Description
public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString())!;
        var attr = field.GetCustomAttribute<System.ComponentModel.DescriptionAttribute>();
        return attr?.Description ?? value.ToString();
    }
}
