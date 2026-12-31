# 商场合并刷数据（MallMerge）领域知识库

> 面向 `source/Mc.CardVoucher.MP/Mc.CardVoucher.RefreshData.MallMerge/` 这个**一次性运维控制台工具**。
> 改代码、调配置或运行前**必读**；它会**真实改写生产库**数据，无 dry-run。

## §0 目录索引

| § | 标题 | 定位 |
|---|------|------|
| §1 | 业务背景与用途 | 首次接触该工具时读 |
| §2 | 架构与项目结构 | 三个库、分层、文件认知 |
| §3 | 运行与配置 | 启动命令、appsettings、分批执行、日志、验证清单 |
| §4 | 处理逻辑（核心机制） | 两种推进模式、并发闸、关联更新顺序 |
| §5 | 表清单与字段规则 | 每张表在哪个库、改哪些字段 |
| §6 | 检查点与断点续刷 | 新旧检查点兼容、中断恢复、冷热表双写边界 |
| §7 | 隐性约束与易错点 | 改代码/配置/跑之前必扫 |
| §8 | 扩展点 | 新增表、新增字段 |

## §1 业务背景与用途

**商场数据迁移**工具：把**源商场（`SourceMallIds`，1 个或多个）**在各集合中的记录，归并到某个**目标商场（`TargetMallId`）**——即把记录里指向任一源商场的字段改写为目标商场。同一文档同时命中多个源时一次更新完成。

- 典型场景：商场合并（含两个商场并入同一目标）、旧商场数据归并、测试数据搬家。
- 一次性（非常驻服务），读改写 MongoDB，`appsettings.json` 的连接串决定**真实改动哪个库**——没有 dry-run，运行前务必核对环境与参数。
- 不是简单的 `Set MallID`：不同表要改的字段不同（有的改 `MallName`/`MallLogo`、有的改数组元素），详见 §5。

## §2 架构与项目结构

单工程控制台，路径 `source/Mc.CardVoucher.MP/Mc.CardVoucher.RefreshData.MallMerge/`（net6.0，`Exe`）。

```
MallMerge/
├── Program.cs                  # 读配置 → 校验 → 组装处理单元 → 并发执行 → 汇总
├── appsettings.json            # 三个 Mongo 连接串 + Doris + MallMerge 配置段
├── NLog.config                 # 控制台 + 文件日志；进度日志只走控制台
├── Repository/                 # 各集合的刷新仓储（分页 + 更新 + 冲突降级）
└── Service/                    # 配置/检查点模型、通用处理器、关联更新器、工厂
```

三层与关键类型：

```mermaid
graph TD
    P[Program.cs<br/>Task.WhenAll + SemaphoreSlim 并发闸] --> PR[TableRefreshProcessor&lt;TKey,TItem&gt;<br/>两种模式循环/进度/检查点]
    PR --> F[ProcessorFactory.Create<br/>表名 → 仓储/处理器]
    PR --> REL[IRelatedUpdater<br/>CouponLifeCycle / CouponRule]
    F --> R[各表 RefreshRepository<br/>继承 RefreshRepositoryBase]
    R --> M[(MongoDB: Coupon / Coupon_Ext / CouponCenter)]
    R --> D[(Doris: OperatorMallID / JoinMallIDList 轮只读查询源)]
    PR --> CK[CheckpointStore 单 JSON 文件]
```

**三个物理库**（以代码为准，见 `ProcessorFactory`）：

| 库（`DatabaseConnections` 字段） | appsettings 键 | 承载的表 |
|---|---|---|
| `Coupon` | `MongoDB_MP_Coupon` | PutInChannel、CardVoucherRule、PutInCouponManage |
| `Coupon_Ext` | `MongoDB_MP_Coupon_Ext` | CardVoucherInfo、CardVoucherInfo_history（冷表）、CouponLifeCycle、CouponAffiliateV2、EDGetCouponRecord、UserEDGetCouponRecord、UserGetCouponRecord、ThirdPartyVCode、DailySendCouponStatistics、TotalSendCouponStatistics、DailyVerifyStatisticsV2、TotalVerifyStatisticsV2、CouponExpireTask、CouponDonationInfo |
| `CouponCenter` | `MongoDB_CouponCenter` | CouponBeToExpireTimeRecord、VerificationRule、CouponRule |
| Doris（MySQL 协议） | `Coupon_DorisDB` | `OperatorMallID` / `JoinMallIDList` 两轮只读查询源（同一张 `cardvoucherinfo`，不按 `__collection` 区分，每个 ID 分别更新冷热表；MallID 轮走 Mongo） |

底层仓储基类 `MallCoo.Framework.MongoDB.MongoBaseRepository<TEntity,TKey>`（构造 `(connectionString, dbName)`）；Doris 走 Dapper + `MySqlConnector`。

## §3 运行与配置

### 构建 / 运行

