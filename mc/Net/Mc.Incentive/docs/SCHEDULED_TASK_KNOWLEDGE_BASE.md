# 定时任务与补偿 Knowledge Base

## §0 Contents

| § | Title | When |
|---|------|------|
| §1 | 业务背景与核心概念 | 第一次接触 Task Host |
| §1.5 | 架构总览 | 需要看任务宿主与任务池 |
| §2 | 核心业务流程 / 状态机 | 改任务、调度、补偿 |
| §2.5 | 物理路径速查 | 直接定位代码目录 |
| §3 | 本域代码入口索引 | 按任务场景找入口 |
| §4 | 本域集合与字段索引 | 改任务字段、锁、状态 |
| §5 | 流程 / 组件 / 任务 / MQ 索引 | 改编排与配置 |
| §6 | 核心业务规则与隐藏约束 | 改代码前必须扫一遍 |
| §7 | 验证路径 | 改完如何验证 |
| §8 | 关联文档 | 跨域阅读 |
| §9 | 覆盖度与待补充 | 判断文档可信度与空白 |

## §1 业务背景与核心概念

满赠的异步动作由 Task Host 承担：扣积分、发赠品、汇总发放状态、回滚名额、生成导出文件、补全用户手机号。它不是消息队列消费者，而是“Windows 服务 + 多线程定时器 + MongoDB 任务池”的组合。

核心概念：

- **Handle**：一个定时任务包装器。继承 `Handle`，实现 `ProcessWorkAction`，在 `GetIntervalMilliseconds` 返回间隔；`Run()` 起后台线程，`Stop()` 停止。
- **任务宿主**（`Mc.Incentive.Task.Wins`）：Windows 服务入口；交互模式下可直接控制台运行。`EnvironmentType=1`（预发布）不启动任务。
- **任务池**（`OrderPoolTask`）：`Pay=1`、`SendGift=2`、`OrderSendState=3` 三类任务共用集合，按 `ID="{PoolTaskType}_{OrderID}"` 唯一。
- **扫描器**：把业务状态（`ProcessWait` / `SendLater`）转成任务池记录；执行器再消费任务池。
- **执行次数**（`ExecuteCount`）：任务已执行次数；不同任务有不同上限（扣分 1 次、发放 2 次、状态汇总 2 次）。
- **任务锁**（`IsLock` / `LockTime`）：批量加锁，防多线程 / 多实例重复执行。
- **任务结束**（`State=Deleted`）：只表示“不再执行”，不代表业务成功。
- **补偿**：名额回滚 `InventoryRollbackTask`、发放兜底 `SendMaxHandle`、导出失败重试由运营重新创建任务。
- **配置**：间隔、导出上限、上传地址来自 `app.config` / 配置中心，通过 `ConfigHelper` 读取。

## §1.5 架构总览

```mermaid
graph TD
    A[Mc.Incentive.Task.Wins MainService] --> B[OrderPayPoolHandle]
    A --> C[IncentiveOrderPayHandle]
    A --> D[OrderSendPoolHandle]
    A --> E[SendGiftHandle]
    A --> F[StoreRollbackHandle]
    A --> G[SendStateHandle]
    A --> H[JoinRecordListHandle]
    A --> I[UserCompletionHandle]
    B --> J[OrderPayPoolTask]
    C --> K[IncentiveOrderPayTask]
    D --> L[OrderSendPoolTask]
    E --> M[SendGiftTask]
    F --> N[StoreRollbackTask]
    G --> O[SendStateTask]
    H --> P[JoinRecordListTask]
    I --> Q[UserCompletionTask]
    J --> R[(OrderPoolTask Pay)]
    L --> S[(OrderPoolTask SendGift)]
    M --> S
    O --> T[(OrderPoolTask OrderSendState)]
    K --> U[(IncentiveOrder)]
    N --> V[(IncentiveAdvancedRule)]
    P --> W[(ExportExcel)]
    Q --> X[(ExtraChanceInfo)]
```

## §2 核心业务流程 / 状态机

### 2.1 任务宿主启动

`MainService.OnStart`：

1. `EnvironmentType == 1`（预发布）直接返回，不启动任何任务；
2. `ShardServiceClientInit` 初始化用户中心与满赠 Service 的 RPC 客户端；
3. 注册并 `Run()` 八个 Handle：
   - `OrderPayPoolHandle`、`IncentiveOrderPayHandle`；
   - `OrderSendPoolHandle`、`SendGiftHandle`；
   - `StoreRollbackHandle`；
   - `SendStateHandle`；
   - `JoinRecordListHandle`；
   - `UserCompletionHandle`。

