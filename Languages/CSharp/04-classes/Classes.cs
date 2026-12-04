// ===== 04 - 类 =====
// 运行: 取消注释 Program.cs 中 Classes.Run()

namespace CSharp.Syntax;

public static class Classes
{
    public static void Run()
    {
        Console.WriteLine("=== 04 - 类 =====\n");

        // ===== 1. 类的定义与实例化 =====
        Console.WriteLine("--- 类 ---");
        var dog = new Dog("旺财", 3);
        dog.Bark();
        Console.WriteLine($"名字: {dog.Name}, 年龄: {dog.Age}");

        // ===== 2. record（值相等的数据类）=====
        Console.WriteLine("\n--- record ---");
        var p1 = new Point(3, 4);
        var p2 = new Point(3, 4);
        Console.WriteLine($"p1 == p2: {p1 == p2}");   // True！值相等
        Console.WriteLine(p1);                        // 自动生成 ToString

        // with 表达式：基于已有 record 复制并改字段
        var p3 = p1 with { X = 5 };
        Console.WriteLine($"p3 = {p3}");

        // ===== 3. 继承 =====
        Console.WriteLine("\n--- 继承 ---");
        var cat = new Cat("咪咪", 2, true);
        cat.Bark();               // 继承自 Animal
        cat.Meow();               // Cat 自己的方法

        // ===== 4. 接口 =====
        Console.WriteLine("\n--- 接口 ---");
        var birds = new List<IAnimal> { dog, cat, new Dog("小黑", 1) };
        foreach (var animal in birds)
            animal.Bark();         // 多态：同一个调用，不同实现

        // ===== 5. 静态类与扩展方法 =====
        Console.WriteLine("\n--- 扩展方法 ---");
        string s = "hello world";
        Console.WriteLine(s.Capitalize());  // 像自带方法一样调用

        // ===== 6. 结构体 struct =====
        Console.WriteLine("\n--- struct ---");
        var money = new Money(99, 99);
        Console.WriteLine($"{money.Yuan}元{money.Fen}分");

        // ===== 7. 可空引用类型 =====
        Console.WriteLine("\n--- 可空引用 ---");
        string? maybeNull = null;       // ? 表示可以为 null
        string notNull = "definitely";   // 编译器帮你检查非 null

        // ?? 空合并运算符
        string display = maybeNull ?? "默认值";
        Console.WriteLine($"display = {display}");

        // ?. 空条件运算符（链式调用时避免 NullReferenceException）
        int? len = maybeNull?.Length;     // null?.Length 不报错，结果是 null
        Console.WriteLine($"len = {len}");
    }
}

// ---- 类与接口定义（放在文件底部，像 Python 的 class 定义）----

public interface IAnimal
{
    string Name { get; }
    void Bark();
}

public class Animal : IAnimal
{
    public string Name { get; }
    public int Age { get; set; }

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void Bark() => Console.WriteLine($"{Name}: 叫一声！");
}

public class Dog : Animal
{
    public Dog(string name, int age) : base(name, age) { }
    public override void Bark() => Console.WriteLine($"{Name}: 汪汪！");
}

public class Cat : Animal
{
    public bool IsIndoor { get; set; }
    public Cat(string name, int age, bool indoor) : base(name, age)
    {
        IsIndoor = indoor;
    }
    public override void Bark() => Console.WriteLine($"{Name}: 喵！");
    public void Meow() => Console.WriteLine($"{Name}: 喵喵喵~");
}

// record（一行定义，自动生成构造函数、ToString、相等判断）
public record Point(int X, int Y);

// struct（值类型，轻量数据）
public struct Money
{
    public int Yuan { get; }
    public int Fen { get; }
    public Money(int yuan, int fen) { Yuan = yuan; Fen = fen; }
}

// 扩展方法（给 string 加一个 Capitalize）
public static class StringExtensions
{
    public static string Capitalize(this string s)
        => char.ToUpper(s[0]) + s[1..];
}
