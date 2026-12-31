# 满赠下单与参与记录 Knowledge Base

## §0 Contents

| § | Title | When |
|---|------|------|
| §1 | 业务背景与核心概念 | 第一次接触满赠订单 |
| §1.5 | 架构总览 | 需要看下单调用链 |
| §2 | 核心业务流程 / 状态机 | 改下单、校验、订单状态 |
| §2.5 | 物理路径速查 | 直接定位代码目录 |
| §3 | 本域代码入口索引 | 按任务场景找入口 |
| §4 | 本域集合与字段索引 | 改订单字段、快照、状态 |
| §5 | 流程 / 组件 / 任务 / MQ 索引 | 改下单编排与后续任务 |
| §6 | 核心业务规则与隐藏约束 | 改代码前必须扫一遍 |
| §7 | 验证路径 | 改完如何验证 |
| §8 | 关联文档 | 跨域阅读 |
| §9 | 覆盖度与待补充 | 判断文档可信度与空白 |

## §1 业务背景与核心概念

满赠订单是“顾客用一组消费小票，参与某个活动档位，领取 N 份奖励”的凭证。它不是电商订单：没有支付金额，只有“是否扣积分”和“赠品发放状态”。一笔满赠订单会拆成 N 个订单项（每个领取份数一个），每个订单项再挂积分、券、抽奖三类赠品。

核心概念：

- **满赠订单**（`IncentiveOrder`）：一次参与行为。字段含活动 / 档位快照、商场、用户、会员卡、手机号、使用的小票快照、领取份数、扣减积分、下单状态、发放状态、退单状态。
- **订单项**（`IncentiveOrderItem`）：一份奖励。`SendIARCount=N` 时生成 N 个订单项，每个订单项独立持有 `SendScore`、`SendCouponList`、`SendLotteryList`，并独立记录每个赠品的发放状态。
- **订单号**（`OrderNumber`）：由 `AutoIncrementedService.GetInstance.GetOrderNumber(MallID)` 生成，不是 MongoDB 主键。对外展示、导出、外部券 / 积分流水都用它。
- **下单状态**（`OrderState`）：`None`、`Success`（下单成功）、`ProcessWait`（等待系统处理）、`Processing`（系统处理中）、`Fail`（下单失败）。
- **发放状态**（`SendState`，订单级）：`SendLater`（待发放）、`Sending`（发放中）、`SendSuccess`（全部成功）、`SendFail`（发放失败）、`PartialSuccess`（部分成功）。
- **单赠品发放状态**（`SendState`，赠品级，类型同为 `SendStateType`）：`SendWait`、`SendSuccess`、`SendFail`。订单级与赠品级使用不同枚举语义，不要混用。
- **退单状态**（`ReturnOrderState`）：`None`、`Process`、`ReturnSuccess`、`ReturnPartialSuccess`、`ReturnDifference`、`ReturnFail`。只有 `None` / `Process` / `ReturnFail` 的订单仍占用小票。
- **扣减积分**：档位 `IsSubtractScore=true` 时，下单先进入 `ProcessWait`，由定时任务调用用户中心扣分；扣分成功才转 `Success`，失败转 `Fail` 并回滚名额。
- **参与来源**（`DataSource`）：标识订单来自哪个客户端 / 渠道；券发放时映射为 `ChangePlatform`。
- **订单生命周期**（`OrderLifeCycle`）：记录下单、下单失败、赠品发放状态变更、退单、取消退单等操作，供排查与审计。

## §1.5 架构总览

```mermaid
sequenceDiagram
    participant C as ClientApp API
    participant S as IncentiveOrderService
    participant U as ClientUser RPC
    participant M as Mall RPC / Repository
    participant R as Redis Lock
    participant D as MongoDB
    participant T as Task Host

    C->>S: SubmitOrder(SubmitOrderParam)
    S->>M: 读 IBR / IAR / 商场 / 会员卡
    S->>U: GetUserAsync / GetMallCardAsync / GetConsumeBonusListAsync
    S->>S: 校验时间、卡等级、次数、小票、份数、名额
    S->>R: LockeTake(UserID, SubmitOrder)
    S->>U: UpdateConBonusAsync(标记小票已用)
    S->>D: OrderInsert(主单 State=Deleted -> Items -> Normal)
    S->>D: DeductStoreCount(扣剩余名额)
    alt 不扣积分
        S->>S: OrderState = Success
    else 扣积分
        S->>S: OrderState = ProcessWait
    end
    S->>D: ExtraChanceService.Use / AddOrderLifeCycle
    S->>R: LockRelease
    S-->>C: SubmitOrderResponse
    T->>D: 扫描 ProcessWait / SendLater 订单
    T->>U: 扣积分 / 发放赠品
```

