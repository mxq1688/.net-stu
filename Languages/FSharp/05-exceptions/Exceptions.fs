// ===== 05 - 异常 =====
// 运行: 取消注释 Program.fs 中 Exceptions.run

module Exceptions

let run () =
    printfn "=== 05 - 异常 =====\n"

    // ===== 1. try / with =====
    printfn "--- try/with ---"
    let safeDivide a b =
        try Some (a / b)
        with | :? System.DivideByZeroException -> None

    match safeDivide 10 0 with
    | Some v -> printfn "10 / 0 = %d" v
    | None -> printfn "不能除以零"

    // ===== 2. 多异常匹配 =====
    printfn "\n--- 多异常 ---"
    try
        let arr = [| 1; 2; 3 |]
        printfn "%d" arr.[10]
    with
    | :? System.IndexOutOfRangeException as ex -> printfn "索引越界: %s" ex.Message
    | ex -> printfn "其他异常: %s" ex.Message

    // ===== 3. 抛出异常 =====
    printfn "\n--- raise ---"
    let validateAge age =
        if age < 0 || age > 150
        then raise (System.ArgumentOutOfRangeException(nameof(age), age, "年龄必须在 0-150 之间"))
        else age

    try validateAge -5 |> printfn "年龄 %d"
    with | ex -> printfn "参数错误: %s" ex.Message
