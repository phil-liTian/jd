# 满赠活动配置与规则 Knowledge Base

## §0 Contents

| § | Title | When |
|---|------|------|
| §1 | 业务背景与核心概念 | 第一次接触本域 |
| §1.5 | 架构总览 | 需要快速建立分层调用模型 |
| §2 | 核心业务流程 / 状态机 | 修改活动、档位、名额、券库存 |
| §2.5 | 物理路径速查 | 直接定位代码目录 |
| §3 | 本域代码入口索引 | 按任务场景找入口 |
| §4 | 本域集合与字段索引 | 改字段、改查询、改序列化 |
| §5 | 流程 / 组件 / 任务 / MQ 索引 | 改编排、定时、消息 |
| §6 | 核心业务规则与隐藏约束 | 改代码前必须扫一遍 |
| §7 | 验证路径 | 改完如何验证 |
| §8 | 关联文档 | 跨域阅读 |
| §9 | 覆盖度与待补充 | 判断文档可信度与空白 |

## §1 业务背景与核心概念

满赠活动是本系统的配置源头：运营在管理后台（MP）创建一场活动，顾客用消费小票参与，按消费金额 / 积分 / 笔数达到某个档位后，领取该档位配置的积分、券、抽奖机会。活动配置决定了“谁能参与、用什么小票、能参与几次、每次领多少、奖池库存有多少”。

核心概念：

- **满赠基础规则**（`IncentiveBaseRule`，代码中常缩写 `IBR`）：一场活动的头信息。它定义活动名称、展示时间、参与时间、参与周期（星期 / 每日时段）、消费汇总方式、参与范围（商场 / 商户 / 业态 / 街区）、会员卡等级限制，以及是否支持额外参与机会。
- **满赠高级规则 / 档位**（`IncentiveAdvancedRule`，代码中常缩写 `IAR`）：挂在基础规则下的一档奖励。一个活动至少一个档位；档位定义消费门槛（金额 / 积分 / 笔数，含上下限）、总名额、剩余名额、每人参与次数限制、每次领取份数限制、扣减积分、奖励内容（积分 / 券 / 抽奖）。
- **集团活动 vs 商场活动**：`IncentiveBaseRule.IsGroup()` 返回 `GroupID > 0 && LevelType == LevelType.Group`。集团活动用 `GroupID` 关联，商场活动用 `MallID` 关联；配置和查询时必须按同一维度过滤，不能把集团活动当成某个商场活动。
- **展示窗口 vs 参与窗口**：`ShowBeginTime/ShowEndTime` 只控制 C 端是否展示活动；`EnableBeginTime/EnableEndTime` 才控制能否真正参与、小票取数区间和每日/活动期次数统计。两个窗口可以不同。
- **消费汇总方式**：`IsActivityHeapConsume`（活动期间累计）、`IsEverydayHeapConsume`（每日累计）、`IsSingleConsume`（单笔小票）。三者可组合，但业务上通常有主语义。
- **计算口径**：`IsConsumeQuota`（按消费金额）、`IsConsumeScore`（按消费积分）、`IsConsumeNumber`（按消费笔数）。档位门槛字段与之对应：`ConsumeMoney/ConsumeMoneyMax`、`ConsumeScore/ConsumeScoreMax`、`ConsumeNumber/ConsumeNumberMax`。
- **参与范围**：`RuleLevel`（商场 `Mall` / 商户 `Shop` / 业态 `YeTai` / 街区 `Street`）决定用哪个范围列表：`JoinMallList`、`JoinShopList`、`JoinYeTaiList`、`JoinStreetList`。
- **名额相关字段**：`JoinCount` 是档位总名额，`StoreOverJoinCount` 是剩余名额，`HideJoinCount` 是“是否在 C 端隐藏剩余名额”的开关，不是数量。`JoinCountLimit`/`JoinLimitCount` 是“每人能参与几次”，与总名额不是同一概念。
- **草稿语义**：MP 列表里的“草稿”不是数据库状态，而是 `RuleBusiness.AdvanceRuleIsDraft(baseRule, advancedRule)` 根据活动是否已开始 / 档位奖励是否配全推导出来的展示态。不要用 `State` 判断草稿。
- **额外参与机会**：当活动开启 `IsExtraChance` 且用户达到 `JoinCountLimit` 后，系统可以消耗一条额外机会继续参与。额外机会本身是独立域，见 `docs/EXTRA_CHANCE_KNOWLEDGE_BASE.md`。

