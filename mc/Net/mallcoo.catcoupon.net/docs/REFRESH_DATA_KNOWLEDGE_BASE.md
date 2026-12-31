# 刷数据控制台（RefreshData）领域知识库

## §0 目录索引

| § | 标题 | 定位 |
|---|------|------|
| §1 | 业务背景与用途 | 首次接触该工具时读 |
| §2 | 架构与项目结构 | 快速建立分层与文件认知 |
| §3 | 运行与配置 | 启动命令、appsettings 配置项 |
| §4 | 处理逻辑（核心机制） | 分页、更新、区间并行、进度 |
| §5 | 检查点与断点续刷 | 检查点 JSON 结构与续刷规则 |
| §6 | 隐性约束与易错点 | 改代码/配置前必扫 |
| §7 | 扩展点 | 每表独有字段、表间关联 |
| §8 | 覆盖度与待补充项 | 文档置信度与缺口 |

## §1 业务背景与用途

`Mc.CatCoupon.RefreshData` 是一个**一次性运维工具**（不是常驻服务），用于**商场数据迁移**：把**刷数据目标库**（appsettings 的 `MongoDB_MP_CatCoupon.DbName`，可指向完整复制的测试库如 `CatCouponRDTest`，当前值以 `appsettings.json` 为准）中一个或多个**源商场（`SourceMallIds`，支持多个源商场合并到同一个目标商场）**的记录，批量改成某个**目标商场（`TargetMallId`）**——改写记录的 `MallID` 字段，不改主键；`CatSendCoupon` 的券领取限制里配置的会员卡级ID会按 `MemberCardLevelMappings` 同步替换成目标商场的卡级ID（见 §4.6），其它字段不改。

典型场景：将测试/旧商场的数据迁移到另一个商场，或做数据归并。核心要求：支持**海量数据（部分表超 1 亿）**、**分页持续处理**、**断点续刷**、**大表按 ID 区间并行**、**清晰日志**。

工具不写任何业务服务代码，只读/改 MongoDB，因此**运行即会真实修改目标库数据**，务必确认环境与参数后再执行。

## §2 架构与项目结构

分两个工程，均位于 `source/Mc.CatCoupon.RefreshData/`：

- `Mc.CatCoupon.RefreshData.Console`（可执行程序）
  - `Program.cs`：初始化 NLog、读配置、初始化数据库连接、装配处理器、并行执行、打印汇总。
  - `appsettings.json`：数据库连接（复用其他 App 的 `MongoDB_MP_CatCoupon` 段）+ `RefreshData` 配置段。
  - `NLog.config`：控制台 + 文件（`logs/`）JSON 日志。
- `Mc.CatCoupon.RefreshData.Service`（类库，业务逻辑）
  - `Repository/`：仓储层，5 张表各一个刷新仓储，继承本工程自带的 `RefreshDataRepositoryBase<TEntity,TKey>`（库名取 appsettings 的 `MongoDB_MP_CatCoupon.DbName`，与业务仓储隔离，便于指向测试库）。
  - `Service/`：业务逻辑层，处理器基类 + 每表处理器 + 配置/检查点模型。

```mermaid
graph TD
    P[Program.cs] -->|new 出处理器, Task.WhenAll 并行| PR[ITableRefreshProcessor]
    PR --> B[TableRefreshProcessor&lt;TKey,TItem&gt; 基类<br/>分页循环/进度/检查点/冲突处理]
    B --> S1[CatSendCouponRefreshProcessor]
    B --> S2[CatPutInCouponManageRefreshProcessor]
    B --> S3[NoSortPagingRefreshProcessor&lt;long,RefreshItem&lt;long&gt;&gt;<br/>CatSendCouponRecord 用]
    B --> S4[CatOperationRecordRefreshProcessor]
    B --> S5[EDSendCountRecordRefreshProcessor]
    S1 & S2 & S3 & S4 & S5 --> R[各表 RefreshRepository]
    B --> CK[CheckpointStore 统一JSON]
    R --> M[(MongoDB 目标库<br/>DbName可配置)]
```

**涉及的 5 张表与处理模式**：

