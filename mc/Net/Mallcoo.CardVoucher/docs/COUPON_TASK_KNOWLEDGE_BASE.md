# 后台任务调度 领域知识库

> 覆盖：券全生命周期的后台异步任务体系——ts-couponmc（Mc.CardVoucher.TS）与 ts-mpsend（Mc.CardVoucher.TS.MpSend）两个任务服务的全部任务链路：任务触发机制（TSP 调度中心 + Mc.HF.Staging/Hangfire 双层）、任务表的消费与状态回写、券状态变更通知（双轨四通道）、券自动过期（快慢双通道）、废弃券数据清理、冷热分离（Keep 体系）、结算补全任务（CouponInfoCompleteTask）、券码补全、券模板变更联动。
> 不覆盖：导出任务编排与下载中心（Export 域）、发券业务流程本身（发券域，此处仅消费其产生的任务）、券明细多存储机制（券明细域，本域只写状态变更入口）、消息中心对接细节（见 `docs/消息中心1.0下线调整记录.md`）。

## §0 目录索引

| 章节 | 定位 |
|------|------|
| §1 业务背景与核心概念 | 两条任务服务是什么、主称谓表、任务分层模型 |
| §1.5 架构概览 | mermaid：任务从产生到消费的全链路（含触发机制） |
| §2 核心流程/状态机 | 任务生命周期状态机、各任务表消费模式、触发机制详解 |
| §2.5 物理路径速查 | 解决方案目录结构速查 |
| §3 代码入口索引 | HostWeb Controllers（任务触发 HTTP 入口）+ Service 层 |
| §4 表与字段入口索引 | 主要任务表逐字段说明（MongoDB Coupon_Ext 库） |
| §5 流程/组件/任务/MQ入口索引 | 任务 Service 全景表、RabbitMQ 通知通道 |
| §6 核心业务规则与隐性约束 | 代码级证据的规则（幂等/锁定/通道选择/清理边界） |
| §7 常见易忽略条件与验证路径 | 任务积压排查、编译验证 |
| §8 关联文档 | 与其他域 KB 的边界 |
| §9 覆盖度与待补充项 | 弱信号处置结果、待补充清单 |

## §1 业务背景与核心概念

### 两条任务服务

| 产品线 | 服务名 | SystemID | 入口项目 | 职责 |
|--------|--------|----------|---------|------|
| 任务调度服务 | ts-couponmc | `ts_Couponmc`（"猫酷券调度服务"） | `Mc.CardVoucher.TS.HostWeb` | 券发放后续补全、核销/作废后续补全、券状态变更通知、券自动过期、废弃券清理、冷热分离、券码补全、模板变更联动、转赠后续 |
| 发券任务服务 | ts-mpsend | `ts_Couponmc_mpsend` | `Mc.CardVoucher.TS.MpSend.HostWeb` | 后台发券任务分解、调用发券接口、失败重试、发券结束用户消息通知 |

两服务均为**纯被动 HTTP API 宿主**（`Program.cs` 中无任何自宿主定时器/Quartz/Hangfire Server 注册），任务执行完全由外部触发（详见 §2 触发机制）。

### 任务分层模型

任务体系分两层：

1. **任务表（MongoDB Coupon_Ext 库）**：业务方（couponmc 券中心 API、MP 后台等）在主流程中同步写入任务记录（如发券时写 `SendCouponFollowUpTask`），任务表是"待办清单"。
2. **任务消费（TS 服务）**：TSP 调度中心按 cron 周期 HTTP 呼叫 HostWeb Controller 端点，端点从任务表取一批数据执行并回写/删除任务。

### 主称谓表

| 业务概念 | 主称谓 | 实现别名 |
|---------|--------|---------|
| 后台任务服务 | ts-couponmc | Mc.CardVoucher.TS |
| 发券任务服务 | ts-mpsend | Mc.CardVoucher.TS.MpSend |
| 券状态变更通知 | 券状态通知 | CouponUseStateNotify |
| 历史归档/冷热分离 | 冷表切割 | Keep、DataKeep、_Keep 后缀 |
| 废弃券处理 | 废弃任务 | SendAbandoned |
| 券结算补全 | 券结算任务 | CouponInfoCompleteTask |
| 任务调度中心 | TSP | mc.tsp（Apollo AppId）、tsp 集群 |
| 即时任务（Hangfire 桥） | 实时任务 | Mc.HF.Staging / hf_rabbit |

### 概念澄清

- **"Hangfire"在代码中的真实含义**：不是本仓自宿主的 Hangfire Server，而是 `Mc.HF.Staging` 客户端——将任务 ID 通过 Staging 服务（RabbitMQ 队列 `hf_rabbit`，product 为京东云 JDRabbitMQ）推给**外部 Hangfire 平台**（AppId 如 `Hangfire_AppID_SendCouponFollowUpTask`），由该平台按 RouteUrl 回调本服务的 HTTP 端点实现单任务的准实时（非 cron 周期）执行。双层模型：TSP cron 负责"搬运任务进 Hangfire"，Hangfire 负责"立即执行单个任务"。
- **遗留库说明**：test 环境 MySQL `coupon_ext` 库中的 `couponexpiretask`、`mpsendrequesttask` 等同名表为**遗留库**（用户已确认），活跃读写全部走 MongoDB——仓储基类 `Ext_CardVoucherBaseRepositoryAsync_Mongo` 固定连 `MongoDB_MP_Coupon_Ext` 连接串、db 名 `Coupon_Ext`（`Ext_CardVoucherBaseRepository_Mongo.cs`）。
- **遗留项目**：`source/Mc.CardVoucher.MP/Mc.CardVoucher.TaskService/`（旧任务项目，代码结构与 TS 高度相似，含 TS 各服务的旧拷贝）与 `*.HostWins/`（.NET 4.5 Windows 服务）已废弃，勿当活跃入口（来源：AGENTS.md 遗留定性 + 2026-09-15 用户确认）。

