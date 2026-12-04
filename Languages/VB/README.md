# VB.NET 语法练习

参考 Python 学习目录结构，按主题编号组织。VB 现在新项目基本不用，但看懂旧代码是必备能力。

## 快速开始

```bash
cd Languages/VB
dotnet run                       # 跑全部 9 节
```

## 目录

| 目录 | 主题 | 核心内容 |
|------|------|----------|
| 01-basics | 基础语法 | Dim 声明、类型转换、运算符、字符串插值、控制流、九九乘法表 |
| 02-data-structures | 数据结构 | 数组、List(Of T)、Dictionary、LINQ 方法语法 + SQL 风格查询语法（VB 独有） |
| 03-functions | 函数 | Sub/Function、可选参数、递归、Lambda、ByRef 代替 out |
| 04-classes | 类 | Class、Inherits、Overrides、多态 |
| 05-exceptions | 异常 | Try/Catch/Finally、多 Catch、Throw |
| 06-files | 文件 I/O | System.IO 读写、清理 |
| 07-modules | 模块 | Module 调用、Namespace、NuGet |
| 08-advanced | 高级特性 | Async/Await、泛型 Stack、空值处理 |
| 09-enum | 枚举 | 基本枚举、Flags |

## 怎么跑某一节

打开 [Program.vb](Program.vb)，注释掉不需要的调用：

```vb
Sub Main()
    Basics.Run()
    ' DataStructures.Run()
    ' Functions.Run()
End Sub
```

## VB 和 C# 的核心差异速查

| 概念 | C# | VB |
|------|----|----|
| 分号 | 必须写 | **不用** |
| 大括号 | `{ }` | **关键字定边界**（End If / Next / Loop） |
| 变量声明 | `int x = 1;` | `Dim x As Integer = 1` |
| 方法 | `void M()` / `int M()` | `Sub M()`（无返回）/ `Function M()`（有返回） |
| 字符串拼接 | `+` | **`&`** |
| null | `null` | `Nothing` |
| this | `this` | `Me` |
| 整除 | `/`（整数相除自动截断） | `\`（专门的整除运算符） |
| LINQ | 方法语法为主 | **SQL 查询语法** 更自然 |

## 官方资源

- [Visual Basic 语言参考](https://learn.microsoft.com/zh-cn/dotnet/visual-basic/)
- [VB 与 C# 的区别](https://learn.microsoft.com/zh-cn/dotnet/visual-basic/overview/visual-basic-and-c)
