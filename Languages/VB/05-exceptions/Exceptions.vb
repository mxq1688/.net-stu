' ===== 05 - 异常 =====
' 运行: 取消注释 Program.vb 中 Exceptions.Run

Module Exceptions
    Sub SafeDivide(a As Integer, b As Integer)
        Try
            Dim result = a \ b
            Console.WriteLine($"{a} \ {b} = {result}")
        Catch ex As DivideByZeroException
            Console.WriteLine($"不能除以零: {ex.Message}")
        Finally
            Console.WriteLine("  Finally 总会执行")
        End Try
    End Sub

    Sub Run()
        Console.WriteLine("=== 05 - 异常 =====\n")

        Console.WriteLine("--- Try/Catch/Finally ---")
        SafeDivide(10, 3)
        SafeDivide(10, 0)

        Console.WriteLine("\n--- 多 Catch ---")
        Try
            Dim arr = {1, 2, 3}
            Console.WriteLine(arr(10))
        Catch ex As IndexOutOfRangeException
            Console.WriteLine($"索引越界: {ex.Message}")
        Catch ex As Exception
            Console.WriteLine($"其他异常: {ex.Message}")
        End Try

        Console.WriteLine("\n--- Throw ---")
        Try
            ValidateAge(-5)
        Catch ex As ArgumentOutOfRangeException
            Console.WriteLine($"参数错误: {ex.Message}")
        End Try
    End Sub

    Sub ValidateAge(age As Integer)
        If age < 0 Or age > 150 Then
            Throw New ArgumentOutOfRangeException(NameOf(age), age, "年龄必须在 0-150 之间")
        End If
    End Sub
End Module