```powershell
dotnet build source\Mc.CardVoucher.MP\Mc.CardVoucher.RefreshData.MallMerge\Mc.CardVoucher.RefreshData.MallMerge.csproj
dotnet run   --project source\Mc.CardVoucher.MP\Mc.CardVoucher.RefreshData.MallMerge
```

- 结束时 `Console.ReadLine()` 暂停；自动化/脚本用 `--no-wait` 跳过。
- **刷完后校验**：`mongosh "<连接串>" source/Mc.CardVoucher.MP/Mc.CardVoucher.RefreshData.MallMerge/verify-mallmerge.js`（只读）。脚本主要检查配置集合的 `MallID`（`PutInChannel` 为 `MallIDList`）残留，包含冷热券表；不检查券明细的 `OperatorMallID/OperatorMallName`、`JoinMallIDList` 或生命周期的 `OperatMallID/OperatMallName`，不能据此判定 Doris 两轮已全部迁移；跑前先改脚本顶部的 `SOURCE_MALL_IDS` / `TARGET_MALL_ID` / `DB_NAMES`（三个库同服务器，一次连接即可）。
- 配置校验失败（`SourceMallIds` 为空/含 ≤0/含目标 ID/重复、`TargetMallId` ≤ 0、`PageSize` ≤ 0）会直接报错退出，且**不暂停**。

### appsettings.json

顶部三个 Mongo 连接串 + `Coupon_DorisDB`，加三个**必填**的 Mongo 库名键 + 一个 `MallMerge` 段（Newtonsoft 解析，容忍 `//` 注释）：

```jsonc
"MongoDB_MP_Coupon": "...",            // 连接串（决定哪台服务器）
"MongoDB_MP_Coupon_DBName": "Coupon",   // 库名（必填，缺失启动即报错）
"MongoDB_MP_Coupon_Ext_DBName": "Coupon_Ext",
"MongoDB_CouponCenter_DBName": "CouponCenter",
```

```jsonc
"MallMerge": {
  "SourceMallIds": [],          // 必填，至少 1 个，>0，不重复，且不含 TargetMallId；两源合并填两个
  "TargetMallId": 0,            // 必填，>0
  "PageSize": 2000,             // 每批条数，>0
  "MaxDegreeOfParallelism": 8,  // 同时在跑的处理单元上限；<=0 表示不限
  "CardVoucherInfoUpdateConcurrency": 3,      // CardVoucherInfo 系批内逐条更新并发数；1=串行
  "UserGetCouponRecordUpdateConcurrency": 8, // UserGetCouponRecord 批内分片并发 updateMany 片数；1=不分片
  "TargetMallName": "",         // 仅当对应 ID 被改成目标时，才把这些名称字段置为该值；留空不改
  "TargetMallLogo": "",         // 同上，Logo 字段
  "CheckpointFile": "mallmerge-checkpoint.json",
  "Tables": [],                 // 需处理的表名；为空 = 全部（见 §5）；配了 Batches 时不生效
  "Batches": [                  // 可选：分批串行执行，批间等人工确认（见「分批执行」）
    { "Name": "1-MallID轮", "Tables": [ "PutInChannel", "CardVoucherRule", "..." ] },
    { "Name": "2-CardVoucherInfo_OperatorMallID轮", "Tables": [ "CardVoucherInfo_OperatorMallID" ] },
    { "Name": "3-CardVoucherInfo_JoinMallIDList轮", "Tables": [ "CardVoucherInfo_JoinMallIDList" ] },
    { "Name": "4-唯一索引冲突合并轮", "Tables": [ "EDGetCouponRecord_Merge", "..." ] },
    { "Name": "5-CardVoucherInfo_history_MallID轮", "Tables": [ "CardVoucherInfo_history_MallID" ] }
  ],
  "TableRanges": {              // 可选：表名 -> ID 闭区间列表，用于大表并行
    // "PutInChannel": [ { "StartId": "1", "EndId": "576" } ]
  }
}
```

- `TargetMallName`/`TargetMallLogo`：**留空则名称/Logo 字段不动**（只改 ID）。要一并改名称就填上。
- `Batches`：分批串行执行，每批结束停住等人工确认（详见下节）。
- `TableRanges`：仅对**游标模式且允许拆区间**的表生效；`NoRangeTables` 里的表（见 §5）即使配了也会被忽略。区间为闭区间 `[StartId, EndId]`，长整型填数字，ObjectId/字符串填对应字符串。
- **跑生产前必须按生产库 `_id` 上下限重新划分区间**（仓库内示例值是 test 库分布）。

### 分批执行（`Batches`）

把表按顺序分成若干批：**批内并行（受 `MaxDegreeOfParallelism` 限制）、批间串行**。

