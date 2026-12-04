' ===== 09 - 枚举 =====
' 运行: 取消注释 Program.vb 中 EnumDemo.Run

Enum Color
    Red = 1
    Green = 2
    Blue = 3
End Enum

<Flags>
Enum Permissions
    None = 0
    Read = 1
    Write = 2
    Execute = 4
End Enum

Module EnumDemo
    Sub Run()
        Console.WriteLine("=== 09 - 枚举 =====\n")

        Console.WriteLine("--- 基本枚举 ---")
        Dim color As Color = Color.Blue
        Console.WriteLine($"颜色: {color}, 整数值: {CInt(color)}")

        Console.WriteLine("\n--- Flags 枚举 ---")
        Dim perms = Permissions.Read Or Permissions.Write
        Console.WriteLine($"权限: {perms}")
        Console.WriteLine($"有读权限? {(perms And Permissions.Read) <> Permissions.None}")
        Console.WriteLine($"有执行权限? {(perms And Permissions.Execute) <> Permissions.None}")
    End Sub
End Module