## §1.5 架构概览

```mermaid
sequenceDiagram
    participant TSP as TSP调度中心<br>(mc.tsp, cron)
    participant HF as 外部Hangfire平台<br>(Mc.HF.Staging/hf_rabbit)
    participant API as couponmc<br>(Mc.Coupon.API)
    participant TSH as ts-couponmc HostWeb<br>(CouponController等)
    participant TSS as TS.Service任务类
    participant MQ as RabbitMQ<br>(Coupon.Notify等)
    participant M as MongoDB Coupon_Ext<br>(任务表)

    Note over API,M: ①主流程同步落任务表
    API->>M: 发券成功→写SendCouponFollowUpTask<br/>核销/作废→写ChangeCouponFollowUpTask、CouponUseStateNotifyTask

    Note over TSP,TSH: ②TSP按cron周期HTTP呼叫(搬运型端点)
    TSP->>TSH: POST Coupon/v1/SendCoupon/SyncHangfire
    TSH->>TSS: SendCouponService.SendCouponSyncHangfire()
    TSS->>M: GetWait(500)取待压入任务
    TSS->>HF: 同批均分两组并发 StagingServiceFactory.Send(任务ID,AppID,RouteUrl)
    TSS->>M: PressIn(成功任务ID)标记已压入

    Note over HF,TSH: ③Hangfire准实时回调(执行型端点)
    HF->>TSH: POST Coupon/v1/SendCoupon/FollowUp(任务ID)
    TSH->>TSS: SendCouponService.SendCouponFollowUp()
    TSS->>M: GetByLock(锁定30s)→执行→Finish(删除)

    Note over TSP,MQ: ④纯周期扫描型(无Hangfire层)
    TSP->>TSH: POST Coupon/v1/UseState/NotifyQuick
    TSH->>TSS: UseStateNotifyQuickTask.Notify()
    TSS->>M: GetPendingQuick(1000)取任务
    TSS->>MQ: Publish核销/作废/撤销核销通知
    TSS->>M: Finish(删除任务)
```

## §2 核心流程/状态机

### 任务触发机制（本域最关键机制，代码证据）

**TS 两个 HostWeb 均为纯被动 API 宿主，自身无任何定时器**（`Program.cs` 仅 `MapControllers` + `app.Run()`，无 HostedService/Quartz/HangfireServer 注册）。触发分两类：

1. **TSP 调度中心 cron 触发**：`appsettings.{test,product}.json` 中 `TSPConfig.Apollo.AppId = "mc.tsp"`——外部任务调度平台按配置的 cron 周期 HTTP POST 呼叫各 Controller 端点（所有端点均为 `[HttpPost]` + `JobResponse` 返回约定）。git 信号「更换实时任务在正式环境的tsp集群」（提交 6fae12568）印证正式环境 TSP 为集群部署。TSP 平台侧的 cron 配置不在本仓（待补充，见 §9）。
2. **外部 Hangfire 平台准实时触发**：`Mc.HF.Staging` 客户端（`AddStagingService()` 注册，RabbitMQ 队列名 `hf_rabbit`，product 环境为京东云 JDRabbitMQ 地址）将单个任务 ID 推给 Hangfire 平台，平台按 `RouteUrl` 回调本服务端点，实现"任务产生后秒级执行"而非等下一 cron 周期。

**端点分三类**：
- **搬运型**（SyncHangfire/Disassemble/Retry）：从任务表批量取任务压入 Hangfire，本身不执行业务——`SendCouponService.SendCouponSyncHangfire()`、`ChangeCouponSyncService.ChangeCouponSyncHangfire()`、`MpSendDisassembleService.StartDisassemble()`、`MPSendRequestTaskRetryService.Retry()`。
- **执行型**（FollowUp/单ID）：接收 Hangfire 回调，锁定单个任务执行——`SendCouponService.SendCouponFollowUp()`、`UseCouponService.UseCouponFollowUp()`、`MPSendCouponService.SendCoupon()`、`DonationService.ReceiveDonationFollowUp()`。
- **周期扫描型**（无Hangfire层，TSP直接驱动）：批量取任务直接执行——`UseStateNotifyTask.NotifyReceiveLarge()/NotifyReceiveOther()/NotifyExpire()`、`UseStateNotifyQuickTask.Notify()`、`CustomUseStateNotifyTask.NotifyCustom()`、`CouponExpiredTask.Expire()`、`CouponExpiredNoticeService.Work()`、`SendAbandonedTaskService.AbandonedCoupon()`、`DataKeepService.Work()`、`UpdateVcodeService.CouponVcodeUpdate()`、`RuleEditJoinPartService.Start()`、`MpSendMsgService.LiftBanUserTask()/SendUserMsgTask()`。

### 任务生命周期状态机

任务表字段风格分两代，对应两种生命周期：

**A. 删除即完成型（多数任务表，无状态枚举）**：`SendCouponFollowUpTask`/`ChangeCouponFollowUpTask`/`MPSendRequestTask`/`CouponUseStateNotifyTask` 用 `IsLock + LockTime + IsPressIn` 三字段管理：

```
生成(Insert, IsLock=false, IsPressIn=false)
  → [搬运型端点] GetWait() 取 IsPressIn=false 批量 → StagingService.Send() 推Hangfire
      成功 → PressIn(): IsPressIn=true（标记防重复搬运）
      失败(MPSendRequestTask) → PushToHFError(): IsHFError=true, PushHFCount+1
  → [执行型端点] GetByLock(): 条件 ID匹配 && (!IsLock || LockTime<=30秒前) → 原子置 IsLock=true
      执行成功 → Finish(): 直接 DeleteOneAsync 物理删除
      执行失败(MPSendRequestTask) → Fail(): IsLock=false 回滚等待重试
  → [兜底] GetByLock 锁失败时 ExistsByID() 判断：存在=被并发锁定(返回Bad)；不存在=已完成(返回Ok)
```