| 表 | 主键 | 处理模式 | 可统计总数 | 说明 |
|---|---|---|---|---|
| `CatSendCoupon` | long | MallID 索引 + 主键降序游标 | 是 | 数据量少；迁移时同步替换券领取限制里的会员卡级ID（见 §4.6） |
| `CatPutInCouponManage` | long | 全表主键降序游标扫描 | 否 | MallID 无索引、量大 |
| `CatSendCouponRecord` | long | MallID 索引分页收缩（无游标/无排序） | 是 | 全表 1.2 亿、待迁移几十万；走 MallID 索引，成本 O(待迁移量) |
| `CatOperationRecord` | long | 全表主键降序游标扫描 | 否 | MallID 无索引、量大 |
| `EDSendCountRecord` | string(ObjectId) | 全表主键降序游标扫描 | 否 | 主键为 ObjectId、MallID 无索引 |

> 表名为类名。共享仓储基类位于 `source/Mc.CatCoupon.Shared/Mc.CatCoupon.Repository/Mongo/`；刷数据专用基类 `RefreshDataRepositoryBase` 位于 `source/Mc.CatCoupon.RefreshData/Mc.CatCoupon.RefreshData.Service/Repository/`。

**Repository 方法约定**：
- 游标模式表：`GetBatchAsync(...)` 按主键**降序**游标取一批记录，投影 `ID + MallID`，返回 `List<RefreshItem<TKey>>`（同时带出其当前 `MallId`）。
- `CatSendCouponRecordRefreshRepository`（收缩模式）：`GetBatchAsync(mallIds, excludeIds, limit)` 走 **MallID 索引（多源商场用 `In`）、不排序、无游标**，返回 `List<RefreshItem<TKey>>`；`excludeIds` 为冲突无法迁移的ID，用 `Nin` 排除以免反复命中。
- `UpdateMallIdByIdsAsync(ids, sourceMallIds, targetMallId)`：`In(ID, ids) & In(MallID, sourceMallIds)` → `Set(MallID, target)`，返回实际迁移条数（`UpdateResult.ModifiedCount`）。唯一索引冲突降级时复用本方法，传**单元素列表**即可等价于单条更新（冲突照样对该条抛出、被逐条循环捕获）。`CatSendCouponRefreshRepository` 的重载多一个会员卡级映射参数（见 §4.6）。
- `CatSendCoupon` 与 `CatSendCouponRecord` 额外有 `CountByMallIdsAsync`（多源用 `In(MallID, mallIds)`；后者用 MallID 索引廉价统计待迁移量、可显示进度百分比）。
- 基类 `RefreshDataRepositoryBase` 另有 `GetMinIdStringAsync/GetMaxIdStringAsync`：走主库、`_id` 索引、limit 1，取全表主键上下界，供启动时的区间覆盖校验使用。

## §3 运行与配置

### 构建 / 运行

```bash
dotnet build source/Mc.CatCoupon.RefreshData/Mc.CatCoupon.RefreshData.Console/Mc.CatCoupon.RefreshData.Console.csproj
dotnet run   --project source/Mc.CatCoupon.RefreshData/Mc.CatCoupon.RefreshData.Console
```

> 结束时会 `Console.ReadLine()` 暂停（双击运行时不至于窗口一闪而过）。脚本/自动化用 `--no-wait` 参数或重定向输入（如 `< nul`）跳过暂停；仅正常跑完路径会暂停，配置校验失败提前退出的路径不暂停。

### appsettings.json

数据库连接沿用项目惯例：`MongoDB_MP_CatCoupon`（`DbName` + `ConnString`）。`DBConfigHelp.Init()` 读取 `ConnString`，并把 `DbName` 存入 `DBConfigHelp.MongoDB_MP_CatCoupon_DbName`，刷数据专用基类据此指向目标库。**换库只改这里的 `DbName`（如指向完整复制的测试库 `CatCouponRDTest`），不需要改代码；当前值以 `appsettings.json` 为准。**

`RefreshData` 配置段（绑定到 `RefreshDataOptions`）：

```json
"RefreshData": {
  "SourceMallIds": [10764, 13087],  // 源商场ID列表（支持多个源商场合并到同一个目标商场）
  "TargetMallId": 13373,            // 目标商场ID
  "PageSize": 2000,                 // 每批处理数量
  "CheckpointFile": "refresh-checkpoint.json",  // 检查点文件（相对路径基于程序运行目录）
  "MemberCardLevelMappings": [      // 可选：会员卡级ID映射行（仅 CatSendCoupon 使用，见 §4.6）；完整 8 行映射见 appsettings.json
    { "SourceMallId": 10764, "SourceLevelId": 1802, "TargetLevelId": 9630 },
    { "SourceMallId": 13087, "SourceLevelId": 8650, "TargetLevelId": 9630 }
  ],
  "TableRanges": {}                 // 可选：需要手动拆ID区间并行处理的表：表名 -> 区间列表；当前无需拆分，留空
}
```

