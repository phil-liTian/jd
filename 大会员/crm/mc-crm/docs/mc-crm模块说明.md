# mc-crm 模块说明

> 适用范围：`crm/mc-crm`
>
> 本文回答“截图中这些模块分别是做什么的”。截图中的 18 个条目都位于同一个 Git 仓库 `mc-crm` 下，是 Maven 模块，不是 18 个独立仓库。其中 9 个模块有独立启动入口，其余模块主要作为被依赖的共享库。

## 1. 一句话理解

`mc-crm` 是 CRM 3.0 的会员运营后端，采用“一个聚合工程 + 多个可独立部署的 Spring Boot 站点”的组织方式。它的主要业务范围包括：

- 会员、用户资料、手机号变更、冻结、注销、合并
- 积分账户、积分流水、积分规则、人工调整、清零和积分订单化
- 消费积分上报、退货回滚
- 会员卡等级、升降级、保级和等级提醒
- 运营后台查询、配置、审核、导出和操作日志
- 基础数据同步、定时任务、数据修复和私有化自动升级

整体分层可以概括为：

| 层次 | 模块 | 作用 |
| --- | --- | --- |
| 共享基础 | `mc-crm-enums`、`mc-crm-pojo`、`mc-crm-common` | 枚举、实体、通用工具和异常 |
| 契约 | `mc-crm-contract`、`mc-crm-mpcontract` | 对外接口的请求/响应模型，不包含业务实现 |
| 能力核心 | `mc-crm-commoncore`、`mc-crm-core`、`mc-crm-mpcore`、`mc-crm-synccore` | 公共领域能力、开放 API 业务、运营后台业务、同步能力 |
| 运行入口 | `mc-crm-host-*`、`mc-crm-data-exportservice`、`mc-crm-autoupdate` | HTTP 服务、任务进程、导出、同步、修复和升级入口 |

依赖方向可以简化为：

```text
host-api / host-service ──────> core ──────> commoncore
host-mp ─────────────────────> mpcore ────> mpcontract
host-task ───────────────────> core / commoncore
data-exportservice ──────────> mpcore
host-synctask / syncconsole ─> synccore
所有模块 ────────────────────> common / pojo / enums
```

更完整的调用链、数据架构和风险分析见 [项目架构.md](./项目架构.md)。

## 2. 18 个模块职责

### 2.1 共享基础模块

| 模块 | 定位 | 主要职责 |
| --- | --- | --- |
| `mc-crm-enums` | 枚举和错误码库 | 业务状态、积分动作、审核状态、活动规则、事件类型，以及开放 API/运营后台使用的错误码。被几乎所有业务模块依赖。 |
| `mc-crm-pojo` | 数据模型库 | 会员、用户、积分、订单、规则、历史记录等实体，以及数据库映射对象、Mongo 文档对象、JSON/TypeHandler 相关模型。 |
| `mc-crm-common` | 技术公共库 | 统一业务异常、注解、对象转换器、编解码、加解密/验签、自增序列、日志与通用工具。它解决“怎么写”，不承载具体 CRM 业务。 |

### 2.2 契约模块

| 模块 | 定位 | 主要职责 |
| --- | --- | --- |
| `mc-crm-contract` | 开放 API 和跨系统契约 | 开放 API 的 Request/Response/DTO、开放平台及用户中心客户端契约、消息 API、MQ 消息模型。供 `commoncore`、`core` 和入口服务使用。 |
| `mc-crm-mpcontract` | 运营后台契约 | 管理后台使用的请求、响应、DTO、分页和校验模型。数量较多，覆盖会员、积分、规则、等级、报表、菜单等后台页面。 |

### 2.3 业务核心模块