30 秒锁超时（`MPSendRequestTaskRepositoryAsync.GetByLock()`）是死锁/进程崩溃的自愈机制。

**B. 计数重试型（带 TaskStatusEnum 的表）**：`MpSendUserMsgTask`/`MpSendMsgGroupTask`/`CouponExpiredNoticeTask`/`CouponExpireTask` 用 `Count/ExecuteCount + NextExecTime/UpdateTime`：

```
生成(TaskStatus=Wait) → GetWait(maxCount, limit) 取 执行次数<上限 的任务
  → 执行成功 → Finish(...TaskStatusEnum.Success) 删除或标记
  → 执行失败 → Finish(...TaskStatusEnum.Fail, NextExecTime=now+1分钟) 延后重试
  → 超过最大执行次数 → 不再被 GetWait 选中，滞留表中等 Keep 清理
```

**TaskStatusEnum**（`Mc.CardVoucher.Enum/Task/TaskStatusEnum.cs`）：`None=0` 占位 / `Wait=1` 待执行 / `Handling=2` 执行中 / `Success=3` 执行成功 / `Fail=4` 执行失败 / `NeedNotHandle=5` 无需执行。

**CouponExpireTask 特殊处理**（`CouponExpiredTask.BatchExpire()`）：任务执行后按券实际状态分两类——券已终态（Used/Abandoned/Expire/GroupbuyCancel）→ `DeleteByIDs` 删除任务；券仍可过期（冻结中等）→ `UpdateProcessed` 打标记留待下轮。`CouponExpiredNoticeTask` 用 `RequestResult: Dictionary<string,bool>` 实现部分失败重试——只重调失败的业务系统。

### 核心任务链路（按券生命周期）

| 链路 | 任务表 | 生产方 | 消费端点 | 后续动作 |
|------|--------|--------|---------|---------|
| 发券后续 | SendCouponFollowUpTask | couponmc `Send/SendCouponService.cs` 发券成功时 | `Coupon/v1/SendCoupon/SyncHangfire` → `FollowUp` | 发券统计、券生命周期、SendCouponNoticeTask、CouponUseStateNotifyTask(Receive)、即将过期时间记录、过期兜底、领取量统计 |
| 核销/作废后续 | ChangeCouponFollowUpTask | couponmc `Operating/UseCouponService.cs` 等 | `Coupon/v1/ChangeCoupon/SyncHangfire` → `Coupon/v1/UseCoupon/FollowUp` | 核销统计、生命周期、CouponUserComplementTask、CouponUseStateNotifyTask(Use) |
| 状态通知 | CouponUseStateNotifyTask | FollowUp 过程/过期任务写入 | `UseState/Notify*` 五个通道端点 | RabbitMQ 发布对应 NotifyInfo |
| 过期处理 | CouponExpireTask | couponmc 发券时写入（`Send/SendCouponService.cs`） | `Coupon/v1/Expire`(+`/Common`+`/Fast`) | 券置过期、生命周期、CouponExpiredNoticeTask、通知任务 |
| 过期业务通知 | CouponExpiredNoticeTask | 过期任务写入（仅团购渠道） | `Coupon/v1/CouponExpired/Notice` | `IExpiredNotice` 实现（Tuan 团购）HTTP 通知 |
| 废弃券清理 | SendAbandonedTask | couponmc（要求全部成功但部分成功的场景） | `Coupon/v1/AbandonedCoupon` | Doris 批量删除（ES 删除已注释） |
| 后台发券执行 | MPSendRequestTask | ts-mpsend 分解任务时写入 | `MPSend/v1/SendCoupon`（Hangfire 回调） | 调 couponmc 发券、结果落 MPPutInInfoTRuleInfo、失败退库存 |
| 后台发券消息 | MpSendMsgGroupTask + MpSendUserMsgTask | 发券全部结束时写入 | `MpSendMsg/v1/LiftBanUserTask` + `SendUserMsgTask` | 消息中心 2.0 `MessageService.SendMessage()` |
| 结算补全 | CouponInfoCompleteTask | couponmc 核销/撤销核销时写入（`Operating/UseCouponService.cs`、`OperatingCouponService.cs`） | （本仓无消费端点，见 §9 待补充） | 结算信息补全（MongoDB `CouponSettlement` 独立库） |
| 模板变更 | RuleEditJoinPartTask | MP `Group/GroupRuleService.cs` | `Rule/v1/SendCoupon/FollowUp` | 券的适用商场 JoinMallID 批量刷新 |
| 用户补全 | CouponUserComplementTask | TS 核销 FollowUp 时写入（券缺卡号/手机号/昵称） | （本仓 TS 无消费端点，消费方待确认） | 券用户信息补全 |
| 转赠后续 | CouponDonationInfo（非任务表，直接ID） | couponmc 转赠领取 | `Donation/v1/ReceiveDonation/FollowUp` | 用户信息补全 + MQ 转赠通知 |
| 冷热切割 | （无任务表，直接扫目标表） | — | `Data/v1/History/Keep` | 按各 KeepProvider 规则清理/归档 |
| 券码补全 | （无任务表，扫 VCode 为空的券） | — | `Data/v1/VCode/Complement` | 调 UniqueCode 服务补 VCode |

## §2.5 物理路径速查

