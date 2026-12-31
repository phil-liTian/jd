# 消费小票与参与条件 Knowledge Base

## §0 Contents

| § | Title | When |
|---|------|------|
| §1 | 业务背景与核心概念 | 第一次接触小票参与逻辑 |
| §1.5 | 架构总览 | 需要看小票数据从哪来、在哪过滤 |
| §2 | 核心业务流程 / 状态机 | 修改小票可用性、参与条件、叠加规则 |
| §2.5 | 物理路径速查 | 直接定位代码目录 |
| §3 | 本域代码入口索引 | 按任务场景找入口 |
| §4 | 本域集合与字段索引 | 改小票字段、快照、关联关系 |
| §5 | 流程 / 组件 / 任务 / MQ 索引 | 改查询编排与外部依赖 |
| §6 | 核心业务规则与隐藏约束 | 改代码前必须扫一遍 |
| §7 | 验证路径 | 改完如何验证 |
| §8 | 关联文档 | 跨域阅读 |
| §9 | 覆盖度与待补充 | 判断文档可信度与空白 |

## §1 业务背景与核心概念

顾客参与满赠的“门票”是消费小票。小票并不存放在本系统，而是来自用户中心（`SP_UserCenter`）的消费积分流水 `ConsBonusHistory`。本系统负责把“用户在某商场、某时间段内的消费流水”拉出来，按活动规则逐张标记为可用 / 已用 / 不满足，并最终让用户勾选可用小票下单。

核心概念：

- **消费小票**（`ConsBonusHistory`，代码中常写 `CBH`）：用户中心的一条消费积分流水，含商场、商户、业态、街区、消费金额、消费积分、交易时间、退款状态。它是实时数据，不是本系统集合。
- **小票快照**（`SmallTicket`）：下单时写进 `IncentiveOrder.SmallTicketList` 的不可变副本。它把用户中心的小票 ID 和交易流水号固化下来，后续退款、对账、导出一律看快照，不再回查用户中心。
- **可用状态**（`CBHState`）：`1` 可用、`2` 已使用（线上或线下）、`3` 不满足条件、`4` 商户信息异常。前端只应让用户勾选 `1`。
- **线上已用**：该小票已经出现在某笔满赠订单的快照里，且订单未失败、未退单成功。判断依据是订单集合，不是用户中心。
- **线下已用**：该消费单已经通过 `ConsumeRelation` 标记为“已参与”，通常来自线下 / 其他渠道核销。标记后不能再参与线上满赠。
- **参与范围**：活动按 `RuleLevel` 选择商场 / 商户 / 业态 / 街区范围；小票必须落在范围内。
- **参与时间**：小票交易时间必须落在活动 `EnableBeginTime/EnableEndTime` 内，并且满足 `WeekList` 星期和 `DPTList` 每日时段。
- **叠加消费**：同一张小票能否同时用于多个满赠活动，由商场配置 `IncentiveConfig.CantStackConsume` 决定；集团活动不受该开关限制。
- **消费聚合**：活动可配置单笔、每日累计、活动期累计。聚合结果用于判断用户“最多能领几份”，并给前端返回代表性小票集合。

## §1.5 架构总览

```mermaid
graph TD
    A[ClientApp OrderController.GetCBHByPage] --> B[Service OrderController.GetCBHByPage]
    B --> C[IncentiveOrderService.GetCBHByPage]
    C --> C2[IncentiveInfoService.GetCBHList]
    C2 --> D[ClientUser.APIClient.GetGroupConsumeBonusListAsync]
    D --> E[(SP_UserCenter ConsBonusHistory)]
    C --> F[IncentiveOrderRepository.GetUseIDsForRule]
    F --> G[(IncentiveOrder 快照 SmallTicketList)]
    C --> H[ConsumeRelationRepository.GetListByTradeIDs]
    H --> I[(ConsumeRelation)]
    C --> J[ShopRepository.GetCTypeListByIDs]
    J --> K[(Mall Shop)]
    C --> L[MarkAll: 时段/星期/范围/门槛/当日票]
    L --> M[返回 CBHState 1/2/3/4]
```

