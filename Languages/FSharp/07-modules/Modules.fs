// ===== 07 - 模块 =====
// 运行: 取消注释 Program.fs 中 Modules.run

// F# 的 module 相当于 C# 的 static class + namespace 合体
// - 同级文件的 module 自动可见
// - 跨项目用 NuGet 包共享（和 C# 一样）

module Modules

let run () =
    printfn "=== 07 - 模块 =====\n"

    // ===== 1. 调用同目录其他 module =====
    printfn "--- 调用 MathUtils ---"
    printfn "3 + 5 = %d" (MathUtils.add 3 5)
    printfn "10 - 4 = %d" (MathUtils.sub 10 4)

    // ===== 2. 嵌套 module =====
    printfn "\n--- 嵌套 module ---"
    printfn "MathUtils 可以嵌套子 module 组织"

    // ===== 3. NuGet =====
    printfn "\n--- NuGet ---"
    printfn "NuGet 是 .NET 的包管理器，F# 用的和 C# 一样："
    printfn "  dotnet add package Newtonsoft.Json"
    printfn "  dotnet add package FSharp.Data    # F# 常用的数据访问库"