| 目录/文件 | 内容 |
|-----------|------|
| `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.HostWeb/` | ts-couponmc 宿主：Controllers(Coupon/MPSend/Donation/Rule/Data/Test)、Config/WebConfig.cs、Filter/GlobalExceptionAttribute.cs、Program.cs |
| `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.MpSend.HostWeb/` | ts-mpsend 宿主：Controllers(MpSend/MpSendMsg/Test)、GlobalService.cs(消息中心2.0初始化) |
| `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.Service/` | 任务实现：`MpSend/`、`ChangeCouponSync/`、`CouponUseState/`、`Expired/`、`ExpiredNotice/`、`HistoryDataKeep/`(+KeepProvider)、`TaskR/`、`UpdateVcode/`、`UseStateNotifyService/`(死代码,csproj排除)、`Config/ServiceConfig.cs`、`StagingServiceFactory.cs` |
| `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.Repository/` | `TaskR/`(全部任务表仓储)、`Coupon/`、`DorisDB/`、`MPSendCoupon/`、`RepositoryContainerExtensions.cs` |
| `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/Task/` | 全部任务实体（MPSendRequestTask、CouponExpireTask、CouponUseStateNotifyTask 等 19 个） |
| `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Enum/Task/` | TaskStatusEnum、CompletionStatus、GrantStatus、ExportTaskStatus |
| `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/CouponSettlement/` | CouponInfoCompleteTask 实体 |
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/Task/` | MP 侧同名任务仓储（任务表定义的 MP 拷贝）+ `Keep/` 冷表仓储 |
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.TaskService/` | 遗留旧任务项目（勿当活跃入口） |

## §3 代码入口索引

### ts-couponmc（Mc.CardVoucher.TS.HostWeb/Controllers/）

| 文件 | 端点 | 模式 | 下沉服务方法 |
|------|------|------|-------------|
| CouponController.cs | `Coupon/v1/SendCoupon/SyncHangfire` | 搬运型 | `SendCouponService.SendCouponSyncHangfire()` |
| CouponController.cs | `Coupon/v1/SendCoupon/FollowUp` | 执行型 | `SendCouponService.SendCouponFollowUp()` |
| CouponController.cs | `Coupon/v1/ChangeCoupon/SyncHangfire` | 搬运型 | `ChangeCouponSyncService.ChangeCouponSyncHangfire()` |
| CouponController.cs | `Coupon/v1/UseCoupon/FollowUp` | 执行型 | `UseCouponService.UseCouponFollowUp()` |
| CouponController.cs | `Coupon/v1/AbandonedCoupon` | 扫描型 | `SendAbandonedTaskService.AbandonedCoupon()` |
| CouponController.cs | `Coupon/v1/UseState/NotifyReceiveLarge` | 扫描型 | `UseStateNotifyTask.NotifyReceiveLarge()` |
| CouponController.cs | `Coupon/v1/UseState/NotifyReceiveOther` | 扫描型 | `UseStateNotifyTask.NotifyReceiveOther()` |
| CouponController.cs | `Coupon/v1/UseState/NotifyExpire` | 扫描型 | `UseStateNotifyTask.NotifyExpire()` |
| CouponController.cs | `Coupon/v1/UseState/NotifyCustom` | 扫描型 | `CustomUseStateNotifyTask.NotifyCustom()` |
| CouponController.cs | `Coupon/v1/UseState/NotifyQuick` | 扫描型 | `UseStateNotifyQuickTask.Notify()` |
| CouponController.cs | `Coupon/v1/CouponExpired/Notice` | 扫描型 | `CouponExpiredNoticeService.Work()` |
| CouponController.cs | `Coupon/v1/Expire`、`/Expire/Common`、`/Expire/Fast` | 扫描型 | `CouponExpiredTask.Expire()` |
| MPSendController.cs | `MPSend/v1/SendCoupon` | 执行型 | `MPSendCouponService.SendCoupon()` |
| DonationController.cs | `Donation/v1/ReceiveDonation/FollowUp` | 执行型 | `DonationService.ReceiveDonationFollowUp()` |
| RuleController.cs | `Rule/v1/SendCoupon/FollowUp` | 扫描型 | `RuleEditJoinPartService.Start()` |
| DataController.cs | `Data/v1/History/Keep` | 扫描型 | `DataKeepService.Work()` |
| DataController.cs | `Data/v1/VCode/Complement` | 扫描型 | `UpdateVcodeService.CouponVcodeUpdate()` |

注意：CouponController 中被注释的 `UseStateNotify/SyncHangfire`、`UseStateNotify/Notify` 端点为废弃的 Hangfire 限流方案（注释原文："用hangfire很麻烦……对数据库并发读取操作太频繁"），已被周期扫描四通道取代。

### ts-mpsend（Mc.CardVoucher.TS.MpSend.HostWeb/Controllers/）

| 文件 | 端点 | 模式 | 下沉服务方法 |
|------|------|------|-------------|
| MpSendController.cs | `MPSend/v1/Disassemble/ToHangire` | 搬运型 | `MpSendDisassembleService.StartDisassemble()` |
| MpSendController.cs | `MPSend/v1/Import/ForBI` | （死链路） | `MpSendImportBIUserService.ImportBIMPPutInCouponUserInfo()`——整体注释 + `[Obsolete("2023-11-03 BI反馈该功能已下线")]` |
| MpSendController.cs | `MPSend/v1/Retry/FailTask` | 扫描型 | `MPSendRequestTaskRetryService.Retry()` |
| MpSendMsgController.cs | `MpSendMsg/v1/LiftBanUserTask` | 扫描型 | `MpSendMsgService.LiftBanUserTask()` |
| MpSendMsgController.cs | `MpSendMsg/v1/SendUserMsgTask` | 扫描型 | `MpSendMsgService.SendUserMsgTask()` |

### 关键支撑类