```jsonc
"Batches": [
  { "Name": "1-MallID轮",                        "Tables": [ ... ] },
  { "Name": "2-CardVoucherInfo_OperatorMallID轮", "Tables": [ "CardVoucherInfo_OperatorMallID" ] },
  { "Name": "3-CardVoucherInfo_JoinMallIDList轮", "Tables": [ "CardVoucherInfo_JoinMallIDList" ] },
  { "Name": "4-唯一索引冲突合并轮",               "Tables": [ "EDGetCouponRecord_Merge", "DailySendCouponStatistics_Merge", "TotalSendCouponStatistics_Merge", "DailyVerifyStatisticsV2_Merge", "TotalVerifyStatisticsV2_Merge" ] },
  { "Name": "5-CardVoucherInfo_history_MallID轮", "Tables": [ "CardVoucherInfo_history_MallID" ] }
]
```

- 每批结束打印**完整检查点汇总**，然后停住：按回车开始下一批，`Ctrl+C` 中止（进度已落盘，重跑从断点继续）。
- 批次独立构建处理器：某批里没列出的表**连处理器都不会创建**，与检查点无关；因此"只跑某几张表"只需把它们单独放一批，不需要换检查点文件。
- 检查点仍是同一个文件、按处理器检查点键保存（Doris 两轮使用 `[hot-history]` 后缀，见 §6）；**只调整批次划分不会重置检查点**。
- `Name` 只用于日志和提示文字。
- 没配 `Batches`（或为空）时退回旧行为：把 `Tables`/`AllTables` 当成一批跑完。
- `--no-wait` 会跳过**所有**停顿（含批间确认），仅用于无人值守；手工分批务必不要加。
- 想加新批（如第六批）：往数组末尾追加一项即可，无需改代码（表名必须在 `AllTables`/`MergeTables` 里）。

### 验证清单

- 先构建本工具项目；不要以执行 `dotnet run` 代替编译验证，入口会直接刷库。
- 隔离验证应拦截 Mongo 写入，检查两个集合收到相同 `_id`、无 upsert，操作商场轮仅写 ID/名称，适用商场轮仅写列表，并覆盖多源替换去重和名称留空。
- 覆盖热表独有、冷表独有、两表都有、两表都无及命中但未修改的记录；核对 `Updated`/`Missing`。模拟第二次写失败，确认本批游标不推进；分别验证旧 `Done`/游标不影响新键、新键完成后重启跳过、其他轮次键不变。
- test 环境验收应按同一批券 ID 分别查询冷热表，检查目标字段及其他字段是否误改；操作商场轮还要检查生命周期字段，第三轮确认未触发关联更新。
- 本次改造已完成项目编译（0 错误）及 65 项断言的临时隔离验证，未连接业务数据库；验证程序未纳入仓库，不能视为已有可直接运行的回归测试。

### 日志

- `NLog.config`：`logfile`（`${basedir}/logs/mallmerge.log`，按天/100MB 归档）+ 控制台。
- 进度日志用独立 logger `MallMergeProgress`，规则 `final="true"`，**只写控制台、不落文件**，避免大表刷爆日志。

## §4 处理逻辑（核心机制）

### 4.1 两种推进模式（`RefreshMode`）

| 模式 | 取批方式 | 终止条件 | 适用 |
|---|---|---|---|
| `Cursor` | ID 游标（默认降序 `< lastId`；`CardVoucherInfo_JoinMallIDList` 轮为升序 `> lastId`），投影 `_id`+业务字段 | 批大小 < PageSize | 支持 ID 区间并行的表；`CardVoucherInfo` 的 OperatorMallID 轮 / JoinMallIDList 轮（Doris 驱动，不支持区间） |
| `MallIdIndex` | `find({MallID:{$in:源列表}}).limit(N)`，**不排序、不用游标** | 段空 | `MallID` 有索引、命中散列的大表（含 `CardVoucherInfo` / `CardVoucherInfo_history` 的 MallID 轮） |

**`MallIdIndex` 原理**：读段 → 更新这些行 `MallID=目标` → 行自动离开源段 → 段收缩，循环至空。整表成本 ∝ 命中行数（+ 索引扫描），与总量无关。

- 失败的记录 `MallID` 仍是源，会被反复命中 → 处理器把失败主键加入**排除集 `Nin(_id, ...)`**；再加“本批更新 0 且无失败即停”的兜底，防死循环。
- 该模式**不支持** ID 区间（配了也忽略）。

> **前置条件**：这些集合的 `MallID` **必须有索引**，否则退化为反复全表扫描。（已与用户确认：相关集合均有索引。反例：`CardVoucherInfo` 的 `OperatorMallID` 在 Mongo 无索引，该轮故仍走 Doris。）

### 4.2 主库读、W1 写

- 读：显式 `ReadPreference.Primary`——避免从库复制延迟把已迁记录反复扫出。
- 写：显式 `WriteConcern.W1`。

### 4.3 关联更新：先关联、后父表（强杀安全的关键）

两张表不独立分页，随父表批次走：