## §2 核心业务流程 / 状态机

### 2.1 下单前确认 `ConfirmCheck`

`IncentiveOrderService.ConfirmCheck` 用于确认页，不创建订单：

1. 基础时间校验：活动未开始 → `IncentiveNotBegin`，已结束 → `IncentiveIsEnd`；
2. 查用户会员卡（`GetMallCardAsync`），`ISRealBonus=true` 时必须有卡；
3. 会员卡类型限制（`JoinCardTypeCheck`）；
4. 若档位 `IsSubtractScore`，校验用户积分 `Bonus >= SubtractScore`；
5. 校验档位剩余名额 `StoreOverJoinCount > 0`；
6. 校验每人参与次数（`JoinCountLimitCheck`）。

确认页详情通过 `GetIARInfoByID` 返回档位与奖品信息；小票分页通过 `GetCBHByPage` 返回。

### 2.2 `SubmitOrder` 主流程

`IncentiveOrderService.SubmitOrder` 的校验顺序是固定的，改任何一步都要考虑前后依赖：

1. **基础参数**：`MallID > 0`、`UserID > 0`、`IBRID > 0`、`IARID > 0`、`SendIARCount > 0` 且 `<= 999`。
2. **读规则**：`ibrRepAsync.GetByID(MallID, IBRID)`、`iarRepAsync.GetByID(IBRID, IARID)`；`GetBaseInfoCheck` 校验参与窗口；至少一张小票；`StoreOverJoinCount > 0`。
3. **读用户**：`Mc.ClientUser.Service.Client.APIClient.GetUserAsync({MallID, UID})`。
4. **读会员卡**：`GetMallCardAsync` 取卡号 / 手机号；失败时允许为空（后续按卡类型 / 积分规则可能拒绝）。
5. **资格校验**：`JoinCardTypeCheck`（会员卡等级）、`ReceiveLimit`（每人每次一份 / 数量限制）、`JoinCountLimitCheck`（每日 / 活动期次数）、`SubmitOrder_STCheck`（小票归属、可用、门槛）、`GetMaxCount`（最多可领份数）、剩余名额。
6. **加锁**：`LockRepAsync.LockeTake(UserID, LockType.SubmitOrder)`；失败返回 `ServiceCode.SendFail`，文案“您手速太快啦，请稍后再试吧！”。
7. **标记小票已用**：`ClientUser.UpdateConBonusAsync(IDList)`；只有返回成功、数据非空、每行 `ConsRefundTypeEnum.UnRefund` 才算成功；否则返回 `PartSmallTicketIsUse` 和“[抱歉，当前选中的小票中有部分已使用或不满足条件，无法参加此满赠[02]]”。
8. **构建订单**：`GetOrderEntity` 生成订单头（`OrderState=ProcessWait`、`SendState=SendLater`、`ReturnOrderState=None`、`State=Normal`，快照小票，生成 `OrderNumber`）；`GetOrderItemEntityList` 按份数生成 N 个订单项，每个订单项初始化积分 / 券 / 抽奖赠品，全部 `SendState=SendWait`。
9. **扣名额**：`iarRepAsync.DeductStoreCount(iarModel.ID, SendIARCount)`；失败返回 `DeductStoreFail`。
10. **决定订单状态**：`order.OrderState = iarModel.IsSubtractScore ? ProcessWait : Success`。
11. **落库**：`OrderInsert` 先插入主单（`State=Deleted`），再插订单项，最后 `UpdateState(order.ID)` 把主单改为 `Normal`；任何一步失败都保持软删除并触发补偿。
12. **额外机会**：如果 `JoinCountLimitCheck` 返回使用了额外机会（`jclResponse.Data`），调用 `ExtraChanceService.Use(...)` 并写 `ExtraChanceUseRecord`。
13. **生命周期**：`AddOrderLifeCycle(order)` 写 `OrderOperationType.PlaceAnOrder`，操作信息“下单”。
14. **成功后续**：`OrderSuccessFollowUp` 仅在 `orderCreateOK && OrderState == Success` 时执行：设置 `IsSuccess=true`、写每日 / 累计统计、投递 `IncentivePushMqTask`（`IncentiveChange=Order`）。
15. **异常补偿**：`finally CallbackOrder` 仅在 `!orderCreateOK && deductStoreOK` 时写 `InventoryRollbackTask`（`StoreCount=SendIARCount`），由定时任务回滚名额。
16. **释放锁**：成功路径最后调用 `LockRepAsync.LockRelease`。