- `StagingServiceFactory`（TS.Service 根目录）：`Mc.HF.Staging` 客户端单例，`Send()/SendBatchAsync()` 推 Hangfire。
- `MQClient`/`MQClientTopic`（`TS.Service/Core/`）：RabbitMQ 发布客户端（直连交换机 / topic 交换机）。
- `TaskService.SaveCouponUseStateNotityTask()`（`TS.Service/TaskR/TaskService.cs`）：各 FollowUp 生成通知任务的公共入口。
- `Config/ServiceConfig.cs`：全部 Hangfire AppID/Route 与 MQ RouteKey 配置读取（AppSettings）。

## §4 表与字段入口索引

> 任务表全部在 MongoDB `Coupon_Ext` 库（`Ext_CardVoucherBaseRepositoryAsync_Mongo`）。实体在 `Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/Task/`。

### MPSendRequestTask（后台发券调用发券接口请求任务表）

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | string(ObjectId) | 主键 |
| MallID | long | 商场ID |
| MPPutInCouponRuleID | long | 后台发券模板ID（后台发券任务ID），BsonElement 映射 `MPPICRID` |
| CouponRequestJson | string | 发券接口入参（SendCouponParam 序列化） |
| CouponResponseJson | string | 发券接口回参/异常信息 |
| UserItemListJson | string | 用户信息集合（TupleUserItem，含 GUID 关联发券结果） |
| PICMListJson | string | 投放信息集合 |
| IsSuccess | bool | 是否执行成功 |
| IsLock | bool | 是否锁定（执行时置 true） |
| LockTime | DateTime | 锁定时间（30 秒超时自愈） |
| CreateTime | DateTime | 创建时间 |
| IsHFError | bool | 推送 Hangfire 是否失败（Retry 端点筛选条件） |
| PushHFCount | int | 尝试推送 Hangfire 次数 |

### CouponExpireTask（卡券过期任务表）

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | long(自增) | 主键（IAutoIncr） |
| MallID | long | 商场ID |
| CVIID | long | 卡券ID |
| PICID | long | 发券业务ID（用于快慢通道路由） |
| OverdueTime | DateTime | 卡券过期时间 |
| ExecuteCount | int | 执行次数 |
| OverdueTimeFormat | int | 过期时间yyyyMMdd（用作索引） |
| Desc | string | 描述 |
| CreateTime/UpdateTime | DateTime | 时间戳 |

### CouponUseStateNotifyTask（券状态变更通知任务表）

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | string(ObjectId) | 主键 |
| MallID | long | 商场ID |
| CVIID | long | 券ID |
| ChangeType | CouponChangeType | 变更类型（Receive/Use/Expire/CancelVerification/ReturnCoupon 等） |
| ChangeChannel | CouponChangeChannelV2 | 业务渠道（目前仅券发放有值） |
| IsPressIn | bool | 是否已压入队列（旧 Hangfire 方案遗留，现行四通道查询不用） |
| IsLock | bool | 是否锁定 |
| LockTime | DateTime | 锁定时间 |
| CreateTime | DateTime | 创建时间（通道查询条件：`CreateTime <= now-5秒`，防主从延迟） |

### CouponInfoCompleteTask（券明细结算信息补全任务表，MongoDB `CouponSettlement` 独立库）

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | string(ObjectId) | 主键 |
| SettlementStatus | int | 结算状态（SettlementStatus：1核销/2撤销核销） |
| MallID / CouponID | long | 商场/券ID |
| OperatorTime/Name/ShopName/ShopID/MallName/MallID | — | 核销操作方信息 |
| TaskStatus | int | 任务状态（TaskStatusEnum，1=等待执行） |
| Count | int | 执行次数 |
| Desc | string | 执行描述 |
| NextExecTime | DateTime | 下次执行时间 |
| CreateTime/UpdateTime | DateTime | 时间戳 |

### CouponExpiredNoticeTask（券过期后通知业务系统任务表）

关键字段：`PutInChannelID`（渠道，仅 `4=团购` 生成）、`ExecuteCount`、`IsProcess`、`RequestResult: Dictionary<string,bool>`（按业务系统记录成功与否，支持部分重试）、`Request`/`Response`（调用留痕）。留存清理规则见 §6。

### 其他任务表速查

| 实体 | 说明 |
|------|------|
| SendCouponFollowUpTask | 发券后续（CouponIDList + 渠道/平台/操作人 + IsPressIn/IsLock） |
| ChangeCouponFollowUpTask | 核销/作废后续（结构同上 + ChangeType 区分 Use/CancelVerification/ReturnCoupon） |
| CouponUseStateNotifyCustomTask | 定制即时通知（仅 Custom_Send_MQ 配置的商场/券类型） |
| MpSendUserMsgTask | 发券结束用户消息（TaskStatusEnum + Count + ExecTime 重试，IAutoIncr long） |
| MpSendMsgGroupTask | 发券结束消息聚合触发器（一条对应一次后台发券任务） |
| CouponUserComplementTask | 券用户信息补全（MallID + CVIID） |
| MakeCouponUserTask | 券用户生成任务（遗留，当前无消费方活跃写入证据） |
| SendCouponNoticeTask | 领券成功推送消息（IsProcess + 10天清理） |
| RuleEditJoinPartTask | 模板变更适用商场（UpdateCVRIDList） |
| SendAbandonedTask | 废弃券（CouponIDList，执行后直接删除） |

### 枚举（`Mc.CardVoucher.Enum/Task/`）

- **TaskStatusEnum**：None=0 / Wait=1 待执行 / Handling=2 执行中 / Success=3 / Fail=4 / NeedNotHandle=5（MpSendUserMsgTask、MpSendMsgGroupTask 使用）。
- **CompletionStatus**：None=0 / Completion=1 已完成 / NotCompletion=2 未完成。
- **GrantStatus**（券冻结状态，非任务状态，被过期任务逻辑引用）：None=0 / FrozenIn=1 冻结中 / Thawing=2 解冻中 / Normal=3 已解冻。
- **ExportTaskStatus/ExportTaskType**：导出域枚举（本域不用）。