| 模块 | 定位 | 主要职责 |
| --- | --- | --- |
| `mc-crm-commoncore` | 公共领域基础设施 | Repository 基类、消息中心/外部调用任务（Outbox 变体）、对象映射、公共客户端、用户信息变更历史等。它被多个业务核心复用，本身不提供 HTTP 接口。 |
| `mc-crm-core` | 开放 API 业务核心 | CRM 的主要领域逻辑：会员与用户、积分账户和流水、消费/退货、等级与升降级、积分订单化、清零规则、缓存与数据访问。入口层只负责接收请求并调用这里。 |
| `mc-crm-mpcore` | 运营后台业务核心 | 管理端业务实现：会员/积分/等级/规则/报表查询，Elasticsearch 查询，MongoDB 业务日志，脱敏、操作日志、查询限流、导出策略和外部客户端适配。 |
| `mc-crm-synccore` | 数据同步核心 | 封装 CRM、SpMALL、用户中心的数据源和同步映射，处理 MongoDB 变更通知到 Kafka、再写入 CRM SaaS 数据的过程。它是同步能力库，实际运行由同步入口模块承载。 |

### 2.4 可运行入口模块

| 模块 | 定位 | 主要职责 |
| --- | --- | --- |
| `mc-crm-host-api` | 开放 API 站点 | 应用名 `crm3-open-api`。面向外部业务系统提供会员注册、会员查询/更新、积分变更、消费上报、等级升级/降级、手机号变更、开放任务补偿等 HTTP 接口，并承载验签、过滤器和统一异常处理。 |
| `mc-crm-host-service` | 内部服务 API 站点 | 应用名 `crm3-service`。面向内部系统提供会员、用户、积分、消费、卡等级、集团/项目/商户/业态、短信配置等 HTTP 接口。 |
| `mc-crm-host-mp` | 运营后台 API 站点 | 应用名 `crm3-mp-api`。面向 CRM 管理后台，提供会员、积分、积分规则、等级、报表、导出任务、任务管理、菜单、操作日志等接口，是运营管理端的主要接入层。 |
| `mc-crm-host-task` | 定时任务站点 | 应用名 `crm3-task`。基于 Quartz 执行会员、积分、消费、等级、清零、短信、风控、事件补发等后台任务，并提供任务查询/动态调度管理接口。 |
| `mc-crm-data-exportservice` | 导出服务 | 应用名 `crm-data-exportservice`。把会员、积分、消费、等级、风控、商户等业务数据按策略异步导出为 Excel，管理导出任务和下载记录，提供文件下载入口。 |
| `mc-crm-host-synctask` | 增量同步站点 | 应用名 `crm-synctask`。消费 Kafka 中的 MongoDB 数据变更通知，将 SpMALL 和用户中心的基础数据增量同步到 CRM。实际启动类是 `ServiceInitializer`。 |
| `mc-crm-host-syncconsole` | 全量同步控制台 | 应用名 `crm-syncconsole`。用于人工触发或执行全量同步，通常不是常驻业务 API；同步逻辑复用 `mc-crm-synccore`。 |
| `mc-crm-host-datarepair` | 数据修复工具 | 应用名 `crm-datarepair`。通过导入 Excel 或执行指定修复逻辑，处理用户、会员、积分、活跃记录等数据。属于运维/修复入口，执行前需要严格确认影响范围。 |
| `mc-crm-autoupdate` | 私有化自动升级任务 | 不提供面向用户的 Web API。拉取升级配置和升级命令，调用部署脚本完成私有化环境升级，并回写升级日志；是发布运维侧的独立进程或 JOB。 |

## 3. 独立运行入口一览