`ConsumeController` 是另一条入口：外部消费系统把消费单标记为“已参与满赠”，写入 `ConsumeRelation`，避免同一笔消费在线下和线上重复参与。

## §2 核心业务流程 / 状态机

### 2.1 查询用户可用小票

1. 前端调 ClientApp `OrderController.GetCBHByPage`，转到 Service `IncentiveOrderService.GetCBHByPage`（下单前 `ConfirmCheck` / `SubmitOrder` 内部也会调用小票逻辑）。
2. `IncentiveInfoService.GetCBHList` 先用 `GetUseIDsForRule` 查出该用户线上已用的小票 ID。
3. `GetRawCBHList` 调用户中心 `GetGroupConsumeBonusListAsync`，入参为活动 `JoinMallList` 的商场 ID、用户 ID、活动 `EnableBeginTime/EnableEndTime`。
4. 原始流水先过滤：`RealAmount > 0`、`ShopID` 有值、`CommercialTypeID` 有值、`ConsRefundType == UnRefund`。
5. `MarkForRule` 把线上已用的小票标为 `CBHState=2`。
6. `GetListByTradeIDs` 查 `ConsumeRelation`，把线下已用的小票也标为 `CBHState=2`。
7. `MarkAll` 逐张检查商户信息、每日时段、星期、参与范围、单笔门槛、当日票限制，不满足标 `3` 或 `4`。
8. 返回列表；默认 `CBHState=1`。

### 2.2 小票可用性判定顺序（重要）

`MarkAll` 的判断顺序是固定的，后面的规则不会覆盖前面的 `CBHState`：

1. 线下已用 → `2`，直接跳过后续判断；
2. 商户信息不存在于 `ShopRepository` → `4`，直接跳过；
3. 活动启用 `IsSetDPTList`，交易时间不在任一 `DPTList` 时段内 → `3`；
4. `WeekList` 非空，交易星期不在列表内 → `3`；
5. `RuleLevel=Shop`，`JoinShopList` 不含该 `ShopID` → `3`；
6. `RuleLevel=YeTai`，`JoinYeTaiList` 不含该 `CommercialTypeID` → `3`；
7. `RuleLevel=Street`，商户 `BlockID` 不在 `JoinStreetList` → `3`；
8. 单笔消费 + 按金额 / 积分，小票金额 / 积分低于档位下限 → `3`；高于档位上限（上限 > 0）→ `3`；
9. 档位要求 `Ticket_CurrentDay`，小票交易日期不是今天 → `3`。

注意：线上已用（`2`）在 `MarkForRule` 阶段已经写入；`MarkAll` 第一步只处理线下已用。两者最终都表现为 `2`。

### 2.3 消费聚合与“最多能领几份”

`IncentiveInfoService.GetMeetConditionByIBRID` 先取全量可用小票，再调 `GetTotalByRule`：

- **单笔消费** `IsSingleConsume`：`ConsumeNumber=1`；按金额取金额最大的一张，按积分取积分最大的一张，`SmallTicketIDList` 放代表小票。
- **每日累计** `IsEverydayHeapConsume`：按 `TradeTime.Date` 分组；按金额 / 积分取“某一天合计最高”的一组，按笔数取“某一天笔数最多”的一组；`SmallTicketIDList` 放该组小票。
- **活动期累计** `IsActivityHeapConsume`：对所有可用小票求和 / 计数，`SmallTicketIDList` 放全部小票。
- 多个开关同时开启时，后执行的聚合会覆盖前面的 `ConsumeMoney` / `ConsumeScore` / `ConsumeNumber` / `SmallTicketIDList`；业务配置应明确主口径，不要依赖“组合求和”。
- 返回结果还会标记 `HasCurrentDayLimitAdvenceRule`，表示该活动下是否存在“仅限当日小票”的档位。

下单时 `IncentiveOrderService.GetMaxCount` 用聚合结果和档位门槛计算最多可领份数：金额 / 积分 / 笔数分别做除法后向下取整，多个口径取最小值；用户申报份数不能超过该值。

### 2.4 线下消费关系标记

