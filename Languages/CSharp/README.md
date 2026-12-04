# C# 语法练习

参考 Python 学习目录结构，按主题编号组织，每个目录一个可运行的演示文件。

## 快速开始

```bash
cd Languages/CSharp
dotnet run                       # 跑全部 9 节
dotnet run --project 01-basics/Basics.cs   # 跑某节（先在 Program.cs 里只保留那一节的调用）
```

## 目录

| 目录 | 主题 | 核心内容 |
|------|------|----------|
| 01-basics | 基础语法 | 变量、类型转换、运算符、字符串插值、if/for/while、模式匹配 |
| 02-data-structures | 数据结构 | 数组、List\<T\>、Dictionary、HashSet、Tuple、LINQ（含 SQL 风格查询语法） |
| 03-functions | 函数 | 表达式体方法、可选参数、params、out 参数、lambda、本地函数、泛型方法 |
| 04-classes | 类 | class / record / struct、继承、接口、扩展方法、可空引用类型 |
| 05-exceptions | 异常 | try/catch/finally、多 catch 块、throw、自定义异常 |
| 06-files | 文件 I/O | File.WriteAllText / ReadAllText、FileInfo、目录操作、清理 |
| 07-namespaces | 命名空间 | using、命名空间嵌套、NuGet 包管理、System.Text.Json |
| 08-advanced | 高级特性 | async/await、泛型类、模式匹配、Span\<T\> |
| 09-enum | 枚举 | 基本枚举、Flags 位标志、带 Description 的枚举 |

## 怎么跑某一节

打开 [Program.cs](Program.cs)，注释掉不需要的调用，只保留想跑的那一节。例如只跑基础语法：

```csharp
CSharp.Syntax.Basics.Run();
// CSharp.Syntax.DataStructures.Run();
// CSharp.Syntax.Functions.Run();
// ...
```

然后 `dotnet run`。

## 官方资源

- [C# 交互式教程](https://learn.microsoft.com/zh-cn/dotnet/csharp/tour-of-csharp/)
- [C# 语言参考](https://learn.microsoft.com/zh-cn/dotnet/csharp/language-reference/)
