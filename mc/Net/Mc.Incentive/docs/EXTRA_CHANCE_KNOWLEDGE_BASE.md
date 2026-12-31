# 额外参与机会 Knowledge Base

## §0 Contents

| § | Title | When |
|---|------|------|
| §1 | 业务背景与核心概念 | 第一次接触额外机会 |
| §1.5 | 架构总览 | 需要看发放与使用链路 |
| §2 | 核心业务流程 / 状态机 | 改发放、校验、消耗逻辑 |
| §2.5 | 物理路径速查 | 直接定位代码目录 |
| §3 | 本域代码入口索引 | 按任务场景找入口 |
| §4 | 本域集合与字段索引 | 改字段、唯一索引、查询 |
| §5 | 流程 / 组件 / 任务 / MQ 索引 | 改编排与外部渠道 |
| §6 | 核心业务规则与隐藏约束 | 改代码前必须扫一遍 |
| §7 | 验证路径 | 改完如何验证 |
| §8 | 关联文档 | 跨域阅读 |
| §9 | 覆盖度与待补充 | 判断文档可信度与空白 |

## §1 业务背景与核心概念

额外参与机会是满赠活动的“加次券”：当用户达到档位的每人参与次数上限后，如果活动开启了 `IsExtraChance`，系统可以消耗一条额外机会让用户再参与一次。额外机会不是活动名额，也不是积分，它是一张独立记录，带自己的可用时间、适用档位和剩余次数。

核心概念：

- **额外机会**（`ExtraChanceInfo`）：一条用户可用的加次权益。含用户、活动 / 档位、总次数、剩余次数、渠道、可用时间。
- **使用记录**（`ExtraChanceUseRecord`）：每次消耗写一条，记录机会 ID、订单 ID、活动 / 档位、使用时间，用于追溯。
- **渠道**（`ChannelType`）：机会由哪个外部渠道发放，如开放平台、IMS、抽奖、勋章、邀请活动。渠道值参与唯一键生成。
- **渠道追踪 ID**（`ChannelTraceID`）：外部渠道传入的业务唯一号；与渠道枚举拼成 `TraceID="{ChannelTraceID}_{Channel}"`，全表唯一。
- **适用档位**：`IARID` 为具体档位 ID 时只适用于该档位；`IARID=0` 表示适用于该活动下所有档位。
- **剩余次数**：`StoreOverJoinLimitCount`，消耗时原子 `$inc -1`；`JoinLimitCount` 是发放时的总次数，仅作记录。
- **发放**：由外部渠道调 `ExtraChance/V1/SendChance` / `SendChanceBatch`，MP 没有发放入口，只有查询列表和使用记录。
- **使用**：下单时 `JoinCountLimitCheck` 发现用户已达上限，若活动支持额外机会且 `UseCheck` 有余额，则放行并标记本单需要消耗额外机会；订单落库后 `ExtraChanceService.Use` 扣减并写使用记录。

## §1.5 架构总览

```mermaid
graph TD
    A[外部渠道 / IMS] -->|SendChance / SendChanceBatch| B[ExtraChanceV1Controller]
    B --> C[SendChanceService]
    C --> D[IncentiveBaseRuleRepository.GetSpecialByIDs]
    C --> E[ExtraChanceInfoRepository.SendChance]
    E --> F[(ExtraChanceInfo)]
    G[下单 SubmitOrder] --> H[JoinCountLimitCheck]
    H --> I[ExtraChanceService.UseCheck]
    I --> J[ExtraChanceInfoRepository.GetListByIARCanUse]
    H --> K[ExtraChanceService.Use]
    K --> L[ExtraChanceInfoRepository.Use 原子扣减]
    K --> M[(ExtraChanceUseRecord)]
    N[MP ExtraChanceController] --> O[SearchList / GetRecordListByECIID]
    O --> F
    O --> M
```

## §2 核心业务流程 / 状态机

### 2.1 发放额外机会

`SendChanceService.SendChanceBatch(ChannelType channel, List<SendChanceEntity>)`：

1. 校验 `channel > 0`、列表非空；
2. 逐条校验：`GroupID` / `MallID` 有且仅有一个、`IBRID > 0`、`UserID > 0`、`JoinLimitCount > 0`、`ChannelTraceID` 非空、`EnableBeginTime` / `EnableEndTime` 合法；
3. 批量读基础规则 `GetSpecialByIDs`；
4. 按集团 / 商场维度匹配规则：集团要求 `ID + GroupID + LevelType.Group`，商场要求 `ID + MallID + LevelType.Mall`；
5. 规则必须存在且 `IsExtraChance=true`，否则该条返回 `DataError`；
6. 组装 `ExtraChanceInfo`，`TraceID = ChannelTraceID_Channel`，`JoinLimitCount = StoreOverJoinLimitCount = 输入次数`，`State=Normal`；
7. `CheckSend(TraceID)` 已存在则返回 `RepeatSubmit`，按成功处理；
8. `SendChance` 插入；唯一索引冲突返回 `Fail`，消息“发放失败，可能是触发唯一索引导致”；
9. 批量接口逐条返回 `Success` / `RepeatSubmit` / `DataError` / `Fail`；单次接口取第一条。