| 关联表 | 父表 | 关系 | 更新内容 |
|---|---|---|---|
| `CouponLifeCycle` | `CardVoucherInfo`（含冷表） | 按 `CouponCenterRuleID` → `CVRID` + `CardVoucherInfo.ID` → `CVIID` 关联 | 第一轮：`MallID`；`OperatMallID` ∈ 源集合时一并改 `OperatMallID`/`OperatMallName`。第二轮：只改 `OperatMallID`/`OperatMallName` |
| `CouponRule` | `CardVoucherRule` | `CouponRule.ID == CardVoucherRule.ID` | `MallID`（∈ 源集合的记录） |

**顺序（关键）**：`TableRefreshProcessor` 每批**先执行关联更新，再执行父表 `ApplyBatchAsync`，最后推进父表游标**。

原因：`CardVoucherInfo` 的重扫源是「`MallID ∈ 源集合`」（MallID 轮为 Mongo 索引消费式 `find({MallID:{$in:源列表}})`，OperatorMallID 轮为 Doris `WHERE OperatorMallID IN (源列表)`），父表一旦改完就离开该集合。若先改父表、再挂关联，强杀落在中间窗口后，重扫再也查不回这批行 → `CouponLifeCycle` 永久漏改。先关联后父表确保父表离开查询条件前关联已经完成，避免这个漏改窗口。关联更新幂等，最终一致。

第二轮（`OperatorMallID` 轮）同样先关联后父表：关联只改 `OperatMallID`/`OperatMallName`（命中源集合的行，**不碰 `MallID`**），父表改完即离开 `OperatorMallID IN (源列表)` 查询；检查点键独立（冷热表共用 `CouponLifeCycle[rel-op-hot-history]`）。冷表 MallID 轮（第五轮）与热表第一轮同逻辑，键为 `CouponLifeCycle[rel-history]`。

### 4.4 并发闸

`Program.cs` 用 `Task.WhenAll` 并发所有处理单元，外层套 `SemaphoreSlim`，上限 = `MaxDegreeOfParallelism`（≤0 表示不限 = 处理单元数）。

- **并行度 ≈ 处理单元数**（多数单元内部串行：取批→更新→等结果）。同时刻在飞的 Mongo 操作 ≈ 单元数，**不是** PageSize 条并发。
- 例外：`CardVoucherInfo` 批内更新最多 `CardVoucherInfoUpdateConcurrency` 条并发（配置项，默认 3——更新是逐条往返、IO 等待型，并发化的正是这条串行队列）。调到 8~16 可再提速，注意 Mongo 主库压力；改回 1 即恢复全串行。关联表（`CouponLifeCycle`）更新仍串行。
- 例外：`MallIdOnlyRefreshRepository` 系的批量表可把一批 id 分片、并发发多条 `updateMany`（构造参数 `updateConcurrency`，默认 1=不并发；当前仅 `UserGetCouponRecord` 有配置项 `UserGetCouponRecordUpdateConcurrency`，默认 8）。单条 `updateMany` 服务端逐行串行执行，**冷缓存**时只有并发分片才能吃满磁盘 IO（该表冷缓存实测 2 路并发吞吐 ≈ 2.2×）；**缓存命中后瓶颈不再是磁盘，加并发基本无用**（见 §5 该表条目与 §7.10）。分片互不重叠，撞 11000 时只出错那一片降级逐条。
- 配了 `TableRanges` 的表每个区间是一个独立单元，单元数随之增加。

## §5 表清单与字段规则

共 **20 个物理集合**（含冷表，18 个独立处理 + 2 个关联）。`AllTables` 默认启用 **20 个入口**：18 个独立集合的入口（含 `CardVoucherInfo_history_MallID`）+ `CardVoucherInfo_OperatorMallID` + `CardVoucherInfo_JoinMallIDList`（两种 Doris 轮每个 ID 分别更新冷热表）；`CouponLifeCycle`/`CouponRule` 由父表驱动。另有 **5 个第四轮 `_Merge` 入口**（**不在 `AllTables`**，需在 `Batches`/`Tables` 显式列出，见本节末）。`Tables` 为空时只处理**默认启用**的表（不含 `_Merge`；建议同时用 `Batches` 分批，见 §3）。

