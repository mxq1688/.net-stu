# 🖥️ WPF 桌面应用项目

## 项目类型
**Windows Presentation Foundation (WPF)** - 构建富客户端桌面应用

## 适用场景
- 💼 企业管理软件
- 🎨 设计工具
- 🏭 工业控制系统
- 📊 数据分析工具
- 🏥 医疗影像系统

## 项目结构示例

### 企业管理系统
```
EnterpriseApp/
├── Views/
│   ├── MainWindow.xaml
│   ├── LoginWindow.xaml
│   ├── Dashboard/
│   │   └── DashboardView.xaml
│   └── Modules/
│       ├── CustomerModule.xaml
│       └── OrderModule.xaml
├── ViewModels/
│   ├── MainViewModel.cs
│   ├── LoginViewModel.cs
│   └── DashboardViewModel.cs
├── Models/
│   ├── Customer.cs
│   └── Order.cs
├── Services/
│   ├── DataService.cs
│   └── AuthenticationService.cs
├── Controls/
│   └── CustomControls/
│       └── ChartControl.xaml
├── Styles/
│   ├── Colors.xaml
│   └── Themes/
│       ├── DarkTheme.xaml
│       └── LightTheme.xaml
├── Resources/
│   └── Icons/
└── App.xaml
```

## 技术栈

### UI 框架
- **MVVM 框架**: Prism / MVVM Light / CommunityToolkit.Mvvm
- **UI 库**: MahApps.Metro / ModernWPF / HandyControl
- **图表**: OxyPlot / LiveCharts2 / SciChart
- **控件**: DevExpress / Telerik / Syncfusion

### 数据访问
- **ORM**: Entity Framework Core
- **数据库**: SQLite / SQL Server
- **本地存储**: LiteDB

### 功能组件
- **依赖注入**: Microsoft.Extensions.DependencyInjection
- **日志**: Serilog
- **配置**: Microsoft.Extensions.Configuration
- **报表**: Crystal Reports / FastReport

## 核心特性
✅ MVVM 架构  
✅ 数据绑定  
✅ 命令模式  
✅ 样式和模板  
✅ 动画效果  
✅ 3D 图形支持  
✅ 触摸和手写  
✅ 高 DPI 支持  

## 示例应用类型

### 1. 财务管理软件
- 账务处理
- 报表生成
- 数据可视化
- 多账套管理

### 2. 库存管理系统
- 实时库存监控
- 条码扫描
- 出入库管理
- 预警提醒

### 3. 医疗