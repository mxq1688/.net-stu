# ⚡ SignalR 实时通信项目

## 项目类型
**ASP.NET Core SignalR** - 构建实时双向通信应用

## 适用场景
- 💬 即时聊天
- 🎮 多人游戏
- 📊 实时仪表板
- 🔔 推送通知
- 👥 协作工具

## 项目结构示例

### 实时聊天应用
```
ChatApplication/
├── Server/
│   ├── Hubs/
│   │   ├── ChatHub.cs         # 聊天中心
│   │   ├── NotificationHub.cs # 通知中心
│   │   └── PresenceHub.cs     # 在线状态
│   ├── Services/
│   │   ├── MessageService.cs
│   │   ├── UserService.cs
│   │   └── ConnectionManager.cs
│   ├── Models/
│   │   ├── Message.cs
│   │   ├── User.cs
│   │   └── Room.cs
│   ├── Data/
│   │   └── ChatDbContext.cs
│   └── Program.cs
├── Client/
│   ├── wwwroot/
│   │   ├── js/
│   │   │   ├── signalr.js
│   │   │   └── chat.js
│   │   └── css/
│   └── Pages/
│       └── Index.html
└── Shared/
    └── DTOs/
```

### 实时协作平台
```
CollaborationPlatform/
├── Hubs/
│   ├── DocumentHub.cs      # 文档协作
│   ├── WhiteboardHub.cs    # 白板共享
│   ├── VideoHub.cs         # 视频会议
│   └── DrawingHub.cs       # 绘图协作
├── Middleware/
│   └── WebSocketMiddleware.cs
└── BackgroundServices/
    └── HeartbeatService.cs # 心跳检测
```

## 技术栈

### 服务端
- **ASP.NET Core SignalR**: 实时通信框架
- **Redis Backplane**: 横向扩展
- **Azure SignalR Service**: 托管服务
- **Orleans**: Actor 模型

### 客户端
- **JavaScript Client**: Web 应用
- **.NET Client**: 桌面/移动应用
- **TypeScript**: 类型安全
- **React/Angular/Vue**: SPA 框架

### 传输协议
- **WebSockets**: 首选协议
- **Server-Sent Events**: 单向推送
- **Long Polling**: 降级方案

## 核心特性
✅ 双向实时通信  
✅ 自动重连  
✅ 连接管理  
✅ 群组广播  
✅ 强类型 Hub  
✅ 消息队列  
✅ 横向扩展  
✅ 认证授权