| 表 | 库 | 模式 | 可拆区间 | 改动字段 |
|---|---|---|---|---|
| `PutInChannel` | Coupon | Cursor | 是 | `MallIDList[]` 元素：源→目标 |
| `CardVoucherRule` | Coupon | Cursor | 是 | `MallID`+`MallName`+`MallLogo`（∈源集合时）；`JoinMallList[].ID/Name/Logo`、`JoinShopList[].MallID`（含任一源就改，不分层级） |
| `PutInCouponManage` | Coupon | MallIdIndex | 否 | `MallID`+`MallName` |
| `CardVoucherInfo` | Coupon_Ext | MallIdIndex(Mongo) / Cursor(Doris) | 否 | `MallID`+`MallName`、`OperatorMallID`+`OperatorMallName`、`JoinMallIDList[]` 元素 |
| `CardVoucherInfo_history`（冷表，MallID 独立轮；另随两种 Doris 轮更新） | Coupon_Ext | MallIdIndex(Mongo) / Cursor(Doris) | 否 | 同 `CardVoucherInfo` |
| `CouponLifeCycle` | Coupon_Ext | 关联（随 CardVoucherInfo） | — | `MallID`；`OperatMallID`/`OperatMallName`（第二轮关联只改后两者） |
| `CouponAffiliateV2` | Coupon_Ext | Cursor | 是 | `MallID`+`MallLogo` |
| `EDGetCouponRecord` | Coupon_Ext | MallIdIndex | 否 | `MallID` |
| `UserEDGetCouponRecord` | Coupon_Ext | MallIdIndex | 否 | `MallID` |
| `UserGetCouponRecord` | Coupon_Ext | MallIdIndex | 否 | `MallID` |
| `ThirdPartyVCode` | Coupon_Ext | MallIdIndex | 否 | `MallID`（主键 `MallID+VCode` **保持不变**） |
| `DailySendCouponStatistics` | Coupon_Ext | MallIdIndex | 否 | `MallID` + 重算 `Only` 首段 |
| `TotalSendCouponStatistics` | Coupon_Ext | MallIdIndex | 否 | `MallID` + 重算 `Only` 首段 |
| `DailyVerifyStatisticsV2` | Coupon_Ext | MallIdIndex | 否 | `MallID` + 重算 `Only` 首段 |
| `TotalVerifyStatisticsV2` | Coupon_Ext | MallIdIndex | 否 | `MallID` + 重算 `Only` 首段 |
| `CouponExpireTask` | Coupon_Ext | MallIdIndex | 否 | `MallID` |
| `CouponDonationInfo` | Coupon_Ext | MallIdIndex | 否 | `MallID` |
| `CouponBeToExpireTimeRecord` | CouponCenter | MallIdIndex | 否 | `MallID` |
| `VerificationRule` | CouponCenter | Cursor | 是 | `MallID`（∈源集合时）；`JoinMallList[].ID/Name/Logo`、`JoinShopList[].MallID` |
| `CouponRule` | CouponCenter | 关联（随 CardVoucherRule） | — | `MallID`（∈源集合） |

**字段命名**：券明细（冷热表）使用 `OperatorMallID/OperatorMallName`，`CouponLifeCycle` 使用 `OperatMallID/OperatMallName`；配置轮次沿用 `CardVoucherInfo_OperatorMallID`，不要把两种拼写混用。

**逐表要点**：

- **`CardVoucherInfo` / `CardVoucherInfo_history`**：四个入口，按配置批次执行：
  - `CardVoucherInfo`：热表 MallID 轮，Mongo 索引消费；源命中时更新 `MallID/MallName`、`OperatorMallID/OperatorMallName`、`JoinMallIDList`。
  - `CardVoucherInfo_OperatorMallID`：Doris `WHERE OperatorMallID IN @SourceMallIds ORDER BY id DESC`；每个 ID 按顺序分别更新热表、冷表，**仅改 `OperatorMallID/OperatorMallName`**。
  - `CardVoucherInfo_JoinMallIDList`：Doris 数组含源、且 `MallID` 不是源，按 id 升序；每个 ID 按顺序分别更新热表、冷表，**仅改 `JoinMallIDList`**，源 ID 替换为目标并去重。
  - `CardVoucherInfo_history_MallID`：第五批，冷表 Mongo 索引消费，字段规则与热表 MallID 轮相同。
  - Doris 两轮都删除 `__collection` 过滤；冷表操作商场独立入口已移除。两次更新都按 `_id` 匹配、不 upsert，保持 W1；`TargetMallName` 为空时不改名称。`CardVoucherInfoUpdateConcurrency` 限制同时处理的券 ID 数，同一 ID 的两次写顺序执行。
  - **关联更新**：热表 MallID 轮使用 `CouponLifeCycle[rel]`、冷表 MallID 轮使用 `[rel-history]`，可改 `MallID` 及源命中的操作商场；合并后的操作商场轮仅挂一次关联，使用 `[rel-op-hot-history]`，只改 `OperatMallID/OperatMallName`。第三轮不挂关联。
  - **第三轮 SQL**（数组无索引，靠 `array_contains` 扫描）：
    ```sql
    SELECT id, MallID, OperatorMallID, JoinMallIDList, CouponCenterRuleID FROM `cardvoucherinfo`
    WHERE (array_contains(joinmallidlist, 10764) OR array_contains(joinmallidlist, 13087))
      AND mallid NOT IN (10764, 13087) AND id > {lastId}
    ORDER BY id ASC LIMIT {pageSize}
    ```
    源条件由 `SourceMallIds` 动态生成；仍属于源商场的行由相应 MallID 轮处理。
  - **计数**：Doris 两轮的 `Missing` 仅在冷热表都未命中时加 1；一边未命中、另一边命中是正常情况。`Updated` 累加实际修改的文档数，同一券两表都修改时计 2；`Processed` 仍按 Doris 返回行数统计。唯一键冲突按写入失败计数，普通异常抛出，处理器不推进本批游标。
