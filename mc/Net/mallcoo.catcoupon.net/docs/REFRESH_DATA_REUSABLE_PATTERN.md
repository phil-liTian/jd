# 数据迁移刷数器 通用设计模式（可移植）

> 本文把「按某个维度批量改写字段、数据量大、需分页/断点续刷/大表并行」这类一次性刷数工具的设计抽成可复用模式。
> 目标读者：要把类似做法搬到**另一个 .NET + MongoDB 项目**的开发者。代码片段是 C#/MongoDB 参考实现，换语言/换驱动时核心思想不变。
> 本文**自包含**，可独立拷贝到目标项目作为指导；文中出现的 `source/Mc.CatCoupon.RefreshData/` 只是本模式的原始参考实现，拷贝后无需依赖它。

## §0 目录索引

| § | 标题 | 定位 |
|---|------|------|
| §1 | 适用场景与设计目标 | 判断该模式是否适用 |
| §2 | 分层结构 | 快速建立整体骨架 |
| §3 | 分页：主键游标（杜绝 skip） | 海量数据分页关键 |
| §4 | 先判断后更新 | 只改该改的记录 |
| §5 | 更新：读主库 / w1 写 / 唯一索引冲突降级 | 写入正确性关键 |
| §6 | 断点检查点 | 断点续刷核心 |
| §7 | 表区间并行 | 大表提速关键 |
| §8 | 日志分级 | 有效信息入库、高频进度控制台 |
| §9 | 启动校验与失败处理 | 防呆与容错 |
| §10 | 移植清单 | 搬到新项目要改哪些点 |
| §11 | 骨架代码 | 可直接抄改的参考实现 |
| §12 | 易错点清单 | 上线前对照检查 |

## §1 适用场景与设计目标

**适用**：把某集合中满足条件（如 `TenantId/MallId/OrgId == 旧值`）的记录，批量改写成新值；数据量大（单表可达亿级）、一次跑不完、需要能中断续跑、需要多线程并行。

**设计目标**（对应用户诉求）：

1. 分页持续处理，不能一次性把全表读进内存。
2. 大表可手动切 ID 区间并行，成倍缩短处理时间。
3. 断点可续刷——中途崩溃/人为中断后重跑，从上次位置继续，不从头。
4. 日志清晰——正常进度、告警、失败分别可见。
5. 写错可防护——不误改非目标记录；写失败不丢数据、可定位。

## §2 分层结构

**两个工程**，职责分离：

- `Xxx.RefreshData.Console`（可执行）：读配置、初始化连接、装配处理器、并行调度、打印汇总、启动校验。
- `Xxx.RefreshData.Service`（类库）：
  - `Repository/`：**仓储层**，每张表一个仓储，只做「查一批」「改一批」的原始读写。
  - `Service/`：**业务逻辑层**，一个通用处理器基类 + 每张表一个处理器子类；分页循环、进度、检查点、冲突处理都在基类。

**每张表 = 一个仓储 + 一个处理器**。处理器只声明本表差异（表名、主键类型、怎么查一批、怎么改一批），通用逻辑全在基类，新增表成本低。

```
Program（编排）
  └─ ITableRefreshProcessor[]（每表/每区间一个）
        └─ TableRefreshProcessor<TKey,TItem>（基类：循环/进度/检查点/冲突）
              └─ XxxRefreshProcessor（本表差异）
                    └─ XxxRefreshRepository（查/改）
```

## §3 分页：两种模式（杜绝 skip）

**共同原则：不要用 `skip` 翻页**——深分页 `skip=N` 要跳过 N 条，越翻越慢，亿级数据是 O(n²)。

**模式 A — 主键降序游标**（维度无索引、必须全表扫描时）：

```
filter = [维度过滤] & [区间下界 StartId] & [区间上界 EndId] & ( _id < lastId )
sort   = ID DESC , limit = PageSize , skip = 0
lastId = 本批最小主键（下一批继续取更旧的）
```

- 首批 `lastId` 空 → 取最新一批；每批 `lastId` 前移；把 `lastId` 存进检查点即天然续刷。
- 主键类型：自增 `long` 用 `Filter.Lt(ID, long.Parse(lastId))`；ObjectId 用 `Filter.Lt(ID, ObjectId.Parse(lastId))`。
- 维度无索引时**不加维度条件**（全表扫描），只在更新时按维度过滤（见 §4）。成本 O(全表量)，大表靠 §7 区间并行。
- 取一批只投影**主键 + 维度字段**，不取整实体。

