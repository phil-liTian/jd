# Mc.OpenPlatform 项目规则导航

## 项目概述
Mc.OpenPlatform 是一个基于 .NET 的开放平台系统，提供客户端应用、小程序（MP）和服务端的完整解决方案。系统采用分层架构，包含Web API、Web站点、后台服务、数据访问层等多个子项目。

## 整体架构

### 应用层（Web API & Web站点）
- **Mc.OpenPlatform.Aigc.WebApi** - AI聊天API服务
- **Mc.OpenPlatform.ClientApp.WebApi** - 客户端应用API服务
- **Mc.OpenPlatform.ClientApp.WebSite** - 客户端应用Web站点
- **Mc.OpenPlatform.MP.WebSite** - 小程序管理Web站点
- **Mc.Openplatform.Service.WebApi** - 服务端API服务

### 后台服务层
- **Mc.OpenPlatform.MP.TaskService** - 小程序后台任务服务

### 数据访问层（Repository）
- **Mc.OpenPlatform.Repository** - 基础数据访问（SQL、ES、Mongo）
- **Mc.OpenPlatform.ClientApp.Repository** - 客户端应用数据访问
- **Mc.OpenPlatform.MP.Repository** - 小程序数据访问
- **Mc.OpenPlatform.Service.Repository** - 服务端数据访问

### 业务服务层（Service）
- **Mc.OpenPlatform.ClientApp.Service** - 客户端应用业务服务
- **Mc.OpenPlatform.MP.Service** - 小程序业务服务
- **Mc.OpenPlatform.Service** - 服务端业务服务

### 实体层
- **Mc.OpenPlatform.Entity** - 实体模型和仓储容器

### 契约模型层
- **Mc.OpenPlatform.ClientApp.ContractModel** - 客户端应用数据契约
- **Mc.OpenPlatform.MP.ContractModel** - 小程序数据契约
- **Mc.OpenPlatform.Service.ContractModel** - 服务端数据契约

### 代码库层
- **Mc.OpenPlatform.ClientApp.Code** - 客户端应用代码常量
- **Mc.OpenPlatform.MP.Code** - 小程序代码常量
- **Mc.OpenPlatform.Service.Code** - 服务端代码常量
- **Mc.OpenPlatform.Enum** - 枚举定义

### 客户端层
- **Mc.OpenPlatform.Service.Client** - 服务端API客户端（版本1）
- **Mc.OpenPlatform.Service2.Client** - 服务端API客户端（版本2）
- **Mc.OpenPlatform.Client.Auth** - 客户端认证

## 核心设计原则

### 分层架构
系统采用经典的分层架构：
1. **表现层**（Web API/WebSite）- 处理HTTP请求和响应
2. **业务服务层**（Service）- 封装业务逻辑
3. **数据访问层**（Repository）- 处理数据持久化
4. **实体层**（Entity）- 定义数据模型

### 依赖关系
- 表现层 → 业务服务层 → 数据访问层 → 实体层
- 契约模型层被表现层和业务服务层引用
- 代码库层被所有层引用
- 客户端层被其他服务调用时使用

### 技术栈统一
- 所有Web应用使用 ASP.NET Core
- JSON序列化使用 Newtonsoft.Json
- 日志使用 Kafka
- 数据库访问使用 Entity Framework Core
- 服务间通信使用 Raven RPC

## 项目规则文件索引

### Web应用项目
1. [mc.openplatform.aigc.webapi.md](mc.openplatform.aigc.webapi.md) - AI聊天API服务规则
2. [mc.openplatform.clientapp.webapi.md](mc.openplatform.clientapp.webapi.md) - 客户端应用API服务规则
3. [mc.openplatform.clientapp.website.md](mc.openplatform.clientapp.website.md) - 客户端应用Web站点规则
4. [mc.openplatform.mp.website.md](mc.openplatform.mp.website.md) - 小程序管理Web站点规则
5. [mc.openplatform.service.webapi.md](mc.openplatform.service.webapi.md) - 服务端API服务规则

### 后台服务项目
6. [mc.openplatform.mp.taskservice.md](mc.openplatform.mp.taskservice.md) - 小程序后台任务服务规则

### 数据访问层项目
7. [mc.openplatform.repository.md](mc.openplatform.repository.md) - 基础数据访问规则
8. [mc.openplatform.clientapp.repository.md](mc.openplatform.clientapp.repository.md) - 客户端应用数据访问规则
9. [mc.openplatform.mp.repository.md](mc.openplatform.mp.repository.md) - 小程序数据访问规则
10. [mc.openplatform.service.repository.md](mc.openplatform.service.repository.md) - 服务端数据访问规则