## §1.5 架构总览

```mermaid
graph TD
    A[MP IncentiveController / GiveGiftController] --> B[Mallcoo.Incentive.MP.Service]
    B --> C[Mallcoo.Incentive.MP.Repository]
    C --> D[(MongoDB: IncentiveBaseRule / IncentiveAdvancedRule / IncentiveConfig)]
    B --> E[CouponAPIClient.PutInCouponBatch]
    B --> F[Mallcoo.Fun.Service.Client.APIClient.GetLotteryInfoByIDList]
    A --> G[MP Views: Incentive/Edit, List, Synopsis]
    H[Service IncentiveInfoV1Controller / IncentiveRuleV1Controller] --> I[Mallcoo.Incentive.Service.Rule]
    I --> J[Mallcoo.Incentive.Service.Repository]
    J --> D
    K[ClientApp IncentiveInfoController / OrderController] --> L[Service.Client.APIClient]
    L --> H
```

配置写入只发生在 MP；Service 侧只读规则并为下单 / 小票判断提供数据。券库存与抽奖信息是外部系统，MP 保存档位时通过 RPC 同步。

## §2 核心业务流程 / 状态机

### 2.1 新建活动

1. `IncentiveController.Edit(mallID, ibrId)` 打开编辑页；`ibrId` 为空表示新建。
2. 前端提交 `IncentiveController.PostEdit(IncentiveBaseRule)`，保存基础规则（展示时间、参与时间、周期、汇总方式、范围、卡等级等）。
3. `IncentiveController.PostRuleAdd(ibrId, entity, ruleEn, joinCount)` 新增档位：把 `StoreOverJoinCount` 初始化为 `JoinCount`，状态置 `Normal`；集团活动会清空 `JoinCardTypeList`。
4. 档位配置券时，MP 先按券规则投放库存，再保存档位的 `JoinCouponList`；`JoinCoupon.GUID` 是档位内券条目的唯一值，`PICMID` 是外部投放管理 ID。
5. 活动状态由 `ModifyStatus(ruleId, StateType)` 切换：`Draft`（锁定 / 草稿）、`Normal`（正常）、`Freezed`（冻结）、`Deleted`（删除）。

### 2.2 编辑已展示 / 已开始的活动

`IncentiveController.PostEdit` 对 `Normal` / `Freezed` 且已经展示或已经开始的 active 活动执行“只能延长、不能缩短”的校验：

- `EnableBeginTime` 不能往后改，`EnableEndTime` 不能往前改；
- `ShowBeginTime` 不能往后改，`ShowEndTime` 不能往前改；
- `WeekList` 只能新增星期，不能删除已有星期；
- 如果原来启用了 `IsSetDPTList`，必须继续启用；`DPTList` 不能减少，且原有每个 `(TimeBegin, TimeEnd)` 时段必须仍然存在，只允许新增时段。

例外：活动还没展示且还没开始时，上述时间 / 周期可以自由调整。

### 2.3 修改档位名额与券库存

`IncentiveController.PostRuleAdd` 在编辑已展示 / 已开始活动的档位时，会同时处理名额和券库存：

- 名额增减量 `addJoinCount = 新 JoinCount - 旧 joinCount`；
- `IsSendCoupon` 为真时，减少名额先校验“不能低于已参与数量”，再调用券投放调整；如果券投放失败，回滚名额减少；
- 增加名额时先投放券，再增加名额；券库存和档位名额必须同步，不能只改一边；
- `HideJoinCount` 是独立开关，通过 `ModifyHideJoin` 更新，不影响真实名额。