`ConsumeController.SaveForRelation`：

1. 校验 `TradeAmount > 0`、`MallID > 0`；
2. 通过 `ShopRepositoryAsync.GetShopCodeByID` / `GetIDByShopCode` 补齐商户 ID / 编码；
3. 先按弱流水号查消费单（`GetTradeIDByNoTradeNo`，用金额、设备号、商场、商户、流水号、交易时间匹配）；
4. 查不到则按交易号创建消费单（`ConsumeAsync`，`BonusChannel=CRM`、`Channel=6`、`DeviceID=PosID`）；
5. 写入 `ConsumeRelation { MallID, TradeID }`，默认 `IsJoin=true`，表示这笔消费已经参与过，线上不能再参与。

`ConsumeController.GetForRelation` 反向查询：消费单不存在返回 `false`；存在则先看 `ConsumeRelation`，再看线上订单 `IsJoinForTradeID`，任意一处命中即返回 `true`。

### 2.5 小票状态机

```mermaid
stateDiagram-v2
    [*] --> 可用1: 默认
    可用1 --> 已用2: 线上订单快照 / 线下 ConsumeRelation
    可用1 --> 不满足3: 时段/星期/范围/门槛/当日票
    可用1 --> 商户异常4: ShopRepository 查不到商户
    已用2 --> [*]
    不满足3 --> [*]
    商户异常4 --> [*]
```

`CBHState` 只是查询结果标记，不会回写用户中心；用户中心的小票始终是原始流水。

### 2.6 小票分页返回规则

`IncentiveOrderService.GetCBHByPage` 是 C 端分页入口：

1. 校验 `MallID > 0`、`UserID > 0`、`IBRID > 0`；
2. 按 `(MallID, IBRID)` 读基础规则，按 `(IBRID, IARID)` 读档位；任一不存在返回参数错误；
3. 构造 `GetCBHListParam`，`MallIDList` 取 `IBR.JoinMallList` 的商场 ID；
4. 调 `IncentiveInfoService.GetCBHList` 得到全量标记结果；
5. 排序：`CBHState` 升序（可用 `1` 在最前），同状态按 `TradeTime` 倒序（新票在前）；
6. 按 `PageIndex` / `PageSize` 做内存分页；
7. 映射为 `GetCBHByPageModel`，补 `CBHStateDesc` 和 `DayString=yyyyMMdd`。

注意：该接口不返回总条数，前端以“返回条数小于 `PageSize`”判断是否最后一页；`IARID` 必须是该 `IBRID` 下的有效档位，否则直接参数错误。

### 2.7 常见边界反馈

- 用户没有小票：返回空列表，不报错；
- 小票全部已用：列表仍有数据，但 `CBHState=2`，前端不应允许勾选；
- 活动配置了 `JoinMallList` 但用户小票在别的商场：用户中心按商场列表取数，别的小票不会进入结果；
- 档位要求当日票：`GetCBHByPage` 传了 `IARID` 时才会在 `MarkAll` 中执行当日票过滤；不传档位不会提前过滤；
- 用户中心 RPC 失败：`GetRawCBHList` 得到空集合，接口表现为“没有可用小票”，不会抛业务异常；排查时要看 RPC 日志而不是只看接口返回。

## §2.5 物理路径速查