### 2.2 使用额外机会

`IncentiveOrderService.JoinCountLimitCheck`：

1. 按 `JoinCountLimit` 统计用户已参与订单数（每日 / 活动期）；
2. 未达上限直接通过；
3. 已达上限且 `IBR.IsExtraChance=false` → `JoinLimitCountZeroError`；
4. 已达上限且 `IBR.IsExtraChance=true` → `ExtraChanceService.UseCheck`，有余额则放行，并在响应中标记使用了额外机会；
5. 下单成功后 `ExtraChanceService.Use`：
   - `ExtraChanceInfoRepository.Use` 按可用条件查一条、按 `EnableEndTime` 升序（先过期先用）、原子 `$inc StoreOverJoinLimitCount -1`；
   - 扣减成功写 `ExtraChanceUseRecord`；
   - 返回 `false` 表示没有可用机会，但此时订单已经创建，调用方需接受“先放行、后扣减”的竞态风险。

### 2.3 可用条件

`GetByIARCanUseFilter` 的条件：

- 集团活动：`GroupID == groupID`；商场活动：`MallID == mallID`；
- `UserID` 匹配；
- `IBRID` 匹配；
- `State == Normal`；
- `IARID == iarID || IARID == 0`；
- `StoreOverJoinLimitCount > 0`；
- `EnableBeginTime <= now < EnableEndTime`。

排序：`EnableEndTime` 升序，先到期的先用。

### 2.4 状态与生命周期

`ExtraChanceInfo.State` 使用通用 `StateType`：`Normal=1`、`Freezed=2`、`Deleted=-1`、`Draft=3`。只有 `Normal` 参与可用查询。

机会没有独立的“已用完”状态：剩余次数为 0 时自然不再满足 `StoreOverJoinLimitCount > 0`，记录仍保留。

## §2.5 物理路径速查

