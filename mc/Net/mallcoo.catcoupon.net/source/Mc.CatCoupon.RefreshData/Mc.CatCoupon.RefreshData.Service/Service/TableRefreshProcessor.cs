using System.Diagnostics;
using Mc.CatCoupon.Util;
using MongoDB.Driver;

namespace Mc.CatCoupon.RefreshData.Service
{
    /// <summary>
    /// 表刷数据处理器基类：封装降序游标分页循环、进度日志、检查点、唯一索引冲突处理。
    /// 子类只负责本表的差异逻辑（查数量、取一批记录、批量/单条改商城ID）。
    /// <para>
    /// 大表可按ID区间拆分为多个处理单元并行执行：同一子类 new 出多个实例、各自 SetRange，
    /// 每个实例用独立的检查点键（表名[起始ID~结束ID]）独立记录分页游标，处理逻辑完全相同。
    /// </para>
    /// <para>
    /// 批记录类型 <typeparamref name="TItem"/> 可继承 <see cref="RefreshItem{TKey}"/> 以携带本表独有字段，
    /// 基类循环只依赖其 Id 与 MallId，子类可在自己的 GetBatchAsync/判断逻辑里使用额外字段。
    /// </para>
    /// </summary>
    /// <typeparam name="TKey">主键类型</typeparam>
    /// <typeparam name="TItem">批记录类型，需继承 RefreshItem&lt;TKey&gt;</typeparam>
    public abstract class TableRefreshProcessor<TKey, TItem> : ITableRefreshProcessor
        where TItem : RefreshItem<TKey>
    {
        /// <summary>
        /// 表名
        /// </summary>
        public abstract string TableName { get; }

        /// <summary>
        /// 本处理单元的起始ID（含；null表示不限）
        /// </summary>
        protected string? StartId { get; private set; }

        /// <summary>
        /// 本处理单元的结束ID（含；null表示不限）
        /// </summary>
        protected string? EndId { get; private set; }

        /// <summary>
        /// 检查点键：未拆区间时等于表名，拆区间时为 表名[起始ID~结束ID]
        /// </summary>
        public virtual string CheckpointKey
            => (StartId == null && EndId == null) ? TableName : $"{TableName}[{StartId}~{EndId}]";

        /// <summary>
        /// 设置本处理单元的ID区间（闭区间）
        /// </summary>
        public void SetRange(string? startId, string? endId)
        {
            StartId = string.IsNullOrWhiteSpace(startId) ? null : startId.Trim();
            EndId = string.IsNullOrWhiteSpace(endId) ? null : endId.Trim();
        }

        /// <summary>
        /// 是否可以按MallID统计数据量。
        /// 数据量大且MallID无索引的表返回false，此时走全表主键扫描，Total未知。
        /// </summary>
        protected virtual bool CanCount => true;

        /// <summary>
        /// 是否使用主键降序游标分页。
        /// true ：降序游标（_id &lt; lastId），适用于无维度索引的全表扫描表。
        /// false：按维度索引直接分页、每批迁移后集合单调收缩（无需游标、无需排序），
        ///        适用于「维度有索引且实际待迁移量远小于全表」的表，总成本 O(待迁移量)。
        /// </summary>
        protected virtual bool UsesIdCursor => true;

        /// <summary>
        /// 冲突无法迁移的ID集合（仅维度收缩模式用于从查询中排除，避免同一批反复命中导致死循环）
        /// </summary>
        private readonly HashSet<TKey> _failedIds = new HashSet<TKey>();

        /// <summary>
        /// 冲突无法迁移的ID集合（供子类在分页查询中排除）
        /// </summary>
        protected IReadOnlyCollection<TKey> FailedIds => _failedIds;

        /// <summary>
        /// 统计本表指定源商场的待迁移数量（走主库；多个源商场合并统计）
        /// </summary>
        protected abstract Task<long> CountAsync(IReadOnlyList<long> mallIds);

        /// <summary>
        /// 按主键降序游标取一批记录（含主键与商场ID，用于判断是否需要处理）。
        /// 子类实现时需带上 <see cref="StartId"/>/<see cref="EndId"/> 区间约束。
        /// </summary>
        /// <param name="mallIds">源商场ID列表（全表扫描模式忽略）</param>
        /// <param name="lastId">上一批的最小主键（null为从区间上限开始）</param>
        /// <param name="limit">每批数量</param>
        protected abstract Task<List<TItem>> GetBatchAsync(IReadOnlyList<long> mallIds, string? lastId, int limit);

        /// <summary>
        /// 批量迁移商城ID（只迁移源商场的记录），返回实际迁移条数
        /// </summary>
        protected abstract Task<long> UpdateManyAsync(List<TKey> ids, IReadOnlyList<long> sourceMallIds, long targetMallId);

        /// <summary>
        /// 主键转字符串（用于检查点持久化）
        /// </summary>
        protected abstract string KeyToString(TKey key);

        /// <summary>
        /// 取本表全表主键上下界（字符串形式，供区间覆盖校验告警使用）
        /// </summary>
        public abstract Task<(string? MinId, string? MaxId)> GetIdBoundsAsync();

        /// <summary>
        /// 执行本表刷新
        /// </summary>
        public async Task RunAsync(IReadOnlyList<long> sourceMallIds, long targetMallId, int pageSize, CheckpointStore store)
        {
            var state = store.GetOrCreate(CheckpointKey);
            if (state.Status == TableStatus.Done || state.Status == TableStatus.DoneWithErrors)
            {
                Log.Info("[{0}] 检查点标记已完成，跳过", CheckpointKey);
                return;
            }

            var sw = Stopwatch.StartNew();
            // 多个源商场：判断成员统一按集合处理，日志输出商场列表文本
            var sourceMallSet = new HashSet<long>(sourceMallIds);
            var sourceMallText = string.Join(",", sourceMallIds);
            try
            {
                if (CanCount && state.Total <= 0)
                {
                    var total = await CountAsync(sourceMallIds);
                    store.Update(CheckpointKey, s => s.Total = total);
                    Log.Info("[{0}] 待迁移总数：{1}", CheckpointKey, total);
                }

                store.Update(CheckpointKey, s => s.Status = TableStatus.Running);

                var lastId = UsesIdCursor && !string.IsNullOrEmpty(state.LastId) ? state.LastId : null;
                var processed = state.Processed;
                var updated = state.Updated;
                var noProgressRounds = 0;

                while (true)
                {
                    var items = await GetBatchAsync(sourceMallIds, lastId, pageSize);
                    if (items == null || items.Count == 0)
                    {
                        break;
                    }

                    // 先判断本批中哪些记录需要处理（属于任一源商场），不需要处理的不做update，仅记录
                    var todo = items.Where(x => sourceMallSet.Contains(x.MallId)).Select(x => x.Id).ToList();
                    var updatedBefore = updated;
                    var failedBefore = _failedIds.Count;
                    if (todo.Count == 0)
                    {
                        Log.Console("[{0}] 本批扫描 {1} 条，均不属于源商场[{2}]，无需更新（仅记录）", CheckpointKey, items.Count, sourceMallText);
                    }
                    else
                    {
                        try
                        {
                            updated += await UpdateManyAsync(todo, sourceMallIds, targetMallId);
                        }
                        catch (Exception ex) when (IsDuplicateKey(ex))
                        {
                            Log.Error("[{0}] 批量更新触发唯一索引冲突，改为逐条更新定位，起始游标={1}，本批需处理{2}条：{3}", CheckpointKey, lastId, todo.Count, ex.Message);
                            updated += await FallbackUpdateOneByOneAsync(store, todo, sourceMallIds, targetMallId);
                        }
                    }

                    if (UsesIdCursor)
                    {
                        lastId = KeyToString(items[items.Count - 1].Id);
                    }
                    processed += items.Count;
                    store.Update(CheckpointKey, s =>
                    {
                        if (UsesIdCursor)
                        {
                            s.LastId = lastId;
                        }
                        s.Processed = processed;
                        s.Updated = updated;
                    });

                    if (CanCount && state.Total > 0)
                    {
                        Log.Console("[{0}] 已扫描 {1}/{2} ({3:P2})，已迁移 {4}，本批扫描 {5} 条/需处理 {6} 条，累计耗时 {7:hh\\:mm\\:ss}",
                            CheckpointKey, processed, state.Total, (double)processed / state.Total, updated, items.Count, todo.Count, sw.Elapsed);
                    }
                    else
                    {
                        Log.Console("[{0}] 已扫描 {1}，已迁移 {2}，本批扫描 {3} 条/需处理 {4} 条，累计耗时 {5:hh\\:mm\\:ss}",
                            CheckpointKey, processed, updated, items.Count, todo.Count, sw.Elapsed);
                    }

                    // 维度收缩模式（无游标）死循环防护：本批既没迁移成功、也没新增冲突时，连续多轮则停止
                    if (!UsesIdCursor)
                    {
                        if (updated == updatedBefore && _failedIds.Count == failedBefore)
                        {
                            noProgressRounds++;
                            if (noProgressRounds >= 5)
                            {
                                Log.Error("[{0}] 连续 {1} 轮未取得任何进展（既未迁移成功也无冲突），为避免死循环已停止本表，请检查数据", CheckpointKey, noProgressRounds);
                                break;
                            }
                        }
                        else
                        {
                            noProgressRounds = 0;
                        }
                    }
                }

                store.Update(CheckpointKey, s =>
                {
                    s.Status = s.FailedCount > 0 ? TableStatus.DoneWithErrors : TableStatus.Done;
                    s.FinishedAt = DateTime.Now;
                });
                Log.Info("[{0}] 处理完成：已扫描 {1} 条，已迁移 {2} 条，失败 {3} 条，总耗时 {4:hh\\:mm\\:ss}",
                    CheckpointKey, state.Processed, state.Updated, state.FailedCount, sw.Elapsed);
            }
            catch (Exception ex)
            {
                store.Update(CheckpointKey, s =>
                {
                    s.Status = TableStatus.Failed;
                    s.LastError = ex.Message;
                });
                Log.Error(ex);
                Log.Error("[{0}] 处理失败：{1}", CheckpointKey, ex.Message);
            }
        }

        /// <summary>
        /// 唯一索引冲突时逐条重试，精确定位失败记录并记录日志，返回成功迁移条数
        /// </summary>
        private async Task<long> FallbackUpdateOneByOneAsync(CheckpointStore store, List<TKey> ids, IReadOnlyList<long> sourceMallIds, long targetMallId)
        {
            long updated = 0;
            foreach (var id in ids)
            {
                try
                {
                    // 单元素批量更新按MallID+ID过滤，等价于单条更新：冲突记录仍为源商场会再次抛出被记录；
                    // 批量时已成功的记录MallID已变，过滤不中、记为0，故本批冲突场景下计数可能略少，不影响数据正确性。
                    updated += await UpdateManyAsync(new List<TKey> { id }, sourceMallIds, targetMallId);
                }
                catch (Exception ex) when (IsDuplicateKey(ex))
                {
                    _failedIds.Add(id);
                    store.Update(CheckpointKey, s => s.FailedCount++);
                    Log.Error("[{0}] 记录迁移失败(唯一索引冲突)：ID={1}，{2}", CheckpointKey, KeyToString(id), ex.Message);
                }
            }
            return updated;
        }

        /// <summary>
        /// 判断异常是否为唯一索引(duplicate key, code 11000)冲突
        /// </summary>
        private static bool IsDuplicateKey(Exception ex)
        {
            if (ex is MongoWriteException writeEx)
            {
                return writeEx.WriteError?.Code == 11000;
            }
            if (ex is MongoBulkWriteException bulkEx)
            {
                return bulkEx.WriteErrors != null && bulkEx.WriteErrors.Any(e => e.Code == 11000);
            }
            return false;
        }
    }
}
