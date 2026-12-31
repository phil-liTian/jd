# 团购系统项目导航文档

## 项目概述

本项目是基于 .NET 的团购系统，采用微服务架构，包含多个独立的服务项目，支持微信小程序、B端管理、后台任务等多种业务场景。

### 项目技术栈
- **后端框架**: .NET Core / .NET
- **数据库**: MongoDB
- **消息队列**: RabbitMQ
- **RPC框架**: Raven.Rpc
- **日志**: NLog
- **缓存**: Redis
- **调度**: Quartz.NET

### 基础框架
- **Mallcoo.AspNetCore**: 猫酷ASP.NET核心框架
- **Mallcoo.AspNetCore.Mobile.Api**: 移动API框架
- **Mallcoo.AspNetCore.Mobile.Web**: 移动Web框架
- **Mallcoo.AspNetCore.MP**: 微信小程序框架

---

## 项目结构

```
d:\work\mallcoo.tuan.net
├── source/                          # 源代码目录
│   ├── Mc.Tuan.API/                 # API服务
│   ├── Mc.Tuan.API.HostWeb/         # API宿主
│   ├── Mc.Tuan.Job/                 # 后台任务
│   ├── Mc.Tuan.Job.Host/            # Job宿主
│   ├── Mc.Tuan.MP/                  # 微信小程序
│   ├── Mc.Tuan.MP.WebSite/         # MP Web站点
│   ├── Mc.Tuan.ClientApp/          # 客户端应用
│   ├── Mc.Tuan.ClientApp.WebSite/  # ClientApp Web站点
│   ├── Mc.Tuan.Service.HostWeb/    # 服务宿主
│   ├── Mc.Tuan.Shared/             # 共享库
│   └── Mc.Market.Client/           # 营销中心客户端
└── rules/                           # 项目规则文档
    ├── Mc.Tuan.API.rules
    ├── Mc.Tuan.Job.rules
    ├── Mc.Tuan.MP.rules
    ├── Mc.Tuan.ClientApp.rules
    └── Mc.Tuan.Service.rules
```

---

## 子项目详解

### 1. Mc.Tuan.API - 核心API服务

**位置**: `source/Mc.Tuan.API/`

**职责**: 提供团购业务的核心API接口，包含团购、订单、消息等业务逻辑

**主要模块**:
- 团购管理（商品、活动、规则）
- 订单处理（创建、支付、退款）
- 消息服务（推送、模板管理）

**技术特点**:
- 控制器层 + 服务层 + 仓储层三层架构
- 使用MongoDB作为数据存储
- 集成RabbitMQ进行异步处理
- 对外提供RESTful API

**相关文档**: [Mc.Tuan.API.rules](Mc.Tuan.API.rules)

---

### 2. Mc.Tuan.Job - 后台任务服务

**位置**: `source/Mc.Tuan.Job/`

**职责**: 处理定时任务、消息队列任务等后台作业

**主要模块**:
- 定时任务（数据同步、清理、统计）
- 消息队列任务（优惠券规则、订单分润、支付结果）
- 数据库任务（备份、恢复、一致性检查）

**技术特点**:
- 使用Quartz.NET进行任务调度
- 使用RabbitMQ进行消息消费
- 支持任务暂停、恢复、重试
- 独立部署，不影响主服务

**相关文档**: [Mc.Tuan.Job.rules](Mc.Tuan.Job.rules)

---

### 3. Mc.Tuan.MP - 微信小程序服务

**位置**: `source/Mc.Tuan.MP/`

**职责**: 提供微信小程序的后端服务，面向C端用户

**主要模块**:
- 团购业务（商品展示、活动管理）
- 订单业务（创建、支付、查询）
- 企业业务（配置、规则、设置）
- 营销业务（活动、优惠券、分润）

**技术特点**:
- 集成微信小程序API
- 微信支付集成
- 模板消息推送
- 用户身份认证

**相关文档**: [Mc.Tuan.MP.rules](Mc.Tuan.MP.rules)

---

### 4. Mc.Tuan.ClientApp - 客户端应用服务

**位置**: `source/Mc.Tuan.ClientApp/`

**职责**: 提供面向B端商家的管理功能和H5页面

**主要模块**:
- 订单管理（查看、处理、查询）
- 配置管理（系统配置、业务参数）
- 用户管理（登录、权限、信息）

**技术特点**:
- ASP.NET Core MVC架构
- 基于Token的身份认证
- 响应式布局设计
- 支持移动端访问

**相关文档**: [Mc.Tuan.ClientApp.rules](Mc.Tuan.ClientApp.rules)

