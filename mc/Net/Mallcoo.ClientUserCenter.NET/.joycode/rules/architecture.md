# 用户中心项目架构规则

## 项目总览

本项目是 Mallcoo(猫酷)用户中心系统，基于 .NET 6 构建，采用微服务架构。包含3个解决方案文件，8个可部署服务站点。

## 解决方案结构

```
source/
├── Mc.ClientUser.WebAPP/       # user.api - 移动端/小程序API (Mc.ClientUser.WebApp.sln)
├── Mc.ClientUser.MP/           # user.mp - 后台管理系统 (Mc.ClientUser.MP.sln)
├── Mc.ClientUser.Service/      # 核心服务层 (Mc.ClientUser.Service.sln)
├── Mc.ClientUser.Shared/       # 共享库
├── Mc.ClientUser.MP.Service/   # MP服务SDK
├── Mc.Consume.Service/         # 消费服务
├── Mc.Face.Service/            # 人脸服务
├── Mc.ClientUser.DouyinOP.Client/ # 抖音开放平台客户端
└── tests/                    # 独立跨层组合测试，按测试项目单独执行
```

## 测试项目归属

- `Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi.Tests`：小程序/H5 API 响应规则，直接引用 WebApi，按 csproj 单独运行；不引用 Service 实现，不连接真实数据库、Redis或OP。
- `Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests`：MP 页面与保存编排测试，通知使用替身，不引用 `Mc.ClientUser.Service` 或 `Mc.ClientUser.ThirdPartAgentOnline` 实现。
- `Mc.ClientUser.Service/Mc.ClientUser.Service.Tests`：Service 与其第三方通知实现测试，直接引用 Service，通过既有依赖访问 ThirdPartAgentOnline；加入 `Mc.ClientUser.Service.sln`。
- `tests/Mc.ClientUser.Integration.Tests`：跨层业务流程组合测试，直接引用 MP.Business 与 Service，不引用 MP.WebSite 或其他测试项目；按 csproj 单独执行。当前支付宝用例以替身隔离数据库和 OP，不验证真实 RPC 网络与支付宝组件。
- `Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests`：公共规则测试。

测试运行命令见 `source/tests/README.md`。

## 服务站点映射

| 服务名 | 项目 | 核心职责 |
|--------|------|----------|
| user.api | Mallcoo.ClientUser.WebApi.csproj | 为小程序/H5提供API接口 |
| user.mp | Mc.ClientUser.MP.WebSite.csproj | 用户中心后台管理(MVC+cshtml) |
| user.service | Mc.ClientUser.Service.HostWeb.csproj | 核心服务，提供用户和积分基础能力 |
| userhangfire.service | Mc.ClientUser.MallCardSNSService.HostApi.csproj | 处理MallCardUpdateTask和MallCardSNSTask |
| ts-usercenter.service | Mc.ClientUser.TaskService.WebApi.csproj | 异步任务处理(tsp调度) |
| ts-usercenter-crmevent.service | Mc.ClientUser.CRMEventBusTaskService.WebApi.csproj | CRM事件总线任务处理 |
| syncopencard.task | Mc.ClientUser.TaskService.Worker.csproj | 异步开卡服务(处理AddMember表) |
| syncmember.task | Mc.ClientUser.SyncMemberService.Worker.csproj | 触发CRM2.0/CRM3.0订阅 |

## 分层架构

```
┌─────────────────────────────────────────────────┐
│  5.ServiceHost / 6.TaskService (可部署项目)       │
├─────────────────────────────────────────────────┤
│  4.Service (服务层 - 静态类)                      │
├─────────────────────────────────────────────────┤
│  3.Business (业务逻辑层)                          │
├─────────────────────────────────────────────────┤
│  2.DataAccess (Repository/Cache/MQ/ES)           │
├─────────────────────────────────────────────────┤
│  1.Entity / Enum                                  │
├─────────────────────────────────────────────────┤
│  0.Shared (Code/Util/ContractModel)              │
└─────────────────────────────────────────────────┘
```

## 技术栈

| 技术领域 | 选型 |
|----------|------|
| 运行时 | .NET 6.0 |
| 数据库 | MongoDB (主存储) |
| 搜索引擎 | Elasticsearch 7.x (NEST) |
| 缓存 | Redis (StackExchange.Redis via Raven.CacheClient) |
| 消息队列 | RabbitMQ (Raven.Message.RabbitMQ) |
| 服务通信 | HTTP RPC (Raven.Rpc.HttpProtocol) |
| 配置中心 | Apollo (Com.Ctrip.Framework.Apollo) |
| 日志 | NLog (JSON结构化日志) |
| 序列化 | MsgPack(RPC/缓存) + Newtonsoft.Json(API) |
| 分布式追踪 | Raven.Rpc.HttpProtocol.Tracing |
| 前端(MP) | jQuery 1.10.2 + Bootstrap 3 + Metronic主题 |
| 前端(Mobile) | Zepto/jQuery + WeUI |

## 内部框架依赖

| 框架 | 用途 |
|------|------|
| Mallcoo.AspNetCore.Mvc | ASP.NET Core MVC扩展 |
| Mallcoo.AspNetCore.MP | MP后台框架 |
| Mallcoo.AspNetCore.Mobile.Api | 移动端API框架 |
| MallCoo.Framework.MongoDB | MongoDB仓储基础框架 |
| Raven.Rpc.HttpProtocol | HTTP RPC通信 |
| Raven.CacheClient | Redis缓存客户端 |
| Raven.Message.RabbitMQ | RabbitMQ消息队列 |
| NEST.Repository | ES仓储基础框架 |
| Mallcoo.PMS.Client | 权限管理 |
| Mallcoo.Security | 加密安全 |

