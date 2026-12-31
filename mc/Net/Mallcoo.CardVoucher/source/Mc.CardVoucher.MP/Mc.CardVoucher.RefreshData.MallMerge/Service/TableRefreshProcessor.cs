using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Mc.CardVoucher.RefreshData.MallMerge.Repository;
using NLog;

namespace Mc.CardVoucher.RefreshData.MallMerge.Service
{
    /// <summary>一个迁移处理单元（某表整表，或某表的某个 ID 区间）。</summary>
    public interface ITableRefreshProcessor
    {
        string TableName { get; }

        string CheckpointKey { get; }

        Task RunAsync(MallMergeOptions options, CheckpointStore store);
    }

    /// <summary>
    /// 通用处理器：支持两种推进方式（_id 游标 / MallID 索引消费），带检查点断点续刷与冲突降级。
    /// </summary>
    public class TableRefreshProcessor<TKey, TItem> : ITableRefreshProcessor
        where TItem : class, IRefreshItem<TKey>
    {
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();
        private static readonly Logger Progress = LogManager.GetLogger("MallMergeProgress");

        private readonly IRefreshRepository<TKey, TItem> _repo;
        private readonly string _tableName;
        private readonly string _startId;
        private readonly string _endId;
        private readonly IRelatedUpdater<TItem> _related;

        public TableRefreshProcessor(IRefreshRepository<TKey, TItem> repo, string tableName,
            string startId, string endId, IRelatedUpdater<TItem> related = null, string checkpointKey = null)
        {
            _repo = repo;
            _tableName = tableName;
            _startId = startId;
            _endId = endId;
            _related = related;

            var hasRange = !string.IsNullOrEmpty(startId) || !string.IsNullOrEmpty(endId);
            CheckpointKey = checkpointKey ?? (hasRange ? $"{tableName}[{startId}~{endId}]" : tableName);
        }

        public string TableName => _tableName;

        public string CheckpointKey { get; }

        public async Task RunAsync(MallMergeOptions options, CheckpointStore store)
        {
            var cp = store.Get(CheckpointKey);
            if (cp != null && (cp.Status == TableStatus.Done || cp.Status == TableStatus.DoneWithErrors))
            {
                Log.Info($"[{CheckpointKey}] 检查点已完成（{cp.Status}），跳过");
                return;
            }

            var lastId = cp?.LastId;
            long processed = cp?.Processed ?? 0, updated = cp?.Updated ?? 0, failed = cp?.FailedCount ?? 0;
            var lastError = cp?.LastError;

            store.Update(CheckpointKey, c => c.Status = TableStatus.Running);
            var sw = Stopwatch.StartNew();
            var excluded = new HashSet<string>();
            long missing = 0;

            try
            {
                while (true)
                {
                    var batch = _repo.Mode == RefreshMode.MallIdIndex
                        ? await _repo.GetBatchByMallAsync(options.SourceMallIds, options.PageSize, excluded)
                        : await _repo.GetBatchAsync(options.SourceMallIds, lastId, _startId, _endId, options.PageSize);
                    if (batch == null || batch.Count == 0) break;

                    var todo = _repo.CountTodo(batch, options.SourceMallIds);

                    // 关联表先于父表更新：父表改完 MallID 就不再被源查询命中（如 CardVoucherInfo），
                    // 先改关联可保证强杀重放时不会漏改关联。关联更新幂等，最终一致。
                    if (_related != null)
                    {
                        var rr = await _related.UpdateAsync(batch, options);
                        if (rr != null)
                        {
                            store.Update(_related.CheckpointKey, c =>
                            {
                                c.Status = TableStatus.Running;
                                c.Processed += batch.Count;
                                c.Updated += rr.Updated;
                                c.FailedCount += rr.Failed;
                                if (rr.Errors.Count > 0) c.LastError = Shorten(rr.Errors);
                            });
                        }
                    }

                    var res = await _repo.ApplyBatchAsync(batch, options.SourceMallIds, options.TargetMallId,
                        options.TargetMallName, options.TargetMallLogo);
                    updated += res.Updated;
                    failed += res.Failed;
                    missing += res.Missing;
                    if (res.Errors.Count > 0)
                        lastError = Shorten(res.Errors);
                    processed += batch.Count;

                    Progress.Info($"[{CheckpointKey}] 已扫描 {processed}，已迁移 {updated}，" +
                                  $"本批扫描 {batch.Count} 条/需处理 {todo} 条，失败 {failed}，未命中 {missing}，累计耗时 {sw.Elapsed:hh\\:mm\\:ss}");

                    if (_repo.Mode == RefreshMode.MallIdIndex)
                    {
                        // MallID 索引消费模式：失败的记录 MallID 仍为源，需排除，否则会反复命中导致死循环。
                        foreach (var fid in res.FailedIds) excluded.Add(fid);
                        if (excluded.Count > 100000)
                        {
                            Log.Warn($"[{CheckpointKey}] 失败主键超过 10 万，停止并保留待人工处理");
                            break;
                        }
                        if (res.Updated == 0 && res.Failed == 0)
                        {
                            Log.Warn($"[{CheckpointKey}] 本批无任何进展（更新 0 且无失败），停止以避免死循环");
                            break;
                        }
                        store.Update(CheckpointKey, c =>
                        {
                            c.Status = TableStatus.Running;
                            c.Processed = processed;
                            c.Updated = updated;
                            c.FailedCount = failed;
                            c.LastError = lastError;
                        });
                    }
                    else
                    {
                        var newLastId = batch[batch.Count - 1].ID?.ToString();
                        if (newLastId == lastId)
                        {
                            Log.Warn($"[{CheckpointKey}] 游标未前进（{lastId}），停止以避免死循环");
                            break;
                        }
                        lastId = newLastId;
                        store.Update(CheckpointKey, c =>
                        {
                            c.Status = TableStatus.Running;
                            c.Processed = processed;
                            c.Updated = updated;
                            c.FailedCount = failed;
                            c.LastId = lastId;
                            c.LastError = lastError;
                        });

                        if (batch.Count < options.PageSize) break;
                    }
                }

                var status = failed > 0 ? TableStatus.DoneWithErrors : TableStatus.Done;
                store.Update(CheckpointKey, c =>
                {
                    c.Status = status;
                    c.Processed = processed;
                    c.Updated = updated;
                    c.FailedCount = failed;
                    c.LastId = lastId;
                    c.LastError = lastError;
                    c.FinishedAt = DateTime.Now;
                });
                Log.Info($"[{CheckpointKey}] 完成：已扫描 {processed}，已迁移 {updated}，失败 {failed}，未命中 {missing}，耗时 {sw.Elapsed}");
            }
            catch (Exception ex)
            {
                store.Update(CheckpointKey, c =>
                {
                    c.Status = TableStatus.Failed;
                    c.LastError = ex.Message;
                    c.FinishedAt = DateTime.Now;
                });
                Log.Error(ex, $"[{CheckpointKey}] 执行失败");
            }
        }

        private static string Shorten(List<string> errors) => string.Join("; ", errors.Take(3));
    }
}