### 业务服务层项目
11. [mc.openplatform.clientapp.service.md](mc.openplatform.clientapp.service.md) - 客户端应用业务服务规则
12. [mc.openplatform.mp.service.md](mc.openplatform.mp.service.md) - 小程序业务服务规则
13. [mc.openplatform.service.md](mc.openplatform.service.md) - 服务端业务服务规则

### 实体和模型层项目
14. [mc.openplatform.entity.md](mc.openplatform.entity.md) - 实体模型规则
15. [mc.openplatform.clientapp.contractmodel.md](mc.openplatform.clientapp.contractmodel.md) - 客户端应用数据契约规则
16. [mc.openplatform.mp.contractmodel.md](mc.openplatform.mp.contractmodel.md) - 小程序数据契约规则
17. [mc.openplatform.service.contractmodel.md](mc.openplatform.service.contractmodel.md) - 服务端数据契约规则

### 代码库和工具项目
18. [mc.openplatform.clientapp.code.md](mc.openplatform.clientapp.code.md) - 客户端应用代码库规则
19. [mc.openplatform.mp.code.md](mc.openplatform.mp.code.md) - 小程序代码库规则
20. [mc.openplatform.service.code.md](mc.openplatform.service.code.md) - 服务端代码库规则
21. [mc.openplatform.enum.md](mc.openplatform.enum.md) - 枚举定义规则

### 客户端项目
22. [mc.openplatform.service.client.md](mc.openplatform.service.client.md) - 服务端API客户端（版本1）规则
23. [mc.openplatform.service2.client.md](mc.openplatform.service2.client.md) - 服务端API客户端（版本2）规则
24. [mc.openplatform.client.auth.md](mc.openplatform.client.auth.md) - 客户端认证规则

## 开发指南

### 新增功能时的开发流程
1. 在 **Entity** 层定义实体模型
2. 在对应的 **Repository** 层实现数据访问
3. 在对应的 **ContractModel** 层定义DTO
4. 在对应的 **Service** 层实现业务逻辑
5. 在 **Web API** 或 **WebSite** 层创建控制器
6. 在对应的 **Code** 层添加必要的代码常量或枚举

### 项目间依赖规则
- 严禁下层依赖上层（如Entity不能依赖Service）
- 契约模型可以独立存在，不依赖业务逻辑
- 服务层之间通过接口交互，避免直接依赖
- 使用RepositoryContainer统一管理数据库上下文

### 统一规范
1. 所有Web应用统一使用Newtonsoft.Json
2. API日志统一使用ApiLogAttribute
3. 异常处理统一使用ExceptionAttribute
4. JSON日期格式统一：yyyy/MM/dd HH:mm:ss 或 yyyy-MM-dd HH:mm:ss
5. 所有服务通过ServiceCollectionExtensions注册
6. RepositoryContainer必须在应用启动时初始化

## 配置管理
- 所有Web应用都使用 appsettings.{Environment}.json 进行配置
- 开发环境：appsettings.Development.json
- 测试环境：appsettings.test.json
- 生产环境：appsettings.product.json
- 通用配置：appsettings.json

## 关键组件说明

### RepositoryContainer
全局仓储容器，管理数据库上下文和服务提供者。所有应用启动时必须调用：
```csharp
RepositoryContainer.SetServiceProvider(app.Services);
```

### OpenAuthCheck
开放API认证过滤器，用于API接口的认证：
```csharp
option.Filters.Add(new OpenAuthCheck("OpenApi"));
```

### KafkaLog
Kafka日志工具，用于日志的统一采集和存储。

### ServiceCollectionExtensions
各项目的服务注册扩展方法，用于依赖注入配置。

## 常见问题

### 如何确定修改哪个项目？
- 修改实体定义 → Entity项目
- 修改数据库访问逻辑 → 对应的Repository项目
- 修改业务逻辑 → 对应的Service项目
- 修改API接口 → 对应的WebApi/WebSite项目
- 修改DTO → 对应的ContractModel项目
- 添加枚举 → Enum项目
- 添加代码常量 → 对应的Code项目

### 如何处理项目间的循环依赖？
- 如果Service A需要调用Service B，通过接口定义在ContractModel中
- 使用事件驱动架构解耦
- 通过后台服务进行异步处理

### 如何进行数据库操作？
- 通过RepositoryContainer获取数据库上下文
- 使用Repository模式封装数据访问
- 避免在Service层直接操作数据库

## 版本说明
- 系统支持多版本API（V1、V2等）
- 不同版本通过Area或路由前缀区分
- 客户端有两个版本（Service.Client 和 Service2.Client）

## 测试和部署
- 测试项目：Mc.Openplatform.Ex/Mc.OpenPlatform.Tests.APITest.WebSite
- 使用NLog进行日志记录
- 支持容器化部署
- 使用配置中心进行统一配置管理（通过Raven RPC）