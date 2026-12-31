# 团购系统（mallcoo.tuan.net）架构说明

> 文档日期：2026-12-24
> 代码基线：`dev_phil_doc` 分支，提交 `0974824`
> 适用范围：`source/` 下全部 .NET 6 项目
> 口径说明：本文以当前代码为准。`rules/` 目录中的历史描述与代码不一致时（例如把 MP 描述为"微信小程序服务"），以代码和本文为准。

## 1. 系统概览

`mallcoo.tuan.net` 是猫酷商业体系中的团购子系统，承接团购商品、拼团、下单支付、退款、卡券发放与核销、分润、营销活动、消息提醒和运营导出等业务。

仓库是 .NET 6 的微服务单仓（monorepo），没有根解决方案，`source/` 下按可部署范围拆成 4 个 `.sln`，对应 5 个宿主进程：

- 面向 C 端的团购 REST API
- 面向 B 端运营人员的团购管理后台
- 面向内部系统的 RPC 服务
- C 端 H5 页面壳
- 后台任务与消息消费者

核心技术与基础设施：

| 类别 | 选型 |
| --- | --- |
| Web 框架 | ASP.NET Core 6 + Mallcoo 基础框架（`Mallcoo.AspNetCore.Mobile.Api` / `MP` / `Mobile.Web`） |
| JSON | Newtonsoft.Json，字段原样输出（保留 PascalCase） |
| 关系库 | MySQL（订单、退款），Dapper + Entity Framework Core 两种访问方式 |
| 文档库 | MongoDB（团购、活动、配置、任务） |
| 缓存 | Redis（StackExchange.Redis） |
| 消息 | RabbitMQ（任务泵主要走 Mongo，MQ 主要用于外部事件订阅） |
| 调度 | Quartz.NET + 自研 Mongo 任务队列（`Mc.Tuan.TaskLib`） |
| RPC | Raven.Rpc.HttpProtocol（HTTP + JSON），统一链路追踪 |
| 日志/追踪 | NLog；TraceId 经 Kafka 写入 `kafka_tracelog` |

## 2. 部署单元

| 宿主 | 所属解决方案 | 职责 | 本地端口 | 备注 |
| --- | --- | --- | --- | --- |
| `Mc.Tuan.API.HostWeb` | `Mc.Tuan.API.sln` | C 端团购 REST API：列表、详情、下单、支付、退款、提醒、统计、企业配置 | 5101（各环境 `serviceAddress` 均为 9013） | 测试环境前端按 `m-t.mallcoo.cn/api/tuan/` 调用，生产环境直连 `tuanapi.mallcoo.cn`（见 ClientApp 各环境 `SiteDomain_API`）；CORS：测试 `m-t`/`mp-t`，生产 `m`/`mp` |
| `Mc.Tuan.Service.HostWeb` | `Mc.Tuan.API.sln` | 内部 RPC 服务：供商城、营销等内部系统查询团购/订单，另含 Dev 运维修复接口 | 5115 | 路由 `{controller}/{action}`，无统一鉴权，依赖内网隔离 |
| `Mc.Tuan.MP.WebSite` | `Mc.Tuan.MP.sln` | B 端团购运营后台：Razor 页面 + AJAX API，管理团购、订单、退款、分润、企业配置 | 5054 | 生产域名 `tuan.mp.mallcoo.cn`，测试 `tuan.mp-t.mallcoo.cn`；`SystemName = 团购后台` |
| `Mc.Tuan.ClientApp.WebSite` | `Mc.Tuan.ClientApp.sln` | C 端 H5 页面壳：团购频道、详情、下单、订单页，页面 JS 调 REST API | 5288 | 路由带商场 ID：`{mid}/{controller}/{action}`；不直接访问数据库 |
| `Mc.Tuan.Job.Host` | `Mc.Tuan.Job.sln` | 后台任务：Mongo 任务泵、Quartz 定时任务、RabbitMQ 消费者 | 无业务入口 | 独立部署，多实例时需关注任务抢占与幂等 |

补充：`source/Mc.Tuan.API/Mc.Tuan.API.Host/` 只有一个空的 `.csproj`，未加入任何解决方案，属于历史遗留目录，不要据此理解部署结构。

## 3. 仓库结构