## 服务间调用关系

```
user.api (WebApi)
    ├── → user.service (via Mc.ClientUser.Service.Client NuGet)
    ├── → OP Service (via Mc.OPService.Client)
    └── → Mall Service (via Mc.Mall.Client)

user.mp (MP WebSite)
    ├── → user.service (via Mc.ClientUser.Service.Client NuGet)
    ├── → OP Service (via Mc.OPService.Client，3.1 图片预上传)
    ├── → 直接访问 MongoDB/ES (Repository层)
    └── → 第三方CRM (via ThirdPartAgent)

user.service (Service.HostWeb)
    ├── → MongoDB (Repository层)
    ├── → Redis (Cache层)
    ├── → RabbitMQ (MQ层)
    ├── → Elasticsearch (ESRepository层)
    ├── → CRM系统 (ThirdPartAgent)
    └── → Consume Service (via Mc.Consume.Service.Client)

syncopencard.task (TaskService.Worker)
    └── → CRM系统 (异步开卡)

ts-usercenter.service (TaskService.WebApi)
    └── → user.service (内部调用)

ts-usercenter-crmevent.service (CRMEventBusTaskService.WebApi)
    └── → user.service / CRM系统 (事件处理)
```

## 配置管理

- 基础配置: `appsettings.json`
- 环境配置: `appsettings.{Environment}.json` (Development/test/product)
- 动态配置: Apollo配置中心
- 遗留配置: `ConfigurationManager.AppSettings[]` (通过SystemWebAdapters兼容)
- 日志配置: `NLog.config`

## 内部NuGet包

以下项目会打包为NuGet供其他服务引用:
- `Mc.ClientUser.Service.Client` - 用户中心服务SDK
- `Mc.ClientUser.Service.ContractModel` - 服务契约模型
- `Mc.ClientUser.Enum` - 枚举定义
- `Mc.ClientUser.Code` - 状态码定义
- `Mc.Consume.Service.Client` - 消费服务SDK

## 开发注意事项

1. 本项目无Entity Framework，所有数据访问均通过MongoDB驱动+自定义Repository
2. Service层(如UserService)是**静态类**，这是历史遗留模式
3. Repository通过`RepositoryContainer.Resolve<T>()`获取(ServiceLocator模式)
4. 多个Controller使用`partial class`拆分到多个文件
5. 不要引入新的ORM框架，保持与现有MongoDB Repository模式一致
6. 服务间通信统一使用RpcHttpClient，不要引入gRPC或其他RPC框架

## 风控体系架构

本项目包含三套并行运行的风控机制，互不干扰：

| 机制 | 用途 | 核心类 | 超时 | 触发方式 |
|------|------|--------|------|----------|
| 用户黑名单 | 老版用户风险拦截（冻结/黑名单/禁止号段） | `UserRiskControlUtil` / `UserRiskControlAttribute` / `UserRiskControlClient` | 1s | Filter + Service显式调用 |
| 铜盾(TongDun) | 设备指纹风控（注册/登录） | `TDIdentifyUtil` / `TDIdentifyClient` | 1s | Service显式调用 |
| 风控中心 | 分级处置（通过/验证码/拦截/不自动登录） | `RiskDispositionService` / `RiskCenterClient` / `RiskCenterAttribute` | 2s | `UseRiskControl`标志位 + Service内部调用 |

### 风控中心（RiskCenter）架构

**目录结构（WebApi项目 `Mallcoo.ClientUser.WebApi/`）：**
```
RiskCenter/
├── RiskDispositionService.cs   # 核心处置服务（对应Java RiskDispositionService）
├── RiskCenterClient.cs         # HTTP客户端（调风控中心 /api/risk/query）
├── RiskCenterCache.cs          # Redis缓存（风控上下文）
├── RiskCenterMQPublisher.cs    # MQ发布（处置结果回传）
└── RiskCenterException.cs      # 风控异常类
Filters/
└── RiskCenterAttribute.cs      # 标识用空Filter
Models/
└── RiskRequestModels.cs        # _Risk接口请求模型
```

**跨项目分布：**
- `Mc.ClientUser.API.ContractModel/RiskCenter/Model/` — 7个DTO（跨项目共享）
- `Mc.ClientUser.API.Business/Cache/` — `RiskCenterCacheBase` + `RiskCenterCacheHelper`（Redis基础类）
- `Mc.ClientUser.MQ/` — `MQClientRiskCenter`（独立MQ客户端）

### 风控中心核心流程

```
HTTP请求(_Risk接口)
  └─ Controller设置 request.UseRiskControl=true → 委托原方法
       └─ Service内部判断 UseRiskControl
            ├─ [是] 调 RiskDispositionService.CheckRiskV2()
            │    ├─ Redis查上下文 → [有] 验证码核验 → MQ回传
            │    └─ [无] 拉处置配置 → 检查开关/时间范围 → 调风控中心HTTP
            │         → 匹配处置规则 → Redis存上下文 → MQ回传
            ├─ [否] 跳过风控中心（仅走老版黑名单）
            └─ [成功] NotifyAllowed() → MQ通知放行 + 清Redis
```

### 关键设计决策

1. **三层风控并存**：风控中心与老版黑名单、铜盾完全独立，不修改原有任何风控逻辑
2. **降级放行**：风控中心HTTP异常/超时/返回异常时，直接放行，不影响主业务
3. **Redis状态机**：10分钟TTL上下文，同一手机号在多次请求间复用businessId，已有key时保留剩余TTL不续期
4. **MQ异步回传**：所有处置结果（通过/验证/拦截/放行）异步通知风控中心
5. **_Risk接口模式**：新增`_Risk`后缀接口，设置`UseRiskControl=true`标志位后委托原方法，原接口不受影响
