# ⚡ Blazor Web 应用项目

## 项目类型
**Blazor** - 使用 C# 构建交互式 Web UI

## 运行模式
- **Blazor Server**: 服务端渲染，实时连接
- **Blazor WebAssembly**: 客户端运行，单页应用
- **Blazor Hybrid**: 混合模式，最佳性能

## 适用场景
- 🖥️ 企业管理系统
- 📊 数据可视化平台
- 🛒 电商网站前端
- 📱 Progressive Web Apps
- 🎮 在线工具和编辑器

## 项目示例

### 1. 企业 ERP 系统
```
ERPSystem/
├── Pages/
│   ├── Dashboard.razor          # 仪表板
│   ├── Products/
│   │   ├── ProductList.razor   # 产品列表
│   │   └── ProductEdit.razor   # 产品编辑
│   ├── Orders/
│   │   └── OrderManagement.razor
│   └── Reports/
│       └── SalesReport.razor
├── Components/
│   ├── Charts/
│   │   ├── LineChart.razor
│   │   └── PieChart.razor
│   └── Forms/
│       └── ProductForm.razor
├── Services/
│   ├── ProductService.cs
│   └── OrderService.cs
├── Shared/
│   ├── MainLayout.razor
│   └── NavMenu.razor
├── wwwroot/
│   ├── css/
│   └── js/
└── Program.cs
```

### 2. 在线教育平台
- 课程管理
- 视频播放器
- 实时互动
- 作业提交
- 成绩统计

### 3. 项目管理工具
- 看板视图
- 甘特图
- 团队协作
- 实时通知

## 技术栈
- **框架**: Blazor (.NET 8)
- **UI 组件**: MudBlazor / AntDesign Blazor / Radzen
- **状态管理**: Fluxor / Built-in Cascading Parameters
- **图表**: ChartJs.Blazor / ApexCharts
- **认证**: ASP.NET Core Identity
- **实时通信**: SignalR
- **数据访问**: Entity Framework Core

## 核心特性
✅ 组件化开发  
✅ 双向数据绑定  
✅ 路由导航  
✅ 表单验证  
✅ JavaScript 互操作  
✅ 懒加载  
✅ PWA 支持  
✅ 热重载  

## 创建命令
```bash
# Blazor Server 应用
dotnet new blazorserver -n MyBlazorApp

# Blazor WebAssembly 应用
dotnet new blazorwasm -n MyWasmApp

# 添加