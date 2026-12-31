# Mc.Incentive 项目

满赠激励系统。顾客用消费小票参与满赠活动，按档位领取积分 / 券 / 抽奖机会；运营在 MP 后台配置活动、查看参与记录、补发失败赠品并导出数据。

技术栈：.NET 6 / ASP.NET Core、MongoDB（`MongoDB.Repository`）、Redis 分布式锁、RPC 客户端（用户中心 / 券 / 抽奖 / 消费）、Windows 服务定时任务。解决方案分为 `Mc.Incentive.Service`（核心服务，含订单 / 发奖）、`Mc.Incentive.MP`（管理后台）、`Mc.Incentive.ClientApp`（C 端 H5 / API）、`Mc.Incentive.Task`（定时任务）、`Mc.Incentive.Shared`（共享实体 / 仓储 / 业务 / 枚举）。

## 编码约定

- 数据访问统一走 `RepositoryContainer.Resolve<T>()` + `*RepositoryAsync`，不要绕开仓储直连 MongoDB。
- 金额 / 积分 / 名额字段保持原有类型，不要在 DTO 与实体之间做无依据的类型转换。
- 状态判断使用 `Mc.Incentive.Enum` 中的枚举，不要写魔法数字；软删除统一用 `StateType.Deleted`。
- 对外 RPC 统一通过已初始化的 `*.Client.APIClient`，不要在业务代码里临时 new HTTP 客户端。
- 定时任务新增 / 修改必须同时检查 `Mc.Incentive.Task.Wins/MainService.cs` 注册与 `ConfigHelper` 间隔配置。
- 改字段 / 状态 / 集合前先读对应知识库；本项目文档明确标注了已确认缺陷，不要“顺手修复”未经确认的行为。

## 验证

- 全量编译（当前 SDK 9.0.314 可编译 net6.0 目标，0 error）：
  - `dotnet build source\Mc.Incentive.Service.sln`
  - `dotnet build source\Mc.Incentive.MP.sln`
  - `dotnet build source\Mc.Incentive.ClientApp.sln`
  - `dotnet build source\Mc.Incentive.Task.sln`
- 仅编译通过不代表业务正确：涉及小票、下单、发奖、统计的改动，按对应 KB 的 §7 做场景验证。
- 当前未连接 MongoDB / 用户中心 / 券 / 抽奖 / 文件服务，运行时验证需在具备配置中心与测试数据的环境执行。

## 文档导航

> 开发、评审、排查以下业务域前，先读对应知识库；标「**必读**」的是硬约束集中、跳过会写错代码的文档。

- `docs/INCENTIVE_RULE_KNOWLEDGE_BASE.md`：**必读**——满赠活动 / 档位 / 名额 / 券库存配置；跳过会把展示窗口当参与窗口、把总名额与每人次数混用，导致活动无法保存或超发。
- `docs/CONSUME_TICKET_KNOWLEDGE_BASE.md`：**必读**——消费小票可用性、线上 / 线下已用、叠加开关、消费聚合；跳过会重复用票、误杀可用票或让退款票继续参与。
- `docs/INCENTIVE_ORDER_KNOWLEDGE_BASE.md`：**必读**——满赠下单、确认、订单状态、锁、小票标记、生命周期；跳过会在错误状态放行、漏掉锁泄漏 / 小票不回滚等已确认缺陷。
- `docs/REWARD_SEND_KNOWLEDGE_BASE.md`：**必读**——积分 / 券 / 抽奖发放、补发、失败兜底、订单级状态汇总；跳过会重复发奖或让赠品永久卡在发放中。
- `docs/EXTRA_CHANCE_KNOWLEDGE_BASE.md`：额外参与机会发放、`TraceID` 唯一键、可用余额、消耗竞态。
- `docs/MP_OPERATION_KNOWLEDGE_BASE.md`：MP 登录 / 权限 / 插件门禁、活动运营、参与记录、补发、导出、手机号脱敏。
- `docs/CLIENT_APP_KNOWLEDGE_BASE.md`：C 端 H5 页面、API 路由、用户令牌注入、订单 / 小票接口。
- `docs/STATISTICS_EXPORT_KNOWLEDGE_BASE.md`：统计口径、导出任务、`FilterExp`、限频、Excel / 压缩 / 上传。
- `docs/SCHEDULED_TASK_KNOWLEDGE_BASE.md`：Task Host、任务池、扣积分 / 发放 / 状态汇总 / 名额回滚 / 导出 / 用户补全任务。
- `docs/LOTTERY_KNOWLEDGE_BASE.md`：抽奖 V1 / V2 版本区分、V1 下线现状、V2 发放与查询、`Mc.Lottery.Client` 包保留约束。