- **`UserGetCouponRecord`**：单表 13.7 亿行；索引 `MallID_1_PICMID_1_UID_1`（唯一、前置 `MallID`）让取批走覆盖索引（实测 2000 条约 64ms），**瓶颈全在写**：每行要改文档并搬动含 `MallID` 的索引项。**写耗时由 WiredTiger 缓存命中率决定，差两个数量级**（2026-10 实测：冷缓存 12.5ms/行 ≈ 25s/批；同一批大小、同样单路，缓存热起来后 0.15ms/行 ≈ 0.3s/批）。唯一性只多一次重复检查、不是慢因，别为提速去动该索引。可选 `UserGetCouponRecordUpdateConcurrency` 批内分片并发（§4.4），**但先确认是不是冷缓存**——热缓存下瓶颈已是服务端内存操作，加并发收益很小却要承担脏页堆积与从库 lag。
- **统计表**：`Only` 首段是 MallID（`Daily*= {mallID}_{shopID}_{cvrID}_{sType}_{createTimeCount}`，`Total*= {mallID}_{shopID}_{cvrID}_{sType}`）。迁移时替换首段，其余保持。
- **`ThirdPartyVCode`**：主键 = `MallID+VCode`，迁商场时**不改主键**，只在原地改 `MallID` 字段（复用通用 MallID 表逻辑）。
- **多源去重**：`PutInChannel.MallIDList`、`CardVoucherInfo.JoinMallIDList` 元素替换后会 `Distinct()`；`CardVoucherRule/VerificationRule.JoinMallList` 替换后按 `ID` 去重——同一记录同时含多个源商场时，映射到同一目标后不会出现重复元素。

### 第四轮：唯一索引冲突合并（`_Merge` 入口）

第一轮是直接 `.Set MallID`（统计表连带重算 `Only`）。如果目标商场已有同唯一键的行，那一行会撞 11000 失败、源行留在原处。第四轮专门收尾这 5 张表：

| 入口 | 唯一键（已实测确认） | 累加字段 |
|---|---|---|
| `EDGetCouponRecord_Merge` | `MallID_1_PICMID_1_GetTimeCount_1` | `Count` |
| `DailySendCouponStatistics_Merge` | `Only_1` | `Count` |
| `TotalSendCouponStatistics_Merge` | `Only_1` | `Count` |
| `DailyVerifyStatisticsV2_Merge` | `Only_1` | `Count` + `CancelCount` |
| `TotalVerifyStatisticsV2_Merge` | `Only_1` | `Count` + `CancelCount` |

- 这 5 个入口**不在 `AllTables` 里**：不配 `Batches`/`Tables` 时不会跑；默认配置已把它们放在第 4 批。
- 仍是 `MallIdIndex` 消费式取源行；逐条用「目标 MallID + 唯一键分量」找目标行（统计表重算 `Only` 首段，`EDGetCouponRecord` 用 `PICMID`+`GetTimeCount`）：
  - 找不到 → 记为该条失败（`FailedIds` 进排除集，不会死循环）。
  - 找到 → 先 `Inc Count`，再**物理删除源行**。
- 累加字段：两张核销统计表同时累加 `Count` 与 `CancelCount`（`$inc` 一次带两个字段）；其余表只有 `Count`。回滚同样按这两个字段成对回退。
- **非原子窗口**：`Inc` 与 `DeleteOne` 是两次写。强杀正好落在两者之间时，重放会把同一份 `Count` 再加一次（数据量 ≤1000，跑完用 `verify-mallmerge.js` 核对源残留即可）。删源失败会尝试回滚本次累加，并把该条记失败。
- 检查点键就是这 5 个入口名，与第一轮的表名不同——第一轮已是 `DoneWithErrors`，若复用同名会被直接跳过。
- 统计行 `Only` 为空时无法推导目标键，直接记失败（不会用 `null` 去乱匹配）。

## §6 检查点与断点续刷

单一 JSON 文件（`CheckpointFile`，路径 = `AppContext.BaseDirectory` 相对程序运行目录），`CheckpointStore` 用 `lock` 保证并发安全。

