// ===== 01 - 基础语法 =====
// 运行: 取消注释 Program.cs 中 Basics.Run()

namespace CSharp.Syntax;

public static class Basics
{
    public static void Run()
    {
        Console.WriteLine("=== 01 - 基础语法 ===\n");

        // ===== 1. 注释 =====
        // 单行注释用 //
        /*
         * 多行注释用 /* *\/ 包裹
         */
        /// <summary>XML 文档注释，写在类/方法上方</summary>

        // ===== 2. 变量与基本类型 =====
        Console.WriteLine("--- 变量与类型 ---");
        string name = "Alice";      // string  字符串
        int age = 25;               // int     整数（32 位）
        long bigNum = 123456789L;   // long    长整数（64 位），后缀 L
        double height = 1.68;       // double  浮点数（64 位）
        bool isStudent = true;      // bool    布尔值（true / false，小写）
        char letter = 'A';          // char    单个字符，单引号
        var nothing = (int?)null;   // 可空类型，值为 null

        Console.WriteLine($"{name}, {age}, {bigNum}, {height}, {isStudent}, {letter}");
        Console.WriteLine($"类型: {name.GetType().Name}, {age.GetType().Name}, {height.GetType().Name}");

        // ===== 3. 类型转换 =====
        Console.WriteLine("\n--- 类型转换 ---");
        Console.WriteLine(int.Parse("42") + 1);         // 字符串 → int
        Console.WriteLine(double.Parse("3.14") * 2);     // 字符串 → double
        Console.WriteLine(100.ToString() + "分");        // 数字 → 字符串
        Console.WriteLine(Convert.ToInt32(3.9));         // double → int，四舍五入（4）
        Console.WriteLine(int.TryParse("abc", out int result)); // 安全转换，失败返回 false

        // ===== 4. 运算符 =====
        Console.WriteLine("\n--- 运算符 ---");
        Console.WriteLine($"加减乘: {7 + 3}, {7 - 3}, {7 * 3}");
        Console.WriteLine($"真除法: {7.0 / 3}");
        Console.WriteLine($"整除、取余: {7 / 3}, {7 % 3}");
        Console.WriteLine($"幂运算: {Math.Pow(2, 10)}");

        Console.WriteLine($"比较: {1 < 2}, {2 <= 2}, {3 == 3}, {3 != 4}");
        Console.WriteLine($"逻辑: {true && false}, {true || false}, {!true}");
        Console.WriteLine($"括号优先: {1 + 2 * 3 == 7}, {(1 + 2) * 3 == 9}");

        int num = 10;
        num += 5;   // 复合赋值
        Console.WriteLine($"num = {num}");

        // ===== 5. 字符串插值 =====
        Console.WriteLine("\n--- 字符串插值 ---");
        string who = "小明";
        int years = 18;
        Console.WriteLine($"我叫{who}，今年{years}岁");              // $"" 插值（推荐）
        Console.WriteLine("我叫{0}，今年{1}岁", who, years);        // string.Format 风格
        Console.WriteLine($"{"右对齐",-10} {"左对齐",10}");         // 对齐格式
        Console.WriteLine($"{3.14159:F2}");                         // 保留 2 位小数
        Console.WriteLine($"{1000000:N0}");                        // 千分位
        Console.WriteLine($"{0.25:P0}");                           // 百分比

        // ===== 6. 条件分支 =====
        Console.WriteLine("\n--- if 分支 ---");
        int score = 85;
        if (score >= 90)
            Console.WriteLine("优秀");
        else if (score >= 60)
            Console.WriteLine("及格");
        else
            Console.WriteLine("不及格");

        // switch（支持 when 条件和直接赋值）
        string level = score switch
        {
            >= 90 => "优秀",
            >= 60 => "及格",
            _ => "不及格"
        };
        Console.WriteLine($"level = {level}");

        // 三元运算符
        string adult = age >= 18 ? "成年" : "未成年";
        Console.WriteLine($"adult = {adult}");

        // ===== 7. for / foreach / while =====
        Console.WriteLine("\n--- for / foreach / while ---");
        for (int i = 0; i < 5; i++) Console.Write($"{i} ");
        Console.WriteLine();

        foreach (var ch in "abc") Console.Write($"{ch} ");
        Console.WriteLine();

        int n = 0;
        while (n < 3)
        {
            n++;
            if (n == 2) continue;   // 跳过本次
            Console.Write($"n={n} ");
        }
        Console.WriteLine();

        // ===== 8. 小练习：打印九九乘法表 =====
        Console.WriteLine("\n--- 小练习: 九九乘法表 ---");
        for (int i = 1; i <= 9; i++)
        {
            for (int j = 1; j <= i; j++)
                Console.Write($"{j}x{i}={i * j}\t");
            Console.WriteLine();
        }
    }
}