```
mallcoo.tuan.net/
├── CLAUDE.md                     # 面向编码助手的仓库约定（启动流程、DI、双库等）
├── docs/                         # 架构与变更文档
│   ├── architecture.md           # 本文
│   └── changes/                  # 按需求/日期归档的变更说明
├── rules/                        # 历史项目规则（中文），rules-main.md 为索引
├── exclude/                      # 工具排除清单，非源码
└── source/
    ├── Mc.Tuan.API.sln           # 主解决方案：REST/RPC 宿主 + 核心分层 + 全部共享库
    ├── Mc.Tuan.MP.sln            # B 端后台及其 Business/Repository
    ├── Mc.Tuan.Job.sln           # 后台任务宿主与任务实现
    ├── Mc.Tuan.ClientApp.sln     # C 端 H5 页面壳
    ├── Mc.Tuan.API.HostWeb/      # C 端 REST 宿主
    ├── Mc.Tuan.Service.HostWeb/  # 内部 RPC 宿主
    ├── Mc.Tuan.API/
    │   ├── Mc.Tuan.API/          # Controller、过滤器、守护任务入口
    │   ├── Mc.Tuan.API.ContractModel/  # REST 请求/响应 DTO
    │   ├── Mc.Tuan.Service/      # 核心业务服务
    │   ├── Mc.Tuan.Repository/   # 核心数据访问
    │   ├── Mc.Tuan.Service.Host/ # RPC Controller
    │   └── Mc.Tuan.Service.Client/     # 供其他系统引用的 RPC 客户端 SDK
    ├── Mc.Tuan.MP/
    │   ├── Mc.Tuan.MP.WebSite/   # B 端页面 + AJAX API 宿主
    │   ├── Mc.Tuan.MP.Business/  # B 端业务逻辑
    │   └── Mc.Tuan.MP.Repository/# B 端数据访问
    ├── Mc.Tuan.MP.ContracModel/  # B 端契约模型（目录名历史拼写为 Contrac）
    ├── Mc.Tuan.Job/
    │   ├── Mc.Tuan.Job/          # 任务实现、MQ 订阅、导出 Provider
    │   └── Mc.Tuan.Job.Host/     # Job 宿主、Quartz 配置
    ├── Mc.Tuan.ClientApp/
    │   └── Mc.Tuan.ClientApp.WebSite/  # C 端 Razor 页面与静态资源
    ├── Mc.Tuan.Shared/           # 共享库（实体、枚举、配置、仓储基类、任务库等）
    └── Mc.Market.Client/         # 营销中心 RPC 客户端
```

## 4. 解决方案划分

| 解决方案 | 包含内容 | 说明 |
| --- | --- | --- |
| `Mc.Tuan.API.sln` | `API.HostWeb`、`Service.HostWeb`、`Mc.Tuan.API`、`ContractModel`、`Service`、`Repository`、`Service.Host`、`Service.Client`、`Mc.Market.Client`、全部 `Mc.Tuan.Shared/*` | "主"解决方案，共享库改动通常在这里编译验证 |
| `Mc.Tuan.MP.sln` | `MP.WebSite`、`MP.Business`、`MP.Repository`、`MP.ContracModel`、共享库 | B 端后台独立一套 Business/Repository |
| `Mc.Tuan.Job.sln` | `Job.Host`、`Job`、`Mc.Tuan.Service`、`Mc.Tuan.Repository`、共享库 | 复用核心 Service/Repository，因此 Job 能直接执行订单、退款、分润等逻辑 |
| `Mc.Tuan.ClientApp.sln` | `ClientApp.WebSite` | 纯页面壳，仅引用 `Mallcoo.AspNetCore.Mobile.Web` 等包，无领域项目引用 |

构建时按解决方案分别执行，不要试图在 `source/` 根目录一次构建全部工程。

## 5. 运行时架构

```
C 端 H5（ClientApp.WebSite）              B 端团购后台（MP.WebSite）
  页面 JS ── SiteDomain_API ─┐                 Razor 页面 + AJAX /api/*
                           ▼                            │
              Mc.Tuan.API.HostWeb (REST)     Mc.Tuan.MP.WebSite
              Controller → Service           Controller → Business
                           │                            │
                           ▼                            ▼
              Mc.Tuan.Repository             Mc.Tuan.MP.Repository
                           │                            │
                           └──────────┬─────────────────┘
                                      ▼
                     MongoDB(Tuan) · MySQL(tuan) · Redis

其他内部系统 ── Raven.Rpc ──▶ Mc.Tuan.Service.HostWeb
                                  Controller → Service → Repository → 同上存储

API / Service / MP ── TaskCenter.CreateTask ──▶ MongoDB 任务集合
                                          │ 轮询（MongoDbJob）
                                          ▼
                                   Mc.Tuan.Job.Host
                                          ▲
支付中心 / 卡券中心 ── RabbitMQ ───────────┘
```

可以概括为三条主链路：

1. **C 端读写链路**：H5/小程序页面 → REST API 宿主 → 核心 Service → Repository → Mongo/MySQL，Redis 承担列表缓存、库存限流和用户 Token。
2. **B 端运营链路**：团购后台页面 → MP 宿主 → MP Business → MP Repository → 同一套 Mongo/MySQL。
3. **异步链路**：API/Service/MP 只负责把任务写入 Mongo，Job 轮询执行；支付、卡券等外部系统的结果通过 RabbitMQ 推给 Job。

## 6. 分层与依赖规则

### 6.1 核心 REST/RPC（API 主线）

调用方向固定为：

```
Controller（Mc.Tuan.API / Mc.Tuan.Service.Host）
    → Service 接口（Mc.Tuan.Service/Abstract）
        → Service 实现（Mc.Tuan.Service）
            → Repository 接口（Mc.Tuan.Repository/Abstract）
                → Repository 实现（Mc.Tuan.Repository）
                    → MongoDB / MySQL
```