### 2.3 订单状态机

```mermaid
stateDiagram-v2
    [*] --> ProcessWait: 下单（需扣积分）
    [*] --> Success: 下单（不扣积分）
    ProcessWait --> Processing: OrderPayPoolTask 入池
    Processing --> Success: 扣积分成功 / 重复提交
    Processing --> Fail: 扣积分失败
    Success --> [*]
    Fail --> [*]
```

订单级发放状态：

```mermaid
stateDiagram-v2
    [*] --> SendLater: 下单默认
    SendLater --> Sending: OrderSendPoolTask 入池
    Sending --> SendSuccess: 全部赠品成功
    Sending --> SendFail: 全部赠品失败
    Sending --> PartialSuccess: 部分成功
    SendFail --> Sending: 手动补发 / 重新入池
    PartialSuccess --> Sending: 手动补发
    SendSuccess --> [*]
```

### 2.4 订单查询与详情

- `ClientApp OrderController.GetOrderList`：分页查当前用户订单；
- `GetOrderBaseInfo`：订单头 + 小票 / 赠品摘要；
- `GetOrderSMTList`：订单使用的小票快照；
- `GetOrderStateByID`：轮询订单状态；
- `GetSendOneFail` / `GetSendAllFail`：对发放失败的单个 / 全部赠品发起补发（详情见发放域）；
- MP `PartakeList` / `PartakeListView` / `PartakeEdit`：运营端参与记录列表与详情；
- MP `SupplementScore` / `SupplementLottery` / `SupplementCoupon` / `SupplementAll`：运营端补发入口。

### 2.5 订单生命周期

`OrderLifeCycle` 记录以下操作（`OrderOperationType`）：

| Value | Name | Meaning |
|---|---|---|
| 1 | `PlaceAnOrder` | 下单 |
| 2 | `PlaceAnOrderFail` | 下单失败 |
| 3 | `SendGift` | 发放赠品 |
| 4 | `OrderSendStateChange` | 订单总发放状态变更 |
| 5 | `QuitAnOrder` | 退单 |
| 6 | `CancelQuitOrder` | 取消退单 |

生命周期只追加，不更新历史记录；排查“为什么这单失败 / 为什么状态变了”优先看它。

## §2.5 物理路径速查

| Directory (relative to project root) | Contents | Key classes / file count |
|------|------|--------|
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Record/IncentiveOrderService.cs` | 下单、确认、订单查询、补发、发奖核心逻辑 | `SubmitOrder`、`ConfirmCheck`、`GetOrderList`、`GetScore`、`GetLottery`、`GetCoupon` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/Order/Controllers/V1/OrderController.cs` | C 端订单 API | `SubmitOrder`、`ConfirmCheck`、`GetScoreOne`、`GetLotteryOne`、`GetCouponOne`、`GetAllBySend` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/ExtraChance/ExtraChanceService.cs` | 额外机会使用 | `Use` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Redis/LockAsync_Redis.cs` | 下单 Redis 锁 | `LockeTake`、`LockRelease` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Log/` | 订单日志 | `OrderLogService` |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.WebApp/Areas/API/Controllers/OrderController.cs` | 客户端订单 API 薄封装 | `SubmitOrder`、`GetOrderList`、`GetSendOneFail`、`GetSendAllFail` |
| `source/Mc.Incentive.ClientApp/Mallcoo.Incentive.ClientApp.Service/Record/IncentiveOrderService.cs` | 客户端订单服务，转调 Service | 方法名与 API 基本一致 |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Controllers/IncentiveController.cs` | 运营端参与记录 / 补发 / 导出 | `PartakeList`、`PartakeEdit`、`Supplement*` |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Record/IncentiveOrder.cs` | 订单实体 | 主单字段 |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Record/IncentiveOrderItem.cs` | 订单项实体 | 每份奖励 |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Record/OrderLifeCycle.cs` | 生命周期实体 | 操作记录 |
| `source/Mc.Incentive.Shared/Mc.Incentive.Enum/Record/` | 订单 / 发放 / 退单 / 操作枚举 | `OrderStateType`、`OrderSendStateType`、`SendStateType`、`ReturnOrderStateType`、`OrderOperationType` |