| Directory (relative to project root) | Contents | Key classes / file count |
|------|------|--------|
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/ExtraChance/SendChanceService.cs` | 发放额外机会、渠道 / 规则校验 | `SendChance`、`SendChanceBatch` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/ExtraChance/ExtraChanceService.cs` | 可用校验、消耗、使用记录 | `UseCheck`、`Use`、`GetExtraChanceCountByIARID` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.Repository/Record/ExtraChanceInfoRepository.cs` | 唯一键、可用查询、原子扣减 | `SendChance`、`CheckSend`、`GetByIARCanUseFilter`、`Use` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service.WebApp/Area/ExtraChance/V1/ExtraChanceV1Controller.cs` | 发放 API | `SendChance`、`SendChanceBatch` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Record/IncentiveOrderService.cs` | 下单时次数判断与消耗 | `JoinCountLimitCheck`、`SubmitOrder` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Controllers/ExtraChanceController.cs` | MP 查询列表 / 使用记录 | `List`、`ListView`、`UseInfoView` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Service/ExtraChanceService.cs` | MP 列表、脱敏、导出 | `SearchList`、`GetRecordListByECIID`、`ExportJoinRecord` |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Record/ExtraChanceInfo.cs` | 机会实体 | `TraceID`、`StoreOverJoinLimitCount` |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Record/ExtraChanceUseRecord.cs` | 使用记录实体 | `ECIID`、`OrderID`、`UseTime` |
| `source/Mc.Incentive.Shared/Mc.Incentive.Enum/Record/ChannelType.cs` | 渠道枚举 | `OpenPlatform=1`、`IMS=2`、`Lottery=3`、`Medal=4`、`InvitingActivity=5` |

## §3 本域代码入口索引

| Scenario | Entry | Class/method/config | Notes |
|---|---|---|---|
| 单次发放机会 | `POST /ExtraChance/V1/SendChance` | `ExtraChanceV1Controller.SendChance` | 外部渠道调用 |
| 批量发放机会 | `POST /ExtraChance/V1/SendChanceBatch` | `ExtraChanceV1Controller.SendChanceBatch` | 逐条返回结果 |
| 校验可用余额 | 下单内部 | `ExtraChanceService.UseCheck` | 只返回是否有余额 |
| 消耗机会 | 下单内部 | `ExtraChanceService.Use` | 原子扣减 + 使用记录 |
| 查询用户可用余额 | 内部 / 详情 | `GetExtraChanceCountByIARID` | 汇总多条机会的剩余次数 |
| MP 机会列表 | `/ExtraChance/List`、`/ExtraChance/ListView` | `ExtraChanceController.List` | 手机号脱敏 |
| MP 使用记录 | `/ExtraChance/UseInfoView` | `ExtraChanceController.UseInfoView` | 按 `ECIID` 查 |
| 复制活动时判断 | `IncentiveController.PostEdit` | 校验 `JoinLimitCount` | 不支持额外机会时限制参与次数 |
| 规则支持开关 | `IncentiveBaseRule.IsExtraChance` | MP 活动编辑 | 关闭后发放会被拒 |

## §4 本域集合与字段索引

### 4.1 `ExtraChanceInfo`

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `long` | 自增主键 | 使用记录 `ECIID` 关联 |
| `ChannelTraceID` | `string` | 渠道内唯一追踪号 | 外部传入 |
| `TraceID` | `string` | `ChannelTraceID_Channel` | **唯一索引**，重复即视为重复提交 |
| `GroupID` / `MallID` | `long` | 集团 / 商场 | 有且仅有一个 |
| `UserID` | `long` | 用户 | 必填 |
| `Mobile` | `string` | 手机号 | 可选，用户信息补全任务会补 |
| `IBRID` / `IARID` | `long` | 活动 / 档位 | `IARID=0` 表示活动下所有档位 |
| `JoinLimitCount` | `int` | 发放总次数 | 记录用，不随消耗变化 |
| `StoreOverJoinLimitCount` | `int` | 剩余次数 | 消耗时 `$inc -1` |
| `Channel` | `ChannelType` | 发放渠道 | 参与唯一键 |
| `EnableBeginTime` / `EnableEndTime` | `DateTime` | 可用窗口 | 过期不可用 |
| `CreateTime` / `UpdateTime` | `DateTime` | 时间戳 | 消耗会更新 `UpdateTime` |
| `State` | `StateType` | 状态 | 只有 `Normal` 可用 |

### 4.2 `ExtraChanceUseRecord`

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` (ObjectId) | 主键 | — |
| `ECIID` | `long` | 机会 ID | 关联 `ExtraChanceInfo.ID` |
| `MallID` / `MallName` | `long` / `string` | 商场 | 快照 |
| `OrderID` | `long` | 满赠订单 ID | 关联 `IncentiveOrder.ID` |
| `UserID` | `long` | 用户 | — |
| `IBRID` / `IARID` | `long` | 活动 / 档位 | 快照 |
| `IBRName` / `IARName` | `string` | 活动 / 档位名称 | 快照 |
| `UseTime` | `DateTime` | 使用时间 | — |

### 4.3 渠道枚举

| Value | Name | Meaning |
|---|---|---|
| 0 | `None` | 未指定，不允许发放 |
| 1 | `OpenPlatform` | 开放平台 |
| 2 | `IMS` | IMS 运营后台 |
| 3 | `Lottery` | 抽奖 |
| 4 | `Medal` | 勋章 |
| 5 | `InvitingActivity` | 邀请活动 |

## §5 本域流程 / 组件 / 任务 / MQ 索引

| Type | Id | Code entry | When used |
|---|---|---|---|
| Flow | 发放 | `SendChanceService.SendChanceBatch` | 外部渠道 |
| Flow | 可用校验 | `ExtraChanceService.UseCheck` | 下单前 |
| Flow | 消耗 | `ExtraChanceService.Use` | 下单成功后 |
| Component | 唯一索引 | `ExtraChanceInfo.TraceID` | 防重复发放 |
| Component | 原子扣减 | `ExtraChanceInfoRepository.Use` | 防超用 |
| Job | 用户信息补全 | `UserCompletionTask` | 补 `ExtraChanceInfo.Mobile` |
| Job | 无过期清理任务 | — | 过期靠查询条件过滤 |
| MQ | 无本域 MQ | — | 发放是同步 RPC |

## §6 核心业务规则与隐藏约束