- Controller 只做参数接收、鉴权标记、调用 Service、组装响应；业务逻辑不写在 Controller。
- Service、Repository 的接口统一放在各自项目的 `Abstract/` 目录，命名 `I*.cs`。
- REST 出入参放在 `Mc.Tuan.API.ContractModel`，按业务域分子目录（`TuanList`、`TuanDetail`、`Order`、`Refund`、`Coupon` 等）。
- 实体、枚举、常量分别位于 `Mc.Tuan.Entity`、`Mc.Tuan.Enum`、`Mc.Tuan.Const`，由 API 与 MP 共用。
- 典型服务：`TuanService`（团购维护）、`TuanQueryService`（查询）、`OrderPayService`（下单/支付）、`OrderRefundService`（退款）、`OrderCommonService`（发券/公共流程）、`TuanActivityService`（活动）、`TuanMarketService`（营销）、`TuanRateLimiterService`（库存限流）、`UserRiskService`（风控）。

### 6.2 B 端后台（MP）

MP 是一条**并行的**分层栈，不复用核心 `Mc.Tuan.Service` / `Mc.Tuan.Repository`：

```
MP.WebSite Controller（页面 + api/[controller]/[action]）
    → MP.Business
        → MP.Repository
            → MongoDB / MySQL
```

- `MP.WebSite/Controllers` 是 Razor 页面控制器，`MP.WebSite/Controllers/Api` 是页面 AJAX 调用的 API。
- 页面控制器继承 `BaseController`（`[CheckLogin]` + `[Basic]`），接口继承 `BasicApiController`（`[CheckLoginAPI]`），具体动作再用 `[CheckPermission(TuanPermissionList.xxx)]` 做权限点校验。
- MP 与核心 API 操作同一套数据库，但代码各自维护。修改数据结构或状态枚举时，两侧都要检查。

### 6.3 C 端 H5（ClientApp）

`Mc.Tuan.ClientApp.WebSite` 只负责渲染页面和静态资源，`wwwroot/assets/js` 中的脚本直接调用 `SiteDomain_API` 指向的 REST API；测试环境为 `//m{env}.mallcoo.cn/api/tuan/`，生产环境为 `//tuanapi{env}.mallcoo.cn/`。它不引用 `Mc.Tuan.Service`、`Mc.Tuan.Repository`，也不连接数据库，是典型的"薄前端"。

### 6.4 后台任务（Job）

- `Mc.Tuan.Job` 存放任务实现：`MessageSendJob`、`ExportTaskJob`、`DbJobs/MongoDbJob`、`MqJobService/*`、导出 Provider、脱敏工具等。
- `Mc.Tuan.Job.Host` 只负责宿主：`Program.cs` 建 Host、注册 DI、启动 `Worker`；`Boot.cs` 启动 Quartz、任务泵和 MQ 订阅；`quartz_jobs.xml` 声明 Quartz 任务。
- Job 复用 `Mc.Tuan.Service` / `Mc.Tuan.Repository`，因此订单、退款、分润等核心逻辑只有一份实现。

### 6.5 共享库

| 项目 | 作用 |
| --- | --- |
| `Mc.Tuan.Entity` | 实体、DTO、视图模型、任务模型（`Tuan`、`Order`、`Share`、`Enterprise`、`Market`、`Statistics` 等子目录） |
| `Mc.Tuan.Enum` | 业务枚举（订单状态、退款状态、团购状态、权限点等） |
| `Mc.Tuan.Config` | 配置静态门面 `ConfigContainer` |
| `Mc.Tuan.Const` | 常量与缓存 Key |
| `Mc.Tuan.Code` | 公共返回码 |
| `Mc.Tuan.Util` | `GlobalAppContext`、`IOCRegister`、`GlobalConfigContainer`、日志、缓存、RabbitMQ 封装 |
| `Mc.Tuan.BaseRepository` | Mongo 基类、Dapper/MySQL 连接工厂、EF Core 上下文 |
| `Mc.Tuan.TaskLib` | 任务抽象、`TaskBoot` / `TaskCenter` / `TaskConstant` |
| `Mc.Tuan.TaskLib.Storage` | 任务存储实现（Mongo / Mongo+MQ） |
| `Mc.Tuan.AllClientService` | 用户、支付、卡券、商城、会员、消息、PMS、企微等外部服务封装 |

## 7. 宿主启动流程

三个 Web 宿主（API、Service、MP）的 `Program.cs` 结构基本一致，以 `source/Mc.Tuan.API.HostWeb/Program.cs` 为范本；ClientApp 更简化，Job 使用 Generic Host：

1. `ConfigureMallcooMvcHosting(...)`：启用猫酷基础框架、最小线程、心跳日志、Body/Form 绑定；关闭框架自带的异常过滤器（`EnableExceptionFilter = false`）。
2. `AddControllers(...)`：注册 `McErrorFilterAttribute`、`GlobalExceptionFilter`；`SuppressModelStateInvalidFilter = true`，兼容旧接口"非法枚举值不自动 400"的行为。
3. Newtonsoft.Json 统一配置：`yyyy-MM-dd HH:mm:ss`、忽略空值、`DefaultContractResolver` 保持字段大小写。
4. `IOCRegister.InitIOCRegister(services, configuration)`：读取 `appsettings.json` 的 `Dependency` 数组，扫描程序集并注册带 `[DependencyIoc]` 的类。
5. 注册单例：`TaskBoot`、`TaskCenter`、`TaskRepository`、（部分宿主）`MQTaskStorage`、`IDistributedCache`（Redis）以及 `AllClientService` 中的外部服务客户端。
6. `GlobalAppContext.ServiceProvider = services.BuildServiceProvider()`：建立全局服务定位器。
7. `GlobalConfigContainerUtil.Init(configuration.Get<GlobalConfigContainer>())`：把配置绑定到全局容器。
8. 初始化外部 RPC 客户端：每个客户端用 `RpcHttpClient` + `RegistTracing` 静态 `Init`，之后全进程共享。
9. 初始化缓存：`TradeCache.Init(new TradeCacheConfig { Region = "tuan" })`。
10. 构建管道：`UseMallcooMvcHandler` → `UseRouting` → `UseCors` → `UseAuthorization` → `MapControllers`。

