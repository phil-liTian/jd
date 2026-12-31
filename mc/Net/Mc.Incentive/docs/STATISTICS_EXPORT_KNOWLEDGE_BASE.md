# 统计、导出与对账 Knowledge Base

## §0 Contents

| § | Title | When |
|---|------|------|
| §1 | 业务背景与核心概念 | 第一次接触统计 / 导出 |
| §1.5 | 架构总览 | 需要看统计写入与导出链路 |
| §2 | 核心业务流程 / 状态机 | 改统计口径、导出任务 |
| §2.5 | 物理路径速查 | 直接定位代码目录 |
| §3 | 本域代码入口索引 | 按任务场景找入口 |
| §4 | 本域集合与字段索引 | 改统计字段、导出记录 |
| §5 | 流程 / 组件 / 任务 / MQ 索引 | 改编排与异步任务 |
| §6 | 核心业务规则与隐藏约束 | 改代码前必须扫一遍 |
| §7 | 验证路径 | 改完如何验证 |
| §8 | 关联文档 | 跨域阅读 |
| §9 | 覆盖度与待补充 | 判断文档可信度与空白 |

## §1 业务背景与核心概念

运营需要知道“这场活动 / 这个档位有多少人参与、退了多少”，也需要把参与明细导出成 Excel 对账。统计和导出都不是实时聚合查询：统计在下单 / 扣分成功时增量写入，导出由运营创建任务、Task Host 异步生成文件。

核心概念：

- **每日统计**（`DailyStatisice`）：按商场 + 活动 + 档位 + 日期记录参与份数、退单份数。
- **累计统计**（`TotalStatisice`）：按商场 + 日期记录整体参与份数、退单份数，不细分活动 / 档位。
- **参与份数**（`JoinCount`）：按 `SendIARCount` 累加，不是订单笔数。
- **退单份数**（`ReturnCount`）：退单流程回写；本仓库只看到字段与增量写入点，退单侧完整逻辑待补。
- **导出任务**（`ExportExcel`，来自 `Mc.Mall.Entity`）：运营创建的异步任务，含查询条件、状态、下载地址。
- **导出条件**（`FilterExp`）：Mongo 查询条件的 JSON 字符串，由 MP 的 `GetListFilter` 渲染，Task 执行时重新解析。
- **导出执行**（`JoinRecordListTask`）：取一条排队任务 → 解析条件 → 计数 → 分页生成 `.xls` → 压缩 → 上传 → 回写状态。
- **限频**：同一运营用户、同一查询条件在 `WebConfig.Search_Minute` 分钟内不能重复导出。

## §1.5 架构总览

```mermaid
graph TD
    A[下单 / 扣分成功] --> B[IncentiveOrderService.OrderStatistics]
    B --> C[(DailyStatisice)]
    B --> D[(TotalStatisice)]
    E[MP ExportJoinRecord] --> F[GetListFilter 生成 FilterExp]
    F --> G[(ExportExcel Queue)]
    H[Task JoinRecordListTask] --> G
    H --> I[解析 FilterExp]
    I --> J[IncentiveOrderRepository 计数 / 分页]
    J --> K[生成 .xls]
    K --> L[Zip]
    L --> M[上传 Site_Upload]
    M --> N[回写 DownloadUrl / 状态]
```

## §2 核心业务流程 / 状态机

### 2.1 统计写入

`IncentiveOrderService.OrderStatistics` 在订单成功时调用：

- 写 `DailyStatisice`：`MallID`、`IBRID`、`IARID`、`JoinCount = SendIARCount`、`CreateDay`、`CreateTime`；
- 写 `TotalStatisice`：`MallID`、`JoinCount = SendIARCount`、`CreateDay`、`CreateTime`。

调用点：

- 不扣积分订单：下单成功 `OrderSuccessFollowUp`；
- 扣积分订单：`IncentiveOrderPayTask` 扣分成功后。

统计是增量写，不是每次全量重算；同一订单只应在成功时写一次。若重复调用，会重复累加。

### 2.2 创建导出任务

1. 运营在参与记录页提交 `IncentiveController.ExportJoinRecord(SelOrderParam)`；
2. `ExtraChanceService.ExportJoinRecord` 校验：
   - `MallID > 0` 或 `MGroupID > 0`；
   - `IBIRID > 0`；
   - `minute` 是整数（来自 `WebConfig.Search_Minute`）；
3. `orderRepAsync.Render(orderRepAsync.GetListFilter(param))` 生成 Mongo 查询条件；
4. `SearchByTimeSlot(cmsUserID, conditions, minute)` 做同用户同条件限频；
5. 未命中限频则插入 `ExportExcel`：
   - `ExportExcelStatus=Queue`；
   - `ExportExcelType=IncentiveList`；
   - `FilterExp=conditions`；
   - `MallID` 或 `GroupID`；
   - `UID=cmsUserID`；
