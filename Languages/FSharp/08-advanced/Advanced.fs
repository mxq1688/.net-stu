// ===== 08 - 高级特性 =====
// 运行: 取消注释 Program.fs 中 Advanced.run

module Advanced

// Option 计算表达式 builder（模块顶层）
type OptionBuilder() =
    member _.Bind(x, f) = Option.bind f x
    member _.Return(x) = Some x
    member _.ReturnFrom(x) = x

let option = OptionBuilder()

let run () =
    printfn "=== 08 - 高级特性 =====\n"

    // ===== 1. 异步 =====
    printfn "--- async/await ---"
    async {
        printfn "  等待 0.5 秒..."
        do! Async.Sleep 500
        printfn "  完成！"
    } |> Async.RunSynchronously

    // ===== 2. 计算表达式 =====
    printfn "\n--- 计算表达式 ---"
    let result =
        option {
            let! x = Some 10
            let! y = Some 20
            return x + y
        }
    printfn "option 计算: %A" result

    // ===== 3. 柯里化（函数式核心）=====
    printfn "\n--- 柯里化 ---"
    let multiply a b c = a * b * c
    let double = multiply 2
    let doubleThenTriple = double 3
    printfn "doubleThenTriple 4 = %d" (doubleThenTriple 4)

    // ===== 4. 惰性计算 Seq =====
    printfn "\n--- Seq（惰性序列）---"
    let squares = seq { for i in 1..5 -> i * i }
    squares |> Seq.iter (printf "%d ")
    printfn ""