## §3 本域代码入口索引

| Scenario | Entry | Class/method/config | Notes |
|---|---|---|---|
| 客户端提交订单 | `POST /Order/V1/SubmitOrder` | `OrderController.SubmitOrder` → `IncentiveOrderService.SubmitOrder` | 核心下单入口 |
| 确认页校验 | `POST /Order/V1/ConfirmCheck` | `IncentiveOrderService.ConfirmCheck` | 不落库 |
| 确认页档位详情 | `POST /Order/V1/GetIARInfoByID` | `IncentiveOrderService.GetIARInfoByID` | 规则 + 奖品 |
| 订单列表 | `POST /Order/V1/GetOrderList` | `IncentiveOrderService.GetOrderList` | 按用户 / 商场 |
| 订单详情 | `POST /Order/V1/GetOrderBaseInfo` | `IncentiveOrderService.GetOrderBaseInfo` | 订单头 + 摘要 |
| 订单小票 | `POST /Order/V1/GetOrderSMTList` | `IncentiveOrderService.GetOrderSMTList` | 小票快照 |
| 订单状态轮询 | `POST /Order/V1/GetOrderStateByID` | `IncentiveOrderService.GetOrderStateByID` | C 端轮询 |
| 单赠品补发 | `POST /Order/V1/GetScoreOne` / `GetLotteryOne` / `GetCouponOne` | `IncentiveOrderService.GetScoreOne` 等 | 只允许 `SendFail` |
| 全部失败赠品补发 | `POST /Order/V1/GetAllBySend` | `IncentiveOrderService.GetAllBySend` | 按 `SendWait` / `SendFail` 过滤 |
| 运营端参与记录 | MP `/Incentive/PartakeList`、`/Incentive/PartakeListView` | `IncentiveController.PartakeList` | 按活动 / 商场筛选 |
| 运营端补发 | MP `/Incentive/Supplement*` | `IncentiveController.Supplement*` | 转调 Service 补发接口 |
| 订单统计 | `IncentiveOrderService.OrderStatistics` | Service | 每日 / 累计 |
| 订单 MQ | `IncentiveOrderService.AddPushMqTask` | Service | `IncentivePushMqTask` |
| 订单状态更新 | `IncentiveOrderService.UpdateBySend` / `UpdateOrderByPay` | Repository / Service | 定时任务调用 |

## §4 本域集合与字段索引