Job 宿主以 `Host.CreateDefaultBuilder` + `ConfigureMallcooHosting` + `Worker` 为主，只挂最小 Web 管道用于框架处理器；`Boot.Start()` 中启动 Quartz、Mongo 任务泵和 MQ 订阅。

## 8. 依赖注入约定

本项目**不是**常见的 `services.AddScoped<IFoo, Foo>()` 写法，而是约定式注册：

```csharp
[DependencyIoc(typeof(ITuanRepository))]
public class TuanRepository : BaseRepository_Mongo<TuanOffer, long>, ITuanRepository
{
}
```

- `IOCRegister` 只扫描 `appsettings.json` 中 `Dependency` 列出的程序集。API 宿主典型配置为：

  ```json
  "Dependency": [ "Mc.Tuan.Repository", "Mc.Tuan.Service", "Mc.Tuan.TaskLib.Storage" ]
  ```

- `DependencyRegistor` 将命中的实现注册为**单例**。
- 新增 Service/Repository 时必须同时满足两个条件：
  1. 实现类标注 `[DependencyIoc(typeof(I接口))]`；
  2. 实现类所在程序集出现在对应宿主的 `Dependency` 数组里。
- Controller 和部分老代码通过 `GlobalAppContext.ServiceProvider.GetRequiredService<T>()` 取依赖（服务定位器模式），构造函数注入并不普遍。
- 单例意味着实现类不要持有请求级可变状态；需要请求上下文时从 `HttpContextData` 等入口获取。

## 9. 数据存储

### 9.1 存储划分

| 存储 | 库/实例 | 主要数据 | 访问方式 |
| --- | --- | --- | --- |
| MongoDB | `Tuan`（配置节 `MongoDB_Tuan`） | 团购、分类、商品、活动、拼团、分润、订单扩展/日志、配置、任务集合 | `BaseRepository_Mongo<TEntity,TKey>` / `BaseSyncRepository`（`Mc.Tuan.BaseRepository/Mongo`） |
| MySQL | `tuan`（配置节 `TuanMySqlDB`） | 订单、订单明细、退款单、退款明细、部分公共数据 | API：Dapper + `AdoTypeHelper` + `ConnectionFactory`；MP：EF Core（`EFRepositoryBase`，`MySql.EntityFrameworkCore`） |
| Redis | `Tuan_Redis`（DB 4） | 团购列表缓存、库存限流、分布式缓存 | `TradeCache`、`RedisDistributedCache`、`StackExchange.Redis` |
| Redis | `UserTokenCache`（测试 0 / 生产 6） | C 端用户登录 Token | `Mc.ClientUser.Auth.CacheClient` |
| Kafka | `kafka_tracelog` | 链路追踪日志 | `Raven.Rpc.HttpProtocol.Tracing` / `Mallcoo.AspNetCore.Tracing` |
| RabbitMQ | `RabbitMq_Connection_String` 等 | 支付、卡券、规则变更事件 | `Raven.Message.RabbitMQ` 封装 |

要点：

- **订单/退款主表不在 MongoDB**：`Order`、`RefundOrder` 在 MySQL；`OrderRepository`（API）使用 Dapper + 手写 SQL，`RefundOrderRepository` 同理。MP 侧 `OrderRepository` 使用 EF Core 读取同一张 `order` 表。`OrderExtend`、`OrderRecord`、退款日志等扩展数据仍在 Mongo。
- Mongo 仓储的库名在基类中硬编码为 `Tuan`，连接串来自 `GlobalConfigContainerUtil.Instance().MongoDB_Tuan.ConnString`。
- 仓库中没有 SQL 脚本或 EF Migration，MySQL 表结构由外部 DBA/发布流程维护；改字段前要先确认线上表结构。
- `UserTokenCache.Database` 在测试环境是 `0`、生产环境是 `6`，`appsettings.json` 中有注释提醒，上线前必须核对，否则会出现"登录态串环境/读不到 Token"。
- 任务数据也保存在 Mongo：`TaskStorageConfig.Isolated = true` 的任务会写入以任务 Key 命名的集合（如 `tuan_deliverycoupon`），其余写入默认任务集合。

### 9.2 数据访问基类

