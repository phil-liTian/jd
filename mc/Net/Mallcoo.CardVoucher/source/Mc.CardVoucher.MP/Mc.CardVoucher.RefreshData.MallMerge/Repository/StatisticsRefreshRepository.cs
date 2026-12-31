using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Driver;
using Repository.IEntity;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>
    /// 统计表（Daily/Total SendCoupon/Verify）：改 MallID 并重算 Only（首段为 MallID）。
    /// </summary>
    public class StatisticsRefreshRepository<TEntity> : RefreshRepositoryBase<TEntity, string, StatisticsRefreshItem>
        where TEntity : class, IEntity<string>, new()
    {
        public StatisticsRefreshRepository(string connectionString, string dbName, RefreshMode mode = RefreshMode.Cursor)
            : base(connectionString, dbName, KeyKind.ObjectIdString)
        {
            Mode = mode;
        }

        public override RefreshMode Mode { get; }

        protected override ProjectionDefinition<TEntity> FieldsProjection =>
            Builders<TEntity>.Projection.Include("_id").Include("MallID").Include("Only");

        public override int CountTodo(List<StatisticsRefreshItem> batch, IReadOnlyList<long> sourceMallIds)
            => batch.Count(x => sourceMallIds.Contains(x.MallID));

        public override async Task<ApplyResult> ApplyBatchAsync(List<StatisticsRefreshItem> batch, IReadOnlyList<long> sourceMallIds,
            long targetMallId, string targetMallName, string targetMallLogo)
        {
            var result = ApplyResult.Empty;
            foreach (var item in batch)
            {
                if (!sourceMallIds.Contains(item.MallID)) continue;

                var update = Builders<TEntity>.Update
                    .Set("MallID", targetMallId)
                    .Set("Only", RecomputeOnly(item.Only, targetMallId));
                var r = await UpdateOneByIdAsync(item.ID, update);
                result = result.Merge(r);
            }
            return result;
        }

        /// <summary>把 Only 的首段（MallID）替换为目标 MallID，其余保持不变。</summary>
        internal static string RecomputeOnly(string only, long targetMallId)
        {
            if (string.IsNullOrEmpty(only)) return only;
            var idx = only.IndexOf('_');
            return idx < 0 ? targetMallId.ToString() : targetMallId + only.Substring(idx);
        }
    }
}
