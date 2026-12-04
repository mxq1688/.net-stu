# F# 语法练习

参考 Python 学习目录结构，按主题编号组织。F# 文件编译顺序很重要（前一个文件可以引用后一个文件里的内容不行），所以 [FSharp.fsproj](FSharp.fsproj) 里显式列出了每个目录的源文件。

## 快速开始

```bash
cd Languages/FSharp
dotnet run                       # 跑全部 9 节
dotnet fsi                       # 交互式 REPL（推荐！一行一行试）
```

## 目录

| 目录 | 主题 | 核心内容 |
|------|------|----------|
| 01-basics | 基础语法 | let 绑定（不可变）、mutable、类型转换、管道符 `\|>`、模式匹配 |
| 02-data-structures | 数据结构 | Array、List（不可变链表）、Map、Set、Tuple、List 模块函数 |
| 03-functions | 函数 | 部分应用、高阶函数、递归、Option 代替 null、泛型函数 |
| 04-classes | 类 | record、discriminated union、class（F# 少用）、Option |
| 05-exceptions | 异常 | try/with、多异常匹配、raise |
| 06-files | 文件 I/O | System.IO 读写、清理 |
| 07-modules | 模块 | 调用其他 module、嵌套 module、NuGet |
| 08-advanced | 高级特性 | async/Async、计算表达式（Option builder）、柯里化、Seq |
| 09-enum | 枚举 | 基本枚举、Flags |

## 怎么跑某一节

打开 [Program.fs](Program.fs)，注释掉不需要的调用：

```fsharp
Basics.run ()
// DataStructures.run ()
// Functions.run ()
```

## F# 和 C# 的核心差异速查

| 概念 | C# | F# |
|------|----|----|
| 变量 | `int x = 1;` 默认可变 | `let x = 1` **默认不可变** |
| 分号 | 必须写 | 不用 |
| 大括号 | 代码块边界 | **缩进**代替 |
| 函数调用 | `add(2, 3)` | `add 2 3`（参数不用括号） |
| null | 有 | **没有**（用 Option） |
| 控制流 | if/for/switch | 同 + `match ... with` 模式匹配 |

## 官方资源

- [F# 快速入门](https://learn.microsoft.com/zh-cn/dotnet/fsharp/tour/)
- [F# Interactive (fsi)](https://learn.microsoft.com/zh-cn/dotnet/fsharp/tools/fsharp-interactive/)
