' ===== 07 - 模块 =====
' 运行: 取消注释 Program.vb 中 Modules.Run

' VB 的 Module 相当于 C# 的 static class，所有成员自动静态
' 同 Module 内的方法互相可以直接调用（不需要模块名前缀）

Module MathUtils
    Function Add(a As Integer, b As Integer) As Integer
        Return a + b
    End Function

    Function Subtract(a As Integer, b As Integer) As Integer
        Return a - b
    End Function
End Module

Module Modules
    Sub Run()
        Console.WriteLine("=== 07 - 模块 =====\n")

        Console.WriteLine("--- 调用其他 Module ---")
        Console.WriteLine($"3 + 5 = {MathUtils.Add(3, 5)}")
        Console.WriteLine($"10 - 4 = {MathUtils.Subtract(10, 4)}")

        Console.WriteLine("\n--- Namespace ---")
        Console.WriteLine("VB 也能用 Namespace 组织：")
        Console.WriteLine("  Namespace MyApp : Sub Math : End Namespace : End Namespace")

        Console.WriteLine("\n--- NuGet ---")
        Console.WriteLine("和 C# / F# 共用同一个 NuGet：")
        Console.WriteLine("  dotnet add package Newtonsoft.Json")
    End Sub
End Module
