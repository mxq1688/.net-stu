# ☁️ 云原生 Azure 项目

## 项目类型
**Azure Cloud Native** - 构建云原生应用和服务

## 适用场景
- 🚀 Serverless 应用
- 🔄 事件驱动架构
- 📊 大数据处理
- 🤖 AI/ML 服务
- 🌐 全球分布式系统

## 项目结构示例

### Azure Functions 项目
```
AzureCloudApp/
├── Functions/
│   ├── HttpTriggers/
│   │   ├── UserFunction.cs
│   │   └── OrderFunction.cs
│   ├── TimerTriggers/
│   │   └── ScheduledJob.cs
│   ├── QueueTriggers/
│   │   └── MessageProcessor.cs
│   └── BlobTriggers/
│       └── ImageProcessor.cs
├── Services/
│   ├── CosmosDbService.cs
│   ├── BlobStorageService.cs
│   └── ServiceBusService.cs
├── Models/
│   └── DataModels.cs
├── Infrastructure/
│   ├── main.bicep              # IaC 部署脚本
│   └── parameters.json
├── Dockerfile
└── host.json
```

### 微服务架构
```
CloudNativeApp/
├── src/
│   ├── ApiGateway/            # Azure API Management
│   ├── Services/
│   │   ├── IdentityService/   # Azure AD B2C
│   │   ├── OrderService/      # Azure Container Apps
│   │   └── NotificationService/ # Azure Functions
│   └── Web/                   # Azure Static Web Apps
├── infrastructure/
│   ├── terraform/
│   └── kubernetes/
└── .github/
    └── workflows/             # GitHub Actions
```

## Azure 服务栈

### 计算服务
- **Azure Functions**: Serverless 函数
- **Azure Container Apps**: 容器化微服务
- **Azure Kubernetes Service**: K8s 托管
- **Azure App Service**: Web 应用托管

### 数据服务
- **Cosmos DB**: 全球分布式数据库
- **Azure SQL**: 托管 SQL Server
- **Azure Cache for Redis**: 分布式缓存
- **Azure Storage**: Blob/Queue/Table

### 消息服务
- **Service Bus**: 企业消息传递
- **Event Grid**: 事件路由
- **Event Hubs**: 大数据流
- **SignalR Service**: 实时通信

### AI/ML 服务
- **Azure OpenAI**: GPT 模型
- **Cognitive Services**: 视觉/语音/语言
- **Machine Learning**: ML 平台
- **Azure Bot Service**: 聊天机器人

### DevOps
- **Azure DevOps**: CI/CD 管道
- **Application Insights**: 监控和分析
- **Azure Monitor