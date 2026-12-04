# .NET

> 免费、开源、跨平台的开发平台，用于构建 Web、桌面、移动、游戏、云原生和 AI 应用。

## .NET 由什么组成

- **语言**：C#（主流）、F#、VB.NET —— 写代码用的语法
- **运行时（CLR）**：执行程序的“引擎”，负责内存回收、异常处理、把代码编译成机器码
- **基础类库（BCL）**：微软写好的现成功能，如文件读写、网络请求、集合、LINQ
- **SDK / CLI**：命令行工具，负责创建、编译、运行、发布项目
- **IDE**：写代码的软件，如 Visual Studio、VS Code、Rider

## 代码怎么跑起来

C# 代码先编译成中间语言（CIL），运行时（CLR）再把它翻译成机器码执行。同一份代码因此可以跑在 Windows、Linux、macOS 上。

## 能做什么

- **Web / API**：ASP.NET Core Web API、Blazor、SignalR、gRPC
- **桌面 / 移动**：WPF、WinForms、.NET MAUI、Avalonia
- **其他**：Unity 游戏、Azure Functions 云原生、ML.NET AI、IoT

## 新建项目

- **控制台程序** `dotnet new console -n MyApp`：在终端里跑的程序，入门练手、写工具脚本用它
- **类库** `dotnet new classlib -n MyLib`：没有入口、不能直接运行，只提供代码给别人引用的"零件包"
- **解决方案** `dotnet new sln -n MySolution`：不是代码，是一个"总文件夹"，管理多个项目（如 API + 类库 + 测试）
- **Web API** `dotnet new webapi -n MyApi`：后端接口服务器，前端/手机 App 通过 HTTP 调它拿数据；加 `--use-controllers` 会按 Controller 文件分层组织，适合大项目
- **MVC 网站** `dotnet new mvc -n MyWeb`：服务端生成 HTML 的传统网站，页面由后端渲染
- **Blazor 应用** `dotnet new blazor -n MyBlazor`：用 C# 写交互式网页（代替 JavaScript），页面组件是 `.razor` 文件
- **gRPC 服务** `dotnet new grpc -n MyGrpc`：服务之间高速通信的接口，比 HTTP+JSON 快，用于微服务内部调用
- **后台服务** `dotnet new worker -n MyWorker`：没有界面和接口，在后台定时干活：轮询任务、消息消费、定时清理
- **WPF 桌面** `dotnet new wpf -n MyApp`：Windows 桌面软件（仅 Windows），如内部管理工具
- **WinForms 桌面** `dotnet new winforms -n MyApp`：更老更简单的 Windows 桌面技术，拖控件即用，适合小工具
- **.NET MAUI** `dotnet new maui -n MyApp`（先执行 `dotnet workload install maui`）：一套代码同时出 Windows/macOS/iOS/Android 应用
- **测试项目** `dotnet new xunit -n MyTests`：写自动化测试的项目，验证你的主项目代码对不对

常用参数：

- `-n` 项目名；`-o` 输出目录
- `-lang` 语言：`C#`（默认）/ `F#` / `VB`
- `-f` 目标框架，如 `net8.0`
- `--dry-run` 只预览，不生成文件
- `dotnet new list` 查看所有模板；`dotnet new <模板> -h` 查看该模板参数

## 本仓库结构

- **[Languages/](Languages/)** — C# / F# / VB 三个 Console 练习项目，用来**学语法**。改 Program 文件，`dotnet run` 看结果，每目录有 README 带练习题
- **[Projects/](Projects/)** — C#（11 种）/ F#（6 种）/ VB（5 种）的**模板实例**，每种项目类型一个，可以对照着看"webapi 模板长什么样"
- **[NET技术文档-最终合并版.md](NET技术文档-最终合并版.md)** — 完整中文技术文档
