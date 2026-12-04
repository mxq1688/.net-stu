// ===== 02 - 数据结构 =====
// 运行: 取消注释 Program.fs 中 DataStructures.run

module DataStructures

let run () =
    printfn "=== 02 - 数据结构 ===\n"

    // ===== 1. 数组 =====
    printfn "--- 数组 ---"
    let arr = [| 1; 2; 3; 4; 5 |]
    printfn "长度: %d, 元素: %s" arr.Length (String.concat ", " (arr |> Array.map string))

    // ===== 2. List（不可变链表）=====
    printfn "\n--- List ---"
    let list = ["苹果"; "香蕉"; "橙子"]
    let list2 = "葡萄" :: list           // 头插
    printfn "长度: %d" (list2.Length)
    printfn "元素: %s" (String.concat ", " list2)

    // ===== 3. Map（字典）=====
    printfn "\n--- Map ---"
    let dict = Map [
        "Alice", 95
        "Bob", 87
        "Charlie", 92
    ]
    printfn "Alice 分数: %d" dict["Alice"]
    printfn "包含 David? %b" (dict.ContainsKey "David")

    // ===== 4. Set（去重集合）=====
    printfn "\n--- Set ---"
    let set = Set [1; 2; 2; 3; 3; 3]
    printfn "去重后: %s" (String.concat ", " (set |> Set.map string))

    // ===== 5. Tuple =====
    printfn "\n--- Tuple ---"
    let t = ("Tom", 25, 90)
    let name, age, score = t
    printfn "%s, %d岁, 分数 %d" name age score

    // ===== 6. 管道符 |> 与 List 模块 =====
    printfn "\n--- 管道符 |> ---"
    let nums = [1; 2; 3; 4; 5; 6; 7; 8; 9; 10]
    let result =
        nums
        |> List.filter (fun x -> x % 2 = 0)
        |> List.map (fun x -> x * x)
        |> List.sortDescending
    printfn "结果: %s" (String.concat ", " (result |> List.map string))

    // 常用聚合
    printfn "总和: %d, 平均: %f" (List.sum nums) (nums |> List.averageBy float)
    printfn "最小: %d, 最大: %d" (List.min nums) (List.max nums)

    // groupBy（分组）
    let words = ["hi"; "hello"; "world"; "csharp"; "dotnet"]
    words
    |> List.groupBy (fun w -> w.Length)
    |> List.sortBy fst
    |> List.iter (fun (len, ws) ->
        printfn "长度%d: [%s]" len (String.concat ", " ws))