### 2.4 复制活动

`GiveGiftController.SeniorPostEdit` 是“满赠复制”，不是“赠品发放”：

1. 复制基础规则和所有档位；
2. 非集团活动且 `JoinMallList` 为空时，用当前商场补齐；
3. 过滤状态异常的商户（`MallOrShopService.JoinShopStatusNormal`）；
4. 为每个券条目重新生成 `GUID = GUDIHelper.GetBy16()`，避免与源活动冲突；
5. 先插基础规则，再插档位；有券的档位调用 `CouponAPIClient.PutInCouponBatch` 投放；
6. 任意一步失败会删除已插入的档位和基础规则，属于全有或全无。

### 2.5 活动列表与展示

- MP 活动列表：`IncentiveController.List` 打开页面，`IncentiveController.ListView` 按层级 / 商场 / 集团、名称、时间筛选；商场级配置通过 `GetConfig` / `SaveConfig` 读写 `IncentiveConfig`。
- C 端活动列表：`IncentiveInfoV1Controller.GetList` → `IncentiveInfoService.GetIncentiveBaseListAsync`，返回活动并按当前时间用 `ConvertAndFlagIsOver` 标记是否结束；活动详情走 `GetIncentiveBaseInfoByIDAsync`。
- C 端可见不等于可参与：列表按展示窗口返回，真正下单仍由 `EnableBeginTime/EnableEndTime`、档位名额、小票条件决定。
- 查询维度必须一致：

| 场景 | 归属维度 | 关键字段 |
|---|---|---|
| 商场活动 | `MallID` | `IncentiveBaseRule.MallID` / `IncentiveAdvancedRule.MallID` |
| 集团活动 | `GroupID` | `IncentiveBaseRule.GroupID` / `IncentiveAdvancedRule.GroupID`，且 `LevelType=Group` |
| C 端按商场查 | 先由 `MallService.GetGroupID(MallID)` 解析集团 | 请求未传 `GroupID` 时自动补齐 |

### 2.6 活动状态机

```mermaid
stateDiagram-v2
    [*] --> Draft: 新建 / 锁定
    Draft --> Normal: ModifyStatus(Normal)
    Normal --> Freezed: ModifyStatus(Freezed)
    Freezed --> Normal: ModifyStatus(Normal)
    Normal --> Deleted: ModifyStatus(Deleted)
    Freezed --> Deleted: ModifyStatus(Deleted)
    Deleted --> [*]
```

`StateType`：`None=0`、`Deleted=-1`、`Normal=1`、`Freezed=2`、`Draft=3`。删除是软删除；查询活动列表默认应排除 `Deleted`，但历史订单仍可能引用已删除规则。

## §2.5 物理路径速查

| Directory (relative to project root) | Contents | Key classes / file count |
|------|------|--------|
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Controllers/` | 活动列表、编辑、档位、复制、参与记录、补发接口 | `IncentiveController`、`GiveGiftController`、`ExtraChanceController` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Areas/Group/Controllers/` | 集团版活动、复制、额外机会控制器 | `IncentiveController`、`GiveGiftController`、`ExtraChanceController` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Views/Incentive/` | 活动列表 / 编辑 / 概要 / 参与记录页面 | `Edit.cshtml`、`List.cshtml`、`Synopsis.cshtml`、`PartakeEdit.cshtml` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Views/GiveGift/` | 满赠复制页面 | `Edit.cshtml` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Service/` | 活动配置、档位、复制、券投放、抽奖查询 | `IncentiveBaseRuleService`、`IncentiveAdvancedRuleService`、`MallOrShopService` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Repository/` | 活动 / 档位 / 配置 MongoDB 仓储 | `IncentiveBaseRuleRepositoryAsync`、`IncentiveAdvancedRuleRepositoryAsync` |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Rule/` | 活动、档位、参与范围、券 / 抽奖 / 卡类型模型 | `IncentiveBaseRule.cs`、`IncentiveAdvancedRule.cs`、`Model/JoinCoupon.cs`、`Model/JoinLottery.cs` |
| `source/Mc.Incentive.Shared/Mc.Incentive.Enum/Rule/` | 参与次数、领取限制、活动层级、小票范围枚举 | `JoinCountLimitType`、`ReceiveLimitType`、`RuleLevelType`、`JoinActivityTicket` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Rule/` | C 端活动查询、规则查询、商场配置 | `IncentiveInfoService`、`RuleInfoService`、`ConfigService` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/IncentiveInfo/V1/` | C 端活动信息 API | `IncentiveInfoV1Controller` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/IncentiveRule/V1/` | C 端规则列表 API（给 IMS 额外机会用） | `IncentiveRuleV1Controller` |

