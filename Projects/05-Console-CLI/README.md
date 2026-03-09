# 🖥️ 控制台 CLI 工具项目

## 项目类型
**命令行工具 (CLI)** - 构建高效的命令行应用程序

## 适用场景
- 🔧 开发工具
- 📦 构建和部署工具
- 🤖 自动化脚本
- 📊 数据处理工具
- 🔄 批处理任务

## 项目结构示例

### CLI 工具框架
```
MyCLITool/
├── Commands/
│   ├── InitCommand.cs         # 初始化命令
│   ├── BuildCommand.cs        # 构建命令
│   ├── DeployCommand.cs       # 部署命令
│   └── ConfigCommand.cs       # 配置命令
├── Services/
│   ├── FileService.cs
│   ├── HttpService.cs
│   └── DatabaseService.cs
├── Models/
│   ├── Configuration.cs
│   └── Project.cs
├── Utilities/
│   ├── ConsoleHelper.cs      # 控制台辅助
│   ├── FileHelper.cs
│   └── JsonHelper.cs
├── Options/
│   └── CommandOptions.cs     # 命令选项
├── Program.cs
└── appsettings.json
```

## 技术栈

### CLI 框架
- **System.CommandLine**: 微软官方 CLI 框架
- **CommandLineParser**: 简单易用的参数解析
- **Spectre.Console**: 美化控制台输出
- **McMaster.Extensions.CommandLineUtils**: 功能丰富

### 常用库
- **Newtonsoft.Json**: JSON 处理
- **RestSharp**: HTTP 客户端
- **Dapper**: 数据访问
- **Serilog**: 日志记录
- **ShellProgressBar**: 进度条显示

## 功能特性
✅ 命令解析  
✅ 参数验证  
✅ 子命令支持  
✅ 交互式提示  
✅ 进度显示  
✅ 彩色输出  
✅ 配置文件  
✅ 管道支持  

## 示例工具类型

### 1. 项目脚手架工具
```bash
# 创建新项目
mytool new webapp --name MyApp --framework net8

# 添加组件
mytool add component --type auth

# 生成代码
mytool generate controller --name User
```

### 2. 数据迁移工具
```bash
# 导出数据
mytool export --source sqlserver --output data.json

# 导入数据
mytool import --file data.json --target postgres

# 数据同步
mytool sync --from prod --to dev
```

### 3. API 测试工具
```bash
# 测试 API
mytool test --url https://api.example.com --method GET

# 批量测试
m