`OnStop` 按相同顺序 `Stop()`。

### 2.2 Handle 执行模型

`Handle.ProcessWork`：

- 第一次循环跳过 `ProcessWorkAction`（`isFirst=true`），先等待一个间隔；
- 之后每轮：执行 `ProcessWorkAction` → `Reset.WaitOne(interval)`；
- 异常被捕获并写日志，然后继续等待，不会杀死线程；
- `Stop()` 置 `isRun=false`、唤醒等待、等待线程退出。

因此任务不是“启动立即执行”，而是启动后等一个间隔再跑；排查“服务刚启动为什么没处理”时先看这个。

### 2.3 扣积分链路

1. `OrderPayPoolTask.PayToPool` 扫描 `OrderState=ProcessWait` 的订单（每批 100）；
2. `SetWaitPayPayToProcessing(ids)` 把订单改为 `Processing`；
3. 为每单插入 `OrderPoolTask { PoolTaskType=Pay, ExecuteCount=0 }`；
4. `IncentiveOrderPayTask.GetOrderPay` 取 `Pay` 任务（`ExecuteCount < 1`、间隔 60 秒、最多 100）；
5. 批量加锁后逐单 `ToPay`；
6. `ToPay`：
   - 读订单；
   - 调用户中心 `ModifyVipBonusAsync`，`Bonus = -(SubtractScore * SendIARCount)`、`BonusAction=FullGift_Redu`、`BonusTime=Order.CreateTime`、`RefID=OrderNumber`；
   - 返回 `Success` 或 `RepeatSubmit` → 任务 `Deleted`、订单 `Success`、写统计；
   - 其他 → 订单 `Fail`、写 `InventoryRollbackTask`；
   - 写 `OrderLifeCycle`（`PlaceAnOrder` / `PlaceAnOrderFail`）；
   - `ExecuteCount >= 1` 或任务已删除时 `UpdateOrderByPay(order)`。

### 2.4 发放链路

1. `OrderSendPoolTask.SendToPool` 扫描 `OrderState=Success && SendState=SendLater`；
2. 订单改 `Sending`，插入 `SendGift` 任务；
3. `SendGiftTask.GetOrderSend` 取 `SendGift` 任务（`ExecuteCount < 2`、间隔 120 秒、最多 100）；
4. `ToSend` 调 Service `GetAllBySend(SendState=SendWait)`；
5. 成功 → 任务 `Deleted`；异常记日志；
6. `ExecuteCount >= 2` 仍 `Normal` → 任务 `Deleted`；
7. `SendMaxHandle` 把剩余 `SendWait` 标 `SendFail`（“系统异常”），补 `OrderSendState` 任务。

### 2.5 发放状态汇总

`SendStateTask.SendStateUpdate`：

- 取 `OrderSendState` 任务（`ExecuteCount < 2`、间隔 60 秒、最多 100）；
- 按订单聚合订单项；
- 计算订单级状态：全部成功 → `SendSuccess`；全部失败 → `SendFail`；混合 → `PartialSuccess`；
- 更新订单 `SendState`；
- 写 `OrderLifeCycle`（`OrderSendStateChange`，“自动更新订单总的发送状态”）；
- 把所有取出的任务置 `Deleted`。

### 2.6 名额回滚

`StoreRollbackTask.StoreRollback`：

1. 取 `InventoryRollbackTask`（`ExcuteCount < 1`）；
2. 调 `IncentiveAdvancedRuleService.CountRollBack(IARID, StoreCount)` 把名额加回；
3. 任务 `State=Deleted`、`Msg="成功"`。

`InventoryRollbackTask.ExcuteCount` 是历史拼写（不是 `ExecuteCount`），改字段时不要“纠正”。

### 2.7 导出任务

`JoinRecordListHandle` 每 10 秒调 `JoinRecordListTask.ExportJoinRecordList`，从 `ExportExcel` 队列取一条任务执行。详见 `docs/STATISTICS_EXPORT_KNOWLEDGE_BASE.md`。

### 2.8 用户信息补全

`UserCompletionTask.Completion`：

- 只处理 `ExtraChanceInfo.Mobile` 为空的记录；
- 每批最多 5000；
- 用静态 `EciMaxID` 做游标，按 ID 递增扫描；
- 调用户中心批量查用户信息，回填手机号；
- 其他表的补全仍是 TODO。

### 2.9 任务状态机