### 4.1 `IncentiveOrder`（满赠订单）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `long` | 主键，自增 | 订单项、生命周期、任务池用它关联 |
| `OrderNumber` | `string` | 对外订单号 | 由 `AutoIncrementedService.GetOrderNumber(MallID)` 生成 |
| `IBRID` | `long` | 基础规则 ID | 活动快照 |
| `IARID` | `long` | 档位 ID | 档位快照 |
| `IARName` | `string` | 档位名称 | 下单时快照，规则改名不影响历史 |
| `MallID` / `MallName` | `long` / `string` | 商场 | 从 `JoinMallList` 匹配当前商场 |
| `GroupID` | `long` | 集团 ID | 集团活动使用 |
| `UserID` | `long` | 用户 ID | 按用户加锁、查重 |
| `CardNo` / `Mobile` / `UserName` / `NickName` | `string` | 会员信息快照 | 会员卡读取失败时可能为空 |
| `SmallTicketList` | `List<SmallTicket>` | 使用的小票快照 | 下单后不可变 |
| `SendIARCount` | `int` | 领取份数 | 必须 `<= 999`，且不超过 `GetMaxCount` |
| `IsSubtractScore` | `bool` | 是否扣积分 | 快照档位配置 |
| `SubtractScore` | `int` | 每份扣减积分 | 总扣减 = `SubtractScore * SendIARCount` |
| `CreateTime` / `UpdateTime` | `DateTime` | 创建 / 更新时间 | 统计按 `CreateTime` |
| `OrderState` | `OrderStateType` | 下单状态 | `ProcessWait` 只应出现在需扣积分的订单 |
| `SendState` | `OrderSendStateType` | 订单级发放状态 | 默认 `SendLater` |
| `ReturnOrderState` | `ReturnOrderStateType` | 退单状态 | 默认 `None` |
| `DataSource` | `int` / enum | 参与来源 | 券发放映射 `ChangePlatform` |
| `LevelType` | `LevelType` | 商场 / 集团层级 | 与规则一致 |
| `State` | `StateType` | 软删除 / 正常 | 查询要显式过滤 `Deleted` |

### 4.2 `IncentiveOrderItem`（订单项，一份奖励）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `long` | 主键 | — |
| `MallID` | `long` | 商场 | 与主单一致 |
| `OrderID` | `long` | 主单 ID | 关联 `IncentiveOrder.ID` |
| `OrderNumber` | `string` | 订单号 | 冗余，便于外部流水对账 |
| `SendCouponList` | `List<SendCoupon>` | 券赠品列表 | 每行有 `ID`、`CVRID`、`PICMID`、`SendState`、`SendMsg`、`CVIID` |
| `SendLotteryList` | `List<SendLottery>` | 抽奖赠品列表 | 每行有 `ID`、`BIID`、`LotteryType`、`Version`、`SendCount`、`SendState` |
| `SendScore` | `SendScore` | 积分赠品 | `ScoreNumber="{OrderNumber}_{份数序号}"`、`Score`、`SendState` |

### 4.3 `OrderLifeCycle`（生命周期）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` (ObjectId) | 主键 | — |
| `MallID` | `long` | 商场 | — |
| `OrderID` | `long` | 订单 ID | — |
| `OrderNumber` | `string` | 订单号 | — |
| `OrderOperationType` | `OrderOperationType` | 操作类型 | 下单 / 失败 / 发放 / 状态变更 / 退单 / 取消退单 |
| `OperatingID` / `OperatingName` | `long` / `string` | 操作人 | 系统任务用系统身份 |
| `OperatingTime` | `DateTime` | 操作时间 | — |
| `OperatingMsg` | `string` | 操作说明 | 注意它是字段，不是属性 |

### 4.4 状态枚举

| Enum | Values | Meaning |
|---|---|---|
| `OrderStateType` | `None=0`、`Success=1`、`ProcessWait=2`、`Processing=3`、`Fail=4` | 下单状态 |
| `OrderSendStateType` | `None=0`、`SendLater=1`、`Sending=2`、`SendSuccess=3`、`SendFail=4`、`PartialSuccess=5` | 订单级发放状态 |
| `SendStateType` | `None=0`、`SendWait=1`、`SendSuccess=2`、`SendFail=3` | 单个赠品发放状态 |
| `ReturnOrderStateType` | `None=0`、`Process=1`、`ReturnSuccess=2`、`ReturnPartialSuccess=3`、`ReturnDifference=4`、`ReturnFail=5` | 退单状态 |

## §5 本域流程 / 组件 / 任务 / MQ 索引