- `SourceMallIds` 为空、任一 ≤ 0、有重复、或包含 `TargetMallId`：程序直接报错退出；`TargetMallId` ≤ 0 同样报错。
- `PageSize` ≤ 0：程序直接报错退出（避免 0 被当作「不限」而一次性读全表）。
- `MemberCardLevelMappings` 中卡级ID ≤ 0 或同一「源商场+卡级ID」重复配置：程序直接报错退出。
- **`MemberCardLevelMappings` 必须写成行列表，不能用 long 键字典**：配置绑定器不支持 long 键字典，会**静默绑成空**（映射失效且无感知）。
- `TableRanges` 留空 / 未配置的表：整表正常处理（当前所有表均如此，含 `EDSendCountRecord`——它按普通 ID 分页，不拆区间）。
- `TableRanges` 中某表配置了区间：该表**只跑区间**，拆成多个独立并行单元；未在其中的表不受影响。
- 区间为闭区间 `[StartId, EndId]`；ID 为 ObjectId 的表填 ObjectId 十六进制字符串。

### 日志

- `NLog.config` 配两个目标：`logfile`（`${basedir}/logs/catcoupon_refreshdata.log`，按天/100MB 归档）与控制台。
- 有效信息（启动、待迁移总数、完成、失败、区间未覆盖告警）走 `Log.Info/Warn/Error`，**同时落文件与控制台**。
- 分页进度（每批「已扫描/已迁移」）走 `Log.Console`，其 logger 名为 `RefreshProgress`；NLog 规则带 `final="true"`，**只写控制台、不落文件**，避免大表刷爆日志文件。

## §4 处理逻辑（核心机制）

### 4.1 分页：两种模式

**模式 A — 主键降序游标**（无维度索引、必须全表扫描的表）：

```
filter = [区间下界 StartId] & [区间上界 EndId] & ( _id < lastId )
sort   = ID 降序，limit = PageSize，skip = 0
```

- 首批 `lastId` 为空 → 取区间内最新的 PageSize 条；每批后 `lastId = 本批最小主键`；断点从检查点 `LastId` 恢复。
- 用于 `CatPutInCouponManage` / `CatOperationRecord` / `EDSendCountRecord`（MallID 无索引，全表扫描）。
- `CatSendCoupon` 也走游标，但额外带 `MallID ∈ 源商场列表` 条件（它有 MallID 索引、数据量少）。

**模式 B — 维度索引收缩分页**（维度有索引、且实际待迁移量远小于全表）：

```
filter = MallID ∈ 源商场列表  （多源用 $in；不排序、无游标）
limit  = PageSize
```

- 每轮查一批 → 迁移 → 这批 `MallID` 变成目标值、不再匹配，集合**单调收缩**；下一轮再 `find({MallID:源}).limit(N)` 取下一批，直到段空。
- 全程每个索引条目只访问一次，**总成本 O(待迁移量)**，与全表总量无关（加 `sort(_id)` 反而多出排序阶段，故**不排序**）。
- 用于 `CatSendCouponRecord`（全表 1.2 亿、待迁移仅几十万）。**绝不按主键全表扫描**。
- 由**通用处理器** `NoSortPagingRefreshProcessor<TKey,TItem>` 实现：把该表仓储的 `CountByMallIdsAsync/GetBatchAsync/UpdateMallIdByIdsAsync` 作为委托注入即可，**无需为该类表再写处理器子类**。
- 无游标 → 检查点 `LastId` 不写（为 null）；续刷靠「已迁移的行不再匹配」天然继续；冲突无法迁移的 ID 会被记入失败集合并从后续查询 `Nin` 排除（见 §6）。

### 4.2 先判断是否需要处理，再决定是否 update

分页投影同时取出每条记录的 `MallID`。拿到一批后：

```
todo = 本批中 MallId ∈ 源商场列表 的记录ID
若 todo 为空 → 只记日志「本批扫描 N 条，均不属于源商场，无需更新」，不执行 update
否则        → 仅对本批 todo 的 ID 批量更新
```

