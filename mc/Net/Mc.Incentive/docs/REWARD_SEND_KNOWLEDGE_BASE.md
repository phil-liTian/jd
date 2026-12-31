# 赠品发放与失败补偿 Knowledge Base

## §0 Contents

| § | Title | When |
|---|------|------|
| §1 | 业务背景与核心概念 | 第一次接触发奖链路 |
| §1.5 | 架构总览 | 需要看同步发放与异步补偿 |
| §2 | 核心业务流程 / 状态机 | 改发放、补发、失败兜底 |
| §2.5 | 物理路径速查 | 直接定位代码目录 |
| §3 | 本域代码入口索引 | 按任务场景找入口 |
| §4 | 本域集合与字段索引 | 改赠品状态、外部流水号 |
| §5 | 流程 / 组件 / 任务 / MQ 索引 | 改编排、定时、MQ |
| §6 | 核心业务规则与隐藏约束 | 改代码前必须扫一遍 |
| §7 | 验证路径 | 改完如何验证 |
| §8 | 关联文档 | 跨域阅读 |
| §9 | 覆盖度与待补充 | 判断文档可信度与空白 |

## §1 业务背景与核心概念

满赠订单只负责“用户获得了领奖资格”；真正把积分、券、抽奖机会送到用户账户，是本域的职责。发放分两条路径：

1. **同步发放**：C 端 / MP 调 `IncentiveOrderService.GetScore` / `GetLottery` / `GetCoupon` / `GetAllBySend`，在请求内调用用户中心、券系统、抽奖系统；
2. **异步兜底**：Task Host 扫描待发放订单，把订单压入任务池，定时调用同一个 `GetAllBySend`；失败或超时后把剩余赠品标为失败，等待人工 / C 端补发。

核心概念：

- **订单项**（`IncentiveOrderItem`）：一份奖励。`SendIARCount=N` 时有 N 个订单项，每个订单项独立发积分、券、抽奖。
- **赠品级状态**（`SendStateType`）：`SendWait` 等待发送、`SendSuccess` 发放成功、`SendFail` 发放失败。每个积分 / 每条券 / 每条抽奖机会都有自己的状态。
- **订单级状态**（`OrderSendStateType`）：`SendLater` 待发放、`Sending` 发放中、`SendSuccess` 全部成功、`SendFail` 发放失败、`PartialSuccess` 部分成功。由 `SendStateTask` 汇总所有订单项得出。
- **发放流水号**：积分用 `SendScore.ScoreNumber`，券用 `SendCoupon.ID`，抽奖用 `SendLottery.ID`。这些 ID 是外部系统的幂等键 / 追踪号，不能重复生成。
- **重试**：同步接口失败时赠品保持 / 变为 `SendFail`；C 端与 MP 都只能对 `SendFail` 的赠品补发，不能对 `SendSuccess` 重复发。
- **任务池**（`OrderPoolTask`）：异步任务队列。`PoolTaskType=SendGift` 表示待发放，`OrderSendState` 表示待汇总订单发放状态。任务 `State=Deleted` 只表示“任务结束”，不代表发放成功。
- **自动兜底**：`SendMaxHandle` 在任务结束后，把仍未成功的 `SendWait` 赠品统一标为 `SendFail`，消息“系统异常”，避免订单永远停在“发放中”。

## §1.5 架构总览

```mermaid
graph TD
    A[OrderSendPoolTask.SendToPool] -->|SendLater -> Sending| B[(IncentiveOrder)]
    A --> C[OrderPoolTask SendGift]
    C --> D[SendGiftTask.ToSend]
    D -->|GetAllBySend| E[IncentiveOrderService.GetAllBySend]
    E --> F[GetScore -> ClientUser.ModifyVipBonus]
    E --> G[GetCoupon -> CouponAPIClient.SendCoupon]
    E --> H[GetLottery -> Fun.APIClient.SendUserChance V2]
    D --> I[SendMaxHandle]
    I -->|SendWait -> SendFail 系统异常| J[(IncentiveOrderItem)]
    I --> K[OrderPoolTask OrderSendState]
    K --> L[SendStateTask.SendStateUpdate]
    L -->|汇总| M[(IncentiveOrder.SendState)]
    N[C 端 / MP 补发] --> E
```

## §2 核心业务流程 / 状态机

### 2.1 自动发放主链路

