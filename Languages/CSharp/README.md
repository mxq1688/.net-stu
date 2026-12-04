# C# 项目

用 C# 创建的 11 种 .NET 项目，解决方案文件为 [CSharp.slnx](CSharp.slnx)。

## 解决方案文件（slnx）

[CSharp.slnx](CSharp.slnx) 是解决方案文件（`.sln` 的新格式），本质是一份项目清单，列出本目录的 11 个项目。作用：

- IDE 打开它，一次加载全部项目，不用逐个打开文件夹
- 对整组项目执行构建、测试等命令，如 `dotnet build CSharp.slnx`
- 统一管理项目之间的引用关系

它不影响项目独立运行：每个项目有自己的 `.csproj`，单独也能编译、运行；删掉 slnx 不影响任何项目。

## 项目说明

- **Console**：[Console/Program.cs](Console/Program.cs)，控制台程序，输出 `Hello, World!`
- **ClassLib**：[ClassLib/Class1.cs](ClassLib/Class1.cs)，类库，不能直接运行，供其他项目引用
- **WebApi**：[WebApi/Program.cs](WebApi/Program.cs)，最小 API 服务，运行后访问 `/weatherforecast`
- **Mvc**：[Mvc/Program.cs](Mvc/Program.cs)，MVC 网站，页面在 `Mvc/Views/`
- **Blazor**：`Blazor/Components/Pages/`，交互式 Web 应用，页面为 `.razor` 组件
- **Grpc**：接口定义在 `Grpc/Protos/`，实现在 `Grpc/Services/`
- **Worker**：[Worker/Worker.cs](Worker/Worker.cs)，后台服务，按周期循环执行
- **Wpf**：[Wpf/MainWindow.xaml](Wpf/MainWindow.xaml)，Windows 桌面应用
- **WinForms**：[WinForms/Form1.cs](WinForms/Form1.cs)，Windows 桌面应用
- **Maui**：[Maui/MainPage.xaml](Maui/MainPage.xaml)，跨平台 App（Android / iOS / macOS / Windows）
- **XUnit**：[XUnit/UnitTest1.cs](XUnit/UnitTest1.cs)，单元测试

## 运行

三种常用命令，按项目类型选：

- `dotnet run --project <项目文件>`：**编译并启动程序**，用于 Console / WebApi / Mvc / Blazor / Wpf / WinForms / Maui / Worker / Grpc（有入口可执行）
- `dotnet test <项目文件>`：**编译并跑测试用例**，用于 XUnit / NUnit / MSTest（测试项目，runner 自动发现 `[Fact]` 等标记）
- `dotnet build <项目文件>`：**只编译不运行**，用于任何项目（包括 ClassLib，它没有入口，只能 build）

示例：

```bash
dotnet run --project Console/Console.csproj
dotnet test XUnit/XUnit.csproj
dotnet build ClassLib/ClassLib.csproj
```

## 本机限制（macOS）

- **WPF / WinForms** 目标框架为 `net10.0-windows`，只能生成、不能编译运行
- **MAUI** 需先执行 `sudo dotnet workload install maui`
- 不要整体构建 `CSharp.slnx`：包含上述项目会编译失败，按单个项目构建即可
