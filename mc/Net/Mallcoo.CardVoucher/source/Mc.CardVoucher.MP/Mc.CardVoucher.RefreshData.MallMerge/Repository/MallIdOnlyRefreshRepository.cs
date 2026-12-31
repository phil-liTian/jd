using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;
using Repository.IEntity;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>
    /// 纯 MallID 表（只改 MallID）的通用刷新仓储。
    /// 大表可选把一批 id 分片、并发发多条 updateMany：单条 updateMany 在服务端是串行的，
    /// 并发分片才能吃满磁盘 IO（UserGetCouponRecord 实测 2 路并发吞吐 ≈ 2.2×）。
    /// </summary>
    public class MallIdOnlyRefreshRepository<TEntity, TKey, TItem> : RefreshRepositoryBase<TEntity, TKey, TItem>
        where TEntity : class, IEntity<TKey>, new()
        where TItem : class, IRefreshItem<TKey>
    {
        private readonly int _updateConcurrency;

        public MallIdOnlyRefreshRepository(string connectionString, string dbName, KeyKind keyKind,
            RefreshMode mode = RefreshMode.Cursor, int updateConcurrency = 1)
            : base(connectionString, dbName, keyKind)
        {
            Mode = mode;
            _updateConcurrency = updateConcurrency < 1 ? 1 : updateConcurrency;
        }

        public override RefreshMode Mode { get; }

        public override int CountTodo(List<TItem> batch, IReadOnlyList<long> sourceMallIds)
            => batch.Count(x => sourceMallIds.Contains(x.MallID));

        /// <summary>批内统一更新定义（子类可追加名称/Logo 字段）。</summary>
        protected virtual UpdateDefinition<TEntity> BuildUpdate(long targetMallId, string targetMallName, string targetMallLogo)
            => Builders<TEntity>.Update.Set("MallID", targetMallId);

        public override async Task<ApplyResult> ApplyBatchAsync(List<TItem> batch, IReadOnlyList<long> sourceMallIds, long targetMallId,
            string targetMallName, string targetMallLogo)
        {
            var ids = batch.Where(x => sourceMallIds.Contains(x.MallID)).Select(x => x.ID).ToList();
            var update = BuildUpdate(targetMallId, targetMallName, targetMallLogo);
            var extraFilter = Builders<TEntity>.Filter.In("MallID", sourceMallIds);

            if (_updateConcurrency <= 1 || ids.Count <= 1)
                return await UpdateManyByIdsAsync(ids, update, extraFilter);

            // 分片互不重叠，可安全并发；某片撞 11000 时只该片降级逐条，其余片不受影响
            var chunkSize = (ids.Count + _updateConcurrency - 1) / _updateConcurrency;
            var tasks = new List<Task<ApplyResult>>();
            for (var i = 0; i < ids.Count; i += chunkSize)
                tasks.Add(UpdateManyByIdsAsync(ids.GetRange(i, Math.Min(chunkSize, ids.Count - i)), update, extraFilter));

            var results = await Task.WhenAll(tasks);
            var merged = ApplyResult.Empty;
            foreach (var r in results)
                merged = merged.Merge(r);
            return merged;
        }
    }
}