**模式 B — 维度索引收缩分页**（维度**有索引**、且实际匹配数据远小于全表时——**优先用它**）：

```
filter = 维度 == 旧值      （不排序、无游标）
limit  = PageSize
```

- 每轮查一批 → 迁移 → 这批维度值变成新值、不再匹配，集合**单调收缩**；下一轮再查取下一批，直到空。
- 全程每个索引条目只访问一次，**总成本 O(待迁移量)**，与全表总量无关（例：全表 1.2 亿、待迁移 40 万 → 只访问 40 万个索引条目）。
- **不要加 `sort(_id)`**：`find({维度:旧值})` 本身就是索引范围候选全集，排序只会多出一个多余的排序阶段。
- 无游标 → 检查点不存 `LastId`；续刷靠「已迁移行不再匹配」天然继续。
- **终止性**：必须把冲突无法迁移的 ID 从后续查询中排除（`Nin`），否则会反复命中；再加「连续 N 轮零进展则停止本表」的保险。

**选择**：维度有索引 → 模式 B；无索引 → 模式 A（并考虑 §7 区间并行）。**不要**对无索引大表用模式 B——那会退化成按维度全表扫描且没有上界。

## §4 先判断后更新

分页投影里带上**维度字段**（如 `MallId`），拿到一批后在内存判断：

```
todo = 本批中 维度字段 == 目标旧值 的记录ID
if todo 为空 : 只记一条日志「本批 N 条均不需处理」，不执行 update
else         : 仅对 todo 的 ID 批量更新
```

好处：
- 全表扫描模式下，绝大多数批次可能没有目标维度记录 → 省掉无意义的写操作。
- 更新语句**再次带维度条件**（`In(ID, ids) & Eq(维度, 旧值)`）做双保险，绝不误改其它维度值的记录。

## §5 更新：读主库 / w1 写 / 唯一索引冲突降级

- **读走主库**：查询/计数/取边界都显式指定 **Primary** read preference。原因：读从库有复制延迟，刚改完的记录可能仍被从库读到，导致同一批被反复扫出/重复计数。
- **写用 w1**：显式指定 WriteConcern = w1（主库确认），保证迁移立即对后续查询可见。
- **唯一索引冲突降级**：批量更新是**有序**的，某条命中唯一索引（duplicate key，错误码 11000）会中断本批剩余更新。处理：

```
try   : 批量 UpdateMany( In(ID,todo) & Eq(维度,旧值) → Set(维度,新值) )   // 返回 ModifiedCount
catch (duplicate key 11000):
        改为逐条：对 todo 里每个 id 单独 UpdateMany(单元素列表, ...)
        单条再冲突 → 记录该 id 到失败日志、FailedCount++
```

- **只对「唯一索引冲突」降级**；网络类异常不降级，直接判该表失败（避免把网络问题放大成逐条风暴）。
- 迁移失败（冲突）的记录不会自动重试——目标维度下已存在同键记录，重试仍冲突，需人工处理。
- 该工具改的是维度字段，不改主键，故游标主键不受更新影响，游标可安全前进。

## §6 断点检查点

**单一 JSON 文件**，任务级 + 每单元级两层。核心是「每个处理单元独立一条记录，独立保存分页游标」。

```json
{
  "SourceId": 100, "TargetId": 200, "PageSize": 2000, "UpdateTime": "...",
  "Tables": {
    "Order":              { "Status": "Done",   "Total": 42, "Processed": 42, "Updated": 42, "LastId": "42", "FailedCount": 0, "LastError": null, "FinishedAt": "..." },
    "OrderLog[1~100000]": { "Status": "Running","Total": 0,  "Processed": 300, "Updated": 12, "LastId": "877" },
    "OrderLog[100001~200000]": { "Status": "Pending" }
  }
}
```

字段：`Status`（Pending/Running/Done/DoneWithErrors/Failed）、`Total`（可统计时为总数，否则 0=未知）、`Processed`（已扫描）、`Updated`（已迁移）、`LastId`（断点游标）、`FailedCount`、`LastError`、`FinishedAt`。