全表扫描的表用这种方式从全量数据里挑出源商场的行，**不会误改其它商场的记录**（update 过滤条件也再次带 `MallID ∈ 源商场列表`，双保险）。

### 4.3 更新方式（主库读、w1 写）

- 读/计数：显式传 `ReadPreference.Primary`（避免从库复制延迟导致已改数据被重复扫出）。
- 写：显式传 `WriteConcern.W1`。
- 底层 `UpdateMany/UpdateOne` 只有 `isUpsert` 参数、无「无序写」参数，故批量更新是**有序**的（详见 §6）。

### 4.4 大表按 ID 区间并行

- 在 `TableRanges` 中把大表手动切成多个闭区间。
- `Program.cs` 对每个区间用 `Activator.CreateInstance` 新建一个**同类型处理器实例**并 `SetRange(StartId, EndId)`，逻辑完全相同，只是区间不同。
- 所有处理器（含未拆区间的整表）统一 `Task.WhenAll` **并行执行**（线程池并发，非字面独占线程）。
- 每个区间用**独立的检查点键**，分页游标互相独立。

### 4.5 进度日志

> 每批进度仅输出到控制台（`Log.Console`），不写入日志文件（见 §3 日志）。

每批打印形如：
```
[EDSendCountRecord[66e3...~68ad...]] 已扫描 300，已迁移 12，本批扫描 2000 条/需处理 84 条，累计耗时 00:05:12
```
能按 MallID 统计总数的表（`CatSendCoupon` / `CatSendCouponRecord`）额外显示 `已扫描/总数 (百分比)`。结束打印每张表/区间的汇总。

### 4.6 会员卡级ID同步替换（仅 CatSendCoupon）

`CatSendCoupon` 的券领取限制（`CouponReceiveLimit.MermberCardLevelIds`，注意实体里字段名拼写为 `Mermber`）里配置的是**源商场**的会员卡级ID。商场迁移后这些ID仍指向源商场的卡级，必须按 `MemberCardLevelMappings` 同步替换：

- 配置：一行一条 `{ SourceMallId, SourceLevelId, TargetLevelId }`；Program 启动时校验并构建 `源商场 -> (源卡级 -> 目标卡级)` 字典传给 `CatSendCouponRefreshProcessor.MemberCardLevelMapping`（拆区间时每个分片副本都会带上）。
- 机制：`CatSendCouponRefreshRepository.UpdateMallIdByIdsAsync(..., memberCardLevelMapping)` 配置了映射时，先按 `In(ID, ids) & In(MallID, sources)` 查出本批记录当前的领取限制（投影 `ID + MallID + CouponReceiveLimit`，主库读）；对卡级ID有实际替换的记录**逐条** `UpdateOneAsync`（同时 `Set(MallID)` 与 `Set("CouponReceiveLimit.MermberCardLevelIds", 新列表)`），其余记录仍整批 `UpdateManyAsync` 只改 `MallID`。
- 未在映射中的卡级ID：**保持原值**并 `Log.Warn`（记录ID + 未映射卡级ID），不阻断迁移。
- 代价：CatSendCoupon 数据量小，只有卡级配置有变化的少量记录走逐条更新，影响可忽略。
- **已迁移记录不会被再处理**：如果之前已用旧版（单源版）把某源商场迁到目标商场，这些记录 `MallID` 已是目标值、不再匹配源条件，卡级ID会残留源卡级；需要时另行人工处理。

## §5 检查点与断点续刷

**统一一个 JSON 文件**（`CheckpointFile`，默认 `refresh-checkpoint.json`，程序运行目录下），`CheckpointStore` 用 `lock` 保证多处理器并发下的线程安全。

结构（`RefreshCheckpoint` / `TableCheckpoint`）：

```json
{
  "SourceMallIds": [100, 101],
  "TargetMallId": 200,
  "PageSize": 2000,
  "UpdateTime": "2026-10-09T15:20:31.123",
  "Tables": {
    "CatSendCoupon":                { "Status": "Done",   "Total": 42, "Processed": 42, "Updated": 42, "LastId": "42", "FailedCount": 0, "LastError": null, "FinishedAt": "..." },
    "CatSendCouponRecord":          { "Status": "Running","Total": 408008, "Processed": 60000, "Updated": 60000, "LastId": null, "FailedCount": 0 },
    "EDSendCountRecord[66e3...~68ad...]": { "Status": "DoneWithErrors", "Processed": 100, "Updated": 3, "LastId": "68ad...", "FailedCount": 1 }
  }
}
```