```mermaid
stateDiagram-v2
    [*] --> Normal: 入池
    Normal --> Deleted: 执行成功
    Normal --> Deleted: 达到最大执行次数
    Normal --> Normal: 执行失败但未达上限
    Deleted --> [*]
```

注意：`Deleted` 同时覆盖“成功”和“放弃”，业务结果要看订单 / 赠品状态，不能只看任务状态。

## §2.5 物理路径速查

| Directory (relative to project root) | Contents | Key classes / file count |
|------|------|--------|
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Wins/MainService.cs` | Windows 服务启动 / 停止、任务注册 | `OnStart`、`OnStop` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Wins/Program.cs` | 服务 / 控制台入口 | `Main` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Handle.cs` | 定时任务基类 | `Run`、`Stop`、`ProcessWork` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/ConfigHelper.cs` | 间隔、导出、上传、RPC 配置 | `*Time`、`MaxExportCount`、`SingleQueryCount` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/Pay/` | 扣积分入池 / 执行 | `OrderPayPoolTask`、`IncentiveOrderPayTask` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/SendGift/` | 发放入池 / 执行 / 兜底 | `OrderSendPoolTask`、`SendGiftTask`、`SendMaxHandle` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/SendStateTask.cs` | 订单级状态汇总 | `SendStateUpdate` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/StoreRollbackTask.cs` | 名额回滚 | `StoreRollback` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/UserExportTask/` | 参与记录导出 | `JoinRecordListTask`、`JoinRecordListHandle` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/UserInfo/` | 用户信息补全 | `UserCompletionTask`、`UserCompletionHandle` |
| `source/Mc.Incentive.Task/Mallcoo.Incentive.Task.Service.WebApi/` | Task Web API 宿主 | `Program.cs`、`Controllers/` |
| `source/Mc.Incentive.Task/Mc.Incentive.ConsoleSystem/` | 控制台宿主 | `Program.cs` |

## §3 本域代码入口索引

| Scenario | Entry | Class/method/config | Notes |
|---|---|---|---|
| 启动 / 停止全部任务 | `MainService.OnStart` / `OnStop` | Wins | 预发布跳过 |
| 任务基类 | `Handle` | Core | 首轮跳过、异常继续 |
| 扣积分入池 | `OrderPayPoolTask.PayToPool` | Core | `ProcessWait` → `Processing` |
| 扣积分执行 | `IncentiveOrderPayTask.GetOrderPay` / `ToPay` | Core | 用户中心扣分 |
| 发放入池 | `OrderSendPoolTask.SendToPool` | Core | `SendLater` → `Sending` |
| 发放执行 | `SendGiftTask.GetOrderSend` / `ToSend` | Core | 调 Service |
| 发放兜底 | `SendGiftTask.SendMaxHandle` | Core | 剩余 `SendWait` → `SendFail` |
| 状态汇总 | `SendStateTask.SendStateUpdate` | Core | `OrderSendState` |
| 名额回滚 | `StoreRollbackTask.StoreRollback` | Core | `InventoryRollbackTask` |
| 导出 | `JoinRecordListTask.ExportJoinRecordList` | Core | 10 秒 |
| 用户补全 | `UserCompletionTask.Completion` | Core | 5000 / 批 |
| 间隔配置 | `ConfigHelper.*Time` | Core | 单位秒 |
| Task Web API | `Mallcoo.Incentive.Task.Service.WebApi` | WebApi | `ExportController`、`OrderController`、`UserController`、`TestController` |

## §4 本域集合与字段索引

### 4.1 `OrderPoolTask`

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` | `"{PoolTaskType}_{OrderID}"` | 同订单同类型唯一 |
| `OrderID` | `long` | 订单 ID | — |
| `MallID` | `long` | 商场 | — |
| `PoolTaskType` | enum | `Pay=1`、`SendGift=2`、`OrderSendState=3` | 共用集合 |
| `IsLock` / `LockTime` | `bool` / `DateTime` | 任务锁 | 防并发 |
| `ExecuteCount` | `int` | 已执行次数 | 扣分 1、发放 2、汇总 2 |
| `Request` / `Response` | `string` | 最近请求 / 响应 | 排查 |
| `CreateTime` / `UpdateTime` | `DateTime` | 时间戳 | — |
| `State` | `StateType` | `Deleted` = 任务结束 | 不等于成功 |

### 4.2 `InventoryRollbackTask`

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` (ObjectId) | 主键 | — |
| `IBRID` | `long` | 活动 ID | — |
| `IARID` | `long` | 档位 ID | 回滚目标 |
| `StoreCount` | `int` | 回滚数量 | 正数 |
| `CreateTime` / `UpdateTime` | `DateTime` | 时间戳 | — |
| `ExcuteCount` | `int` | 已执行次数 | 拼写是 `Excute` |
| `Msg` | `string` | 结果说明 | 成功 / 失败 |
| `State` | `StateType` | 任务状态 | 执行后 `Deleted` |