**key 规则**：未拆区间 = 表名；拆区间 = `表名[起始ID~结束ID]`；因此每个区间的 `LastId`/进度互相独立。

**并发安全**：多个处理单元共享一个文件，所有状态变更走统一入口：

```
store.Update(key, s => { s.LastId = ...; s.Processed = ...; })   // 内部：lock { 读改写 + 保存 }
```

**原子写**：保存时先写 `文件.tmp` 再 `File.Move(tmp, 文件, overwrite:true)`，进程被 kill 不会留下半截损坏的 JSON。

**续刷规则**：启动时若文件存在且 `SourceId/TargetId` 与当前配置一致 → 复用，各单元从各自 `LastId` 继续；`Status` 为 `Done/DoneWithErrors` 的键直接跳过；不一致 → 整份重置。

## §7 表区间并行

大表在配置里手动切成多个闭区间：

```json
"TableRanges": {
  "OrderLog": [
    { "StartId": "1",     "EndId": "30000000" },
    { "StartId": "30000001", "EndId": "60000000" },
    { "StartId": "60000001", "EndId": "100000000" }
  ]
}
```

- `Program` 对每个区间用 `Activator.CreateInstance(处理器类型)` 新建一个**同类型实例**，`SetRange(StartId, EndId)`；逻辑完全相同，只有区间不同。
- 所有处理单元（含未拆区间的整表）统一 `Task.WhenAll` 并行执行。
- 每个区间用独立检查点键 → 独立游标、独立进度。
- 区间为**闭区间** `[StartId, EndId]`；long 主键相邻区间用 `+1` 错开，ObjectId 表可共用边界（边界记录被两个区间各扫一次、只迁移一次，无正确性问题）。
- 未配置区间的表照常整表处理；未配置区的表与拆区间的表互不影响。

## §8 日志分级

两个通道，避免高频进度刷爆日志文件：

- **有效信息**（启动、总数、完成、失败、告警）→ 写**文件 + 控制台**。
- **高频进度**（每批「已扫描/已迁移」）→ **只写控制台**。实现：用独立 logger 名（如 `RefreshProgress`），NLog 规则对该 logger `writeTo="console" final="true"`，`final` 阻止其继续落入文件。

日志文件按天 + 大小归档，编码 UTF-8。

## §9 启动校验与失败处理

- **参数校验**：源/目标 id 必须 >0 且不相等；`PageSize` 必须 >0（防止 0 被当作「不限」一次性读全表）。校验失败直接报错退出。
- **区间覆盖告警（不阻断）**：对配了区间的表，取全表 min/max 主键（走主键索引，limit 1）与「所有区间的最小 StartId / 最大 EndId」比较；若全表数据超出区间包络，输出 **WARNING 并继续**（提醒操作者漏改了区间，避免数据被静默跳过）。只校验全局上下界，不校验区间之间的空隙。
- **单表失败隔离**：每个处理器内部 `try/catch`，某张表/某区间失败只标记自身 `Failed` 并记录 `LastError`，不影响其它表。
- **结束汇总**：全部结束后统一 `Save` 并打印每表/每区间状态。
- **退出暂停**：交互式双击运行时最后 `Console.ReadLine()` 暂停；脚本用 `--no-wait` 或重定向输入跳过。

## §10 移植清单

搬到另一个项目时，按此逐项替换：

| 项 | 说明 |
|---|---|
| 目标库 | 让仓储基类指向可配置的库名（如 appsettings 的 `MongoDB_xxx.DbName`），与业务仓储隔离，避免影响线上表 |
| 实体/主键 | 每张表对应的实体类 + 主键类型（long / ObjectId / string） |
| 维度字段 | 要改写的字段名（本文示例为 `MallId`）与「源值/目标值」来自配置 |
| 表清单 | `Program` 里登记的处理器列表 |
| 读/写 concern | 按所用驱动 API，把查询设为 Primary、写入设为 w1；指定批量写参数 |
| 检查点 | 文件路径、原子写、`Update(key, action)` 入口 |
| 日志 | NLog（或其它）双通道配置；进度 logger 的 `final` 规则 |
| 区间 | 用目标库真实 `_id` 上下限划分，勿照搬测试库区间 |

