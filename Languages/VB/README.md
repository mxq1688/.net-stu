# VB 项目

用 VB（Visual Basic .NET）创建的 5 种 .NET 项目，解决方案文件为 [VB.slnx](VB.slnx)。

## 解决方案文件（slnx）

[VB.slnx](VB.slnx) 是解决方案文件（`.sln` 的新格式），本质是一份项目清单，列出本目录的 5 个项目。作用：

- IDE 打开它，一次加载全部项目，不用逐个打开文件夹
- 对整组项目执行构建、测试等命令，如 `dotnet build VB.slnx`
- 统一管理项目之间的引用关系

它不影响项目独立运行：每个项目有自己的 `.vbproj`，单独也能编译、运行；删掉 slnx 不影响任何项目。

## 项目说明

- **Console**：[Console/Program.vb](Console/Program.vb)，控制台程序，输出 `Hello World!`
- **ClassLib**：[ClassLib/Class1.vb](ClassLib/Class1.vb)，类库，不能直接运行，供其他项目引用
- **Wpf**：[Wpf/MainWindow.xaml](Wpf/MainWindow.xaml)，Windows 桌面应用
- **WinForms**：[WinForms/Form1.vb](WinForms/Form1.vb)，Windows 桌面应用
- **XUnit**：[XUnit/UnitTest1.vb](XUnit/UnitTest1.vb)，单元测试

## 运行

三种常用命令，按项目类型选：

- `dotnet run --project <项目文件>`：**编译并启动程序**，用于有入口的可执行项目
- `dotnet test <项目文件>`：**编译并跑测试用例**，用于 XUnit 等测试项目
- `dotnet build <项目文件>`：**只编译不运行**，用于 ClassLib 等无入口项目

示例：

```bash
dotnet run --project Console/Console.vbproj
dotnet test XUnit/XUnit.vbproj
dotnet build ClassLib/ClassLib.vbproj
```

## 为什么只有 5 个

官方不提供 VB 版本的 WebApi、Mvc、Worker、Blazor、gRPC、MAUI 模板，因此未创建。这不是漏建。

## 本机限制（macOS）

WPF / WinForms 目标框架为 `net10.0-windows`，只能生成、不能编译运行，需 Windows 环境。