| Type | Id | Code entry | When used |
|---|---|---|---|
| Flow | 下单 | `IncentiveOrderService.SubmitOrder` | C 端提交 |
| Flow | 确认 | `IncentiveOrderService.ConfirmCheck` | 确认页 |
| Flow | 订单查询 | `IncentiveOrderService.GetOrderList` / `GetOrderBaseInfo` / `GetOrderSMTList` | C 端列表 / 详情 |
| Flow | 补发 | `IncentiveOrderService.GetScoreOne` / `GetLotteryOne` / `GetCouponOne` / `GetAllBySend` | 失败赠品重试 |
| Component | Redis 锁 | `LockAsync_Redis.LockeTake` / `LockRelease` | 防同一用户并发下单 |
| Component | 用户中心 | `ModifyVipBonusAsync` / `GetUserAsync` / `GetMallCardAsync` | 扣积分、用户 / 卡信息 |
| Component | 订单统计 | `DailyStatisice` / `TotalStatisice` | 下单成功 / 扣分成功 |
| Job | 扣积分入池 | `OrderPayPoolTask.PayToPool` | `ProcessWait` → `Processing` |
| Job | 扣积分执行 | `IncentiveOrderPayTask.ToPay` | 调用户中心扣分 |
| Job | 发放入池 | `OrderSendPoolTask.SendToPool` | `SendLater` → `Sending` |
| Job | 发放执行 | `SendGiftTask.GetOrderSend` | 调 Service 发放 |
| Job | 发放状态汇总 | `SendStateTask.SendStateUpdate` | 汇总订单级发放状态 |
| Job | 名额回滚 | `StoreRollbackTask.StoreRollback` | 下单失败回滚库存 |
| MQ | `IncentivePushMqTask` | `IncentiveOrderService.AddPushMqTask` | 下单 / 扣分成功后投递 |

## §6 核心业务规则与隐藏约束

- 【Disambiguation】订单级 `SendState` 与赠品级 `SendState` 都叫 `SendState`，但类型语义不同：订单级用 `OrderSendStateType`（`SendLater/Sending/SendSuccess/SendFail/PartialSuccess`），赠品级用 `SendStateType`（`SendWait/SendSuccess/SendFail`）。把 `SendLater` 写进赠品级、或把 `SendWait` 写进订单级，都会让扫描任务永远捞不到数据。
- 【Disambiguation】`SendIARCount` 是“本次领取份数”，不是“每人剩余次数”。每人次数由 `JoinLimitCount` 按订单笔数统计；总名额由 `StoreOverJoinCount` 按份数扣减。三者混用会导致超领或提前售罄。
- 【AI pitfall】`OrderInsert` 先以 `State=Deleted` 插主单，再插订单项，最后 `UpdateState` 改 `Normal`。这是三步一致性设计：中途失败时主单保持软删除，由补偿任务回滚名额。排查时不能看到 `Deleted` 就直接判定“脏数据”并物理删除，必须先看是否有订单项、是否有 `InventoryRollbackTask`。
- 【AI pitfall】Redis 下单锁只在成功路径末尾释放。已确认：`UpdateConBonusAsync` 失败、`DeductStoreCount` 失败、订单落库失败、异常分支都会在持锁状态下提前返回，锁要等 TTL 才释放；同一用户会持续收到“您手速太快啦，请稍后再试吧！”。修改 `SubmitOrder` 的任一提前返回分支时，必须确认锁的释放策略；当前代码不是 `try/finally`，不要假设已释放。
- 【AI pitfall】小票“已用”标记先于订单落库。已确认：`UpdateConBonusAsync` 先把小票标为已用，`CallbackOrder` 只回滚名额（`InventoryRollbackTask`），不会把小票标记改回未用。订单创建失败时小票会保持已用，用户无法再次选择。修改失败补偿时必须同时考虑小票标记，而不只是库存。
- 【Hidden dependency】`OrderState` 的初始值取决于 `IsSubtractScore`：不扣积分直接 `Success`，扣积分才 `ProcessWait`。不要把所有新订单都当成 `ProcessWait`，否则不扣积分的订单永远不会被支付任务处理，也不会进入成功后续。
- 【Hidden dependency】`OrderSuccessFollowUp` 只做“成功标记 + 统计 + MQ”，不会直接把订单塞进发放 / 扣分任务池。发放与扣分依赖 Task Host 的扫描任务（`OrderSendPoolTask` / `OrderPayPoolTask`）。改下单逻辑时不要假设“下单返回成功就已发奖”。
- 【Hidden dependency】下单成功统计按 `SendIARCount` 累加，不是按订单笔数。`DailyStatisice` / `TotalStatisice` 的 `JoinCount` 表示领取份数；MP 参与记录列表按订单展示，二者口径不同。
- 【Low confidence】`GetMaxCount` 使用“除法后减 0.5 再四舍五入”的向下取整写法，当前对正数等价于 `floor`；若未来出现负数或浮点精度变化，需要重新核对边界（证据：`IncentiveOrderService.GetMaxCount`；待补：边界单测）。