### 4.3 `ExportExcel`

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` | 任务 ID | — |
| `UID` | `long` | 创建人 | — |
| `MallID` / `GroupID` | `long` | 商场 / 集团 | 二选一 |
| `FilterExp` | `string` | 查询条件 | Task 解析 |
| `ExportExcelStatus` | enum | `Queue` / `ExportSuccess` / `Failure` | 队列 |
| `DownloadUrl` | `string` | 下载地址 | 成功后回写 |

### 4.4 配置项

| Key | Unit | Meaning |
|---|---|---|
| `OrderSendPoolTime` | 秒 | 待发放订单入池间隔 |
| `SendGiftTime` | 秒 | 发放执行间隔 |
| `SendStateTime` | 秒 | 订单发放状态汇总间隔 |
| `OrderPayPoolTime` | 秒 | 待扣分订单入池间隔 |
| `IncentiveOrderPayTime` | 秒 | 扣分执行间隔 |
| `StoreRollbackTime` | 秒 | 名额回滚间隔 |
| `UserCompletionTime` | 秒 | 用户信息补全间隔 |
| `MaxExportCount` | 条 | 单次导出上限 |
| `SingleQueryCount` | 条 | 导出单页查询量 |
| `Site_Upload` | URL | 文件上传地址 |
| `EnvironmentType` | 枚举 | 0 测试、1 预发布、2 生产、10 本地 |

## §5 流程 / 组件 / 任务 / MQ 索引

| Type | Id | Code entry | When used |
|---|---|---|---|
| Job | 扣分入池 | `OrderPayPoolHandle` → `OrderPayPoolTask` | `ProcessWait` |
| Job | 扣分执行 | `IncentiveOrderPayHandle` → `IncentiveOrderPayTask` | `Pay` 任务 |
| Job | 发放入池 | `OrderSendPoolHandle` → `OrderSendPoolTask` | `SendLater` |
| Job | 发放执行 | `SendGiftHandle` → `SendGiftTask` | `SendGift` 任务 |
| Job | 状态汇总 | `SendStateHandle` → `SendStateTask` | `OrderSendState` 任务 |
| Job | 名额回滚 | `StoreRollbackHandle` → `StoreRollbackTask` | `InventoryRollbackTask` |
| Job | 导出 | `JoinRecordListHandle` → `JoinRecordListTask` | `ExportExcel` |
| Job | 用户补全 | `UserCompletionHandle` → `UserCompletionTask` | `ExtraChanceInfo.Mobile` 空 |
| Component | 任务锁 | `OrderPoolTask.IsLock` / `LockTime` | 批量执行前 |
| Component | 用户中心 RPC | `ModifyVipBonusAsync` | 扣积分 |
| Component | 满赠 Service RPC | `GetAllBySendAsync` | 发放 |
| MQ | 无本域 MQ | — | 任务池替代消息队列 |

## §6 核心业务规则与隐藏约束

- 【AI pitfall】`OrderPoolTask.State=Deleted` 不代表成功。扣分达到执行上限、发放达到 2 次、状态汇总处理完，都会把任务置 `Deleted`；业务是否成功必须看订单 `OrderState`、赠品 `SendState`、`InventoryRollbackTask`。
- 【AI pitfall】`Handle` 首轮不执行，启动后先等一个间隔。服务刚启动时看不到处理结果是正常的；不要为了“立即跑”把 `isFirst` 逻辑删掉，否则所有任务会在同一时刻并发启动。
- 【Hidden dependency】任务间隔配置单位是秒，`Handle` 用 `TimeSpan.FromSeconds` 转换；`Handle` 构造函数的毫秒参数在多数子类被 `GetIntervalMilliseconds` 覆盖。改间隔时改配置键，不要直接改构造函数默认值。
- 【Hidden dependency】`OrderSendPoolTask` 先把订单 `SendLater` 改成 `Sending`，再入池。如果入池失败，订单会停在 `Sending`，不会再次被扫描；排查“订单一直发放中”要同时看订单状态和任务池是否有对应 `SendGift` 记录。
- 【Disambiguation】扣分任务 `IncentiveOrderPayTask` 的成功条件是 `Success` 或 `RepeatSubmit`；`RepeatSubmit` 视为成功，避免重复扣分。发放任务的积分也是同样规则；券 / 抽奖没有统一的 `RepeatSubmit` 语义，要看各自返回码。
- 【AI pitfall】`SendStateTask` 的 `isAllSuccess` / `isAllFail` 在订单循环外初始化，多个订单会互相污染；已确认这是当前代码的缺陷。不要假设汇总出的 `SendSuccess` / `SendFail` 一定准确，修的时候要把标志位移到每个订单内部。
- 【Hidden dependency】名额回滚任务字段是 `ExcuteCount`，不是 `ExecuteCount`；查询 / 更新时拼错会永远取不到任务。改实体时不要“顺手纠正”拼写，否则历史数据与新代码不一致。
- 【Hidden dependency】预发布 `EnvironmentType=1` 不启动任务；本地调试如果配置成 1，会看到“服务启动但什么都不做”。确认环境类型再排查任务逻辑。
- 【Low confidence】多实例部署时任务锁是否足够（`IsLock` 的过期 / 释放策略）未在本次阅读范围内完整确认；当前按单实例 / 短任务假设（证据：`OrderPoolTask` 锁字段与批量锁方法；待补：多实例部署说明）。

## §7 常见易漏条件与验证路径

- 改任务逻辑后，编译 Task：
  - `dotnet build source\Mc.Incentive.Task.sln`
- 本地用控制台模式启动 `Mc.Incentive.Task.Wins`（`Environment.UserInteractive=true`），确认八个 Handle 都打印启动日志，且首轮等待后开始处理。
- 构造一笔 `ProcessWait` 订单，确认 `OrderPayPoolTask` 把它改成 `Processing` 并生成 `Pay` 任务；扣分成功后订单 `Success`、统计增加。
- 构造一笔 `SendLater` 订单，确认 `OrderSendPoolTask` 改成 `Sending` 并生成 `SendGift` 任务；发放成功后任务 `Deleted`、订单级状态最终正确。
- 构造扣分失败，确认订单 `Fail` 且生成 `InventoryRollbackTask`；`StoreRollbackTask` 执行后名额加回、任务 `Deleted`。
- 把 `SendGiftTime` 调大，确认任务按新间隔执行；改回后确认不需要重启即可生效（若配置为静态只读，则需重启，按 `ConfigHelper` 实现判断）。
- 运行时验证（未执行，需环境）：Task WebApi `curl -s http://localhost:7239/Order/...`；WinS 无 HTTP 端口，需看 log4net 日志 / 控制台输出。

