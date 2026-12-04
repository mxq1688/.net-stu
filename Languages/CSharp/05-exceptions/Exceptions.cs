// ===== 05 - 异常处理 =====
// 运行: 取消注释 Program.cs 中 Exceptions.Run()

namespace CSharp.Syntax;

public static class Exceptions
{
    public static void Run()
    {
        Console.WriteLine("=== 05 - 异常处理 =====\n");

        // ===== 1. try / catch / finally =====
        Console.WriteLine("--- try/catch/finally ---");
        DivideAndPrint(10, 3);
        DivideAndPrint(10, 0);    // 触发 DivideByZeroException

        // ===== 2. 多 catch 块 =====
        Console.WriteLine("\n--- 多 catch ---");
        int[] nums = { 1, 2, 3 };
        try
        {
            Console.WriteLine(nums[10]);   // IndexOutOfRangeException
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"索引越界: {ex.Message}");
        }
        catch (Exception ex)             // 兜底，放最后
        {
            Console.WriteLine($"其他异常: {ex.Message}");
        }

        // ===== 3. throw 抛出异常 =====
        Console.WriteLine("\n--- throw ---");
        try
        {
            ValidateAge(-5);             // 主动抛出 ArgumentOutOfRangeException
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"参数错误: {ex.Message}");
        }

        // ===== 4. 自定义异常 =====
        Console.WriteLine("\n--- 自定义异常 ---");
        try
        {
            var user = UserFactory.Create("Tom", -100);
        }
        catch (InvalidAgeException ex)
        {
            Console.WriteLine($"自定义异常: {ex.Message} (年龄={ex.Age})");
        }
    }

    static void DivideAndPrint(int a, int b)
    {
        try
        {
            int result = a / b;
            Console.WriteLine($"{a} / {b} = {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"不能除以零: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("  finally 总会执行");
        }
    }

    static void ValidateAge(int age)
    {
        if (age < 0 || age > 150)
            throw new ArgumentOutOfRangeException(nameof(age), age, "年龄必须在 0-150 之间");
    }
}

// ---- 自定义异常 ----
public class InvalidAgeException : Exception
{
    public int Age { get; }
    public InvalidAgeException(string message, int age)
        : base(message) { Age = age; }
}

public record User(string Name, int Age);

// 工厂方法里做校验
public static class UserFactory
{
    public static User Create(string name, int age)
    {
        if (age < 0 || age > 150)
            throw new InvalidAgeException($"年龄 {age} 不合法", age);
        return new User(name, age);
    }
}