1. `OrderSendPoolTask.SendToPool` 扫描 `OrderState=Success && SendState=SendLater` 的订单（每批 100），把订单级状态改为 `Sending`，并为每单插入一条 `OrderPoolTask { PoolTaskType=SendGift, ExecuteCount=0, State=Normal }`。
2. `SendGiftTask.GetOrderSend` 从任务池取 `SendGift` 任务（最多 100 条，`ExecuteCount < 2`，间隔 120 秒），批量加锁后逐单 `ToSend`。
3. `SendGiftTask.ToSend` 增加 `ExecuteCount`，调 Service 客户端 `GetAllBySendAsync`，请求 `SendState=SendWait`、`OperatingMsg="赠品自动发放（发放所有赠品）"`。
4. Service `GetAllBySend` 校验订单可发放，按“积分 → 抽奖 → 券”的顺序发放该订单所有 `SendWait` 赠品；每个赠品成功后更新为 `SendSuccess`，失败更新为 `SendFail`，并记录 `SendMsg`。
5. 只要本次处理过赠品，`GetAllBySend` 就插入一条 `OrderPoolTask { PoolTaskType=OrderSendState }`，由 `SendStateTask` 汇总订单级状态。
6. `SendGiftTask.ToSend` 收到成功响应后把任务 `State=Deleted`；异常只记日志。`finally` 中若 `ExecuteCount >= 2` 且任务仍 `Normal`，也会把任务置 `Deleted`。
7. 任务结束后 `SendMaxHandle` 检查该订单所有订单项：仍有 `SendWait` 的赠品，统一改为 `SendFail`、`SendMsg="系统异常"`，并补一条 `OrderSendState` 任务。

### 2.2 积分发放 `GetScore`

- 对每个 `SendScore` 调 `Mc.ClientUser.Service.Client.APIClient.ModifyVipBonusAsync`：
  - `BonusAction=FullGift`；
  - `RefID=SendScore.ScoreNumber`；
  - 积分值 `Score`。
- 返回码为 `Success` 或 `RepeatSubmit` 都视为成功，`SendState=SendSuccess`；其他返回码为失败。
- 异常捕获后返回 `Code=-1`、消息“服务器错误”，该积分保持 / 置为失败。
- 积分是三类赠品里唯一“重复提交也算成功”的，依赖 `ScoreNumber` 做幂等。

### 2.3 券发放 `GetCoupon`

- 构建 `Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam`：
  - `IsAllSuccess=false`，允许部分成功；
  - `MallID`、`GroupID`；
  - `ChangeChannel = groupID > 0 ? Incentive_Group : Incentive`；
  - `ChangePlatform` 由订单 `DataSource` 映射；
  - `ReceiveState=Receive`；
  - 每个 `SendCoupon` 对应一个用户信息：`BussinessID=OrderNumber`、`TraceID=SendCoupon.ID`、`UserID`、`CardNo`、`Mobile`、`NickName`、`UserName`、`PICMID`。
- 调 `CouponAPIClient.SendCoupon`；单条返回码为 `Success` 或 `CouponReceive` 视为成功，并保存 `CVIID`；其余为失败。
- 因为 `IsAllSuccess=false`，同一批里可能一部分券成功、一部分失败；每个 `SendCoupon` 独立更新状态。

### 2.4 抽奖发放 `GetLottery`

- 先按 `{BIID, LotteryType}` 分组，累加同组 `SendCount`，每组只调一次外部接口。
- `CallSendLottery` 只允许 `Version == LotteryVersionType.V2`；V1 直接返回失败“老版抽奖(V1)已下线，不支持发放”。
- V2 调 `Mallcoo.Fun.Service.Client.APIClient.SendUserChance`，请求 `UserAddChanceParam`：
  - `MallID`、`TracID=SendLottery.ID`、`ChannelNo=26`；
  - `ChannelBusinessID=IARID`、`ChannelBusinessName=IARName`；
  - `SendUserChances[0].UserID`；
  - `SendUserChanceItems[0] = { LotteryID=BIID, Count=SendCount, LotteryType }`。
- 接口成功后，把该组内每个 `SendLottery` 都标为成功；失败则整组标失败。
- 抽奖 V1/V2 的完整背景见 `docs/LOTTERY_KNOWLEDGE_BASE.md`。

### 2.5 发放状态机