## §11 骨架代码

> 下面是最小可用骨架，可直接抄改。省略了 using 与部分 XML 注释。

### 11.1 配置

```csharp
public class RefreshDataOptions
{
    public long SourceMallId { get; set; }
    public long TargetMallId { get; set; }
    public int PageSize { get; set; } = 2000;
    public string CheckpointFile { get; set; } = "refresh-checkpoint.json";
    public Dictionary<string, List<TableRange>>? TableRanges { get; set; }
}
public class TableRange { public string StartId { get; set; } = ""; public string EndId { get; set; } = ""; }
```

### 11.2 检查点模型 + Store（单一 JSON，原子写，线程安全）

```csharp
public enum TableStatus { Pending, Running, Done, DoneWithErrors, Failed }

public class TableCheckpoint
{
    public TableStatus Status { get; set; } = TableStatus.Pending;
    public long Total { get; set; }
    public long Processed { get; set; }
    public long Updated { get; set; }
    public string? LastId { get; set; }
    public long FailedCount { get; set; }
    public string? LastError { get; set; }
    public DateTime? FinishedAt { get; set; }
}
public class RefreshCheckpoint
{
    public long SourceMallId { get; set; }
    public long TargetMallId { get; set; }
    public int PageSize { get; set; }
    public DateTime UpdateTime { get; set; }
    public Dictionary<string, TableCheckpoint> Tables { get; set; } = new();
}

public class CheckpointStore
{
    private readonly object _sync = new();
    private readonly string _path;
    private readonly JsonSerializerOptions _json = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };
    public RefreshCheckpoint Data { get; }

    public CheckpointStore(string path, long src, long dst, int pageSize)
    {
        _path = path;
        _json.Converters.Add(new JsonStringEnumConverter());
        if (File.Exists(path))
        {
            var old = JsonSerializer.Deserialize<RefreshCheckpoint>(File.ReadAllText(path), _json);
            if (old != null && old.SourceMallId == src && old.TargetMallId == dst) { Data = old; return; } // 续刷
        }
        Data = new RefreshCheckpoint { SourceMallId = src, TargetMallId = dst, PageSize = pageSize };
        Save();
    }

    // 状态变更统一入口：锁内「读改写 + 原子保存」
    public void Update(string key, Action<TableCheckpoint> apply)
    {
        lock (_sync)
        {
            if (!Data.Tables.TryGetValue(key, out var s)) { s = new TableCheckpoint(); Data.Tables[key] = s; }
            apply(s);
            SaveLocked();
        }
    }
    public TableCheckpoint GetOrCreate(string key) { lock (_sync) { if (!Data.Tables.TryGetValue(key, out var s)) { s = new(); Data.Tables[key] = s; } return s; } }
    public void Save() { lock (_sync) SaveLocked(); }
    private void SaveLocked()
    {
        Data.UpdateTime = DateTime.Now;
        var tmp = _path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(Data, _json));
        File.Move(tmp, _path, overwrite: true); // 原子替换
    }
}
```

### 11.3 处理项 + 仓储

```csharp
public class RefreshItem<TKey> { public TKey Id { get; set; } = default!; public long MallId { get; set; } }

// 仓储：查一批（降序游标，投影 ID+维度，主库读）/ 改一批（w1 写，返回 ModifiedCount）
public async Task<List<RefreshItem<long>>> GetBatchAsync(string? startId, string? endId, string? lastId, int limit)
{
    var f = Filter.Empty;
    if (!string.IsNullOrEmpty(startId)) f &= Filter.Gte(nameof(ID), long.Parse(startId));
    if (!string.IsNullOrEmpty(endId))   f &= Filter.Lte(nameof(ID), long.Parse(endId));
    if (!string.IsNullOrEmpty(lastId))  f &= Filter.Lt(nameof(ID), long.Parse(lastId));
    var proj = Projection.Include(x => x.ID).Include(x => x.MallID);
    var list = await base.GetListAsync(f, proj, Sort.Descending(nameof(ID)), limit, 0, null, ReadPreference.Primary);
    return list.Select(x => new RefreshItem<long> { Id = x.ID, MallId = x.MallID }).ToList();
}
public async Task<long> UpdateMallIdByIdsAsync(List<long> ids, long src, long dst)
{
    var f = Filter.In(nameof(ID), ids) & Filter.Eq(nameof(MallID), src);
    var u = Update.Set(nameof(MallID), dst);
    var r = await base.UpdateManyAsync(f, u, false, WriteConcern.W1);
    return r.ModifiedCount;
}
```

