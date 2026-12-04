' ===== 03 - 函数 =====
' 运行: 取消注释 Program.vb 中 Functions.Run

Module Functions
    Function Add(a As Integer, b As Integer) As Integer
        Return a + b
    End Function

    Sub Print(msg As String)
        Console.WriteLine(msg)
    End Sub

    ' 可选参数
    Sub Greet(Optional name As String = "World")
        Console.WriteLine($"Hello, {name}!")
    End Sub

    ' 递归
    Function Factorial(n As Integer) As Integer
        If n <= 1 Then Return 1
        Return n * Factorial(n - 1)
    End Function

    Sub Run()
        Console.WriteLine("=== 03 - 函数 =====\n")

        Console.WriteLine("--- 基本方法 ---")
        Console.WriteLine($"Add(2, 3) = {Add(2, 3)}")
        Print("Hello")

        Console.WriteLine("\n--- 可选参数 ---")
        Greet()
        Greet("Alice")

        Console.WriteLine("\n--- 递归 ---")
        Console.WriteLine($"5! = {Factorial(5)}")

        Console.WriteLine("\n--- Lambda ---")
        Dim doubleIt = Function(x As Integer) x * 2
        Console.WriteLine($"doubleIt 5 = {doubleIt(5)}")

        Console.WriteLine("\n--- out 参数（用 ByRef 代替）---")
        Dim q As Integer = 0
        If TryDivide(10, 3, q) Then
            Console.WriteLine($"10 / 3 = {q}")
        End If
    End Sub

    Function TryDivide(a As Integer, b As Integer, ByRef quotient As Integer) As Boolean
        If b = 0 Then quotient = 0 : Return False
        quotient = a \ b
        Return True
    End Function
End Module
