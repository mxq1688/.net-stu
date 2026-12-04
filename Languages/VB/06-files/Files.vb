' ===== 06 - 文件 I/O =====
' 运行: 取消注释 Program.vb 中 Files.Run

Imports System.IO

Module Files
    Sub Run()
        Console.WriteLine("=== 06 - 文件 I/O =====\n")

        Dim path As String = System.IO.Path.Combine(AppContext.BaseDirectory, "test_io_vb.txt")
        Console.WriteLine($"文件路径: {path}")

        Console.WriteLine("\n--- 写入 ---")
        File.WriteAllText(path, "第一行" & vbCrLf & "第二行")
        File.AppendAllLines(path, {"第三行", "第四行"})
        Console.WriteLine("写入完成")

        Console.WriteLine("\n--- 读取 ---")
        Dim all = File.ReadAllText(path)
        Console.WriteLine(all)

        Dim lines = File.ReadAllLines(path)
        Console.WriteLine($"共 {lines.Length} 行")

        Console.WriteLine("\n--- 清理 ---")
        If File.Exists(path) Then File.Delete(path)
        Console.WriteLine("已删除测试文件")
    End Sub
End Module