| 基类 | 位置 | 用途 |
| --- | --- | --- |
| `BaseRepository_Mongo<TEntity,TKey>` | `Mc.Tuan.BaseRepository/Mongo/BaseRepository_Mongo.cs` | 异步 Mongo 仓储 |
| `BaseSyncRepository<TEntity,TKey>` | 同上 | 少量同步 Mongo 场景（如库存自增） |
| `BaseRepository_Mongo_Sync` | `Mongo/BaseRepository_Mongo_Sync.cs` | 同步仓储基类 |
| `ConnectionFactory` / `AdoTypeHelper` | `Mc.Tuan.BaseRepository/Ado` | Dapper + MySqlConnector，手写 SQL 与列名映射 |
| `EFRepositoryBase` / `EFContext` | `Mc.Tuan.BaseRepository/EntityFramework` | EF Core + `TuanMySqlDB`，主要被 MP 使用 |

## 10. 异步任务与消息

### 10.1 Mongo 任务队列（主任务泵）

这是本项目最核心的异步机制：

```
业务代码（Service/Repository）
    → TaskCenter.CreateTask(new TaskInfo { Key = TaskConstant.xxx, Id = ... })
        → MongoTaskStorage 写入 MongoDB
            → Job 宿主启动 MongoDbJob，轮询对应集合
                → TaskCenter.RunTask(task)
                    → 业务 Handler 执行（发券、退款、分润、关单等）
```

- 任务 Key 与重试/过期策略集中在 `Mc.Tuan.Shared/Mc.Tuan.TaskLib/TaskConstant.cs` 和 `TaskBoot.cs` 的 `Register(...)` 中。
- API/Service/MP 宿主启动 `TaskBoot` 后即可"投递任务"；实际执行发生在 Job 宿主。
- `Mc.Tuan.Job/Mc.Tuan.Job/DbJobs/MongoDbJob.cs` 按集合轮询，`Boot.cs` 中注册了约 20 个任务 Key，覆盖：发券、批量发券、订单过期、秒杀订单过期、退款冻结、退款解冻、库存回滚、限购回滚、拼团成团/失败、积分扣减/返还、活动订单回滚、分润、券状态查询等。
- 轮询间隔按任务类型配置（常见 10 秒 / 20 秒 / 30 秒），任务本身的重试间隔与过期时间由 `TaskBoot` 的 `TaskTimerConfig` 控制。

### 10.2 Quartz 定时任务

`Mc.Tuan.Job.Host/quartz_jobs.xml` 当前只启用了两个任务：

| 任务 | 作用 | 触发 |
| --- | --- | --- |
| `MessageSendJob` | 发送开团提醒 | SimpleTrigger，每秒检查，`SmartPolicy` |
| `ExportTaskJob` | 处理订单导出任务 | SimpleTrigger，每秒检查，`SmartPolicy` |

`MongoTaskJob`、`ExpireOrderTaskJob`、`DeliveryCouponTaskJob`、`AutomateMarketTaskJob` 等 Quartz 配置已被注释，对应逻辑由 10.1 的 Mongo 任务泵承担。新增 Quartz 任务时需要同时改 `quartz_jobs.xml` 和任务类，并在 `Boot`/DI 中确保可解析。

### 10.3 RabbitMQ 订阅

MQ 消费者全部位于 `Mc.Tuan.Job/Mc.Tuan.Job/MqJobService/`，由 `Boot.Start()` 统一 `Run()`：

| 消费者 | 交换机 | 路由键 | 队列 | 用途 |
| --- | --- | --- | --- | --- |
| `MQTuanCouponRuleJob` | `CouponCenter` | `CouponCenter.RuleChange` | `CouponCenter.RuleChange.TuanCouponRuleChange` | 卡券规则变更，刷新团购券规则 |
| `MqUseCouponSubJob` | `Coupon.Notify` | `Coupon.UseStatus` | `Coupon.UseStatus.Tuan` | 券核销/使用状态回调 |
| `MqOrderShareProfitResultSubJob` | `pay.profitsharing.result.notify` | `1` | `pay.profitsharing.result.notify.tuan` | 订单分润结果 |
| `MqFundUnFreezeResultSubJob` | `pay.finish.profitsharing.result.notify` | `1` | `pay.finish.profitsharing.result.notify.tuan` | 资金解冻/分润完结结果 |

注意：

- API 宿主已移除直接 RabbitMQ 初始化（见 `docs/changes/remove-msg-service-config.md` 及提交 `666f767`），业务侧只写 Mongo 任务，不再直接发 MQ。
- `Service.HostWeb` 仍保留 `TuanRabbitMQClient.Init(...)`，但当前代码中未发现实际发送调用，属于待清理的残留初始化。

## 11. 外部服务依赖

所有外部服务都通过 `RpcHttpClient` 以 HTTP + JSON 调用，客户端在宿主启动时静态 `Init`，并注册链路追踪。

