// ===== 03 - 函数 =====
// 运行: 取消注释 Program.cs 中 Functions.Run()

namespace CSharp.Syntax;

public static class Functions
{
    public static void Run()
    {
        Console.WriteLine("=== 03 - 函数 =====\n");

        // ===== 1. 基本方法 =====
        Console.WriteLine("--- 基本方法 ---");
        int Add(int a, int b) => a + b;                   // 表达式体（一行方法）
        void Print(string msg) => Console.WriteLine(msg);   // void 返回

        Console.WriteLine($"Add(2, 3) = {Add(2, 3)}");
        Print("Hello from Print()");

        // ===== 2. 可选参数与命名参数 =====
        Console.WriteLine("\n--- 可选参数 & 命名参数 ---");
        void Greet(string name = "World", string prefix = "Hello")
            => Console.WriteLine($"{prefix}, {name}!");

        Greet();                                        // Hello, World!
        Greet("Alice");                                 // Hello, Alice!
        Greet(prefix: "Hi", name: "Bob");               // 命名参数，顺序随意

        // ===== 3. 可变参数 params =====
        Console.WriteLine("\n--- params ---");
        int Sum(params int[] numbers) => numbers.Sum();
        Console.WriteLine(Sum(1, 2, 3));              // 6
        Console.WriteLine(Sum(1, 2, 3, 4, 5));        // 15

        // ===== 4. out 参数（多个返回值）=====
        Console.WriteLine("\n--- out 参数 ---");
        bool TryDivide(int a, int b, out int quotient)
        {
            if (b == 0) { quotient = 0; return false; }
            quotient = a / b;
            return true;
        }
        if (TryDivide(10, 3, out int q))
            Console.WriteLine($"10 / 3 = {q}");

        // ===== 5. lambda 表达式 =====
        Console.WriteLine("\n--- lambda 表达式 ---");
        Func<int, int, int> add = (a, b) => a + b;
        Console.WriteLine($"lambda add(2, 3) = {add(2, 3)}");

        // 无参数 lambda
        Action greet = () => Console.WriteLine("Hi!");
        greet();

        // 作为参数传给 LINQ
        var nums = new[] { 1, 2, 3, 4, 5 };
        var doubled = nums.Select(x => x * 2).ToList();   // x => x * 2 就是 lambda
        Console.WriteLine($"doubled: {string.Join(", ", doubled)}");

        // ===== 6. 本地函数 =====
        Console.WriteLine("\n--- 本地函数 ---");
        int Factorial(int n)
        {
            if (n <= 1) return 1;
            return n * Factorial(n - 1);    // 递归调用自己
        }
        Console.WriteLine($"5! = {Factorial(5)}");

        // ===== 7. 泛型方法 =====
        Console.WriteLine("\n--- 泛型方法 ---");
        T Max<T>(T a, T b) where T : IComparable<T>
            => a.CompareTo(b) > 0 ? a : b;

        Console.WriteLine(Max(3, 7));
        Console.WriteLine(Max("apple", "banana"));
    }
}