## §5 流程/组件/任务/MQ入口索引

### RabbitMQ 通知通道（TS.Service/Core/MQClient 发布）

| 配置键 | 值（test） | 消息体 | 发布方 |
|--------|-----------|--------|--------|
| RabbitMq_Use_Exchange / RabbitMq_Use_RouteKey | `Coupon.Notify` / `Coupon.UseStatus` | UseNotifyInfo | `UseStateNotifyQuickTask.UseNotify()`（核销） |
| 同上 | 同上 | InvalidNotifyInfo | `UseStateNotifyQuickTask.InvalidNotify()`（作废） |
| 同上 | `Coupon.UseStatusUseCancel` | UseCancelNotifyInfo | `UseStateNotifyQuickTask.UseCancelNotify()`（撤销核销） |
| 同上 | `Coupon.UseStatusInvalid` | InvalidNotifyInfo | 同作废 |
| RabbitMq_Send_Exchange / RabbitMq_Send_RouteKey | `Coupon.SendNotify` / `Coupon.UseStatusSend` | SendNotifyInfo | `UseStateNotifyTask.SendNotify()`（V1 发券） |
| RabbitMq_Send_ExchangeV2 / RouteKeyV2 | `Coupon.SendNotifyV2` / `Coupon.UseStatusSendV2.[business].[mallid]` | SendNotifyInfo | 同上（V2 topic） |
| RabbitMq_Use_ExchangeV2 / RabbitMq_Expire_RouteKeyV2 | `Coupon.NotifyV2` / `Coupon.UseStatusExpireV2.[business].[mallid]` | ExpireNotifyInfo | `UseStateNotifyTask.ExpireNotify()`（V2 topic） |
| Custom_RabbitMq_Send_Exchange / RouteKey | `Coupon.SendNotifyCustom` / `Coupon.UseStatusSendCustom.[business].[mallid]` | SendNotifyInfo | `CustomUseStateNotifyTask`（定制即时） |
| RabbitMq_Donation_RouteKey | `Coupon.Donation` | DonationNotifyModel | `DonationService.ReceiveDonationFollowUp()` |

通知 DTO 在 `Mc.CardVoucher.Shared/Mc.CardVoucher.ContractModel/DTO/Taskz/Coupon/`（SendNotifyInfo、UseNotifyInfo、UseCancelNotifyInfo、ExpireNotifyInfo、InvalidNotifyInfo）与 `DTO/Taskz/Donation/DonationNotifyModel`。

### 券状态通知四通道（拆分演进结果）

git 信号「从2通道拆成4通道」，代码证据 `CouponUseStateNotifyTaskRepositoryAsync`：

| 通道 | 端点 | 筛选条件 | ChangeType |
|------|------|---------|-----------|
| 快速 | `UseState/NotifyQuick` | `GetPendingQuick()` | Use、CancelVerification、ReturnCoupon |
| 券过期 | `UseState/NotifyExpire` | `GetPendingExpire()` | Expire |
| 券发放-后台发券和MA | `UseState/NotifyReceiveLarge` | `GetPendingReceiveLarge()`：渠道 ∈ {MPSendCoupon, MarketingAutomationActive/Timing(±_Group)} | Receive |
| 券发放-其他 | `UseState/NotifyReceiveOther` | `GetPendingReceiveOther()`：渠道 ∉ 上述集合 | Receive |
| 定制即时（第5通道） | `UseState/NotifyCustom` | CustomTask 表 + 配置的商场/券类型 | Receive |

### HistoryDataKeep（冷热分离执行侧）

`DataKeepService.Work()` 用 `ObjectFactory.GetInsByInterface<IKeep>()` 反射加载全部 KeepProvider（`TS.Service/HistoryDataKeep/KeepProvider/`）：
- `CouponExpiredNoticeTaskData`：已处理或创建超 10 天 → 直接删除（Keep 方法 `throw new Exception()`，不做归档）。
- `SendCouponNoticeTaskData`：同规则直接删除。
- `OperatingLogData`：操作日志切割。
- 每次 Keep 操作写 `KeepLog`（TraceID、表名、数量、描述，`TS.Service/LogR/KeepLogRepository.cs`）。

**边界**：约两年前历史券到 `_Keep` 冷表的切割由仓外定时脚本执行（2026-09-15 用户确认），本仓 `DataKeepService` 仅做任务表自身的过期清理。存储视角（冷表机制、Keep 仓储）归券明细域 KB。

## §6 核心业务规则与隐性约束