## §3 本域代码入口索引

| Scenario | Entry | Class/method/config | Notes |
|---|---|---|---|
| 打开活动列表 | MP `GET /Incentive/List`、`/Incentive/ListView` | `IncentiveController.List`、`IncentiveController.ListView` | 按商场 / 集团、名称、时间筛选 |
| 新建 / 编辑活动头 | MP `GET /Incentive/Edit`、`POST /Incentive/PostEdit` | `IncentiveController.Edit`、`IncentiveController.PostEdit` | 已展示活动只能延长窗口 |
| 新增 / 编辑档位 | MP `POST /Incentive/PostRuleAdd` | `IncentiveController.PostRuleAdd` | 同时处理名额与券库存 |
| 删除档位 | MP `POST /Incentive/DelAdvancedRule` | `IncentiveController.DelAdvancedRule` | 与基础规则删除分开 |
| 删除活动 | MP `POST /Incentive/ModifyStatus` | `IncentiveController.ModifyStatus` | `StateType.Deleted` 为软删除 |
| 复制活动 | MP `GET/POST /GiveGift/Edit`、`/GiveGift/SeniorPostEdit` | `GiveGiftController.SeniorPostEdit` | 不是发放赠品 |
| 查询档位内容 | `IncentiveAdvancedRuleService.GetRuleContentList` | MP Service | 返回券 / 抽奖 / 积分描述与草稿标记 |
| 修改档位名额 | `IncentiveAdvancedRuleService.ModifyJoinCount` | MP Service / Repository | 增量为正负，券库存同步由控制器编排 |
| 同步券投放 | `IncentiveAdvancedRuleService.InitPutInV2`、`OperatingPutInStoreCount`、`ResettingPutInStock` | MP Service | 调 `CouponAPIClient.PutInCouponBatch` |
| 查询抽奖信息 | `IncentiveAdvancedRuleService.GetLotteryList` | MP Service | 固定走 V2，V1 已下线 |
| C 端活动列表 | `GET /IncentiveInfo/V1/GetList` | `IncentiveInfoV1Controller.GetList` | 只返回可展示活动 |
| C 端档位列表 | `GET /IncentiveInfo/V1/GetIARListByIBRID` | `IncentiveInfoV1Controller.GetIARListByIBRID` | 下单页档位选择 |
| C 端规则列表 | `GET /IncentiveRule/V1/GetRuleInfoList` | `IncentiveRuleV1Controller.GetRuleInfoList` | 给 IMS 额外机会查询可用活动 |
| 商场不叠加配置 | `ConfigService.GetConfigByMall` | Service | 缺省 `CantStackConsume=false` |

## §4 本域集合与字段索引

> 数据存储为 MongoDB。集合名由仓储基类按实体类型推导，本文以实体名指代集合；字段类型来自 C# 实体。未连接生产库核对实际索引，索引信息以仓储代码为准。