| 配置节 | 客户端 | 用途 |
| --- | --- | --- |
| `Service_User` | `Mc.ClientUser.Service.Client.APIClient` | 用户信息、登录态 |
| `Service_MPAuth` | `Mc.MPUserIdentity.AuthService.Client` | B 端后台登录与权限 |
| `Service_PayCenter` | `Mc.PayCenter.Client.PayService` | 下单、支付、退款、资金解冻、分润 |
| `Service_Coupon_v2` | `Mc.Coupon.API.Client.V1.CouponAPIClient` | 卡券发放、核销、查询、规则 |
| `Service_Market` | `Mc.Market.Client.McMarketServiceClient` | 营销活动、CVR、自动化营销 |
| `Service_Common` | `Mc.Common.Service.Client.CommonServiceClient` | 公共基础数据 |
| `Service_Member` | `Mc.MemberPro.Service.Client.APIClient` | 付费会员权益 |
| `Service_Mall` / `MallService` | `Mc.Tuan.AllClientService.MallService` | 商场、商户基础信息 |
| `PMS_Service` | `Mallcoo.PMS.Client.APIClient` | 维保服务开通校验（维保拼团、付费会员等） |
| `Enterprise_Service` | `Mc.Tuan.AllClientService.EnterpriseServiceClient` | 企业微信 |
| `Service_MsgCenter2` | `Mc.MessageCenter2.Client.Std.MessageService` | 消息中心 2.0（1.0 的配置与初始化已移除） |

约定：新增外部依赖时，在宿主 `Program.cs` 初始化静态客户端，并在 `Mc.Tuan.AllClientService` 中提供统一封装，避免业务代码直接 new `RpcHttpClient`。

## 12. 配置与环境

### 12.1 配置文件

每个 Web/Job 宿主都有：

- `appsettings.json`（测试环境默认值）
- `appsettings.Development.json`
- `appsettings.test.json`
- `appsettings.product.json`

绑定链路：

- 强类型根对象：`GlobalConfigContainer`（`Mc.Tuan.Util/ConfigUtil/GlobalConfigContainer.cs`），通过 `GlobalConfigContainerUtil.Init(...)` 初始化后全局读取。
- 静态门面：`ConfigContainer`（`Mc.Tuan.Config`），业务代码常用 `ConfigContainer.Service_PayCenter` 这类属性。
- Web 宿主另有 `WebConfig`（MP、ClientApp），从 `Mallcoo.AspNetCore.ConfigurationManager.AppSettings` 读取页面级配置。

### 12.2 关键配置项

| 配置项 | 说明 |
| --- | --- |
| `MongoDB_Tuan` | Mongo 库名与连接串（库名固定 `Tuan`） |
| `TuanMySqlDB` | MySQL 连接串（库 `tuan`，订单/退款） |
| `Tuan_Redis` / `Tuan_RedisDB` | 业务 Redis 与 DB（默认 4） |
| `UserTokenCache` | C 端 Token Redis；注意 Database 测试 0 / 生产 6 |
| `Dependency` | 约定式 DI 的程序集清单 |
| `Tracing` | SystemID / SystemName / Environment（0 测试、1 预发布、2 正式） |
| `Service_*` | 各外部服务地址 |
| `RabbitMq_Connection_String` | Job/Service 的 MQ 连接 |
| `kafka_tracelog` | 链路追踪 Kafka |
| `CorsUrls` | API 允许的跨域来源 |

### 12.3 环境差异

- 测试环境地址普遍带 `-t` / `stand` 标记（如 `*.service-t.mallcoo.cn`、`master-t.*`）。
- 生产环境配置通常不带 `-t`；Redis `UserTokenCache.Database` 从 0 变为 6。
- `siteAddress` / `serviceAddress`、CORS 白名单、回调 URL（`OrderDetailUrl`、`PayResultUrl`）都按环境区分，发布前逐项核对。
- 配置文件中存在明文连接串与密码，属于历史遗留，本文不复制具体值；新增配置应走发布系统的配置管理。

## 13. 请求与返回约定

### 13.1 路由

| 宿主 | 路由形态 | 示例 |
| --- | --- | --- |
| API | `{controller}/{action}`（`BaseApiController` 上 `[Route("[controller]/[action]")]`） | `Tuan/List`、`Order/CreateNew`、`Refund/Apply` |
| Service | `{controller}/{action}` | `Tuan/GetTuan`、`Order/CouponExpiredNotify` |
| MP 页面 | `{controller=Home}/{action=Index}/{id?}` | `Tuan/TuanList`、`Order/OrderList` |
| MP API | `api/{controller}/{action}` | `api/TuanApi/GetTuanListByIds` |
| ClientApp | `{mid}/{controller=Home}/{action=Index}/{id?}`，另有 `test/invoke` | `/{mallId}/Tuan/Detail` |

### 13.2 鉴权

- C 端 REST：动作上标注 `[CheckUserToken]`，由 `Mc.Mobile.API.Util.Filters` 解析用户 Token（`UserTokenCache` Redis）。
- B 端后台：页面 `[CheckLogin]` + `[Basic]`，API `[CheckLoginAPI]`，权限点 `[CheckPermission(TuanPermissionList.xxx)]`，身份来自 `Service_MPAuth`。
- C 端 H5：`[ThirdPlatformAuthID]`（`Mc.Mobile.WebSite.Util.Filters`）。
- RPC 服务与 `Test`/`Dev` 运维接口没有统一鉴权，只能部署在内网，不能直接暴露公网。

### 13.3 JSON 与统一响应

- 日期格式：`yyyy-MM-dd HH:mm:ss`。
- 空值：`NullValueHandling.Ignore`。
- 字段大小写：`DefaultContractResolver`，**不做 camelCase 转换**，C# 属性名即 JSON 字段名；改 DTO 属性名等于改接口契约。
- 统一包装：`Mc.Tuan.API.ContractModel.ResponseModel<T>` 序列化为：

  ```json
  { "m": 1, "e": "成功", "d": { } }
  ```

  其中 `m = 1` 表示成功；部分老接口仍使用 `Code` / `Message` / `Data` 命名，改造时需兼容前端。