```mermaid
stateDiagram-v2
    [*] --> SendWait: 下单初始化
    SendWait --> SendSuccess: 发放成功 / RepeatSubmit
    SendWait --> SendFail: 外部失败 / 异常 / 系统兜底
    SendFail --> SendSuccess: C 端或 MP 补发成功
    SendFail --> SendFail: 补发仍失败
    SendSuccess --> [*]
```

订单级汇总：

```mermaid
stateDiagram-v2
    [*] --> SendLater: 下单
    SendLater --> Sending: 入发放池
    Sending --> SendSuccess: 所有赠品成功
    Sending --> SendFail: 所有赠品失败
    Sending --> PartialSuccess: 成功与失败混合
    SendFail --> Sending: 补发
    PartialSuccess --> Sending: 补发
```

### 2.6 补发入口

`GetScoreOne` / `GetLotteryOne` / `GetCouponOne`：

1. 校验 `MallID`、`UserID`、`OrderID`、`SendID`；
2. 按商场 / 集团查订单；
3. `CheckOrderBySend(order)`：
   - 订单不存在 → `ParamsError[99]`；
   - `OrderState != Success` → “抱歉，当前满赠参与记录不处于‘参与成功’状态，无法领取该赠品”；
   - `SendState == SendSuccess` → “...处于发送成功状态，无法再手动领取...”；
   - `ReturnOrderState != None && != ReturnFail` → 不允许领取；
4. 找到对应赠品，必须 `SendState == SendFail`，否则“当前赠品不处于发放失败状态，无法手动领取”；
5. 调对应发放方法，更新赠品状态；若变为 `SendSuccess`，补一条 `OrderSendState` 任务；写生命周期。

`GetAllBySend`：

- 要求订单级 `SendState` 为 `SendWait` 或 `SendFail`；
- 只处理传入状态匹配的赠品（自动发放传 `SendWait`，手动补发传 `SendFail`）；
- 按积分、抽奖、券顺序发放；
- 只要处理过赠品，就补一条 `OrderSendState` 任务；
- 写生命周期。

## §2.5 物理路径速查

| Directory (relative to project root) | Contents | Key classes / file count |
|------|------|--------|
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Record/IncentiveOrderService.cs` | 发积分 / 券 / 抽奖、补发、订单校验 | `GetScore`、`GetCoupon`、`GetLottery`、`GetAllBySend`、`CheckOrderBySend` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/Order/Controllers/V1/OrderController.cs` | 补发 API | `GetScoreOne`、`GetLotteryOne`、`GetCouponOne`、`GetAllBySend` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/SendGift/OrderSendPoolTask.cs` | 待发放订单入池 | `SendToPool`、`GetByWaitSend`、`SetWaitSendToSending` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/SendGift/OrderSendPoolHandle.cs` | 入池任务调度 | `OrderSendPoolHandle` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/SendGift/SendGiftTask.cs` | 发放任务执行、兜底 | `GetOrderSend`、`ToSend`、`SendMaxHandle` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/SendGift/SendGiftHandle.cs` | 发放任务调度 | `SendGiftHandle` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/SendStateTask.cs` | 订单级发放状态汇总 | `SendStateUpdate`、`CheckSendState` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/SendStateHandle.cs` | 汇总任务调度 | `SendStateHandle` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/SendGift/GiftFailTask.cs` | 旧失败补偿（已废弃） | 标 `[Obsolete]`，不要复用 |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Record/IncentiveOrderItem.cs` | 订单项与赠品列表 | `SendScore`、`SendCouponList`、`SendLotteryList` |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Record/Model/` | 赠品模型 | `SendCoupon.cs`、`SendLottery.cs`、`SendScore.cs` |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Other/OrderPoolTask.cs` | 任务池实体 | `PoolTaskType`、`State`、`ExecuteCount` |
| `source/Mc.Incentive.Shared/Mc.Incentive.Enum/Record/` | 发放状态枚举 | `SendStateType`、`OrderSendStateType` |

## §3 本域代码入口索引