## §7 常见易漏条件与验证路径

- 改下单逻辑后，编译 Service 与 ClientApp：
  - `dotnet build source\Mc.Incentive.Service.sln`
  - `dotnet build source\Mc.Incentive.ClientApp.sln`
- 用“不扣积分”和“扣积分”两档活动各下一单，确认：
  - 不扣积分订单直接 `OrderState=Success`；
  - 扣积分订单先 `ProcessWait`，由 `IncentiveOrderPayTask` 扣分成功后转 `Success`，失败转 `Fail` 并生成 `InventoryRollbackTask`。
- 构造小票已被使用、名额不足、超过每人次数三种失败场景，确认返回码与文案分别是 `PartSmallTicketIsUse`、`StoreOverJoinCountLack`、`JoinLimitCountZeroError`，且没有产生半成品订单。
- 构造订单落库失败（可用测试桩），确认主单保持 `State=Deleted`、生成 `InventoryRollbackTask`，并记录当前小票标记是否被回滚（当前代码不会回滚，见 §6）。
- 并发同一用户两次 `SubmitOrder`，确认第二次返回“您手速太快啦，请稍后再试吧！”，且只有一单落库。
- 运行时验证（未执行，需环境）：`curl -s -X POST http://localhost:7006/Order/V1/SubmitOrder -H 'Content-Type: application/json' -d '{"MallID":1,"UserID":1,"IBRID":1,"IARID":1,"SendIARCount":1,"SmallTicketIDList":[1]}'`；需要有效登录态与活动数据。

## §8 关联文档

- `docs/CONSUME_TICKET_KNOWLEDGE_BASE.md`：小票如何筛选、标记已用、退款释放。
- `docs/INCENTIVE_RULE_KNOWLEDGE_BASE.md`：档位名额、每人限制、扣积分、奖励配置。
- `docs/REWARD_SEND_KNOWLEDGE_BASE.md`：订单项里的积分 / 券 / 抽奖如何发放与补偿。
- `docs/SCHEDULED_TASK_KNOWLEDGE_BASE.md`：扣积分、发放、状态汇总、库存回滚任务如何编排。
- `docs/EXTRA_CHANCE_KNOWLEDGE_BASE.md`：达到每人限制后额外机会如何参与。
- `docs/LOTTERY_KNOWLEDGE_BASE.md`：抽奖发放的 V1/V2 约束。

## §9 覆盖度与待补充

- 代码推断覆盖：下单校验、锁、小票标记、订单 / 订单项构建、名额扣减、订单状态、落库三步、补偿、成功后续、生命周期、查询与补发入口均已读代码确认。
- 领域语言统一：本域统一使用“满赠订单 / 订单项 / 领取份数 / 下单状态 / 发放状态 / 退单状态 / 生命周期”；代码字段名保留在 §4。
- 用户 / 材料：产品口径已由用户确认（小票参与、按档位领取、后台配置、失败补偿、统计）；未提供订单状态流转图、退单规则文档、历史故障记录。
- 多源证据：已读 Service 核心类、控制器、ClientApp 服务、实体、枚举、Task 任务类；未连接 MongoDB，未执行真实下单。
- 问答补充：确认了三类状态枚举、扣积分分流、锁泄漏、小票标记不回滚、`OrderInsert` 三步一致性、补发入口；隐藏约束 10 条，消歧 2 条，验证路径 6 条。
- 待补充：退单 / 取消退单的完整入口与状态流转、`DataSource` 枚举全集、并发下单锁 TTL 配置、订单列表分页在超大用户量下的索引与性能、`GetMaxCount` 边界单测。

<!-- Generated by doc-init on 2026-11-10; positioning: quick reference before AI changes order submission, states, and compensation -->