---

### 5. Mc.Tuan.Service.HostWeb - RPC服务宿主

**位置**: `source/Mc.Tuan.Service.HostWeb/`

**职责**: 提供RPC服务接口，供其他系统调用团购功能

**主要模块**:
- RPC服务接口
- 开发者调试接口
- 系统监控接口

**技术特点**:
- 使用Raven.Rpc.HttpProtocol框架
- 支持链路追踪
- 服务发现和注册
- 统一的错误处理

**相关文档**: [Mc.Tuan.Service.rules](Mc.Tuan.Service.rules)

---

## 共享组件

### Mc.Tuan.Shared - 共享库

**位置**: `source/Mc.Tuan.Shared/`

**主要组件**:
- **Mc.Tuan.AllClientService** - 外部服务客户端封装
  - MallService（商城服务）
  - EnterpriseServiceClient（企微服务）
  - ClientUserService（用户服务）
  - TuanRabbitMQClient（消息队列客户端）
- **Mc.Tuan.Util** - 工具类库
  - IOCRegister（依赖注入注册）
  - ObjectFactory（对象工厂）
  - Cache（缓存工具）
- **Mc.Tuan.Config** - 配置管理
  - ConfigContainer（配置容器）
- **Mc.Tuan.TaskLib** - 任务库
  - RabbitMQ任务存储
  - 任务抽象接口
- **Mc.Tuan.Entity** - 实体模型
- **Mc.Tuan.Enum** - 枚举定义

### Mc.Market.Client - 营销中心客户端

**位置**: `source/Mc.Market.Client/`

**职责**: 封装营销中心服务的调用

**主要功能**:
- 营销活动调用
- 优惠券调用
- 数据统计调用

---

## 系统架构图

```mermaid
graph TB
    subgraph "客户端层"
        MP[微信小程序<br/>Mc.Tuan.MP]
        ClientApp[B端管理<br/>Mc.Tuan.ClientApp]
    end
    
    subgraph "API网关层"
        API[API服务<br/>Mc.Tuan.API.HostWeb]
        RPC[RPC服务<br/>Mc.Tuan.Service.HostWeb]
    end
    
    subgraph "服务层"
        APIsvc[API服务<br/>Mc.Tuan.API]
    end
    
    subgraph "后台任务层"
        JOB[后台任务<br/>Mc.Tuan.Job]
    end
    
    subgraph "数据层"
        MongoDB[(MongoDB)]
        Redis[(Redis)]
        RabbitMQ[(RabbitMQ)]
    end
    
    subgraph "外部服务"
        PayCenter[支付中心]
        CouponCenter[优惠券中心]
        MarketCenter[营销中心]
        MallService[商城服务]
    end
    
    subgraph "共享组件"
        Shared[共享库<br/>Mc.Tuan.Shared]
        MarketClient[营销客户端<br/>Mc.Market.Client]
    end
    
    MP --> API
    ClientApp --> API
    API --> APIsvc
    RPC --> APIsvc
    APIsvc --> MongoDB
    APIsvc --> Redis
    APIsvc --> RabbitMQ
    JOB --> MongoDB
    JOB --> RabbitMQ
    APIsvc --> Shared
    JOB --> Shared
    APIsvc --> PayCenter
    APIsvc --> CouponCenter
    APIsvc --> MarketClient
    MarketClient --> MarketCenter
    Shared --> MallService
```

---

## 服务依赖关系

### API服务依赖
- MongoDB（数据存储）
- Redis（缓存）
- RabbitMQ（消息队列）
- 支付中心
- 优惠券中心
- 营销中心客户端
- 商城服务

### MP服务依赖
- MongoDB（数据存储）
- Redis（缓存）
- RabbitMQ（消息队列）
- 微信小程序API
- 支付中心
- 优惠券中心
- 用户中心

### Job服务依赖
- MongoDB（数据存储）
- RabbitMQ（消息队列）
- 共享库
- API服务

### ClientApp服务依赖
- MongoDB（数据存储）
- RPC服务
- Redis（缓存）

### RPC服务依赖
- MongoDB（数据存储）
- 支付中心
- 优惠券中心
- 营销中心
- 商城服务
- RabbitMQ（消息队列）

---

## 开发指南

### 环境配置

所有项目使用 `appsettings.json` 进行配置，支持多环境：
- `appsettings.json` - 默认配置
- `appsettings.Development.json` - 开发环境
- `appsettings.test.json` - 测试环境
- `appsettings.product.json` - 生产环境

