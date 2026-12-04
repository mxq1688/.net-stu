# F# 项目

用 F# 创建的 6 种 .NET 项目，解决方案文件为 [FSharp.slnx](FSharp.slnx)。

## 解决方案文件（slnx）

[FSharp.slnx](FSharp.slnx) 是解决方案文件（`.sln` 的新格式），本质是一份项目清单，列出本目录的 6 个项目。作用：

- IDE 打开它，一次加载全部项目，不用逐个打开文件夹
- 对整组项目执行构建、测试等命令，如 `dotnet build FSharp.slnx`
- 统一管理项目之间的引用关系

它不影响项目独立运行：每个项目有自己的 `.fsproj`，单独也能编译、运行；删掉 slnx 不影响任何项目。

## 项目说明

- **Console**：[Console/Program.fs](Console/Program.fs)，控制台程序，输出 `Hello from F#`
- **ClassLib**：[ClassLib/Library.fs](ClassLib/Library.fs)，类库，不能直接运行，供其他项目引用
- **WebApi**：[WebApi/Program.fs](WebApi/Program.fs)，Web API 服务，模型在 `WebApi/WeatherForecast.fs`
- **Mvc**：[Mvc/Program.fs](Mvc/Program.fs)，MVC 网站，页面在 `Mvc/Views/`
- **Worker**：[Worker/Worker.fs](Worker/Worker.fs)，后台服务，按周期循环执行
- **XUnit**：[XUnit/Tests.fs](XUnit/Tests.fs)，单元测试

## 运行

三种常用命令，按项目类型选：

- `dotnet run --project <项目文件>`：**编译并启动程序**，用于有入口的可执行项目
- `dotnet test <项目文件>`：**编译并跑测试用例**，用于 XUnit 等测试项目
- `dotnet build <项目文件>`：**只编译不运行**，用于 ClassLib 等无入口项目

示例：

```bash
dotnet run --project Console/Console.fsproj
dotnet test XUnit/XUnit.fsproj
dotnet build ClassLib/ClassLib.fsproj
```

## 为什么只有 6 个

官方不提供 F# 版本的 Blazor、gRPC、WPF、WinForms、MAUI 模板，因此未创建。这不是漏建。