### 4.1 `IncentiveBaseRule`（满赠基础规则）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `long` | 活动主键，自增 | 订单、统计、额外机会都用它关联 |
| `MallID` | `long` | 商场 ID | 集团活动可为 0 或归属商场，按 `GroupID`/`LevelType` 判定 |
| `GroupID` | `long` | 集团 ID | 仅集团活动使用；与 `MallID` 的取舍看 `IsGroup()` |
| `Name` | `string` | 活动名称 | 会快照到订单 `IARName`（档位名）之外的展示 |
| `PictureOne` / `PictureTow` | `string` | 活动主图 / 次图 | `Tow` 是历史拼写，改字段时不要“纠正”成 Two |
| `EnableBeginTime` / `EnableEndTime` | `DateTime` | 实际参与窗口 | 小票取数、每日/活动期次数统计都以它为准 |
| `ShowBeginTime` / `ShowEndTime` | `DateTime` | C 端展示窗口 | 只影响展示，不影响参与 |
| `Explain` | `string` | 活动说明 | 可编辑 |
| `Sort` | `int` | 排序 | 影响列表顺序 |
| `IsActivityHeapConsume` | `bool` | 活动期间累计消费 | 与每日累计、单笔可组合 |
| `IsEverydayHeapConsume` | `bool` | 每日累计消费 | 按自然日聚合 |
| `IsSingleConsume` | `bool` | 单笔消费 | 一笔小票独立判断 |
| `WeekList` | `List<int>` | 可参与星期 | 1=周一 … 7=周日；已开始活动只能加不能删 |
| `IsSetDPTList` | `bool` | 是否启用每日时段 | 与 `DPTList` 配对 |
| `DPTList` | `List<DailyPartTime>` | 每日可参与时段 | 小票交易时间必须落在某个时段内 |
| `IsExtraChance` | `bool` | 是否支持额外参与机会 | 达到每人限制后可消耗额外机会 |
| `ExtraChanceExplain` | `string` | 额外机会说明 | C 端展示 |
| `IsConsumeQuota` | `bool` | 是否按消费金额计算 | 对应 `ConsumeMoney` 门槛 |
| `IsConsumeMoney` | `bool` | 按消费金额计算的开关之一 | 必须与 `IsConsumeQuota` 同时为真才按金额；保存校验会要求档位 `ConsumeMoney > 0` |
| `IsConsumeScore` | `bool` | 是否按消费积分计算 | 对应 `ConsumeScore` 门槛 |
| `IsConsumeNumber` | `bool` | 是否按消费笔数计算 | 对应 `ConsumeNumber` 门槛 |
| `RuleLevel` | `RuleLevelType` | 参与范围层级 | `Mall` / `Shop` / `YeTai` / `Street` |
| `JoinMallList` | `List<JoinMall>` | 适用商场 | 集团活动常用；下单时用当前商场匹配名称 |
| `JoinShopList` | `List<JoinShop>` | 适用商户 | `RuleLevel=Shop` 时生效 |
| `JoinYeTaiList` | `List<JoinYeTai>` | 适用业态 | `RuleLevel=YeTai` 时按 `CommercialTypeID` 匹配 |
| `JoinStreetList` | `List<JoinStreet>` | 适用街区 | `RuleLevel=Street` 时按商户 `BlockID` 匹配 |
| `LevelType` | `LevelType` | 商场 / 集团层级 | 与 `GroupID` 一起决定活动归属 |
| `UseRank` | `bool` | 是否启用档位权重 / 排序 | 与 `Rank` 配合 |
| `State` | `StateType` | 软删除 / 正常 / 冻结 / 锁定 | 列表查询要显式过滤 `Deleted` |