- 异常：业务层直接抛异常，`McErrorFilterAttribute` + `GlobalExceptionFilter` 统一转成错误响应；不要重复添加框架异常过滤器。
- 参数校验：`SuppressModelStateInvalidFilter = true`，非法枚举等不会自动 400，需要业务代码自行校验。

### 13.4 日志与追踪

- 日志使用 NLog，每个宿主有独立 `NLog.config`；业务代码用 `new Log(nameof(Xxx))`。
- RPC 客户端统一 `RegistTracing(SystemID, SystemName, Environment)`，TraceId 贯穿 API → Service → 外部中心，最终写入 Kafka。
- 心跳、线程池日志由 `ConfigureMallcooMvcHosting` 的 `EnableMinThreads` 控制。

## 14. 核心业务域

| 业务域 | 主要实体/服务 | 说明 |
| --- | --- | --- |
| 团购商品 | `TuanOffer`、`TuanDetail`、`Category`、`GoodsInfo`；`TuanService`、`TuanQueryService` | 团购创建/编辑/上下架、详情、分类、库存与限购 |
| 拼团 | `GroupFound`、`GroupItem`、`TuanBuyChanceOrder`、`TuanBuyChanceRecord`、`UserBuyCount` | 开团、参团、成团/失败、额外购买机会、限购计数 |
| 订单 | `Order`、`OrderItem`、`OrderExtend`、`OrderRecord`；`OrderPayService`、`OrderCommonService` | 下单、支付回调、订单状态、发券、订单扩展 |
| 退款 | `RefundOrder`、`RefundOrderItem`、`RefundOrderLog`、`CouponExpired`；`OrderRefundService` | 随时退、过期自动退、退款审核、资金解冻、库存/限购回滚 |
| 卡券 | `DeliveryCouponRecord`、`CouponVerificationType`；`CouponService`、`TuanCouponRuleMQService` | 发券、批量发券、核销状态同步、券规则变更 |
| 分润 | `TuanShareDetail`、`TuanShareOrder`；`ShareProfitBusiness`（MP） | 订单分润、分润退款、分账结果回调 |
| 营销 | `TuanActivity`、`TuanActivityRule`、`TuanMarketRecord`；`TuanActivityService`、`TuanMarketService` | 团购活动、自动化营销、活动订单回滚 |
| 配置 | `GlobalConfig`、`TuanSetting`、`EnterpriseConfig`、`EnterpriseConfigRule` | 商场级/企业级团购开关、列表样式、退款策略 |
| 消息提醒 | `TuanMessageController`、`GroupMsgTask`、`MessageSendJob` | 开团提醒、模板消息/消息中心 2.0 |
| 风控/限流 | `UserRisk`、`TuanRateLimiterService` | 黑名单、库存限流缓存（`Cache/DaemonsStart` 可手动刷新） |
| 导出/统计 | `ExportTask`、`StatisticsController` | 订单导出、运营统计 |

## 15. 构建与本地运行

环境要求：

- 已安装 .NET SDK（当前机器为 .NET 10 SDK），项目目标框架统一为 `net6.0`。
- 没有 `global.json`，直接 `dotnet build` 即可。
- 仓库**没有测试项目**，验证以编译 + 手工调用开发接口为主。

常用命令：

```bash
# 主解决方案（核心 API/RPC + 全部共享库）
dotnet build source/Mc.Tuan.API.sln

# B 端后台
dotnet build source/Mc.Tuan.MP.sln

# 后台任务
dotnet build source/Mc.Tuan.Job.sln

# C 端 H5 页面壳
dotnet build source/Mc.Tuan.ClientApp.sln

# 本地启动（需能访问测试环境 Mongo/MySQL/Redis/内网服务）
dotnet run --project source/Mc.Tuan.API.HostWeb
dotnet run --project source/Mc.Tuan.Service.HostWeb
dotnet run --project source/Mc.Tuan.MP/Mc.Tuan.MP.WebSite
dotnet run --project source/Mc.Tuan.ClientApp/Mc.Tuan.ClientApp.WebSite
dotnet run --project source/Mc.Tuan.Job/Mc.Tuan.Job.Host
```

各宿主启动后可直接访问的开发接口：

- API：`http://localhost:5101/Test/Invoke`、`/Test/InvokeAsync`
- Service：`http://localhost:5115/Test/Invoke`
- MP：`http://localhost:5054/`，团购后台入口（未登录会跳转 `Site_Passport`）
- ClientApp：`http://localhost:5288/{mallId}/Tuan/Index`

注意：本地运行依赖测试环境的 Mongo/MySQL/Redis/RabbitMQ 以及 `*.service-t.mallcoo.cn` 内网地址；没有内网或未开通权限时，宿主可能启动成功但接口不可用。

## 16. 开发指引

### 16.1 新增一个 C 端 REST 接口