- **key**：通常整表 = 表名；Doris 两轮分别为 `CardVoucherInfo_OperatorMallID[hot-history]`、`CardVoucherInfo_JoinMallIDList[hot-history]`。关联键为 `CouponLifeCycle[rel]`、`CouponLifeCycle[rel-op-hot-history]`、`CouponLifeCycle[rel-history]` 和 `CouponRule[rel]`；拆区间 = `表名[起始ID~结束ID]`。
- **冷热合并版本兼容**：Doris 两轮使用新键，从头扫描，避免旧热表轮的 `Done` 或游标跳过冷表。旧检查点条目保留但不再使用，其他轮次照常续跑；新版再次启动沿用新键，不会每次重置。无需删除整份检查点文件。旧配置中的 `CardVoucherInfo_history_OperatorMallID` 应删除，冷表操作商场已由第二轮覆盖。
- **状态**：`Pending` / `Running` / `Done` / `DoneWithErrors` / `Failed`。
- **写入时机**：**每处理完一批就落盘**（`Update` → `SaveInternal`，先写 `.tmp` 再原子替换）；完成/失败写状态与 `FinishedAt`。
- **续刷**：文件存在且 `SourceMallIds`（按集合比较、忽略顺序）/`TargetMallId` 与配置一致 → 复用；`Done`/`DoneWithErrors` 的键**直接跳过**；不一致（含旧版单源 `SourceMallId` 格式）整份重置。
- **关联键不会被终结**：关联键每批只写 `Running` 和累计计数，父表完成时只终结父表自己的键，属显示缺口。应结合父表状态和关联 `FailedCount` 判断；中断重放可能重复累计关联处理数。

### 中断恢复与非原子写入边界

- 常规字段替换使用 `.Set`，同一批数据重复应用的结果幂等；这不代表跨集合写入具备原子性。第四轮 `_Merge` 的累加与删除另有非原子窗口（§5）。
- 强杀落在文件替换瞬间：先写 tmp 再原子 rename，原文件仍在，最坏丢一次计数，回放即可。
- `MallIdIndex` 表：重启后重新 `find({MallID:源})`，未改的行自愈。
- `Cursor` 表：`lastId` 仅在批次更新返回后推进；普通异常不推进，下次从原游标重新查询。
- **冷热表双写非事务**：两次写之间中断可能只完成一边；若已完成的写入同步到 Doris 后使该 ID 离开查询条件，仅靠原游标不能保证补回另一边。此类中断需核对该批 ID 在冷热表中的字段，不能把双写当成原子操作。
- 关联更新顺序（§4.3）保证 `CouponLifeCycle` 不漏。

> **失败行不会自动重试**：冲突（11000）等失败行 `MallID` 停在源；表最终 `DoneWithErrors`，重跑**整表跳过**，需人工处理（见 §7.4）。EDGetCouponRecord 与 4 张统计表的冲突行可用第四轮 `_Merge` 入口自动收尾（见 §5）。
>
> **重跑该表的人工步骤**：处理完冲突行后，把检查点 JSON 里该表条目**整条删除**再启动（`MallIdIndex` 表重新消费源段，修复后应为 0 行、秒完成；游标大表可改为 `FailedCount=0` + `Status=Running` 续跑）。只把 `Status` 改回 `Pending` 而保留 `FailedCount` 的话，重跑结束仍按 `failed>0` 判 `DoneWithErrors`（失败计数从检查点继承）。

## §7 隐性约束与易错点

1. **运行即改数据、无 dry-run**：跑前核对环境（连接串）、`SourceMallIds`/`TargetMallId`、`TableRanges`、`TargetMallName`/`TargetMallLogo`。
2. **`MallIdIndex` 表依赖 `MallID` 索引**：无索引会反复全表扫描。已确认相关集合均有索引（含 2026-10 新增的 `TotalSendCouponStatistics`、`CouponDonationInfo`；`CardVoucherInfo` / `CardVoucherInfo_history` 的 MallID 轮同样依赖）。注意 `OperatorMallID` 在 Mongo **无**索引，该轮必须走 Doris，勿改成 Mongo 查询。新增索引消费表时必须确认。
3. **区间覆盖**：`TableRanges` 之外的行被跳过。区间拆分的表建议用 `+1` 错开避免重叠（长整型）；`NoRangeTables` 忽略区间配置。
4. **唯一索引冲突降级**：批量更新命中 11000 时，**只有冲突那一条失败**，其余继续（内部降级为逐条 `UpdateOne`，失败主键记入 `FailedIds`）。
   - `updateMany` **非跨文档原子**：冲突中断时，前面已改的行已落库，随后逐条回补覆盖全批（幂等）。**只有 11000 才降级**；其它异常（网络等）直接抛出 → 该表 `Failed`、游标不推进 → 下次整批重放。
   - 失败行不自动重试，需人工处理；`MallIdIndex` 模式失败主键进排除集防死循环。多源并入同一目标（如两个源商场）时唯一索引撞车概率更高（如统计表 `Only` 同 key），失败行会更多，处理方式同上。
   - **上述 5 张表的冲突行有自动收尾入口**：第四轮 `_Merge`（见 §5），删源行并把 `Count` 累加到目标行；仍需在 `Batches`/`Tables` 里显式配置才会跑。
