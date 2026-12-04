// ===== 03 - 函数 =====
// 运行: 取消注释 Program.fs 中 Functions.run

module Functions

let run () =
    printfn "=== 03 - 函数 =====\n"

    // ===== 1. 基本函数 =====
    printfn "--- 基本函数 ---"
    let add a b = a + b                    // 最简洁的函数
    let print msg = printfn "%s" msg
    printfn "add(2, 3) = %d" (add 2 3)
    print "Hello"

    // ===== 2. 部分应用（函数式核心）=====
    printfn "\n--- 部分应用 ---"
    let add10 = add 10                    // 先填一个参数，返回新函数
    printfn "add10 5 = %d" (add10 5)      // 相当于 add 10 5

    // ===== 3. 高阶函数（函数当参数）=====
    printfn "\n--- 高阶函数 ---"
    let apply f x = f x                   // 接受函数，对 x 调用
    printfn "apply (fun x -> x*2) 5 = %d" (apply (fun x -> x * 2) 5)

    // ===== 4. 递归 =====
    printfn "\n--- 递归 ---"
    let rec factorial n =
        if n <= 1 then 1 else n * factorial (n - 1)
    printfn "5! = %d" (factorial 5)

    // ===== 5. 多返回值（返回 tuple）=====
    printfn "\n--- 多返回值 ---"
    let minMax nums = (List.min nums, List.max nums)
    let mn, mx = minMax [3; 1; 4; 1; 5; 9]
    printfn "最小: %d, 最大: %d" mn mx

    // ===== 6. Option 代替 null =====
    printfn "\n--- Option ---"
    let findUser id = if id = 1 then Some "Alice" else None
    match findUser 1 with
    | Some name -> printfn "找到: %s" name
    | None -> printfn "用户不存在"

    // ===== 7. 泛型函数 =====
    printfn "\n--- 泛型函数 ---"
    let maxOf a b = if compare a b > 0 then a else b
    printfn "%d" (maxOf 3 7)
    printfn "%s" (maxOf "apple" "banana")