| Directory (relative to project root) | Contents | Key classes / file count |
|------|------|--------|
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Rule/IncentiveInfoService.cs` | 小票查询、可用性标记、消费聚合、档位列表 | `IncentiveInfoService.GetCBHList`、`GetMeetConditionByIBRID`、`GetTotalByRule`、`MarkAll` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Consume/ConsumeRelationService.cs` | 线下消费关系写入 / 查询 | `SaveForRelation`、`GetForRelation` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/Consume/Controllers/V1/ConsumeController.cs` | 消费关系 API | `SaveForRelation`、`GetForRelation` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/Order/Controllers/V1/OrderController.cs` | C 端小票分页 API | `GetCBHByPage` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/IncentiveInfo/V1/IncentiveInfoV1Controller.cs` | C 端活动信息 / 达成条件 API | `GetMeetConditionByIBRID`、`GetList` |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Relation/ConsumeRelation.cs` | 线下消费关系实体 | `MallID`、`TradeID`、`IsJoin` |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Record/Model/SmallTicket.cs` | 订单内小票快照 | `InnerID`、`InnerSerialID`、`OuterSerialID`、`Money`、`Bonus` |
| `source/Mc.Incentive.Service/Mc.Incentive.Service.ContractModel/DTO/V1/Rule/Model/GetCBHListModel.cs` | 小票查询模型 | `CBHState` 默认 1 |
| `source/Mc.Incentive.Service/Mc.Incentive.Service.Repository/Record/IncentiveOrderRepository.cs` | 线上已用查询 | `GetSTUseListByMallAndIBR`、`GetSTUseListByUser`、`IsJoinForTradeID` |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Business/` | 通用星期换算等业务工具 | `CommonBusiness.GetDayOfWeek` |

## §3 本域代码入口索引

| Scenario | Entry | Class/method/config | Notes |
|---|---|---|---|
| C 端分页查可用小票 | `POST /Order/V1/GetCBHByPage` | `OrderController.GetCBHByPage` → `IncentiveOrderService.GetCBHByPage` | 返回 `CBHState` 与不可用原因 |
| 查活动达成条件 | `GET /IncentiveInfo/V1/GetMeetConditionByIBRID` | `IncentiveInfoV1Controller.GetMeetConditionByIBRID` | 聚合金额 / 积分 / 笔数 |
| 下单前校验 | `POST /Order/V1/ConfirmCheck` | `OrderController.ConfirmCheck` → `IncentiveOrderService.ConfirmCheck` | 会二次校验小票与资格 |
| 下单提交 | `POST /Order/V1/SubmitOrder` | `IncentiveOrderService.SubmitOrder` | 小票标记已用 + 订单快照 |
| 查询单张小票是否已参与 | `POST /Consume/V1/GetForRelation` | `ConsumeRelationService.GetForRelation` | 线下关系 + 线上订单 |
| 标记线下已参与 | `POST /Consume/V1/SaveForRelation` | `ConsumeRelationService.SaveForRelation` | 外部消费系统调用 |
| 线上已用小票查询 | Repository | `IncentiveOrderRepositoryAsync.GetSTUseListByMallAndIBR` / `GetSTUseListByUser` | 受 `CantStackConsume` 影响 |
| 线下已用小票查询 | Repository | `ConsumeRelationRepositoryAsync.GetListByTradeIDs` | 按商场列表 + 交易号 |
| 商户 / 业态 / 街区补全 | Repository | `ShopRepositoryAsync.GetCTypeListByIDs` | 同时用于 `CBHState=4` 判断 |
| 用户中心小票拉取 | RPC | `Mc.ClientUser.Service.Client.APIClient.GetGroupConsumeBonusListAsync` | 按活动参与窗口取数 |
| 消费单查询 / 创建 | RPC | `Mc.Consume.Service.Client.APIClient.GetConsumeAsync` / `ConsumeAsync` | 线下关系补齐用 |

## §4 本域集合与字段索引

> `ConsBonusHistory` 属于用户中心，不在本仓库；本域只读。以下以本仓库实体 / DTO 为准。

### 4.1 `SmallTicket`（订单内小票快照）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `InnerID` | `long` | 用户中心 `ConsBonusHistory._id` | 线上已用判断用它和订单快照比对 |
| `InnerSerialID` | `string` | 用户中心交易 ID（`CBH.TradeID`） | 线下 `ConsumeRelation.TradeID` 与它对应 |
| `OuterSerialID` | `string` | 外部交易流水号（`TradeSerialNo`） | 仅展示 / 导出，可能为空 |
| `CommercialTypeID` | `long` | 业态 ID | 用于 `RuleLevel=YeTai` 范围匹配 |
| `CommercialTypeName` | `string` | 业态名称 | 快照冗余 |
| `ShopID` | `long` | 商户 ID | 用于 `RuleLevel=Shop` 范围匹配 |
| `ShopName` | `string` | 商户名称 | 快照冗余 |
| `MallID` / `MallName` | `long` / `string` | 商场 | 快照冗余 |
| `Money` | `decimal` | 消费金额（`RealAmount`） | 金额门槛、导出用 |
| `Bonus` | `decimal` | 消费积分（`RealBonus`） | 积分门槛、导出用 |
| `TradeTime` | `DateTime` | 交易时间 | 时段 / 星期 / 当日票判断的原始依据 |

