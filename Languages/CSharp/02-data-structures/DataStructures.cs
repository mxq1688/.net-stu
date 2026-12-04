// ===== 02 - 数据结构 =====
// 运行: 取消注释 Program.cs 中 DataStructures.Run()

namespace CSharp.Syntax;

public static class DataStructures
{
    public static void Run()
    {
        Console.WriteLine("=== 02 - 数据结构 ===\n");

        // ===== 1. 数组 =====
        Console.WriteLine("--- 数组 ---");
        int[] arr = { 1, 2, 3, 4, 5 };
        Console.WriteLine($"长度: {arr.Length}, 元素: {string.Join(", ", arr)}");

        var arr2d = new int[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } };   // 二维数组
        Console.WriteLine($"二维数组长度: {arr2d.Length}, 第1行第2列: {arr2d[0, 1]}");

        // ===== 2. List<T>（最常用的动态数组）=====
        Console.WriteLine("\n--- List<T> ---");
        var list = new List<string> { "苹果", "香蕉" };
        list.Add("橙子");
        list.AddRange(new[] { "葡萄", "西瓜" });    // 批量添加
        list.Insert(1, "梨");                         // 插入到索引 1
        list.Remove("香蕉");                          // 按值删除
        list.RemoveAt(0);                             // 按索引删除
        Console.WriteLine($"元素数: {list.Count}");
        foreach (var item in list) Console.Write($"{item} ");
        Console.WriteLine();

        // ===== 3. Dictionary<TKey, TValue> =====
        Console.WriteLine("\n--- Dictionary ---");
        var dict = new Dictionary<string, int>
        {
            ["Alice"] = 95,
            ["Bob"] = 87,
            ["Charlie"] = 92
        };
        dict["David"] = 80;                           // 添加/更新
        Console.WriteLine($"Alice 分数: {dict["Alice"]}");
        Console.WriteLine($"包含 Bob? {dict.ContainsKey("Bob")}");
        foreach (var kv in dict)
            Console.WriteLine($"  {kv.Key}: {kv.Value}");

        // ===== 4. HashSet<T>（去重集合）=====
        Console.WriteLine("\n--- HashSet ---");
        var set = new HashSet<int> { 1, 2, 2, 3, 3, 3 };
        set.Add(4);
        Console.WriteLine($"去重后: {string.Join(", ", set)}");

        // ===== 5. Tuple（元组）=====
        Console.WriteLine("\n--- Tuple ---");
        var tuple = (name: "Tom", age: 25, score: 90);
        Console.WriteLine($"{tuple.name}, {tuple.age}岁, 分数 {tuple.score}");

        // 方法返回多个值（比 out 参数更简洁）
        (int min, int max) FindMinMax(int[] nums) => (nums.Min(), nums.Max());
        var result = FindMinMax(new[] { 3, 1, 4, 1, 5, 9 });
        Console.WriteLine($"最小: {result.min}, 最大: {result.max}");

        // ===== 6. LINQ（语言集成查询，C# 灵魂）=====
        Console.WriteLine("\n--- LINQ ---");
        var nums = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        // 链式方法语法（最常用）
        var query = nums
            .Where(x => x % 2 == 0)           // 过滤偶数
            .Select(x => x * x)                // 平方
            .OrderByDescending(x => x)         // 降序
            .ToList();
        Console.WriteLine($"结果: {string.Join(", ", query)}");

        // SQL 风格查询语法（了解即可）
        var query2 = from n in nums
                     where n > 5
                     orderby n descending
                     select n;
        Console.WriteLine($"大于 5 的数: {string.Join(", ", query2)}");

        // 常用聚合
        Console.WriteLine($"总和: {nums.Sum()}, 平均: {nums.Average()}, 计数: {nums.Count()}");
        Console.WriteLine($"最小: {nums.Min()}, 最大: {nums.Max()}");
        Console.WriteLine($"是否全部 > 0: {nums.All(x => x > 0)}");
        Console.WriteLine($"是否有 > 5: {nums.Any(x => x > 5)}");

        // GroupBy（分组）
        var words = new[] { "hi", "hello", "world", "csharp", "dotnet" };
        var groups = words.GroupBy(w => w.Length)
                          .OrderBy(g => g.Key)
                          .Select(g => $"长度{g.Key}: [{string.Join(", ", g)}]");
        Console.WriteLine($"按长度分组: {string.Join(" | ", groups)}");
    }
}