5. **主库读**：读强制 `ReadPreference.Primary`，连接串勿加 `secondaryPreferred`。
6. **`CardVoucherInfo` 系共 4 个入口，全部默认启用**：冷热表各自的 MallID 轮走 Mongo；操作商场轮（Doris 降序）、适用商场轮（Doris 升序）各自统一覆盖冷热表，按轮次限制更新字段，详见 §5。
   - **第三轮只补 `JoinMallIDList`**：保留「数组含源商场且 `MallID` 已不是源」条件，不挂 `CouponLifeCycle` 关联。
   - **第二轮关联只改 `OperatMallID/OperatMallName`**：操作商场命中不能作为改写生命周期 `MallID` 的依据。
   - **冷热表更新**：Doris 不再过滤 `__collection`，每个 ID 都尝试更新两个集合；仅两边均未命中才计 `Missing`，不算失败。
   - **检查点版本**：两种 Doris 轮必须使用 `[hot-history]` 新键，不可直接沿用旧热表轮游标或完成状态（§6）。
7. **并发即线程池 + 闸**：`Task.WhenAll` 非独占线程；`MaxDegreeOfParallelism` 限流。三个并发参数（`MaxDegreeOfParallelism`、`CardVoucherInfoUpdateConcurrency`、`UserGetCouponRecordUpdateConcurrency`）都是 appsettings.json 配置项，**改后需重启才生效**（配置只在启动时读一次）。
8. **改数据库/环境 = 改 `appsettings.json`**：连接串定服务器，`*_DBName` 三键定 Mongo 库名（2026-10 起必填，缺失启动即报错），不改代码。
9. **验证边界**：仓库尚无 MallMerge 专用自动化测试工程；字段、双写和检查点改动按 §3 验证清单执行，隔离验证不能替代 test 环境数据验证。
10. **先判断是冷缓存还是真瓶颈，再谈并发**：Mongo 大表刷数据的耗时主要是 WiredTiger 缓存未命中导致的磁盘随机读，**同一份代码同一批大小可以差 80 倍**（2026-10 `UserGetCouponRecord` 实测：首夜冷缓存 25s/批 → 次日热缓存 0.3s/批，单路、未开并发）。推论：
    - **别拿首批速率推算总时长**，也别据此断定"必须加并发"；跑几分钟等缓存预热后再测一次。
    - 换到缓存外的区间（另一张表开跑抢 cache、或走到很老的数据段）速率会打回磁盘延迟，**降速是预期行为，不是故障**。
    - W:1 写只标脏页、不等落盘，故短时峰值可超过磁盘随机写 IOPS；脏页积到阈值时 checkpoint 会造成**几秒停顿**（`mongostat` 的 `dirty%`），同样不是故障。
    - 升并发前后都看 `rs.printSecondaryReplicationInfo()` 的 lag，持续增长就调回去。
11. **分批执行的两个坑**：批间确认是 `Console.ReadLine()`，`--no-wait` 会**一并跳过**（只有无人值守才该用）；`Name` 只是批次显示文本，改批次名不影响处理器检查点键（键规则见 §6），但**换 `CheckpointFile` 或改 `SourceMallIds` 会让检查点整份重置**，那就变成所有批全部重跑。

## §8 扩展点

1. **新增表**：`Repository/` 加刷新仓储（继承 `RefreshRepositoryBase`，实现 `CountTodo` + `ApplyBatchAsync`，按需覆写 `FieldsProjection`/`GetBatchAsync`、指定 `KeyKind`/`RefreshMode`）；在 `ProcessorFactory.Create` 登记表名→仓储/库，并加入 `AllTables`/`NoRangeTables`。
2. **新增字段参与判断/更新**：定义 `XxxRefreshItem : IRefreshItem<TKey>`，在投影里带上该字段，仓储里据此生成 `UpdateDefinition`。
3. **新增关联表**：实现 `IRelatedUpdater<TItem>` 并挂到父表处理器的 `related` 参数；关联更新会自动排在父表 `ApplyBatchAsync` 之前（§4.3）。
4. **每表独有的主键形态**：`KeyKind`（`Int64` / `ObjectIdString` / `PlainString`）决定游标比较的 Bson 转换，新增主键类型时在此扩展。
5. **待改进：固定隔离验证入口**。当前临时测试需检查外部 `MongoBaseRepository` 二进制并注入替身；后续建立工具专用测试工程或提供集合注入点，固化 §3 清单，避免再次反查依赖实现。现有框架的 `UpdateOneAsync` 不能在派生类中重写；替身应拦截 `IMongoDatabase/IMongoCollection`，不要仅凭反射的 `IsVirtual` 判断可重写。
6. **待改进：校验脚本覆盖**。`verify-mallmerge.js` 未覆盖 Doris 两轮目标字段，仍有旧“第 5/6 批”提示；统计 `Only` 检查使用数值 `$in`，不能验证字符串前缀。补齐前按 §3 做定向核对，不把脚本的“全部通过”当作全字段验收结论。
