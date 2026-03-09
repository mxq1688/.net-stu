# 🌐 RESTful Web API 项目

## 项目类型
**ASP.NET Core Web API** - 构建高性能的 RESTful 服务

## 适用场景
- 🏢 企业级后端服务
- 📱 移动应用后端
- 🌍 微服务架构
- 🔌 第三方集成 API
- 💼 SaaS 平台后端

## 项目示例

### 1. 电商平台 API
```
ECommerceAPI/
├── Controllers/
│   ├── ProductsController.cs      # 商品管理
│   ├── OrdersController.cs        # 订单处理
│   ├── UsersController.cs         # 用户管理
│   └── PaymentController.cs       # 支付接口
├── Models/
│   ├── Product.cs
│   ├── Order.cs
│   └── User.cs
├── Services/
│   ├── IProductService.cs
│   ├── ProductService.cs
│   └── OrderService.cs
├── Data/
│   └── ApplicationDbContext.cs    # EF Core 数据上下文
├── Middleware/
│   ├── AuthenticationMiddleware.cs
│   └── ExceptionMiddleware.cs
├── appsettings.json
└── Program.cs
```

### 2. 金融服务 API
- 账户管理
- 交易处理
- 报表生成
- 风控系统

### 3. 物联网数据 API
- 设备管理
- 数据采集
- 实时监控
- 告警服务

## 技术栈
- **框架**: ASP.NET Core 8.0
- **数据库**: SQL Server / PostgreSQL / MongoDB
- **ORM**: Entity Framework Core / Dapper
- **缓存**: Redis / In-Memory Cache
- **认证**: JWT / OAuth 2.0
- **文档**: Swagger / OpenAPI
- **日志**: Serilog / NLog
- **测试**: xUnit / Postman

## 核心特性
✅ RESTful 设计原则  
✅ 版本控制 (api/v1, api/v2)  
✅ 分页、排序、过滤  
✅ 响应压缩  
✅ 速率限制  
✅ CORS 配置  
✅ 健康检查端点  
✅ 依赖注入  

## 创建命令
```bash
# 创建新的 Web API 项目
dotnet new webapi -n MyAPI

# 添加常用包
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Swashbuckle.AspNetCore
dotnet add package Serilog.AspNetCore
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection

# 运行项目
dotnet run
```

## 示例 Controller
```csharp
[ApiController