## §8 关联文档

- `docs/INCENTIVE_ORDER_KNOWLEDGE_BASE.md`：订单状态、扣积分分流、名额扣减。
- `docs/REWARD_SEND_KNOWLEDGE_BASE.md`：发放、补发、兜底、状态汇总。
- `docs/STATISTICS_EXPORT_KNOWLEDGE_BASE.md`：导出任务执行。
- `docs/EXTRA_CHANCE_KNOWLEDGE_BASE.md`：用户信息补全目标字段。
- `docs/LOTTERY_KNOWLEDGE_BASE.md`：抽奖 V2 发放约束。

## §9 覆盖度与待补充

- 代码推断覆盖：任务宿主、Handle 模型、八条任务链路、任务池字段、配置项、补偿语义均已读代码确认。
- 领域语言统一：本域统一使用“任务宿主 / Handle / 任务池 / 扫描器 / 执行器 / 兜底 / 名额回滚”；代码别名 `PoolTaskType`、`Handle` 保留在索引。
- 用户 / 材料：产品口径已由用户确认（异步发放、失败补偿、统计）；未提供运维部署手册、多实例策略、任务告警阈值。
- 多源证据：已读 Wins、Core、任务类、配置、实体；未启动服务，未连接 MongoDB。
- 问答补充：确认了首轮跳过、秒级间隔、任务删除不等于成功、发送先改状态后入池、状态汇总缺陷、预发布不启动；隐藏约束 9 条，消歧 1 条，验证路径 6 条。
- 待补充：多实例锁 / 任务抢占策略、任务积压监控与告警、`SendStateTask` 缺陷修复回归、各任务在生产的实际间隔与批量参数。

<!-- Generated by doc-init on 2026-11-10; positioning: quick reference before AI changes scheduled tasks and compensation jobs -->
