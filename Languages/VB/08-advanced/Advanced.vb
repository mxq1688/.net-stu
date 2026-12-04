' ===== 08 - 高级特性 =====
' 运行: 取消注释 Program.vb 中 Advanced.Run

Module Advanced
    Async Function RunAsync() As Task
        Console.WriteLine("=== 08 - 高级特性 =====\n")

        ' ===== 1. Async/Await =====
        Console.WriteLine("--- async/await ---")
        Console.WriteLine("  等待 0.5 秒...")
        Await Task.Delay(500)
        Console.WriteLine("  完成！")

        ' ===== 2. 泛型 =====
        Console.WriteLine("\n--- 泛型 ---")
        Dim stack As New Stack(Of Integer)()
        stack.Push(1)
        stack.Push(2)
        stack.Push(3)
        Console.WriteLine($"弹出: {stack.Pop()}, {stack.Pop()}, {stack.Pop()}")

        ' ===== 3. 空值处理 =====
        Console.WriteLine("\n--- 空值处理 ---")
        Dim maybeNull As String = Nothing
        Dim display = If(maybeNull, "默认值")
        Console.WriteLine($"display = {display}")
    End Function
End Module