6. 返回“请等待一段时间后去下载页面下载”。

### 2.3 执行导出任务

`JoinRecordListTask.ExportJoinRecordList`：

1. `GetOneOfExportExcel` 取一条排队任务；
2. `FilterExp` 为空 → 失败“未检测到查询条件”；
3. `BsonDocumentFilterDefinition<IncentiveOrder>(QueryDocument.Parse(FilterExp))` 解析条件；
4. `CountAsync` 计数：0 → 失败“当前查询条件下数据不存在”；超过 `ConfigHelper.MaxExportCount` → 失败并提示实际数量；
5. 按 `ConfigHelper.SingleQueryCount` 计算页数；
6. 每页查订单（按 `ID` 倒序），生成 `DataTable`，写一个 `.xls` 文件到 `Temp/Incentive/{任务ID}/`；
7. 全部页生成后压缩为 `Temp/Incentive/{随机16位}.zip`；
8. 删除临时目录；
9. 上传到 `ConfigHelper.Site_Upload`，文件 key `Incentive/{任务ID}`；
10. 上传结果为空字符串时标记 `ExportSuccess` 并回写 `DownloadUrl`（`uploadResult.Item2`），删除临时 zip；否则保持失败 / 未回写；
11. 异常 → `Failure`，`Desc` 写异常信息。

### 2.4 导出任务状态机

```mermaid
stateDiagram-v2
    [*] --> Queue: 创建任务
    Queue --> Exporting: Task 取出
    Exporting --> ExportSuccess: 文件上传成功
    Exporting --> Failure: 条件为空 / 无数据 / 超限 / 压缩失败 / 异常
    ExportSuccess --> [*]
    Failure --> [*]
```

### 2.5 导出文件内容

`OrderToDataTable` 固定列：

| Column | Source | Notes |
|---|---|---|
| 编号 | `OrderNumber` | 订单号 |
| 会员卡号 | `CardNo` | — |
| 手机号 | `Mobile` | 导出文件不脱敏（运营权限内） |
| 规则名称 | `IARName` | 档位名 |
| 参与时间 | `CreateTime` | `yyyy-MM-dd HH:mm:ss` |
| 领取数量 | `SendIARCount` | 份数 |
| 扣减积分值 | `SubtractScore * SendIARCount` | 不扣积分显示 `--` |
| 下单状态 | `OrderState.Description()` | 中文 |
| 退单状态 | `ReturnOrderState.Description()` | `None` 显示 `--` |
| 领取状态 | `SendState.Description()` | 中文 |
| 交易流水号 | `SmallTicketList[].OuterSerialID` | 逗号拼接，空值过滤 |
| 内部交易编号 | `SmallTicketList[].InnerSerialID` | 逗号拼接 |
| 消费商户 | `SmallTicketList[].ShopName` | 逗号拼接 |
| 消费金额 | `SmallTicketList[].Money` | 逗号拼接 |
| 消费积分 | `SmallTicketList[].Bonus` | 逗号拼接 |

## §2.5 物理路径速查

| Directory (relative to project root) | Contents | Key classes / file count |
|------|------|--------|
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Statistics/DailyStatisice.cs` | 每日统计实体 | `MallID`、`IBRID`、`IARID`、`JoinCount` |
| `source/Mc.Incentive.Shared/Mallcoo.Incentive.Entity/Statistics/TotalStatisice.cs` | 累计统计实体 | `MallID`、`JoinCount` |
| `source/Mc.Incentive.Service/Mallcoo.Incentive.Service/Record/IncentiveOrderService.cs` | 统计写入、下单成功后续 | `OrderStatistics` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.WebApp/Controllers/IncentiveController.cs` | 导出入口 | `ExportJoinRecord` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Service/ExtraChanceService.cs` | 导出任务创建、限频 | `ExportJoinRecord` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Service/UserTask/ExportExcelService.cs` | 导出记录查询 / 插入 | `SearchByTimeSlot`、`Insert_Async` |
| `source/Mc.Incentive.MP/Mallcoo.Incentive.MP.Repository/UserTask/ExportExcelRepository.cs` | 导出记录仓储 | `GetOneOfExportExcel`、`ModifyStatus` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/UserExportTask/JoinRecordListTask.cs` | 导出任务执行 | `ExportJoinRecordList`、`OrderToDataTable` |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/Order/UserExportTask/JoinRecordListHandle.cs` | 导出任务调度 | 10 秒间隔 |
| `source/Mc.Incentive.Task/Mc.Incentive.Task.Core/ConfigHelper.cs` | 导出上限 / 单页数量 / 上传地址 | `MaxExportCount`、`SingleQueryCount`、`Site_Upload` |

## §3 本域代码入口索引