### 4.2 `IncentiveAdvancedRule`（高级规则 / 档位）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `long` | 档位主键 | 订单 `IARID`、统计 `IARID` 关联 |
| `MallID` / `GroupID` | `long` | 归属维度 | 与基础规则保持一致 |
| `IBRID` | `long` | 所属基础规则 ID | 必须与活动一致 |
| `Name` | `string` | 档位名称 | 会快照到订单 `IARName` |
| `ConsumeMoney` / `ConsumeMoneyMax` | `decimal` | 金额门槛下限 / 上限 | 上限 0 常表示不限；单笔消费时上限会参与 `CheckSingleConsumeQuota` |
| `ConsumeScore` / `ConsumeScoreMax` | `int` | 积分门槛下限 / 上限 | 同上 |
| `ConsumeNumber` / `ConsumeNumberMax` | `int` | 笔数门槛下限 / 上限 | 笔数按小票数聚合 |
| `JoinCount` | `int` | 档位总名额 | 修改时与券库存联动 |
| `StoreOverJoinCount` | `int` | 剩余名额 | 下单扣减、退单回滚都改它 |
| `HideJoinCount` | `bool` | 是否隐藏剩余名额 | 不是数量 |
| `IsAllCardType` | `bool` | 是否不限会员卡类型 | 为假时读 `JoinCardTypeList` |
| `JoinCardTypeList` | `List<JoinCardType>` | 可参与会员卡类型 | 集团活动保存时会被清空 |
| `IsSubtractScore` | `bool` | 是否扣减积分 | 为真时下单进入 `ProcessWait`，由支付任务扣分 |
| `SubtractScore` | `int` | 每份扣减积分 | 总扣减 = `SubtractScore * SendIARCount` |
| `JoinCountLimit` | `JoinCountLimitType` | 每人参与次数限制类型 | `Infinite` / `Everyday` / `Activity` |
| `JoinLimitCount` | `int` | 每人限制次数 | 与总名额无关 |
| `ReceiveLimit` | `ReceiveLimitType` | 每人每次领取份数限制 | `PerPersonPerTimeOne` / `PerPersonPerTimeQuantity` |
| `ReceiveLimitCount` | `int` | 每次数量上限 | `ReceiveLimitType` 为数量限制时生效 |
| `IsSendScore` / `SendScore` | `bool` / `int` | 是否送积分 / 每份积分 | 每份生成一个 `SendScore` |
| `IsSendLottery` | `bool` | 是否送抽奖机会 | 读 `JoinLotteryList` |
| `JoinLotteryList` | `List<JoinLottery>` | 抽奖配置 | 含 `BIID`、`LotteryType`、`Version`、`SendCount` |
| `IsSendCoupon` | `bool` | 是否送券 | 读 `JoinCouponList` |
| `JoinCouponList` | `List<JoinCoupon>` | 券配置 | 含 `CVRID`、`PICMID`、`GUID`、`SendCount` |
| `JoinActivityTicket` | `JoinActivityTicket` | 小票时间范围 | `Ticket_ActivityPeriod` 活动期；`Ticket_CurrentDay` 仅当天 |
| `Rank` | `int` | 档位排序 / 权重 | `UpdateRank` 修改 |
| `State` | `StateType` | 档位状态 | 软删除后不再参与下单 |

### 4.3 `IncentiveConfig`（商场满赠配置）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `MallID` | `long` | 商场 ID | 按商场读取 |
| `CantStackConsume` | `bool` | 是否禁止同一张小票叠加多个满赠活动 | `false` 或缺省时只禁止同活动重复用票；`true` 时禁止该商场任意满赠订单重复用票；集团活动不受此开关限制 |

`ConfigService.GetConfigByMall` 在配置不存在时返回 `{MallID, CantStackConsume=false}`，不会落库。

### 4.4 关联模型

| Model | Key fields | Business meaning |
|---|---|---|
| `JoinCoupon` | `GUID`、`CVRID`、`PICMID`、`Type`、`SendCount`、`BeforSendCount` | 档位内一条券配置；`GUID` 是档位内唯一值，复制活动时重新生成 |
| `JoinLottery` | `BIID`、`LotteryType`、`Version`、`LotteryUrl`、`SendCount` | 档位内一条抽奖配置；V1 已下线，当前只应写 V2 |
| `JoinCardType` | `ID`、`Name` | 会员卡类型限制 |
| `JoinMall` / `JoinShop` / `JoinYeTai` / `JoinStreet` | `ID`、`Name`（及展示字段） | 活动参与范围 |

