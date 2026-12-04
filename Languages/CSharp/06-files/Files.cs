// ===== 06 - 文件 I/O =====
// 运行: 取消注释 Program.cs 中 Files.Run()
// 注意：会在项目目录下创建 test_io.txt

namespace CSharp.Syntax;

public static class Files
{
    public static void Run()
    {
        Console.WriteLine("=== 06 - 文件 I/O =====\n");

        string path = Path.Combine(AppContext.BaseDirectory, "test_io.txt");
        Console.WriteLine($"文件路径: {path}");

        // ===== 1. 写入文件 =====
        Console.WriteLine("\n--- 写入 ---");
        string content = "第一行\n第二行\n第三行";
        File.WriteAllText(path, content);           // 覆盖写入
        File.AppendAllLines(path, new[] { "第四行", "第五行" });  // 追加
        Console.WriteLine("写入完成");

        // ===== 2. 读取文件 =====
        Console.WriteLine("\n--- 读取 ---");
        string all = File.ReadAllText(path);
        Console.WriteLine($"ReadAllText:\n{all}");

        string[] lines = File.ReadAllLines(path);
        Console.WriteLine($"\n共 {lines.Length} 行：");
        foreach (var line in lines) Console.WriteLine($"  {line}");

        // ===== 3. 文件/目录信息 =====
        Console.WriteLine("\n--- 文件信息 ---");
        FileInfo fi = new(path);
        Console.WriteLine($"存在: {fi.Exists}, 大小: {fi.Length} 字节");
        Console.WriteLine($"创建时间: {fi.CreationTime:yyyy-MM-dd HH:mm:ss}");

        string dir = Path.GetDirectoryName(path)!;
        Console.WriteLine($"所在目录: {dir}");

        // ===== 4. 目录操作 =====
        Console.WriteLine("\n--- 目录操作 ---");
        string subDir = Path.Combine(dir, "temp_subdir");
        if (!Directory.Exists(subDir))
            Directory.CreateDirectory(subDir);
        File.WriteAllText(Path.Combine(subDir, "a.txt"), "A");
        File.WriteAllText(Path.Combine(subDir, "b.txt"), "B");
        Console.WriteLine($"子目录文件: {string.Join(", ", Directory.GetFiles(subDir).Select(Path.GetFileName))}");

        // ===== 5. 删除清理 =====
        Console.WriteLine("\n--- 清理 ---");
        if (File.Exists(path)) File.Delete(path);
        if (Directory.Exists(subDir)) Directory.Delete(subDir, true);
        Console.WriteLine("已删除创建的测试文件和目录");
    }
}