| Scenario | Entry | Class/method/config | Notes |
|---|---|---|---|
| 自动发放订单入池 | Job | `OrderSendPoolTask.SendToPool` | 扫 `SendLater` |
| 自动发放执行 | Job | `SendGiftTask.GetOrderSend` / `ToSend` | 调 `GetAllBySend` |
| 发放兜底 | Job | `SendGiftTask.SendMaxHandle` | 剩余 `SendWait` → `SendFail` |
| 订单级状态汇总 | Job | `SendStateTask.SendStateUpdate` | 生成 `SendSuccess/SendFail/PartialSuccess` |
| C 端单积分补发 | `POST /Order/V1/GetScoreOne` | `IncentiveOrderService.GetScoreOne` | 只允许 `SendFail` |
| C 端单抽奖补发 | `POST /Order/V1/GetLotteryOne` | `IncentiveOrderService.GetLotteryOne` | 只允许 `SendFail` |
| C 端单券补发 | `POST /Order/V1/GetCouponOne` | `IncentiveOrderService.GetCouponOne` | 只允许 `SendFail` |
| C 端全部补发 | `POST /Order/V1/GetAllBySend` | `IncentiveOrderService.GetAllBySend` | 按状态批量 |
| MP 补发 | `/Incentive/Supplement*` | `IncentiveController.Supplement*` | 运营端 |
| 积分发放 | Service | `IncentiveOrderService.GetScore` | 用户中心 `ModifyVipBonus` |
| 券发放 | Service | `IncentiveOrderService.GetCoupon` | 券系统 `SendCoupon` |
| 抽奖发放 | Service | `IncentiveOrderService.GetLottery` → `CallSendLotteryV2` | 只走 V2 |
| 订单可发放校验 | Service | `IncentiveOrderService.CheckOrderBySend` | 状态 / 退单门禁 |
| 生命周期 | Service | `IncentiveOrderService.SaveOrderLife` | 写 `OrderLifeCycle` |

## §4 本域集合与字段索引

### 4.1 `IncentiveOrderItem`（赠品载体）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `long` | 订单项主键 | — |
| `OrderID` | `long` | 主单 ID | 发放入口按它找订单 |
| `OrderNumber` | `string` | 订单号 | 券 `BussinessID` 用它 |
| `SendScore` | `SendScore` | 积分赠品 | 含 `ID`、`ScoreNumber`、`Score`、`SendState`、`SendMsg` |
| `SendCouponList` | `List<SendCoupon>` | 券赠品 | 含 `ID`、`CVRID`、`PICMID`、`SendCount`、`SendState`、`SendMsg`、`CVIID` |
| `SendLotteryList` | `List<SendLottery>` | 抽奖赠品 | 含 `ID`、`BIID`、`LotteryType`、`Version`、`SendCount`、`SendState`、`SendMsg` |

### 4.2 `SendScore`

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` | 赠品 ID | 补发 `SendID` |
| `ScoreNumber` | `string` | 积分流水号 | `"{OrderNumber}_{份数序号}"`，用户中心幂等键 |
| `Score` | `int` | 积分值 | 档位 `SendScore` |
| `SendState` | `SendStateType` | 发放状态 | 初始 `SendWait` |
| `SendMsg` | `string` | 失败原因 | 外部返回或“系统异常” |

### 4.3 `SendCoupon`

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` | 赠品 ID（GUDI 32 位） | 券系统 `TraceID`，补发 `SendID` |
| `CVRID` | `long` | 券规则 ID | 外部券规则 |
| `PICMID` | `long` | 投放管理 ID | 券投放 |
| `SendCount` | `int` | 发放数量 | 每条券通常 1 |
| `SendState` | `SendStateType` | 发放状态 | 初始 `SendWait` |
| `SendMsg` | `string` | 失败原因 | 外部返回 |
| `CVIID` | `string` | 券实例 ID | 发放成功后回填 |

### 4.4 `SendLottery`

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` | 赠品 ID（GUDI 32 位） | 抽奖 `TracID`，补发 `SendID` |
| `BIID` | `long` | 抽奖活动 ID | V2 `LotteryID` |
| `LotteryType` | `int` | 抽奖类型 | 与 `BIID` 一起分组 |
| `Version` | `LotteryVersionType` | 抽奖版本 | 只允许 V2 |
| `SendCount` | `int` | 赠送机会数 | 同组累加 |
| `SendState` | `SendStateType` | 发放状态 | 初始 `SendWait` |
| `SendMsg` | `string` | 失败原因 | 外部返回 |

### 4.5 `OrderPoolTask`（任务池）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` | `"{PoolTaskType}_{OrderID}"` | 同一订单同类型任务唯一 |
| `OrderID` | `long` | 订单 ID | — |
| `MallID` | `long` | 商场 ID | — |
| `PoolTaskType` | enum | `Pay=1`、`SendGift=2`、`OrderSendState=3` | 不同任务共用集合 |
| `ExecuteCount` | `int` | 已执行次数 | 发放最多 2 次 |
| `IsLock` / `LockTime` | `bool` / `DateTime` | 任务锁 | 防并发执行 |
| `Request` / `Response` | `string` | 最近请求 / 响应 | 排查用 |
| `State` | `StateType` | `Deleted` 表示任务结束 | **不代表发放成功** |

