// ===== 06 - 文件 I/O =====
// 运行: 取消注释 Program.fs 中 Files.run

module Files

open System.IO

let run () =
    printfn "=== 06 - 文件 I/O =====\n"

    let path = Path.Combine(System.AppContext.BaseDirectory, "test_io_fsharp.txt")
    printfn "文件路径: %s" path

    // ===== 1. 写入 =====
    printfn "\n--- 写入 ---"
    File.WriteAllText(path, "第一行\n第二行\n第三行")
    File.AppendAllLines(path, [| "第四行"; "第五行" |])
    printfn "写入完成"

    // ===== 2. 读取 =====
    printfn "\n--- 读取 ---"
    let all = File.ReadAllText(path)
    printfn "ReadAllText:\n%s" all

    let lines = File.ReadAllLines(path)
    printfn "\n共 %d 行" lines.Length

    // ===== 3. 清理 =====
    printfn "\n--- 清理 ---"
    if File.Exists(path) then File.Delete(path)
    printfn "已删除测试文件"
