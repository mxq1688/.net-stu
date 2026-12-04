// ===== 08 - 高级特性 =====
// 运行: 取消注释 Program.cs 中 Advanced.Run()

namespace CSharp.Syntax;

public static class Advanced
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== 08 - 高级特性 =====\n");

        // ===== 1. async / await（异步编程核心）=====
        Console.WriteLine("--- async/await ---");
        Console.WriteLine("  等待 1 秒模拟 IO 操作...");
        await Task.Delay(1000);     // 非阻塞等待
        Console.WriteLine("  完成！");

        // 并行异步
        Console.WriteLine("  并行等待两个任务...");
        var t1 = FetchAsync("A");
        var t2 = FetchAsync("B");
        await Task.WhenAll(t1, t2);
        Console.WriteLine($"  {await t1}, {await t2}");

        // ===== 2. 泛型 =====
        Console.WriteLine("\n--- 泛型 ---");
        var stack = new MyStack<int>();
        stack.Push(1); stack.Push(2); stack.Push(3);
        Console.WriteLine($"栈元素: {stack.Pop()}, {stack.Pop()}, {stack.Pop()}");

        // ===== 3. 模式匹配（switch 表达式 / is / when）=====
        Console.WriteLine("\n--- 模式匹配 ---");
        object obj = "hello";
        if (obj is string s && s.Length > 3)
            Console.WriteLine($"是长字符串: {s}");

        // 带属性的模式
        var p = new Point(3, 4);
        switch (p)
        {
            case { X: 0, Y: 0 }:
                Console.WriteLine("原点"); break;
            case { Y: 0 }:
                Console.WriteLine("在 X 轴上"); break;
            case { X: var x, Y: var y }:
                Console.WriteLine($"坐标 ({x}, {y})"); break;
        }

        // ===== 4. Span<T>（高性能切片）=====
        Console.WriteLine("\n--- Span<T> ---");
        byte[] data = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        Span<byte> slice = data.AsSpan();
        var mid = slice.Slice(3, 3);   // 不分配新数组，直接引用原内存
        Console.WriteLine($"中间 3 个: {string.Join(", ", mid.ToArray())}");
    }

    static async Task<string> FetchAsync(string name)
    {
        await Task.Delay(500);
        return $"{name}-OK";
    }
}

// ---- 泛型类示例 ----
public class MyStack<T>
{
    private readonly List<T> _items = new();
    public void Push(T item) => _items.Add(item);
    public T Pop()
    {
        var item = _items[^1];     // ^1 = 倒数第一个元素（索引从末尾算）
        _items.RemoveAt(_items.Count - 1);
        return item;
    }
}