1. **任务幂等靠"锁定+删除"而非状态机**【AI 易错点】：绝大多数任务表无 TaskStatus 字段，`GetByLock()`（条件 `!IsLock || LockTime <= 30秒前`，`FindOneAndUpdateAsync` 原子置锁）防并发，`Finish()` 物理删除表示完成。改任务逻辑时若在删除前抛异常，任务 30 秒后会被重新执行——**必须保证执行体幂等**（如 `SendCouponService.SendCouponFollowUp()` 中各子步骤重复执行会重复写统计/生命周期，靠"任务已删"兜底不重入，中断场景存在重复写风险）。
2. **锁失败 ≠ 失败**【AI 易错点】：`GetByLock()` 返回 null 时走 `TaskExistsHandle()`：任务仍存在=被其他实例锁定（返回 Bad）；任务不存在=已完成（返回 Ok 直接成功）。Hangfire 重复回调由此自然幂等。写新的执行型端点必须复制此模式。
3. **通知 5 秒延迟防主从延迟**【AI 易错点】：`CouponUseStateNotifyTaskRepositoryAsync.GetPendingFilter()` 强制 `CreateTime <= DateTime.Now.AddSeconds(-5)`（注释原文：防止主从同步延迟导致推送消息数据不全）。新增通知通道若绕过此过滤会导致消息体缺字段。
4. **废弃任务只清 Doris，不清 ES**：`SendAbandonedTaskService.Handle()` 中 ES 逐条删除已整段注释（git：「注释掉ES数据删除逻辑」），仅保留 `CardVoucherInfoRepository_Doris.DeleteByIDs()` 批量删除。原因与升级路径未记录（待补充）。
5. **过期任务分快慢双通道**：`CouponExpiredTask.Expire(bool useFastPipeline)` 按投放渠道（`PutInChannel.ChannelEnumValue`）分流——快速通道=团购(Groupbuy)+电商(ShoppingMall)，普通通道=其余+PICID=0。渠道 ID 列表内存缓存 1 小时（`PutInChannelCacheValues`）。全量端点 `/Expire` 与双通道端点并存，调用哪个由 TSP 侧配置决定。
6. **过期通知仅团购渠道生成**：`CouponExpiredTask.SaveExpiredCoupon()` 中 `expireNoticeIncludeList = {4}`（团购），硬编码渠道白名单（曾有排除列表 9/22/28 的注释演进）。改渠道范围需改代码非配置。
7. **"发放即过期"的券由发券 FollowUp 兜底**：`SendCouponService.CouponExpireFollowHandle()`——`UseState==Expire && OverdueTime <= task.CreateTime` 的券直接调 `CouponExpiredTask.CouponExpireFollowHandle()`，因过期服务对这类券的处理顺序不可靠（注释自述）。
8. **发券失败退库存走 couponmc 接口**：`MPSendCouponService.HandCouponResult()` 对每张失败券拼接 `PutInCouponEntity(StoreCount=-1)` 调 `PutInCouponBatch()`，成功券则写 `MpSendUserMsgTask`（先记录、等整任务结束才发消息）。
9. **MpSend 消息双段式**：整条后台发券任务到终态（Success/PartSuccess/AllFail）才写 `MpSendMsgGroupTask`（聚合触发器），`LiftBanUserTask` 分批解禁（2000/批）用户消息任务，`SendUserMsgTask` 再逐条调消息中心 2.0。失败重试上限 3 次、失败延后 1 分钟（`MpSendMsgService`）。
10. **Custom 即时通知是配置驱动的定制层**：`TaskService.SaveCouponUseStateNotityTaskCustom()` 按 `Custom_Send_MQ_MallIDList`（product=12949）+ `Custom_Send_MQ_TypeList`（=5）过滤后写入 CustomTask 表，与常规通知双轨（git：「增加定制的券状态变更通知……为了特定场景下的即时性」）。
11. **结算任务走独立 Mongo 库**：`CouponInfoCompleteTaskRepository : CouponSettlement_ExtBaseRepository_Mongo`（db=`CouponSettlement`，连接串键 `MongoDB_MP_CouponSettlement`），与本域 `Coupon_Ext` 物理分库。核销/撤销核销各写一次（`SaveCouponInfoCompleteTask()`），消费方在本仓无端点（§9 待确认）。
12. **死代码辨别**：`UseStateNotifyService/` 整目录（Hangfire 限流旧方案）与 `CouponUseStateNotifyTaskRepository_支持hangfire限流.cs` 均被 csproj `<Compile Remove>` 排除——同名类双文件中**生效的是不带后缀的那个**，改通知仓储勿改错文件。
13. **发券后续推送限制为每次调用两路并发**：`SendCouponSyncHangfire()` 每次 `GetWait(500)` 后均分两组（奇数相差 1 条），两组通过 `Task.Run` 各自顺序 `Send`，`Task.WhenAll` 完成后合并成功集合并统一 `PressIn()`。必须在同一批查询结果内分组，不能让两个工作任务分别 `GetWait()`，因为该查询不占锁；两路限制不覆盖其他 HTTP 调用或服务实例。调整并发前核对 SDK 通道管理：当前 `Mc.HF.Staging.Client 3.6.5` 使用 `Mc.HF.SDK.RabbitMQ 3.6.4`，`RabbitPublishService.Send()` 每次借用 channel、finally 归还，`ChannelPoolService.GetChannel()` 加锁出队，支持独立 channel 并发推送（依据：本地对应 NuGet DLL 的 IL 核验）。

## §7 常见易忽略条件与验证路径

1. **任务积压排查**（Mongo Shell / mongosh，连 `MongoDB_MP_Coupon_Ext` 的 `Coupon_Ext` 库）：
   ```js
   // 通知任务按通道分布
   db.CouponUseStateNotifyTask.aggregate([
     {$match: {CreateTime: {$lte: new Date(Date.now()-5*1000)}}},
     {$group: {_id: {t: "$ChangeType", c: "$ChangeChannel"}, n: {$sum: 1}}}, {$sort: {n: -1}}])
   // 发券后续任务积压（未压入 Hangfire 的）
   db.SendCouponFollowUpTask.countDocuments({IsPressIn: false})
   // 后台发券推送失败待重试
   db.MPSendRequestTask.countDocuments({IsHFError: true})
   // 过期任务按到期日分布
   db.CouponExpireTask.aggregate([
     {$group: {_id: "$OverdueTimeFormat", n: {$sum: 1}}}, {$sort: {_id: -1}}, {$limit: 10}])
   ```
