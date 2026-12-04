// ===== 09 - 枚举 =====
// 运行: 取消注释 Program.fs 中 EnumDemo.run

module EnumDemo

open System

type Color =
    | Red = 1
    | Green = 2
    | Blue = 3

[<Flags>]
type Permissions =
    | None = 0
    | Read = 1
    | Write = 2
    | Execute = 4

let run () =
    printfn "=== 09 - 枚举 =====\n"

    // ===== 1. 基本枚举 =====
    printfn "--- 基本枚举 ---"
    let color = Color.Blue
    printfn "颜色: %A, 整数值: %d" color (int color)

    // ===== 2. Flags =====
    printfn "\n--- Flags 枚举 ---"
    let perms = Permissions.Read ||| Permissions.Write
    printfn "权限: %A" perms
    printfn "有读权限? %b" (perms &&& Permissions.Read <> Permissions.None)
    printfn "有执行权限? %b" (perms &&& Permissions.Execute <> Permissions.None)