| 模块 | `spring.application.name` | 主要调用方/用途 |
| --- | --- | --- |
| `mc-crm-host-api` | `crm3-open-api` | 外部业务系统，开放 API |
| `mc-crm-host-service` | `crm3-service` | 内部系统，内部服务 API |
| `mc-crm-host-mp` | `crm3-mp-api` | CRM 运营管理后台 |
| `mc-crm-host-task` | `crm3-task` | Quartz 任务调度与任务管理 |
| `mc-crm-data-exportservice` | `crm-data-exportservice` | 异步导出与文件下载 |
| `mc-crm-host-synctask` | `crm-synctask` | Kafka 增量同步 |
| `mc-crm-host-syncconsole` | `crm-syncconsole` | 人工/全量同步 |
| `mc-crm-host-datarepair` | `crm-datarepair` | 数据修复工具 |
| `mc-crm-autoupdate` | 无固定应用名 | 私有化自动升级 |

其余 9 个模块是共享库或契约库，不单独启动，主要包括：

- 基础层：`mc-crm-enums`、`mc-crm-pojo`、`mc-crm-common`
- 契约层：`mc-crm-contract`、`mc-crm-mpcontract`
- 核心能力：`mc-crm-commoncore`、`mc-crm-core`、`mc-crm-mpcore`、`mc-crm-synccore`

## 4. 容易混淆的模块

| 对比 | 区别 |
| --- | --- |
| `contract` vs `mpcontract` | `contract` 主要服务开放 API、开放平台和用户中心；`mpcontract` 服务运营后台。前者偏外部集成，后者偏管理端页面。 |
| `core` vs `mpcore` | `core` 承载开放 API 侧的会员/积分/消费/等级业务；`mpcore` 承载后台运营、ES 查询、日志、脱敏和导出等管理端业务。 |
| `common` vs `commoncore` | `common` 是技术工具和异常等低层公共代码；`commoncore` 是带领域语义的公共基础设施，例如消息中心和 Repository 基类。 |
| `host-*` vs 核心模块 | `host-*` 是启动、HTTP 接入、过滤器、响应包装和配置入口；业务规则应落在 `core`/`mpcore`/`synccore`，不要只在 Controller 里实现。 |
| `synccore` vs `host-synctask`/`host-syncconsole` | `synccore` 是可复用的同步能力；`host-synctask` 和 `host-syncconsole` 分别是增量同步、全量同步的运行入口。 |
| `host-task` vs `data-exportservice` | `host-task` 是通用业务定时任务宿主；`data-exportservice` 是专门的导出服务，内部也使用 Quartz 执行导出任务。 |
| `datarepair` vs `autoupdate` | `datarepair` 修业务数据；`autoupdate` 升级部署程序，二者都不是日常业务 API。 |

## 5. 建议的阅读顺序

1. **先看模块边界**：`mc-crm-enums` → `mc-crm-pojo` → `mc-crm-common`。
2. **看外部契约**：`mc-crm-contract`，确认开放 API 能接收和返回什么。
3. **看开放 API 业务**：`mc-crm-host-api` → `mc-crm-core` → `mc-crm-commoncore` → 数据访问。
4. **看运营后台**：`mc-crm-host-mp` → `mc-crm-mpcontract` → `mc-crm-mpcore`。
5. **看后台链路**：`mc-crm-host-task`、`mc-crm-data-exportservice`。
6. **看数据同步**：`mc-crm-host-synctask`、`mc-crm-host-syncconsole`、`mc-crm-synccore`。
7. **最后看运维工具**：`mc-crm-host-datarepair`、`mc-crm-autoupdate`。

## 6. 依据与边界

本文基于当前工作区的源码结构静态整理，主要依据：

- `source/pom.xml` 中的 18 个 `<module>` 声明和父工程依赖
- 各模块的 `src/main/java` 包结构
- 各模块的 `application.properties` 中的 `spring.application.name`
- 各入口模块的 `ServiceInitializer` / `Application` 启动类
- 现有 [项目架构.md](./项目架构.md) 中的模块清单和运行站点说明

本文用于快速理解模块职责，不代表生产环境一定按默认配置部署。具体接口权限、服务编排、数据源和客户差异，需要结合实际部署配置及接口契约复核；涉及 `host-datarepair`、`host-task`、`autoupdate` 的操作还应按变更流程确认影响范围。
