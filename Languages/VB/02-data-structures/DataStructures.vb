' ===== 02 - 数据结构 =====
' 运行: 取消注释 Program.vb 中 DataStructures.Run

Imports System.Linq

Module DataStructures
    Sub Run()
        Console.WriteLine("=== 02 - 数据结构 ===\n")

        ' ===== 1. 数组 =====
        Console.WriteLine("--- 数组 ---")
        Dim arr = {1, 2, 3, 4, 5}
        Console.WriteLine($"长度: {arr.Length}, 元素: {String.Join(", ", arr)}")

        ' ===== 2. List(Of T) =====
        Console.WriteLine("\n--- List(Of T) ---")
        Dim list As New List(Of String) From {"苹果", "香蕉", "橙子"}
        list.Add("葡萄")
        Console.WriteLine($"元素: {String.Join(", ", list)}")

        ' ===== 3. Dictionary =====
        Console.WriteLine("\n--- Dictionary ---")
        Dim dict As New Dictionary(Of String, Integer) From {
            {"Alice", 95}, {"Bob", 87}, {"Charlie", 92}
        }
        Console.WriteLine($"Alice 分数: {dict("Alice")}")
        Console.WriteLine($"包含 David? {dict.ContainsKey("David")}")

        ' ===== 4. LINQ =====
        Console.WriteLine("\n--- LINQ ---")
        Dim nums = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10}
        Dim result = nums.Where(Function(x) x Mod 2 = 0).Select(Function(x) x * x).OrderByDescending(Function(x) x)
        Console.WriteLine($"结果: {String.Join(", ", result)}")
        Console.WriteLine($"总和: {nums.Sum()}, 平均: {nums.Average()}")

        ' SQL 风格查询语法（VB 独有）
        Dim query2 = From n In nums Where n > 5 Select n Order By n Descending
        Console.WriteLine($"大于5的数: {String.Join(", ", query2)}")
    End Sub
End Module