### 4.2 `ConsumeRelation`（线下消费参与关系）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `ObjectId string` | 主键 | MongoDB ObjectId |
| `MallID` | `long` | 商场 ID | 与 `TradeID` 一起定位 |
| `TradeID` | `string` | 消费单 ID（猫酷消费系统） | 与小票 `InnerSerialID` 对应 |
| `IsJoin` | `bool` | 是否已参与 | 默认 `true`；一旦置真，线上不能再参与 |
| `CreateTime` / `UpdateTime` | `DateTime` | 创建 / 更新时间 | — |
| `Status` | `int` | `0` 冻结、`1` 正常 | 非正常状态查询时应排除 |
| `IsDel` | `bool` | 软删除 | 默认 `false` |

### 4.3 `GetCBHListModel`（查询结果模型，非集合）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `long` | 小票 ID | 前端勾选、下单传参 |
| `TradeID` | `string` | 消费单 ID | 线下关系匹配 |
| `RealAmount` / `RealBonus` | `decimal` | 消费金额 / 积分 | 门槛判断 |
| `ConsRefundType` | enum | 退款状态 | 只有 `UnRefund` 进入候选 |
| `CBHState` | `int` | `1` 可用、`2` 已用、`3` 不满足、`4` 商户异常 | 默认 1 |
| `ShopID` / `CommercialTypeID` / `BlockID` | `long` | 商户 / 业态 / 街区 | 范围匹配 |
| `TradeTime` | `DateTime` | 交易时间 | 时段 / 星期 / 当日票 |

### 4.4 `IncentiveOrder` 中与小票相关的字段

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `SmallTicketList` | `List<SmallTicket>` | 本单使用的小票快照 | 下单时写入，后续不随用户中心变化 |
| `OrderState` | `OrderStateType` | 订单状态 | 只有 `Fail` 的订单不占用小票 |
| `ReturnOrderState` | `ReturnOrderStateType` | 退单状态 | `ReturnSuccess` / `ReturnDifference` 视为已退，释放小票；`None` / `Process` / `ReturnFail` 仍占用 |
| `State` | `StateType` | 软删除 | 查询线上已用只看 `Normal` |

### 4.5 查询入参（`GetCBHByPageParam` / `GetCBHListParam`）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `MallID` | `long` | 当前商场 | 必填，用于读基础规则 |
| `UserID` | `long` | 用户 ID | 必填，取该用户小票 |
| `IBRID` | `long` | 活动 ID | 必填 |
| `IARID` | `long` | 档位 ID | 分页接口必填；决定当日票 / 门槛过滤 |
| `PageIndex` / `PageSize` | `int` | 分页 | 非法页码由 `CorrectPageIndex()` 纠正 |
| `ConsBonusHistoryList` | `List<ConsBonusHistoryEntity>` | 调用方直传小票 | 非空时跳过用户中心 RPC 和原始过滤 |
| `MallIDList` | `List<long>` | 活动参与商场列表 | 由 `IBR.JoinMallList` 生成 |

## §5 本域流程 / 组件 / 任务 / MQ 索引

| Type | Id | Code entry | When used |
|---|---|---|---|
| Flow | 小票查询 | `IncentiveInfoService.GetCBHList` | C 端选票、下单校验 |
| Flow | 达成条件聚合 | `IncentiveInfoService.GetMeetConditionByIBRID` → `GetTotalByRule` | 下单页展示“已消费 / 还差多少” |
| Flow | 线下关系写入 | `ConsumeRelationService.SaveForRelation` | 外部消费系统核销 |
| Flow | 线下关系查询 | `ConsumeRelationService.GetForRelation` | 判断消费单是否已参与 |
| Component | 用户中心小票 RPC | `ClientUser.APIClient.GetGroupConsumeBonusListAsync` | 拉取原始小票 |
| Component | 消费系统 RPC | `Mc.Consume.Service.Client.APIClient` | 消费单查询 / 创建 |
| Component | 商场配置 | `ConfigService.GetConfigByMall` | 决定 `CantStackConsume` |
| Job | 无本域定时任务 | — | 小票状态实时计算，不落库 |
| MQ | 无本域 MQ | — | 退款释放小票由订单退单流程处理 |