## §5 本域流程 / 组件 / 任务 / MQ 索引

| Type | Id | Code entry | When used |
|---|---|---|---|
| Flow | 新建活动 | `IncentiveController.PostEdit` → `IncentiveBaseRuleService.Insert_Async` | 运营创建活动头 |
| Flow | 新增档位 | `IncentiveController.PostRuleAdd` → `IncentiveAdvancedRuleService.Insert_Async` | 活动头保存后加档位 |
| Flow | 修改名额 | `IncentiveController.PostRuleAdd` → `ModifyJoinCount` / `OperatingPutInStoreCount` | 已开始活动加减名额 |
| Flow | 复制活动 | `GiveGiftController.SeniorPostEdit` → `InitPutInV2` | 复制已有活动 |
| Component | 券投放 | `CouponAPIClient.PutInCouponBatch` | 新增 / 调整 / 回滚券库存 |
| Component | 抽奖查询 | `Mallcoo.Fun.Service.Client.APIClient.GetLotteryInfoByIDList` | 档位配置抽奖时校验 |
| Cache | 无本域专用缓存 | — | 规则通常直接查 MongoDB |
| Job | 无本域定时任务 | — | 活动状态切换由运营手动触发 |
| MQ | 无本域 MQ | — | 下单成功后的 MQ 在订单域 |

## §6 核心业务规则与隐藏约束

- 【Forbidden】不要用 `ShowBeginTime/ShowEndTime` 判断能否参与 -> 必须用 `EnableBeginTime/EnableEndTime`（原因：展示窗口和参与窗口可以不同，展示中不代表能下单）。
- 【Hidden dependency】改已展示 / 已开始活动的 `WeekList`、`DPTList`、四个时间字段前，必须先通过 `IncentiveController.PostEdit` 的“只能延长”校验 -> 直接改库或绕过校验会让历史可参与日期消失，已参与用户和新用户的判断口径不一致。
- 【Disambiguation】`JoinCount` / `StoreOverJoinCount` / `JoinLimitCount`：前者是档位总名额，中者是剩余名额，后者是每人参与次数。下单扣的是 `StoreOverJoinCount`，不是 `JoinCount`；`JoinLimitCount` 统计的是订单笔数，不是领取份数。
- 【Disambiguation】`HideJoinCount` 是布尔开关（是否隐藏剩余名额），不是隐藏名额数量。不要把它当 `int` 参与名额计算。
- 【AI pitfall】集团活动和商场活动的过滤维度不同：`IncentiveBaseRule.IsGroup()` 为真时必须用 `GroupID` 查询，商场活动才用 `MallID`。只按 `MallID` 查集团活动会漏数据；只按 `GroupID` 查商场活动会串数据。
- 【AI pitfall】`JoinCouponList` 的 `GUID` 不是外部券 ID，也不是全局唯一奖励 ID；复制活动时必须重新生成，否则会和源活动的券条目冲突。真正的外部券规则 ID 是 `CVRID`，投放管理 ID 是 `PICMID`。
- 【AI pitfall】修改档位名额时不能只改 `JoinCount`：`IsSendCoupon` 为真时必须同步调用券投放接口；减少名额还要先校验“不能低于已参与数量”。只改数据库会导致超发或券库存与名额不一致。
- 【Hidden dependency】保存档位前，若活动按金额 / 积分 / 笔数计算，档位对应门槛必须满足 `ConsumeMoney > 0` / `ConsumeScore > 0` / `ConsumeNumber >= 1`；否则 `PostEdit` 会拒绝整场活动保存。
- 【Hidden dependency】`IsExtraChance=false` 时，任何档位都不允许 `JoinCountLimit != Infinite && JoinLimitCount == 0`；否则保存失败。开启额外机会后，达到限制的用户会走额外机会而不是直接报错。
- 【Low confidence】集合的实际索引（尤其是 `IBRID`、`MallID+State`、`GroupID+State`）未连接生产库核对；改高频查询前应先在目标环境 `explain` 验证（证据：仓储查询代码；待补：生产索引清单）。