### 11.4 处理器基类（循环 / 进度 / 检查点 / 冲突处理）

```csharp
public abstract class TableRefreshProcessor<TKey, TItem> : ITableRefreshProcessor
    where TItem : RefreshItem<TKey>
{
    public abstract string TableName { get; }
    protected string? StartId { get; private set; }
    protected string? EndId { get; private set; }
    public string CheckpointKey => (StartId == null && EndId == null) ? TableName : $"{TableName}[{StartId}~{EndId}]";
    public void SetRange(string? s, string? e) { StartId = s?.Trim(); EndId = e?.Trim(); }
    protected virtual bool CanCount => true;

    protected abstract Task<long> CountAsync(long mallId);
    protected abstract Task<List<TItem>> GetBatchAsync(long mallId, string? lastId, int limit);
    protected abstract Task<long> UpdateManyAsync(List<TKey> ids, long src, long dst);
    protected abstract string KeyToString(TKey key);
    public abstract Task<(string? MinId, string? MaxId)> GetIdBoundsAsync();

    public async Task RunAsync(long src, long dst, int pageSize, CheckpointStore store)
    {
        var st = store.GetOrCreate(CheckpointKey);
        if (st.Status is TableStatus.Done or TableStatus.DoneWithErrors) return;

        try
        {
            if (CanCount && st.Total <= 0) store.Update(CheckpointKey, s => s.Total = CountAsync(src).GetAwaiter().GetResult());
            store.Update(CheckpointKey, s => s.Status = TableStatus.Running);

            var lastId = string.IsNullOrEmpty(st.LastId) ? null : st.LastId;
            long processed = st.Processed, updated = st.Updated;
            while (true)
            {
                var items = await GetBatchAsync(src, lastId, pageSize);
                if (items.Count == 0) break;

                var todo = items.Where(x => x.MallId == src).Select(x => x.Id).ToList(); // 先判断后更新
                if (todo.Count > 0)
                {
                    try { updated += await UpdateManyAsync(todo, src, dst); }
                    catch (Exception ex) when (IsDupKey(ex))
                    {
                        foreach (var id in todo) // 冲突降级：逐条隔离
                            try { updated += await UpdateManyAsync(new List<TKey> { id }, src, dst); }
                            catch (Exception e2) when (IsDupKey(e2)) { store.Update(CheckpointKey, s => s.FailedCount++); /* log failed id */ }
                    }
                }

                lastId = KeyToString(items[^1].Id);
                processed += items.Count;
                store.Update(CheckpointKey, s => { s.LastId = lastId; s.Processed = processed; s.Updated = updated; });
                // Log.Console(进度)
            }

            store.Update(CheckpointKey, s => { s.Status = s.FailedCount > 0 ? TableStatus.DoneWithErrors : TableStatus.Done; s.FinishedAt = DateTime.Now; });
        }
        catch (Exception ex)
        {
            store.Update(CheckpointKey, s => { s.Status = TableStatus.Failed; s.LastError = ex.Message; });
            // Log.Error(ex)
        }
    }

    private static bool IsDupKey(Exception ex) =>
        ex is MongoWriteException w && w.WriteError?.Code == 11000
        || ex is MongoBulkWriteException b && b.WriteErrors?.Any(e => e.Code == 11000) == true;
}
```

### 11.5 Program 编排（区间展开 + 并行 + 覆盖告警）

```csharp
var baseProcessors = new List<ITableRefreshProcessor> { new OrderRefreshProcessor(), new OrderLogRefreshProcessor() };
var processors = new List<ITableRefreshProcessor>();
foreach (var bp in baseProcessors)
{
    if (options.TableRanges?.TryGetValue(bp.TableName, out var ranges) == true && ranges.Count > 0)
        foreach (var r in ranges)
        {
            var shard = (ITableRefreshProcessor)Activator.CreateInstance(bp.GetType())!;
            shard.SetRange(r.StartId, r.EndId);
            processors.Add(shard);
        }
    else processors.Add(bp);
}
await Task.WhenAll(processors.Select(p => p.RunAsync(options.SourceMallId, options.TargetMallId, options.PageSize, store)));
```