- **key**：未拆区间 = 表名；拆区间 = `表名[起始ID~结束ID]`，故每个区间独立记录 `LastId`/进度。
- **状态**（`TableStatus`）：`Pending` 待处理 / `Running` 进行中 / `Done` 完成 / `DoneWithErrors` 完成(有失败) / `Failed` 失败。
- **字段**：`Total`（待迁移总数，可统计时为总数，否则 0=未知）、`Processed`（已扫描）、`Updated`（已迁移）、`LastId`（断点游标；模式 B 收缩分页为 null）、`FailedCount`、`LastError`、`FinishedAt`。
- **写入时机**：文件不存在或源商场集合/目标商场变化 → 构造时新建；每批完成 → 更新该键 `LastId/Processed/Updated`；完成/失败 → 写 `Status/FinishedAt/LastError`；程序结束再统一 `Save`。
- **并发与原子性**：所有状态变更经 `CheckpointStore.Update(key, apply)` 在锁内「读改写 + 保存」，多处理单元并发下不会互相读到他方半更新的状态；保存为**原子替换**（先写 `.tmp` 再 `File.Move(overwrite)`），进程中途被 kill 不会写坏文件。
- **续刷规则**：文件存在且 `SourceMallIds`（与配置**集合一致、顺序无关**）与 `TargetMallId` 一致 → 复用旧数据，各单元从各自 `LastId` 继续；`Status` 为 `Done/DoneWithErrors` 的键直接跳过；不一致则整份重置。
- 旧版（单源 `SourceMallId` 字段）的检查点文件反序列化后 `SourceMallIds` 为空，视为不一致整份重置（安全）。
- 修改区间后，旧区间键会残留在 JSON 中（不影响运行）；要干净可先删除该文件。

## §6 隐性约束与易错点

1. **运行即改数据**：本工具直接 `Set MallID`（CatSendCoupon 还会按映射替换会员卡级ID），无 dry-run。运行前务必核对 `SourceMallIds/TargetMallId`、卡级映射、数据库连接串、`TableRanges`。
2. **区间必须覆盖目标库全部数据**（仅当确实拆了区间时）：区间之外的记录会被跳过。程序启动时会校验：对配了区间的表取全表 min/max 主键（走 `_id` 索引）与区间总上下界比较，超出则输出 **WARNING（不阻断启动）**。注意**只校验全局上下界，区间与区间之间的空隙不校验**。比较规则：long 主键按数值，ObjectId 等字符串主键按字典序。**当前 `appsettings.json` 的 `TableRanges` 为空，未拆任何区间**；如要拆，必须按目标库（尤其生产库）真实 `_id` 上下限划分。**维度有索引的表（`CatSendCouponRecord`）不要拆区间**——它走索引收缩分页，拆区间既无必要、且多个区间会重复扫同一批 `MallID=源` 的数据。
3. **区间不要重叠**：long 主键的区间建议用 `+1` 错开；ObjectId 表相邻区间可共用边界 ID（边界记录会被两个区间各扫描一次但只迁移一次，无正确性问题）。
4. **有序写 + 唯一索引冲突降级**：`MallCoo.Framework.MongoDB` 的 `UpdateMany/UpdateOne` 只暴露 `isUpsert`，无无序写参数，故批量更新是**有序**的——一旦某条命中唯一索引冲突会中断本批剩余更新。基类捕获 `MongoWriteException/MongoBulkWriteException` 的 **code 11000**（duplicate key），改为**逐条更新**精确定位失败记录并 `Log.Error`，累加 `FailedCount`，游标照常前进。**非**冲突类异常（如网络）不降级，直接判该表 `Failed`。
   - 冲突记录不会自动重试（目标库已存在同键记录，重试仍会冲突），需人工处理。
   - 冲突批次降级时，已成功的记录 `MallID` 已变、过滤不中记为 0，故 `Updated` 可能略少，不影响数据正确性。