## §7 常见易漏条件与验证路径

- 改完活动配置代码后，至少编译 MP 与 Service 两个解决方案：
  - `dotnet build source\Mc.Incentive.MP.sln`
  - `dotnet build source\Mc.Incentive.Service.sln`
- 改 `PostEdit` / `PostRuleAdd` 的校验后，用 MP 页面走一遍“已展示活动改时间 / 改星期 / 改时段 / 减名额 / 减券”的反向用例，确认返回的是预期中文错误，而不是 500。
- 改券库存联动后，在测试环境用一场 `IsSendCoupon=true` 的活动执行“加名额、减名额、删档位”，检查：
  - 档位 `StoreOverJoinCount` 与 `JoinCount` 的差值符合预期；
  - 券投放接口返回成功，`PICMID` 未丢失；
  - 失败回滚时名额没有被单边修改。
- 改集团活动逻辑后，分别用 `GroupID>0` 和 `MallID>0` 两种身份查询活动列表与档位，确认没有互相串数据。
- 运行时验证（未执行，需环境）：`curl -s -X POST http://localhost:7284/Incentive/PostEdit ...` 需要 MP 登录态与权限，当前仅做编译验证；接口级验证待补充测试账号后执行。

## §8 关联文档

- `docs/CONSUME_TICKET_KNOWLEDGE_BASE.md`：小票如何按活动范围、星期、时段、金额门槛筛选；本域的 `JoinShopList` / `JoinYeTaiList` / `JoinStreetList` / `DPTList` 在该域落地。
- `docs/INCENTIVE_ORDER_KNOWLEDGE_BASE.md`：档位名额扣减、每人次数限制、下单快照如何使用本域配置。
- `docs/REWARD_SEND_KNOWLEDGE_BASE.md`：档位奖励（积分 / 券 / 抽奖）如何发放与补偿。
- `docs/EXTRA_CHANCE_KNOWLEDGE_BASE.md`：`IsExtraChance` 与额外机会的配合。
- `docs/LOTTERY_KNOWLEDGE_BASE.md`：抽奖 V1/V2 路由与已下线约束。

## §9 覆盖度与待补充

- 代码推断覆盖：基础规则、档位、券 / 抽奖 / 卡类型 / 范围模型、MP 配置与复制、Service 查询入口、状态枚举、名额与券库存联动均已阅读代码确认。
- 领域语言统一：本域统一使用“基础规则 / 档位（高级规则）/ 剩余名额 / 每人参与次数 / 展示窗口 / 参与窗口”；代码别名 `IBR`、`IAR` 在入口索引中保留。
- 用户 / 材料：产品口径已由用户确认（满赠活动配置、档位领取、后台运营）；未提供 PRD、运营手册、历史事故记录。
- 多源证据：已读 MP 控制器、MP Service、实体、枚举、视图文件名、Service 查询；未连接 MongoDB，未读取生产索引与真实配置数据。
- 问答补充：确认了展示/参与窗口、名额三类字段、券库存联动、集团/商场维度、复制活动语义；隐藏约束 8 条，消歧 3 条，验证路径 5 条。
- 待补充：活动状态在 C 端的精确可见性规则（`Draft`/`Freezed` 是否展示）、`UseRank` 与 `Rank` 的完整排序算法、券投放失败的回滚边界（跨多个档位时是否批量回滚）、生产集合索引清单。

<!-- Generated by doc-init on 2026-11-10; positioning: quick reference before AI changes activity and tier configuration -->