## §6 核心业务规则与隐藏约束

- 【Disambiguation】`InnerID`、`InnerSerialID`、`OuterSerialID` 不是同一个东西：`InnerID` 是用户中心小票主键（线上已用比对），`InnerSerialID` 是用户中心交易 ID（线下 `ConsumeRelation.TradeID` 比对），`OuterSerialID` 是外部流水号（展示 / 导出）。传错字段会导致“明明没用过却提示已用”或“线下已用查不到”。
- 【Forbidden】不要把用户中心 `ConsBonusHistory` 当成本系统集合直接写入 -> 小票只能通过用户中心 RPC 读取；本系统只写订单快照和 `ConsumeRelation`（原因：数据所有权在用户中心，直写会破坏积分 / 退款一致性）。
- 【AI pitfall】线上已用不是“只要订单存在就算”。查询 `GetSTUseListByMallAndIBR` / `GetSTUseListByUser` 只应把 `State=Normal`、`OrderState != Fail`、`ReturnOrderState in {None, Process, ReturnFail}` 的订单算作占用；退单成功 / 退差价的订单会释放小票。改查询时漏掉任一条件都会导致小票被永久占用或可重复使用。
- 【AI pitfall】`CantStackConsume` 的语义是“禁止同一张小票叠加该商场任意满赠活动”，不是“禁止同一活动重复用票”。`false` 时只禁止同一 `IBRID` 重复用票；`true` 时才扩大到该商场所有满赠订单。集团活动（`LevelType=Group`）始终走“只禁同活动”的老逻辑，不受该开关影响。
- 【Hidden dependency】`RuleLevel=Street` 的匹配值来自商户档案的 `BlockID`，不是小票自身字段；必须先通过 `ShopRepositoryAsync.GetCTypeListByIDs` 补全商户，再匹配 `JoinStreetList`。商户查不到会先被标 `4`，不会进入街区判断。
- 【Hidden dependency】档位要求 `JoinActivityTicket=Ticket_CurrentDay` 时，只有交易日期等于“今天”的小票可用；该判断在 `MarkAll` 最后一步，且只对传入的 `IARModel` 生效。分页接口 `GetCBHByPage` 必传 `IARID`，会执行该判断；聚合查询 `GetMeetConditionByIBRID` 不带具体档位时不会提前过滤当日票。
- 【AI pitfall】单笔消费的金额 / 积分上限判断只在 `IsConsumeQuota` 为真时执行；且 `ConsumeMoneyMax` / `ConsumeScoreMax` 为 0 表示不限，不是“必须为 0”。把 0 当上限会误杀所有小票。
- 【Hidden dependency】`GetRawCBHList` 在请求已带 `ConsBonusHistoryList` 时直接使用入参，不再走用户中心，也不重复过滤 `RealAmount/ShopID/CommercialTypeID/ConsRefundType`。调用方必须保证入参已经过滤，否则会把退款或异常小票带进后续判断。
- 【AI pitfall】`GetCBHByPage` 是“先取全量、再内存排序分页”，不是数据库分页。用户小票量大时会把整段活动期的流水一次拉回内存；改查询时不要以为 `Skip/Take` 已经下推到用户中心，也不要在大用户量场景直接放大 `PageSize`。
- 【Hidden dependency】`CBHState=4` 只在“小票有 `ShopID`、但 `ShopRepository` 查不到该商户”时出现；`CommercialTypeID` 为空的小票在 `GetRawCBHList` 阶段已被过滤，不会进入 `MarkAll`。因此列表里看到 `4` 通常意味着商户档案缺失，而不是业态缺失。
- 【Low confidence】用户中心 `ConsBonusHistory.TradeID` 与 `ConsumeRelation.TradeID` 的实际生成规则由外部系统决定；本仓库只能看到匹配代码，未连接用户中心 / 消费系统核对（证据：`GetGroupConsumeBonusListAsync`、`GetConsumeAsync` 调用；待补：外部接口字段说明）。