1. 在 `Mc.Tuan.API.ContractModel/<业务域>` 增加 `XxxRequest` / `XxxResponse`。
2. 在 `Mc.Tuan.Service/Abstract` 定义 `IXxxService`，在 `Mc.Tuan.Service` 实现并标注 `[DependencyIoc(typeof(IXxxService))]`。
3. 如需新表/新集合，在 `Mc.Tuan.Repository/Abstract` 定义接口，在 `Mc.Tuan.Repository` 实现并标注 `[DependencyIoc]`；Mongo 继承 `BaseRepository_Mongo`，MySQL 用 Dapper。
4. 在 `Mc.Tuan.API/Controllers` 增加动作，继承 `BaseApiController`，按需加 `[CheckUserToken]`。
5. 确认 `Mc.Tuan.API.HostWeb/appsettings*.json` 的 `Dependency` 已包含新实现所在程序集。
6. 编译 `Mc.Tuan.API.sln`，用 `Test/Invoke` 或前端联调验证。

### 16.2 新增 B 端后台功能

1. 页面控制器放 `MP.WebSite/Controllers`，API 控制器放 `MP.WebSite/Controllers/Api`。
2. 业务逻辑放 `MP.Business`，数据访问放 `MP.Repository`，两者同样使用 `[DependencyIoc]`。
3. 页面加 `[CheckPermission(TuanPermissionList.xxx)]`，并在权限点枚举中登记。
4. 视图放 `MP.WebSite/Views/<模块>`，脚本放 `wwwroot/assets/scripts`。
5. 确认 `MP.WebSite/appsettings*.json` 的 `Dependency` 包含 `Mc.Tuan.MP.Repository`。

### 16.3 新增后台任务

- **Mongo 任务泵方式（推荐）**：
  1. 在 `TaskConstant` 增加 Key；
  2. 在 `TaskBoot.Register(...)` 配置重试/过期/存储；
  3. 在 `Mc.Tuan.Job` 增加任务处理类（继承 `TaskJobBase` 或实现对应 Handler）；
  4. 在 `Job.Host/Boot.cs` 的 `_jobs` 中增加 `new MongoDbJob(TaskConstant.XxxKey)`；
  5. 调用方通过 `TaskCenter.CreateTask(new TaskInfo { Key = ... })` 投递。
- **Quartz 方式**：新增 `IJob` 实现，在 `quartz_jobs.xml` 增加 job/trigger，并在 `Boot` 中确认调度器加载。

### 16.4 新增 MQ 消费者

1. 在 `Mc.Tuan.Job/Mc.Tuan.Job/MqJobService` 新增类，参考现有 `MqUseCouponSubJob` 的 `Subscribe(queue, exchange, routeKey, handler)` 写法。
2. 在 `Job.Host/Boot.cs` 注入、`Start()` 中 `Run()`、`Stop()` 中 `Stop()`。
3. 消费逻辑必须幂等，异常要记录日志并避免阻塞其它消费者。

## 17. 已知问题与技术债

按影响从高到低：

1. **`Service.HostWeb` 启动时存在硬编码业务调用**：`Program.cs` 中直接 `new OrderRefundService().DoOrderShareRefundHandle("<写死的订单号>")`（订单号见源码），每次启动都会处理该订单，疑似临时修复代码，部署前必须确认是否保留。
2. **两套并行实现**：API 与 MP 各自维护 Service/Business、Repository，实体共用；同一业务规则改动容易漏改一侧。
3. **服务定位器 + 单例**：`GlobalAppContext.ServiceProvider` 和单例仓储降低了可测试性，也要求实现类线程安全。
4. **双 ORM/双 SQL 风格**：API 用 Dapper 手写 SQL，MP 用 EF Core；表结构变更需同时验证两侧。
5. **无自动化测试**：仓库没有测试项目，回归依赖手工验证；改动订单、退款、分润、发券等核心链路时要格外谨慎。
6. **配置明文**：`appsettings*.json` 中存在数据库/Redis 密码，属于历史遗留；不要在文档、日志、提交信息中扩散。
7. **历史文档漂移**：`rules/` 中部分描述（MP 定位、MQ 队列名、RabbitMQ 使用范围）已与代码不一致，阅读时以代码为准。
8. **残留代码**：空的 `Mc.Tuan.API.Host` 项目、`Service.HostWeb` 中未使用的 `TuanRabbitMQClient.Init`、被注释的 Quartz Job 配置等，建议后续清理。
9. **前端技术较旧**：ClientApp/MP 使用 Razor + jQuery 风格脚本，页面与接口耦合较紧，改接口字段时要全局搜索 `wwwroot/assets/js`。

## 18. 参考资料

- `CLAUDE.md`：仓库级开发约定（启动、DI、双库、构建、提交风格）。
- `rules/rules-main.md`：历史项目导航与模块说明。
- `rules/Mc.Tuan.API.rules`、`Mc.Tuan.MP.rules`、`Mc.Tuan.Job.rules`、`Mc.Tuan.ClientApp.rules`、`Mc.Tuan.Service.rules`：分项目规则。
- `docs/changes/`：按需求归档的变更说明，包含具体文件、验证方式与回滚方案。

---

## 变更记录

| 日期 | 说明 |
| --- | --- |
| 2026-12-24 | 首次创建，基于 `dev_phil_doc` 分支代码梳理部署单元、分层、存储、任务与外部依赖 |
