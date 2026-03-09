# 📱 .NET MAUI 移动应用项目

## 项目类型
**.NET Multi-platform App UI (MAUI)** - 跨平台移动和桌面应用

## 支持平台
- 📱 Android
- 🍎 iOS
- 🪟 Windows
- 🖥️ macOS

## 适用场景
- 📲 企业移动应用
- 🛍️ 电商 APP
- 💬 社交应用
- 📰 新闻阅读器
- 🏋️ 健康健身应用

## 项目结构示例

### MAUI 应用结构
```
MyMauiApp/
├── Platforms/
│   ├── Android/
│   │   ├── MainActivity.cs
│   │   └── MainApplication.cs
│   ├── iOS/
│   │   ├── AppDelegate.cs
│   │   └── Program.cs
│   └── Windows/
│       └── App.xaml.cs
├── Views/
│   ├── MainPage.xaml
│   ├── LoginPage.xaml
│   ├── HomePage.xaml
│   └── SettingsPage.xaml
├── ViewModels/
│   ├── BaseViewModel.cs
│   ├── LoginViewModel.cs
│   └── HomeViewModel.cs
├── Models/
│   ├── User.cs
│   └── Product.cs
├── Services/
│   ├── IDataService.cs
│   ├── DataService.cs
│   ├── NavigationService.cs
│   └── AuthService.cs
├── Resources/
│   ├── Fonts/
│   ├── Images/
│   └── Styles/
│       ├── Colors.xaml
│       └── Styles.xaml
├── MauiProgram.cs
└── App.xaml
```

## 技术栈

### 核心框架
- **框架**: .NET MAUI (.NET 8)
- **MVVM**: CommunityToolkit.Mvvm
- **依赖注入**: Microsoft.Extensions.DependencyInjection

### UI 组件
- **控件库**: Syncfusion / DevExpress / Telerik
- **图表**: Microcharts / OxyPlot
- **地图**: Microsoft.Maui.Maps
- **扫码**: ZXing.Net.Maui

### 数据和网络
- **本地数据库**: SQLite-net-pcl
- **HTTP 客户端**: RestSharp / Refit
- **实时通信**: SignalR Client
- **缓存**: Akavache

### 原生功能
- **相机**: MediaPicker
- **定位**: Location API
- **推送通知**: Firebase / Azure Notification Hubs
- **传感器**: Accelerometer, Gyroscope

## 核心特性
✅ 单一代码库  
✅ 原生性能  
✅ 热重载  
✅ 平台特定代码  
✅ 自适应 UI