| Scenario | Entry | Class/method/config | Notes |
|---|---|---|---|
| 下单成功统计 | `IncentiveOrderService.OrderSuccessFollowUp` | Service | 不扣积分订单 |
| 扣分成功统计 | `IncentiveOrderPayTask.ToPay` → `Statisice` | Task | 扣积分订单 |
| 每日统计集合 | `DailyStatisice` | Entity | 按活动 / 档位 |
| 累计统计集合 | `TotalStatisice` | Entity | 按商场 / 日期 |
| 创建导出 | `/Incentive/ExportJoinRecord` | `IncentiveController.ExportJoinRecord` | MP |
| 导出限频 | `ExtraChanceService.SearchByTimeSlot` | MP Service | 同用户同条件 |
| 插入导出任务 | `ExportExcel` | MP Repository | `Queue` |
| 执行导出 | `JoinRecordListTask.ExportJoinRecordList` | Task | 异步 |
| 导出列拼装 | `JoinRecordListTask.OrderToDataTable` | Task | 15 列 |
| 导出调度 | `JoinRecordListHandle` | Task | 10 秒 |
| 导出配置 | `ConfigHelper.MaxExportCount` / `SingleQueryCount` / `Site_Upload` | Task | 上限 / 分页 / 上传 |

## §4 本域集合与字段索引

### 4.1 `DailyStatisice`（每日统计）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` (ObjectId) | 主键 | — |
| `MallID` | `long` | 商场 | — |
| `IBRID` | `long` | 活动 ID | — |
| `IARID` | `long` | 档位 ID | — |
| `JoinCount` | `int` | 参与份数 | 按 `SendIARCount` 累加 |
| `ReturnCount` | `int` | 退单份数 | 退单流程回写，完整逻辑待补 |
| `CreateDay` | `long` | 日期天数 | 按天聚合的键 |
| `CreateTime` | `DateTime` | 创建时间 | 本地时间 |

### 4.2 `TotalStatisice`（累计统计）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` (ObjectId) | 主键 | — |
| `MallID` | `long` | 商场 | — |
| `JoinCount` | `int` | 参与份数 | 按 `SendIARCount` 累加 |
| `ReturnCount` | `int` | 退单份数 | 待补 |
| `CreateDay` | `long` | 日期天数 | — |
| `CreateTime` | `DateTime` | 创建时间 | — |

### 4.3 `ExportExcel`（导出任务）

| Field | Type | Business meaning | Change notes |
|---|---|---|---|
| `ID` | `string` | 任务 ID | 文件名 / 上传 key |
| `UID` | `long` | 创建人 | 限频按用户 |
| `MallID` / `GroupID` | `long` | 商场 / 集团 | 二选一 |
| `ExportExcelType` | enum | `IncentiveList` | 本域固定 |
| `FilterExp` | `string` | Mongo 查询条件 JSON | 执行时解析 |
| `ExportExcelStatus` | enum | `Queue` / `ExportSuccess` / `Failure` | 队列状态 |
| `DownloadUrl` | `string` | 下载地址 | 上传成功回写 |
| `Desc` | `string` | 结果说明 | 失败原因 |
| `CreateTime` / `ExportInTime` | `DateTime` | 创建 / 处理时间 | — |

## §5 本域流程 / 组件 / 任务 / MQ 索引

| Type | Id | Code entry | When used |
|---|---|---|---|
| Flow | 统计写入 | `IncentiveOrderService.OrderStatistics` | 下单 / 扣分成功 |
| Flow | 创建导出 | `ExtraChanceService.ExportJoinRecord` | MP |
| Flow | 执行导出 | `JoinRecordListTask.ExportJoinRecordList` | Task |
| Component | 查询条件渲染 | `IncentiveOrderRepository.Render` / `GetListFilter` | 导出 |
| Component | Excel | `Mc.Web.Util.ExcelHelper.ExportExcel` | 生成 `.xls` |
| Component | 压缩 | `Mc.Web.Util.Zip.ZipFile` | 打包 |
| Component | 上传 | `Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile` | 文件服务 |
| Job | 导出调度 | `JoinRecordListHandle` | 10 秒 |
| MQ | 无本域 MQ | — | 集合队列 |

## §6 核心业务规则与隐藏约束