### 依赖注入

使用 `Mc.Tuan.Util.IOC` 组件进行依赖注入管理：
- `IOCRegister` - 服务注册
- `DependencyRegistor` - 自动依赖注册
- `ObjectFactory` - 对象工厂

### 日志记录

所有项目使用 NLog 进行日志记录：
- 配置文件：`NLog.config`
- 日志级别：Debug、Info、Warn、Error
- 日志输出：控制台 + 文件

### 异常处理

统一使用自定义异常和全局异常过滤器：
- `McErrorFilterAttribute` - 错误过滤
- `CustomException` - 自定义异常
- 统一的错误响应格式

---

## 数据库设计

### MongoDB集合
- 团购相关：Tuan、TuanActivity、TuanRule
- 订单相关：Order、OrderPay、OrderRefund
- 用户相关：User、UserSession
- 企业相关：Enterprise、EnterpriseConfig
- 营销相关：Coupon、ShareDetail

### Redis缓存
- 用户会话
- 团购商品信息
- 配置信息
- 热点数据

---

## 外部服务集成

### 支付中心
- 支付接口调用
- 退款接口调用
- 资金解冻
- 支付回调处理

### 优惠券中心
- 优惠券发放
- 优惠券核销
- 优惠券查询
- 优惠券规则

### 营销中心
- 营销活动管理
- 数据统计分析
- CVR查询

### 商城服务
- 商城信息查询
- 商户信息管理
- 用户信息查询

---

## 消息队列使用

### RabbitMQ队列
- **TuanCouponRule** - 团购优惠券规则
- **OrderShareProfit** - 订单分润结果
- **FundUnFreeze** - 资金解冻结果
- **UseCoupon** - 优惠券使用
- **TraceLogs** - 链路追踪日志

### 消息处理规范
- 消息幂等性保证
- 死信队列处理
- 消息重试机制
- 消息确认机制

---

## 部署架构

### 服务部署
- **Mc.Tuan.API.HostWeb** - 独立部署，支持多实例
- **Mc.Tuan.Service.HostWeb** - 独立部署，支持多实例
- **Mc.Tuan.MP.WebSite** - 独立部署，支持多实例
- **Mc.Tuan.ClientApp.WebSite** - 独立部署
- **Mc.Tuan.Job.Host** - 独立部署，需考虑分布式锁

### 基础设施
- MongoDB集群（主从/分片）
- Redis集群
- RabbitMQ集群

---

## 监控和运维

### 日志管理
- NLog统一日志框架
- 日志文件按日期归档
- 日志级别动态调整
- 链路追踪日志

### 监控指标
- 服务健康状态
- API响应时间
- 数据库查询性能
- 消息队列积压
- 系统资源使用率

### 告警机制
- 异常告警
- 性能告警
- 服务不可用告警
- 消息队列积压告警

---

## 开发规范速查

### 命名规范
- 控制器：`XXXController`
- 服务：`XXXService`
- 仓储：`XXXRepository`
- DTO：`Request`/`Response`后缀
- 实体：业务名词

### 代码组织
- Controller → Service → Repository → Database
- 业务逻辑在Service层
- 数据访问在Repository层
- DTO在ContractModel层

### 最佳实践
- 使用异步方法
- 合理使用缓存
- 参数验证
- 异常处理
- 日志记录
- 单元测试

---

## 常见问题

### 如何快速开始？
1. 阅读 [Mc.Tuan.API.rules](Mc.Tuan.API.rules) 了解核心服务
2. 查看相关项目的源代码
3. 运行项目并使用开发者接口测试

### 如何添加新功能？
1. 确定功能属于哪个项目
2. 阅读该项目对应的rules文件
3. 遵循项目规范进行开发
4. 编写单元测试
5. 更新文档

### 如何调试跨服务调用？
1. 启用链路追踪
2. 查看NLog日志
3. 使用开发者接口
4. 检查RPC调用链

---

## 相关文档索引

- [Mc.Tuan.API.rules](Mc.Tuan.API.rules) - API服务详细规范
- [Mc.Tuan.Job.rules](Mc.Tuan.Job.rules) - 后台任务详细规范
- [Mc.Tuan.MP.rules](Mc.Tuan.MP.rules) - 微信小程序详细规范
- [Mc.Tuan.ClientApp.rules](Mc.Tuan.ClientApp.rules) - 客户端应用详细规范
- [Mc.Tuan.Service.rules](Mc.Tuan.Service.rules) - RPC服务详细规范

---

## 更新日志

- 2026-02-20: 创建项目导航文档