### 11.6 模式 B 的通用处理器（免写子类）

模式 B（维度索引收缩分页）各表逻辑一致，可写成一个**通用处理器**，把「计数 / 取批 / 迁移」作为委托注入；新增此类表时**无需再写处理器子类**：

```csharp
public sealed class NoSortPagingRefreshProcessor<TKey, TItem> : TableRefreshProcessor<TKey, TItem>
    where TItem : RefreshItem<TKey>
{
    private readonly string _tableName;
    private readonly Func<long, Task<long>> _count;
    private readonly Func<long, IReadOnlyCollection<TKey>, int, Task<List<TItem>>> _getBatch;
    private readonly Func<List<TKey>, long, long, Task<long>> _updateMany;
    private readonly Func<TKey, string> _keyToString;

    public NoSortPagingRefreshProcessor(string tableName,
        Func<long, Task<long>> count,
        Func<long, IReadOnlyCollection<TKey>, int, Task<List<TItem>>> getBatch,
        Func<List<TKey>, long, long, Task<long>> updateMany,
        Func<TKey, string> keyToString)
    { _tableName = tableName; _count = count; _getBatch = getBatch; _updateMany = updateMany; _keyToString = keyToString; }

    public override string TableName => _tableName;
    protected override bool UsesIdCursor => false;   // 关键：无游标、无排序
    protected override Task<long> CountAsync(long mallId) => _count(mallId);
    protected override Task<List<TItem>> GetBatchAsync(long mallId, string? lastId, int limit)
        => _getBatch(mallId, FailedIds, limit);       // 把冲突失败集传给仓储做 Nin 排除
    protected override Task<long> UpdateManyAsync(List<TKey> ids, long src, long dst) => _updateMany(ids, src, dst);
    protected override string KeyToString(TKey key) => _keyToString(key);
    public override Task<(string? MinId, string? MaxId)> GetIdBoundsAsync()
        => Task.FromResult<(string?, string?)>((null, null));
}
```

用法（每张此类表一行）：

```csharp
new NoSortPagingRefreshProcessor<long, RefreshItem<long>>(
    nameof(OrderLog),
    mallId => repo.CountByMallIdAsync(mallId),
    (mallId, exclude, limit) => repo.GetBatchAsync(mallId, exclude, limit),
    (ids, src, dst) => repo.UpdateMallIdByIdsAsync(ids, src, dst),
    key => key.ToString());
```

> 前提：基类需暴露 `FailedIds`（冲突排除集合）与 `UsesIdCursor` 开关。注意此类处理器有构造参数、没有无参构造，**不能被 `Activator.CreateInstance` 克隆去拆区间**（模式 B 本就不该拆区间）。

## §12 易错点清单

1. **运行即改数据**——本类工具直接 `Set`，无 dry-run；先核对源/目标 id、连接串、区间。
2. **区间必须覆盖全量**——区间外数据被**静默跳过**；程序只对全局上下界告警，区间之间的空隙不校验。生产库必须按生产 `_id` 重划，别照搬测试库。
3. **区间勿重叠**——long 用 `+1` 错开；ObjectId 可共用边界。
4. **有序写 + 唯一索引冲突**——批量冲突会中断本批；必须降级逐条隔离并记录，否则该批剩余记录全丢。只对冲突(11000)降级，网络异常直接失败。
5. **读走主库**——否则复制延迟导致重复扫/重复计数；连接串勿加 `secondaryPreferred`。
6. **不要 skip 深分页**——维度无索引用主键游标；维度有索引用收缩分页（更优）。
7. **检查点原子写 + 单入口 Update**——否则并发/中断会写坏文件或状态互相覆盖。
8. **高频进度别落文件**——独立 logger + `final`，否则大表刷爆磁盘。
9. **全表扫描代价 / 模式选择**——维度有索引优先用收缩分页（成本 O(待迁移量)）；无索引只能全表扫，大表用区间并行（成本 O(全表量)）。
10. **并发是线程池**——`Task.WhenAll` 并发 I/O，非独占线程；一般够用，确需独占可 `LongRunning`。