2. **手工触发单任务**（test 环境，绕过 TSP 直接验证执行型端点）：`POST http://{ts-host}/Coupon/v1/SendCoupon/FollowUp`，body `{"Data": "<任务ObjectId>"}`（Hangfire 回调即此格式）。
3. **编译验证**：`dotnet build source\Mc.CardVoucher.TS.sln`（TS 域改动）；改 Shared 实体/枚举时需评估全部 5 个 solution（`Mc.Coupon.API.sln` 等均引用 TS 所在的 Shared 项目）。
4. **改通知内容先查 MQ 消费方**：通知 RouteKey（`Coupon.UseStatus*` 系列）被外部业务系统订阅，改 DTO 字段（`Taskz/Coupon/*NotifyInfo`）是跨系统契约变更，仓内 grep 不到全部消费方。
5. **Keep 清理确认**：`db.KeepLog.find().sort({CreateTime:-1}).limit(20})` 查最近切割记录（表名/数量/描述），判断清理任务是否在跑。

## §8 关联文档

| 文档 | 边界关系 |
|------|---------|
| `docs/COUPON_INFO_KNOWLEDGE_BASE.md`（券明细域） | 任务变更券明细状态；Doris/ES/冷表多存储机制归该域；本域持有冷热分离的执行视角（DataKeepService），存储视角归其 |
| `docs/COUPON_SEND_KNOWLEDGE_BASE.md`（发券域） | 后台发券产生 MPPutInCouponRule→本域 MpSend 分解消费执行；MPPutInState 状态机归该域 |
| `docs/COUPON_VERIFICATION_KNOWLEDGE_BASE.md`（核销域） | 核销/撤销核销产生 ChangeCouponFollowUpTask、CouponUseStateNotifyTask(Use)、CouponInfoCompleteTask；核销业务规则归该域 |
| `docs/COUPON_TEMPLATE_KNOWLEDGE_BASE.md`（券模板域） | RuleEditJoinPartTask 由模板变更（MP GroupRuleService）产生，本域消费刷新存量券 |
| `docs/消息中心1.0下线调整记录.md` | 消息中心 1.0 已下线（领券/即将过期两条推送链删除）；MpSend 用户消息现走 2.0 `MessageService`（`Service_MessageCenter2` 配置） |

## §9 覆盖度与待补充项

### 弱信号处置（git 信号核实结果）

| 信号 | 核实结果 | 处置 |
|------|---------|------|
| 「定制的券状态变更通知……即时性」 | 采信：`CustomUseStateNotifyTask` + `TaskService.SaveCouponUseStateNotityTaskCustom()` 双轨 | §2/§5/§6 已记录 |
| 「2通道拆成4通道」 | 采信：`CouponUseStateNotifyTaskRepositoryAsync` 四个 GetPending 方法 + 四端点（另加定制即时共5通道） | §5 已记录 |
| 「注释掉ES删除逻辑/添加doris删除」 | 采信：`SendAbandonedTaskService.Handle()` ES 删除注释、Doris DeleteByIDs 保留 | §6.4 已记录 |
| 「去掉消息中心1.0」（f23b59798） | 采信：引用 `docs/消息中心1.0下线调整记录.md` | §8 已链接 |
| 「更换实时任务在正式环境的tsp集群」（6fae12568） | 采信：TSPConfig Apollo 配置存在于 test/product appsettings | §2 触发机制已记录 |
| 「后台发券结束后给用户发小消息通知 去掉定时发送配置」 | 部分采信：现为双段式（GroupTask→UserMsgTask），"去掉定时发送配置"的具体演进细节未在代码留下痕迹 | §6.9 已记录现状 |
| 用户 Q&A「冷表切割由仓外脚本执行」 | 采信（来源：用户补充 2026-09-15） | §5 Keep 边界已记录 |

### 待补充项

- [待确认] **TSP 平台侧 cron 配置**：各端点的调度周期/并发数在 mc.tsp 平台配置，本仓不可见。需要运维侧导出端点-周期清单。
- [待补充] **Staging SDK 并发契约来源**：补充匹配版本的 SDK 源码或官方线程安全说明；当前 §6.13 的通道池依据来自本地 DLL 核验，升级 SDK 时需复核，避免每次优化都重新分析二进制。
- [待确认] **CouponInfoCompleteTask 消费方**：couponmc 写入后由谁消费（本仓 5 个 solution 均无消费端点；可能为独立结算服务或已废弃）。
- [待确认] **CouponUserComplementTask / MakeCouponUserTask 消费方**：TS 侧有写入（`UseCouponService.FollowUp()`）但无消费端点；遗留 `Mc.CardVoucher.TaskService` 有旧实现（`MakeUpCouponInfo/`），活跃消费方待确认。
- [待确认] **废弃任务 ES 删除注释的原因**（是 ES 已不支持该删除方式还是数据一致性考虑）。
- [待补充] SendCouponNoticeTask（领券成功推送）的消费链路——消息中心 1.0 下线后其消费方（原 `SendSuccessService`）已删除，当前是否仍有活跃消费方需另行确认（`docs/消息中心1.0下线调整记录.md` 部署注意一节同样遗留此问题）。
- [待补充] `MPSendRequestTaskRepositoryAsync.GetListByHFError()` 注释中 MPPICRID 138151/138353/152947/155044 的手工重试历史背景（代码内注释已有部分说明）。

### 覆盖度说明

- 端点覆盖：ts-couponmc 17 个活跃端点 + ts-mpsend 5 个端点（含 1 个 Obsolete）全部核实到 Service 方法级。
- 任务表覆盖：14 张任务表中 6 张逐字段核实，其余结构级核实。
- 未覆盖（明确排除）：`Mc.CardVoucher.TaskService/`（遗留）、`Mc.CardVoucher.ControlSystem/`（运维工具域）、`MallNewsMessageSendTask`/`UserExportTask`（导出/消息推送域）、`GeneratePDF`/`GenerateQRCode`（券码域 backlog）。