- 【Disambiguation】`JoinCount` 是“领取份数”，不是“订单笔数 / 参与人数”。`SendIARCount=3` 的订单会累加 3；按订单数对账会与统计表对不上。
- 【AI pitfall】统计是增量写，不是幂等 upsert。同一订单重复调用 `OrderStatistics` 会重复累加 `JoinCount`。修改下单 / 扣分流程时必须保证成功回调只触发一次，不能把统计塞进会重试的分支。
- 【Hidden dependency】导出是异步任务：`ExportJoinRecord` 只创建 `ExportExcel` 队列记录，文件由 `JoinRecordListTask` 生成。接口返回成功不代表文件已可下载，前端必须提示“等待后去下载页”。
- 【AI pitfall】导出条件以 `FilterExp`（Mongo JSON 字符串）保存，执行时 `QueryDocument.Parse` 重新解析。新增筛选项时如果只改页面 / `GetListFilter` 其中一边，页面列表与导出文件会不一致；改条件字段名还会让历史任务解析失败。
- 【Hidden dependency】导出有硬上限 `ConfigHelper.MaxExportCount`（默认由配置决定）。超过上限直接失败并提示实际数量；不要为了“导出全量”绕过上限，否则会拖垮 Task 和文件服务。
- 【Hidden dependency】导出按 `ConfigHelper.SingleQueryCount` 分页生成多个 `.xls`，最后压缩成一个 zip。改分页大小时要同时考虑内存、Excel 单文件行数、压缩时间；不是越大越好。
- 【AI pitfall】下载地址回写依赖上传接口返回：`uploadResult.Item1` 为空字符串时标记成功，`Item2` 作为 `DownloadUrl`。不同上传客户端对 `Item1/Item2` 的语义可能相反；改上传实现时必须核对该约定，否则会出现“上传成功但状态失败”或“下载地址为空”。
- 【Hidden dependency】导出限频按“同一运营用户 + 同一 `FilterExp` + 分钟数”判断；换一个筛选条件就可以立即再导。不要把它当全局并发限制。
- 【Low confidence】`ReturnCount` 的回写入口未在本次阅读范围内完整确认；统计表是否对 `(MallID, IBRID, IARID, CreateDay)` 建唯一索引也未连接数据库核对（证据：实体字段；待补：退单统计代码与生产索引）。

## §7 常见易漏条件与验证路径

- 改统计 / 导出后，编译 Service 与 Task：
  - `dotnet build source\Mc.Incentive.Service.sln`
  - `dotnet build source\Mc.Incentive.Task.sln`
- 下一笔 `SendIARCount=2` 的不扣积分订单，确认 `DailyStatisice.JoinCount` / `TotalStatisice.JoinCount` 各增加 2，而不是 1。
- 重复触发同一订单的成功回调（测试桩），确认统计不会重复累加；若会，说明幂等保护缺失。
- 创建导出任务后，检查 `ExportExcel` 状态从 `Queue` 变为 `ExportSuccess`，`DownloadUrl` 非空，zip 内 `.xls` 数量与分页数一致。
- 构造“无数据 / 超过 MaxExportCount / FilterExp 为空”三种任务，确认状态为 `Failure` 且 `Desc` 有明确原因。
- 对比页面列表与导出文件的行数 / 列值，重点检查小票多值字段（交易流水号、商户、金额、积分）是否正确拼接。
- 运行时验证（未执行，需环境）：`curl -s -X POST http://localhost:7284/Incentive/ExportJoinRecord ...` 需要 MP 登录态；Task 侧验证需启动 Windows 服务或控制台宿主。

## §8 关联文档

- `docs/INCENTIVE_ORDER_KNOWLEDGE_BASE.md`：订单成功、扣分成功、退单状态。
- `docs/MP_OPERATION_KNOWLEDGE_BASE.md`：导出入口、限频、参与记录页面。
- `docs/SCHEDULED_TASK_KNOWLEDGE_BASE.md`：导出任务宿主与调度。
- `docs/REWARD_SEND_KNOWLEDGE_BASE.md`：领取状态如何进入导出。
- `docs/CONSUME_TICKET_KNOWLEDGE_BASE.md`：小票快照字段来源。

## §9 覆盖度与待补充

- 代码推断覆盖：统计实体、统计写入点、导出创建、限频、任务执行、Excel 列、压缩上传、状态回写均已读代码确认。
- 领域语言统一：本域统一使用“参与份数 / 每日统计 / 累计统计 / 导出任务 / 导出条件”；代码字段名保留在 §4。
- 用户 / 材料：产品口径已由用户确认（数据统计）；未提供对账口径、退单统计规则、导出文件保留策略。
- 多源证据：已读 Service、MP Service / Controller、Task、实体、配置；未连接 MongoDB / 文件服务，未执行真实导出。
- 问答补充：确认了统计按份数、导出异步、FilterExp、限频、上限、上传回写约定；隐藏约束 9 条，消歧 1 条，验证路径 6 条。
- 待补充：`ReturnCount` 回写入口与退单统计算法、统计集合唯一索引、导出文件保留 / 清理策略、上传接口 `Item1/Item2` 的正式契约、生产导出量级与耗时。

<!-- Generated by doc-init on 2026-11-10; positioning: quick reference before AI changes statistics and export jobs -->