5. **主库读**：读/计数强制 `ReadPreference.Primary`；连接串不要为表加 `secondaryPreferred`，否则复制延迟会导致已迁移记录被反复扫出。
6. **全表扫描代价**：无 MallID 索引的表要扫全表来挑出源商场行，耗时与表总量相关；这是无索引条件下的必然代价。大表务必用 `TableRanges` 并行。
7. **并发即线程池**：区间并行是 `Task.WhenAll` 并发 I/O，不是独占 OS 线程；通常足够。确需独占线程可改 `LongRunning`（当前未做）。
8. **无自动化测试**：项目无测试工程，逻辑正确性靠构建 + 人工小数据验证。
9. **维度收缩模式（模式 B）的死循环防护**：模式 B 无游标，若某条记录永远无法迁移（唯一索引冲突）会被反复查出。基类把冲突 ID 记入失败集合，并在后续查询用 `Nin` 排除；另加保险：连续 5 轮「既无迁移成功、也无新冲突」则停止本表并 `Log.Error`。游标模式（A）靠游标前进天然不会死循环。
10. **模式选择**：维度（如 MallID）有索引 → 用模式 B（成本 O(待迁移量)）；无索引 → 只能模式 A（全表扫描，成本 O(全表量)）并考虑用 `TableRanges` 拆区间并行。不要对无索引的大表用模式 B（那会退化成按维度全表扫描且无上限）。
11. **卡级映射遗漏的后果**：CatSendCoupon 领取限制未映射到的卡级ID会保留源商场卡级，券领取限制将指向原商场的卡级（业务上等于限制失效或错乱）；程序只 `Log.Warn` 不阻断，事后要按日志核对。若某源商场历史迁移已经改过 `MallID`，本工具不会再碰到这些记录（见 §4.6）。

## §7 扩展点

1. **表间关联**：目前 5 张表都自带 `MallID`，按 MallID 直接改即可，未实现「先查 A 表拿 ID 再查 B 表」的关联逻辑。需要时在对应 `XxxRefreshProcessor` 内扩展，不影响其它表。
2. **每表独有字段**：处理器基类为 `TableRefreshProcessor<TKey, TItem> where TItem : RefreshItem<TKey>`，基类循环只依赖 `TItem.Id` 与 `TItem.MallId`。若某表需要额外字段参与判断/更新，定义 `class XxxRefreshItem : RefreshItem<long> { public ...; }`，让该表处理器用 `TableRefreshProcessor<long, XxxRefreshItem>`，并在该表 `GetBatchAsync` 的投影里带上该字段即可。
3. **新增表**：
   - 维度无索引（全表扫描）：在 `Repository/` 加一个刷新仓储（`GetBatchAsync` 带区间/游标 + `UpdateMallIdByIdsAsync`），在 `Service/` 加一个处理器**子类**（继承 `TableRefreshProcessor`、实现差异方法），在 `Program.cs` 的 `baseProcessors` 登记。
   - 维度有索引（收缩分页）：仓储提供 `CountByMallIdsAsync` + `GetBatchAsync(mallIds, excludeIds, limit)` + `UpdateMallIdByIdsAsync`，**直接用通用处理器 `NoSortPagingRefreshProcessor<TKey,TItem>`** 注入这三个方法即可，**不必写处理器子类**（`CatSendCouponRecord` 即此用法）。
   - 若新表也存在「非 MallID 的商场相关ID需要同步替换」（类似 CatSendCoupon 的卡级映射）：参考 `CatSendCouponRefreshRepository.UpdateMallIdByIdsAsync` 的「配置映射时先查出需替换记录、逐条 `UpdateOne` 同时改多字段，其余整批只改 `MallID`」写法，并把映射配置从 `RefreshDataOptions` 注入对应处理器。

## §8 覆盖度与待补充项

- 本文覆盖控制台的结构、配置、分页/更新/区间并行机制、检查点格式与隐性约束，基于当前代码（`source/Mc.CatCoupon.RefreshData/`）。
- **未覆盖**：表间关联的具体规则（用户约定后续再定）；生产库的 ID 区间划分（需按生产数据实算）；会员卡级对照关系靠人工配置（未实现自动查询卡级表校验映射正确性）。
- **依赖**：`MallCoo.Framework.MongoDB`（当前 1.0.0.7）；其 `UpdateManyAsync/UpdateOneAsync` 的 `isUpsert`、`WriteConcern` 参数，`GetListAsync/CountAsync` 的 `ReadPreference` 参数为该工具的正确性关键。
