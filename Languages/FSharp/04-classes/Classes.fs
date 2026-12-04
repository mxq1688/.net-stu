// ===== 04 - 类（F# 里主要用 record / union / object expression）=====
// 运行: 取消注释 Program.fs 中 Classes.run

module Classes

// 类型定义放在 module 顶层
type Point = { X: int; Y: int }

type Shape =
    | Circle of radius: float
    | Rectangle of w: float * h: float

type Dog(name: string) =
    member _.Name = name
    member _.Bark() = printfn "%s: 汪汪！" name

let run () =
    printfn "=== 04 - 类 =====\n"

    // ===== 1. record =====
    printfn "--- record ---"
    let p1 = { X = 3; Y = 4 }
    let p2 = { X = 3; Y = 4 }
    printfn "p1 = p2: %b" (p1 = p2)
    let p3 = { p1 with X = 5 }
    printfn "p3 = %A" p3

    // ===== 2. discriminated union =====
    printfn "\n--- union ---"
    let area shape =
        match shape with
        | Circle r -> System.Math.PI * r * r
        | Rectangle (w, h) -> w * h

    printfn "圆面积: %f" (area (Circle 3.0))
    printfn "矩形面积: %f" (area (Rectangle (4.0, 5.0)))

    // ===== 3. 类 =====
    printfn "\n--- 类（class）---"
    let dog = Dog("旺财")
    dog.Bark()

    // ===== 4. 接口 =====
    printfn "\n--- 接口 ---"
    let shapes: Shape list = [Circle 2.0; Rectangle (3.0, 4.0); Circle 5.0]
    shapes |> List.iter (fun s -> printfn "面积: %.1f" (area s))

    // ===== 5. 可空（Option）=====
    printfn "\n--- Option 代替 null ---"
    let maybeName: string option = None
    let display = maybeName |> Option.defaultValue "默认值"
    printfn "display = %s" display