## §5 本域流程 / 组件 / 任务 / MQ 索引

| Type | Id | Code entry | When used |
|---|---|---|---|
| Flow | 自动发放入池 | `OrderSendPoolTask.SendToPool` | `SendLater` 订单 |
| Flow | 自动发放 | `SendGiftTask.ToSend` → `GetAllBySend` | 任务池 `SendGift` |
| Flow | 发放兜底 | `SendGiftTask.SendMaxHandle` | 任务结束后仍有 `SendWait` |
| Flow | 订单级汇总 | `SendStateTask.SendStateUpdate` | `OrderSendState` 任务 |
| Flow | 手动补发 | `GetScoreOne` / `GetLotteryOne` / `GetCouponOne` / `GetAllBySend` | C 端 / MP |
| Component | 用户中心积分 | `ModifyVipBonusAsync` | 积分发放 / 扣减 |
| Component | 券系统 | `CouponAPIClient.SendCoupon` | 券发放 |
| Component | 抽奖系统 V2 | `Fun.APIClient.SendUserChance` | 抽奖发放 |
| Job | 发放入池调度 | `OrderSendPoolHandle` | `OrderSendPoolTime` 秒 |
| Job | 发放执行调度 | `SendGiftHandle` | `SendGiftTime` 秒 |
| Job | 状态汇总调度 | `SendStateHandle` | `SendStateTime` 秒 |
| MQ | 无本域 MQ | — | 发放是 RPC + 任务池，不依赖消息 |
| Obsolete | 旧失败补偿 | `GiftFailTask` / `GiftFailHandle` | 已废弃，不要启用 |

## §6 核心业务规则与隐藏约束

- 【Disambiguation】订单级 `SendState` 与赠品级 `SendState` 同名不同义。订单级用 `OrderSendStateType`，赠品级用 `SendStateType`；把 `SendLater` 当赠品状态、或把 `SendWait` 当订单状态，会让任务扫描和补发门禁全部失效。
- 【AI pitfall】`OrderPoolTask.State=Deleted` 只表示“任务结束”，不表示“发放成功”。`SendGiftTask.ToSend` 在 `ExecuteCount >= 2` 时也会把任务置 `Deleted`，随后由 `SendMaxHandle` 把剩余 `SendWait` 标为 `SendFail`。排查时看到任务删除就认为成功，会漏掉大量失败赠品。
- 【AI pitfall】补发不是“只要订单存在就能发”。`CheckOrderBySend` 要求 `OrderState == Success`、订单级 `SendState != SendSuccess`、`ReturnOrderState` 为 `None` / `Process` / `ReturnFail`；单个赠品还必须 `SendState == SendFail`。漏掉任一条件会造成重复发奖或退单后仍发奖。
- 【Hidden dependency】券发放使用 `IsAllSuccess=false`，允许部分成功。不要假设一次 `SendCoupon` 调用要么全成要么全败；必须逐条读返回并更新每个 `SendCoupon` 的状态，否则会出现“接口成功但部分券没发”。
- 【Hidden dependency】抽奖必须走 V2。`CallSendLottery` 对 `Version != V2` 直接返回失败“老版抽奖(V1)已下线，不支持发放”；不要为了兼容旧数据把 V1 分支加回来。V1 客户端的完整约束见 `docs/LOTTERY_KNOWLEDGE_BASE.md`。
- 【Hidden dependency】积分幂等依赖 `ScoreNumber`，券幂等依赖 `SendCoupon.ID`（`TraceID`），抽奖幂等依赖 `SendLottery.ID`（`TracID`）。这些 ID 在下单时生成，补发 / 重试必须复用原 ID；重新生成会导致外部系统重复发奖。
- 【AI pitfall】`SendStateTask.SendStateUpdate` 的 `isAllSuccess` / `isAllFail` 在循环外初始化，处理多个订单时不会按订单重置。已确认：后处理的订单会继承前一个订单的布尔值，订单级状态可能被算成 `PartialSuccess` 或错误状态，而不是真实的 `SendSuccess` / `SendFail`。修改汇总逻辑时必须把标志位放进每个订单的循环内；当前不要假设汇总结果一定准确。
- 【Forbidden】不要把 `GiftFailTask` / `GiftFailHandle` 重新启用或作为新补偿逻辑的模板 -> 它们标了 `[Obsolete]`，当前补偿由 `SendMaxHandle` + `SendStateTask` 完成（原因：旧任务与当前任务池、状态机不兼容）。
- 【Hidden dependency】自动发放只处理 `SendWait`，手动补发只处理 `SendFail`。`GetAllBySend` 的 `SendState` 入参决定处理哪一类；自动任务传 `SendWait`，C 端 / MP 补发传 `SendFail`。传错会重复发放或漏发。
- 【Low confidence】外部券 / 抽奖接口的幂等实现由对方系统保证；本仓库只能看到 `TraceID` / `TracID` 传递，未连接外部系统验证重复请求的真实行为（证据：`GetCoupon`、`GetLottery`；待补：外部接口幂等说明）。