- 【Forbidden】不要用 `JoinLimitCount` 判断还能不能用 -> 必须看 `StoreOverJoinLimitCount > 0`（原因：`JoinLimitCount` 只是发放总量，消耗后不变；用它判断会无限加次）。
- 【AI pitfall】`TraceID` 是 `"{ChannelTraceID}_{(int)Channel}"` 的全表唯一键。修改渠道枚举值、拼接格式或大小写，会让历史机会无法被 `CheckSend` 命中，导致重复发放；新增渠道时必须保证拼接结果稳定。
- 【Disambiguation】`GroupID` 与 `MallID` 有且仅有一个：集团机会只按 `GroupID` 查，商场机会只按 `MallID` 查。两个都传或都不传，发放直接参数错误；查询时用错维度会永远查不到余额。
- 【Hidden dependency】`IARID=0` 表示“该活动下所有档位可用”，不是“未指定档位”。`GetByIARCanUseFilter` 用 `IARID == iarID || IARID == 0` 匹配；如果误把 0 当无效值过滤掉，会让通用机会全部失效。
- 【AI pitfall】消耗是“先 `UseCheck` 放行、下单成功后再 `Use` 扣减”，不是同一事务。高并发下两个订单可能都通过 `UseCheck`，但只有一个能扣到机会；`Use` 返回 `false` 时订单已经创建，当前代码不会回滚订单。修改下单逻辑时必须考虑这个竞态，不能假设“校验通过就一定能扣到”。
- 【Hidden dependency】机会可用时间窗口是 `[EnableBeginTime, EnableEndTime)`：开始时间包含、结束时间不包含。把结束时间写成包含会把过期机会继续放出去。
- 【Hidden dependency】发放要求活动 `IsExtraChance=true`。活动关闭开关后，历史机会仍在集合里，但新发放会被 `DataError` 拒绝；下单侧是否还能用历史机会，取决于 `JoinCountLimitCheck` 是否仍走额外机会分支，改开关语义时要同时检查两边。
- 【Low confidence】MP 列表的手机号脱敏依赖 `PrivacyDataBusiness.ReplaceMobile(cmsUser, ..., DataPermissionType.Query)`，具体脱敏规则由权限中心决定；本仓库未连接权限中心验证（证据：`ExtraChanceService.SearchList`；待补：权限中心脱敏规则）。

## §7 常见易漏条件与验证路径

- 改发放逻辑后，编译 Service：
  - `dotnet build source\Mc.Incentive.Service.sln`
- 用同一 `ChannelTraceID + Channel` 连发两次，确认第二次返回 `RepeatSubmit` 且只落一条记录；换渠道再发，确认新记录可落库。
- 给同一用户发两条不同到期时间的机会，下单消耗时确认先扣 `EnableEndTime` 更早的那条。
- 把 `StoreOverJoinLimitCount` 扣到 0，再次下单确认 `UseCheck=false`，不会继续放行。
- 构造“`IARID=0` 的通用机会 + 指定档位机会”，确认两者都能被对应档位使用。
- 运行时验证（未执行，需环境）：`curl -s -X POST http://localhost:7006/ExtraChance/V1/SendChance -H 'Content-Type: application/json' -d '{"Channel":2,"SendChance":{"MallID":1,"IBRID":1,"UserID":1,"JoinLimitCount":1,"ChannelTraceID":"test-001","EnableBeginTime":"2026-01-01 00:00:00","EnableEndTime":"2026-12-31 23:59:59"}}'`。

## §8 关联文档

- `docs/INCENTIVE_RULE_KNOWLEDGE_BASE.md`：`IsExtraChance` 配置与每人次数限制。
- `docs/INCENTIVE_ORDER_KNOWLEDGE_BASE.md`：`JoinCountLimitCheck` 与下单消耗时机。
- `docs/MP_OPERATION_KNOWLEDGE_BASE.md`：MP 机会列表、使用记录、手机号脱敏。
- `docs/CONSUME_TICKET_KNOWLEDGE_BASE.md`：额外机会放行后仍需满足小票条件。

## §9 覆盖度与待补充

- 代码推断覆盖：发放校验、唯一键、可用查询、原子扣减、使用记录、下单放行、MP 查询均已读代码确认。
- 领域语言统一：本域统一使用“额外参与机会 / 剩余次数 / 渠道追踪 ID / 使用记录”；代码字段名保留在 §4。
- 用户 / 材料：产品口径已由用户确认（后台配置、失败补偿、统计）；未提供渠道发放协议、IMS 对接文档、历史重复发放事故。
- 多源证据：已读 Service、Repository、Controller、MP Service、实体、枚举；未连接 MongoDB / 权限中心。
- 问答补充：确认了 `IARID=0` 语义、`TraceID` 唯一键、先放行后扣减竞态、时间窗口边界、渠道枚举；隐藏约束 8 条，消歧 1 条，验证路径 5 条。
- 待补充：`Use` 扣减失败时订单是否应回滚的产品结论、各渠道 `ChannelTraceID` 的生成规则、过期机会清理策略、MP 脱敏规则。

<!-- Generated by doc-init on 2026-11-10; positioning: quick reference before AI changes extra participation chances -->