## Ops cheat sheet

| Service | Port | Start command | Log path |
|---|---|---|---|
| Service WebApp | `7006` / `5006`（IIS Express `65198` / SSL `44306`） | `dotnet run --project source\Mc.Incentive.Service\Mallcoo.Incentive.Service.WebApp` | `NLog.config`（控制台 JSON；文件路径运行时决定） |
| MP WebApp | `7284` / `5284`（IIS `65284` / SSL `44584`） | `dotnet run --project source\Mc.Incentive.MP\Mallcoo.Incentive.MP.WebApp` | `NLog.config`（控制台 JSON；文件路径运行时决定） |
| ClientApp WebApp | `7153` / `5153`（IIS `65045` / SSL `44453`） | `dotnet run --project source\Mc.Incentive.ClientApp\Mallcoo.Incentive.ClientApp.WebApp` | `NLog.config`（控制台 JSON；文件路径运行时决定） |
| Task Service.WebApi | `7239` / `5239`（IIS `65288` / SSL `44539`） | `dotnet run --project source\Mc.Incentive.Task\Mallcoo.Incentive.Task.Service.WebApi` | `NLog.config`（控制台 JSON；文件路径运行时决定） |
| Task Windows Service | 无 HTTP 端口 | `dotnet run --project source\Mc.Incentive.Task\Mc.Incentive.Task.Wins`（交互模式）或安装为 Windows 服务 | `Config/log4net.config`（路径运行时决定） |

### Build commands

- `dotnet build source\Mc.Incentive.Service.sln`
- `dotnet build source\Mc.Incentive.MP.sln`
- `dotnet build source\Mc.Incentive.ClientApp.sln`
- `dotnet build source\Mc.Incentive.Task.sln`

### Common compile issues

- `NETSDK1138`：net6.0 已停止支持，仅为警告；当前 SDK 9 可编译。
- `NU1701`：部分历史 NuGet 包按 .NET Framework 还原，属已知警告。
- `CS1591` / `CS0168`：XML 注释与未使用变量警告，不阻断编译。
- `NU1903`：`Newtonsoft.Json` 12.0.2 存在已知高危漏洞（GHSA-5crp-9r3c-p9vr）；升级依赖需单独评估，不在文档任务中处理。
- 真实配置（MongoDB / Redis / RPC 地址）来自配置中心，`appsettings.json` 本地几乎为空；启动前需确认配置中心与环境。

## 领域地图（doc-init）

> 本表是文档覆盖基线：每个业务域列出入口锚点与文档状态。新增 Controller / Service / Job / 子模块后，同步更新本表并重跑 `doc_coverage.py`。