## §7 常见易漏条件与验证路径

- 改发放逻辑后，编译 Service 与 Task：
  - `dotnet build source\Mc.Incentive.Service.sln`
  - `dotnet build source\Mc.Incentive.Task.sln`
- 用一笔含积分 + 券 + 抽奖的订单，执行自动发放，检查：
  - 每个赠品 `SendState` 是否从 `SendWait` 变为 `SendSuccess` / `SendFail`；
  - 订单级 `SendState` 是否最终为 `SendSuccess` / `SendFail` / `PartialSuccess`；
  - `OrderLifeCycle` 是否有 `SendGift` / `OrderSendStateChange` 记录。
- 模拟外部接口失败（断网 / 测试桩），确认失败赠品为 `SendFail`、`SendMsg` 有值，且 `SendMaxHandle` 不会把已成功赠品改回失败。
- 构造“任务执行两次仍失败”的场景，确认任务 `State=Deleted`、剩余 `SendWait` 被标 `SendFail`、并生成 `OrderSendState` 任务。
- 对同一 `SendFail` 赠品连续补发两次，确认第二次不会重复发（外部幂等键不变），且状态最终一致。
- 运行时验证（未执行，需环境）：`curl -s -X POST http://localhost:7006/Order/V1/GetAllBySend -H 'Content-Type: application/json' -d '{"MallID":1,"UserID":1,"OrderID":1,"SendState":1}'`；需要有效订单与登录态。

## §8 关联文档

- `docs/INCENTIVE_ORDER_KNOWLEDGE_BASE.md`：订单项如何生成、订单状态如何流转。
- `docs/INCENTIVE_RULE_KNOWLEDGE_BASE.md`：档位奖励配置（积分 / 券 / 抽奖）与库存。
- `docs/SCHEDULED_TASK_KNOWLEDGE_BASE.md`：任务宿主、调度间隔、任务池扫描与补偿。
- `docs/LOTTERY_KNOWLEDGE_BASE.md`：抽奖 V1/V2 路由与 V1 下线约束。
- `docs/STATISTICS_EXPORT_KNOWLEDGE_BASE.md`：发放状态如何进入导出与对账。

## §9 覆盖度与待补充

- 代码推断覆盖：自动发放链路、三类赠品发放、补发门禁、失败兜底、订单级汇总、任务池状态、生命周期均已读代码确认。
- 领域语言统一：本域统一使用“赠品 / 赠品级状态 / 订单级发放状态 / 补发 / 兜底 / 任务池”；代码别名 `SendState`、`OrderSendState` 保留在索引。
- 用户 / 材料：产品口径已由用户确认（发放失败补偿、后台补发）；未提供外部券 / 抽奖接口文档、历史发放事故记录。
- 多源证据：已读 Service 发放方法、控制器、Task 任务类、实体、枚举；未连接外部系统，未执行真实发放。
- 问答补充：确认了三类赠品幂等键、券部分成功、抽奖只走 V2、任务删除不等于成功、汇总标志位缺陷、旧补偿废弃；隐藏约束 11 条，消歧 1 条，验证路径 6 条。
- 待补充：`SendStateTask` 标志位缺陷的修复方案与回归用例、外部券 / 抽奖接口的真实幂等行为、发放任务锁超时与并发边界、`SendMsg` 的完整错误码字典。

<!-- Generated by doc-init on 2026-11-10; positioning: quick reference before AI changes reward sending, retry, and fallback -->

