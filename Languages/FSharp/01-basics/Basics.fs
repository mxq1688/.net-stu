// ===== 01 - 基础语法 =====
// 运行: 取消注释 Program.fs 中 Basics.run

module Basics

let run () =
    printfn "=== 01 - 基础语法 ===\n"

    // ===== 1. 变量（let 绑定，不可变）=====
    printfn "--- 变量 ---"
    let name = "Alice"
    let age = 25
    let height = 1.68
    let isStudent = true
    let letter = 'A'
    printfn "%s, %d, %f, %b, %c" name age height isStudent letter

    // 可变变量（必须显式声明 mutable）
    let mutable count = 0
    count <- count + 1
    printfn "mutable count = %d" count

    // ===== 2. 类型转换 =====
    printfn "\n--- 类型转换 ---"
    printfn "%d" (int "42" + 1)
    printfn "%f" (float "3.14" * 2.0)
    printfn "%s" (string 100 + "分")

    // ===== 3. 运算符 =====
    printfn "\n--- 运算符 ---"
    printfn "加减乘: %d, %d, %d" (7 + 3) (7 - 3) (7 * 3)
    printfn "真除法: %f" (7.0 / 3.0)
    printfn "整除、取余: %d, %d" (7 / 3) (7 % 3)
    printfn "幂运算: %f" (2.0 ** 10.0)

    // ===== 4. 字符串格式化 =====
    printfn "\n--- 字符串格式化 ---"
    let who = "小明"
    let years = 18
    printfn "我叫%s，今年%d岁" who years
    printfn "%.2f" 3.14159
    printfn "%s" (string 1000000)

    // ===== 5. if / for / while =====
    printfn "\n--- if/for/while ---"
    let score = 85
    if score >= 90 then printfn "优秀"
    elif score >= 60 then printfn "及格"
    else printfn "不及格"

    for i in 0..4 do printf "%d " i
    printfn ""

    for ch in "abc" do printf "%c " ch
    printfn ""

    // ===== 6. 模式匹配（F# 的 switch）=====
    printfn "\n--- 模式匹配 ---"
    let level =
        match score with
        | s when s >= 90 -> "优秀"
        | s when s >= 60 -> "及格"
        | _ -> "不及格"
    printfn "level = %s" level

    // ===== 7. 九九乘法表 =====
    printfn "\n--- 九九乘法表 ---"
    for i in 1..9 do
        for j in 1..i do
            printf "%dx%d=%d\t" j i (i * j)
        printfn ""