| 领域 | 入口锚点 | 状态 | 文档 |
|---|---|---|---|
| 满赠活动配置与规则 | `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Controllers/` · `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Service/` · `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Rule/` | 深写（core） | `docs/INCENTIVE_RULE_KNOWLEDGE_BASE.md` |
| 消费小票与参与条件 | `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Consume/` · `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Rule/IncentiveInfoService.cs` · `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Relation/` | 深写（core） | `docs/CONSUME_TICKET_KNOWLEDGE_BASE.md` |
| 满赠下单与参与记录 | `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Record/` · `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/Order/` · `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.WebApp/Areas/API/Controllers/OrderController.cs` | 深写（core） | `docs/INCENTIVE_ORDER_KNOWLEDGE_BASE.md` |
| 赠品发放与失败补偿 | `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/SendGift/` · `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Record/IncentiveOrderService.cs` | 深写（core） | `docs/REWARD_SEND_KNOWLEDGE_BASE.md` |
| 额外参与机会 | `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/ExtraChance/` · `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Controllers/ExtraChanceController.cs` | 标准 | `docs/EXTRA_CHANCE_KNOWLEDGE_BASE.md` |
| 抽奖发放与查询 | `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Record/IncentiveOrderService.cs` · `docs/LOTTERY_KNOWLEDGE_BASE.md` | 已生成（复用现有） | `docs/LOTTERY_KNOWLEDGE_BASE.md` |
| MP 管理后台运营 | `source/Mc.Incentive.MP/` · `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/` · `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Service/` | 标准 | `docs/MP_OPERATION_KNOWLEDGE_BASE.md` |
| 客户端 H5 / API | `source/Mc.Incentive.ClientApp/` | 标准 | `docs/CLIENT_APP_KNOWLEDGE_BASE.md` |
| 统计、导出与对账 | `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/UserExportTask/` · `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Statistics/` | 标准 | `docs/STATISTICS_EXPORT_KNOWLEDGE_BASE.md` |
| 定时任务与补偿 | `source/Mc.Incentive.Task/` | 标准 | `docs/SCHEDULED_TASK_KNOWLEDGE_BASE.md` |
| 商场 / 门店基础数据 | `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Service/MallOrShopService.cs` · `source/Mc.Incentive.Shared/Mallcoo.Incentive.Business/` | 待补充 | 见 backlog |
| 认证与权限 | `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Filters/` · `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Core/` | 标准（并入 MP 运营 KB） | `docs/MP_OPERATION_KNOWLEDGE_BASE.md` |
| 服务宿主、契约与测试支撑 | `source/Mc.Incentive.Service/` · `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/Consume/` · `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/IncentiveInfo/` · `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/ExtraChance/` · `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/IncentiveRule/` · `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Program.cs` · `source/Mc.Incentive.Service/Mc.Incentive.Service.ContractModel/` · `source/Mc.Incentive.Service/Mc.Incentive.Service.Client/` · `source/Mc.Incentive.Service/Mc.Incentive.Service.Code/` · `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.Repository/` · `source/Mc.Incentive.Service/Mc.Incentive.Service.HostWinS/` · `source/TDD/` · `source/Libs/` | 标准（宿主 / 契约 / 测试支撑） | 见相关域 KB 的 §2.5 / §3 |
| 共享实体、仓储与枚举 | `source/Mc.Incentive.Shared/` | 标准（分布在各域） | 见各域 KB 的 §4 |

<!-- 覆盖度复核基线：2026-11-10 · 源码指纹 扫描 4167 文件 / C#/.NET 499 · JavaScript 69 / 26 子模块 · 基线提交 1d32ebe -->

## 待补充知识库（doc-init backlog）

- [待补充] 商场 / 门店基础数据 —— 入口锚点：`source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Service/MallOrShopService.cs`；触发场景：改商场 / 商户 / 业态 / 街区查询、活动参与范围选择、商户状态过滤前，需补独立 KB（当前只在活动 / MP 文档中零星引用）。
- [待补充] 退单与退款释放 —— 入口锚点：`source/Mc.Incentive.Shared/Mc.Incentive.Enum/Record/ReturnOrderStateType.cs`；触发场景：改退单状态、退款释放小票、`ReturnCount` 统计、退单后补发门禁前，需补完整入口与状态流转（当前只记录了 `ReturnOrderState` 对领取 / 小票占用的影响）。