## §7 常见易漏条件与验证路径

- 改小票过滤逻辑后，编译 Service：
  - `dotnet build source\Mc.Incentive.Service.sln`
- 用一笔已退款小票、一笔已线下参与小票、一笔非活动商户小票、一笔活动期外小票，分别调 `GetCBHByPage`，确认 `CBHState` 分别为 `3` / `2` / `3` / `3`，而不是全部 `1`。
- 改叠加配置后，用同一张小票分别参与两个活动：
  - `CantStackConsume=false` 时应允许参与不同活动、禁止同一活动重复；
  - `CantStackConsume=true` 时应禁止该商场任意第二个满赠订单。
- 改退单释放逻辑后，构造 `ReturnSuccess` / `ReturnDifference` 订单，确认小票重新变为 `CBHState=1`；构造 `ReturnFail` 订单，确认小票仍为 `2`。
- 改分页逻辑后，用超过一页的小票数据调用 `GetCBHByPage`，确认可用票始终排在已用 / 不满足票之前，同状态内按交易时间倒序，且最后一页返回条数小于 `PageSize`。
- 改用户中心 RPC 后，断网或返回非成功码，确认接口降级为空列表而不是 500，并检查日志里是否有 RPC 失败记录。
- 运行时验证（未执行，需环境）：`curl -s -X POST http://localhost:7006/Order/V1/GetCBHByPage -H 'Content-Type: application/json' -d '{"MallID":1,"UserID":1,"IBRID":1,"IARID":1,"PageIndex":1,"PageSize":20}'`；需要有效用户与活动数据。
- 回归时同时验证 `GetMeetConditionByIBRID` 的聚合值，避免只改分页过滤却让“还差多少”计算口径与列表不一致。

## §8 关联文档

- `docs/INCENTIVE_RULE_KNOWLEDGE_BASE.md`：活动范围、星期、时段、档位门槛的配置来源。
- `docs/INCENTIVE_ORDER_KNOWLEDGE_BASE.md`：小票如何被标记已用、写入订单快照、失败回滚。
- `docs/EXTRA_CHANCE_KNOWLEDGE_BASE.md`：达到每人限制后，额外机会如何让小票继续参与。
- `docs/LOTTERY_KNOWLEDGE_BASE.md`：抽奖奖励与 V1/V2 约束。

## §9 覆盖度与待补充

- 代码推断覆盖：小票拉取、过滤、线上 / 线下已用、时段 / 星期 / 范围 / 门槛 / 当日票、聚合口径、下单校验、线下关系写入与查询均已读代码确认。
- 领域语言统一：本域统一使用“消费小票 / 小票快照 / 线上已用 / 线下已用 / 可用状态 / 消费聚合”；代码别名 `CBH`、`CBHState`、`SmallTicket` 保留在入口索引。
- 用户 / 材料：产品口径已由用户确认（顾客用消费小票参与满赠）；未提供用户中心接口文档、退款规则说明、历史事故记录。
- 多源证据：已读 Service 查询、ContractModel、实体、仓储、控制器、用户中心 RPC 调用；未连接 MongoDB / 用户中心，未验证生产数据。
- 问答补充：确认了小票三 ID 语义、`CBHState` 四态、叠加开关、退单释放、当日票、聚合覆盖顺序；隐藏约束 8 条，消歧 1 条，验证路径 5 条。
- 待补充：用户中心 `ConsBonusHistory` 的真实索引与退款状态枚举全集、消费系统 `TradeID` 生成规则、跨商场小票查询的性能边界、`GetSTUseListByUser` 在大用户量下的分页策略。

<!-- Generated by doc-init on 2026-11-10; positioning: quick reference before AI changes small-ticket eligibility and participation conditions -->

