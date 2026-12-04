' ===== 01 - 基础语法 =====
' 运行: 取消注释 Program.vb 中 Basics.Run

Module Basics
    Sub Run()
        Console.WriteLine("=== 01 - 基础语法 ===\n")

        ' ===== 1. 变量 =====
        Console.WriteLine("--- 变量 ---")
        Dim name As String = "Alice"
        Dim age As Integer = 25
        Dim height As Double = 1.68
        Dim isStudent As Boolean = True
        Dim letter As Char = "A"c
        Console.WriteLine($"{name}, {age}, {height}, {isStudent}, {letter}")

        ' ===== 2. 类型转换 =====
        Console.WriteLine("\n--- 类型转换 ---")
        Console.WriteLine(CInt("42") + 1)
        Console.WriteLine(CDbl("3.14") * 2.0)
        Console.WriteLine(CStr(100) & "分")

        ' ===== 3. 运算符 =====
        Console.WriteLine("\n--- 运算符 ---")
        Console.WriteLine($"加减乘: {7 + 3}, {7 - 3}, {7 * 3}")
        Console.WriteLine($"真除法: {7.0 / 3.0}")
        Console.WriteLine($"整除、取余: {7 \ 3}, {7 Mod 3}")

        ' ===== 4. 字符串插值 =====
        Console.WriteLine("\n--- 字符串插值 ---")
        Dim who = "小明"
        Dim years = 18
        Console.WriteLine($"我叫{who}，今年{years}岁")

        ' ===== 5. If / For / While =====
        Console.WriteLine("\n--- 控制流 ---")
        Dim score = 85
        If score >= 90 Then
            Console.WriteLine("优秀")
        ElseIf score >= 60 Then
            Console.WriteLine("及格")
        Else
            Console.WriteLine("不及格")
        End If

        For i = 0 To 4
            Console.Write($"{i} ")
        Next
        Console.WriteLine()

        For Each ch In "abc"
            Console.Write($"{ch} ")
        Next
        Console.WriteLine()

        ' ===== 6. 九九乘法表 =====
        Console.WriteLine("\n--- 九九乘法表 ---")
        For i = 1 To 9
            For j = 1 To i
                Console.Write($"{j}x{i}={i * j}" & vbTab)
            Next
            Console.WriteLine()
        Next
    End Sub
End Module
