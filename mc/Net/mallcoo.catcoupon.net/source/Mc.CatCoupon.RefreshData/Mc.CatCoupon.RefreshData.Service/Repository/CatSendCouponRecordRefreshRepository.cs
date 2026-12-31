using Mc.CatCoupon.Entity;
using Mc.CatCoupon.RefreshData.Service;
using MongoDB.Driver;

namespace Mc.CatCoupon.RefreshData.Repository
{
    /// <summary>
    /// 发券记录表(CatSendCouponRecord)商场迁移刷新仓储。
    /// MallID 有索引、全表 1.2 亿但实际待迁移仅几十万：直接按 MallID 索引查一批 → 迁移 → 下一轮集合单调收缩，
    /// 既不按主键全表扫描、也不加排序，总成本 O(待迁移量)。
    /// </summary>
    public class CatSendCouponRecordRefreshRepository : RefreshDataRepositoryBase<CatSendCouponRecord, long>
    {
        /// <summary>
        /// 统计源商场的待迁移数量（走 MallID 索引，走主库）
        /// </summary>
        public Task<long> CountByMallIdsAsync(IReadOnlyList<long> mallIds)
        {
            var filter = Filter.In(nameof(CatSendCouponRecord.MallID), mallIds);
            return base.CountAsync(filter, 0, 0, null, ReadPreference.Primary);
        }

        /// <summary>
        /// 取一批源商场记录（走 MallID 索引，不排序；每批迁移后集合收缩，故不需要游标）。
        /// </summary>
        /// <param name="mallIds">源商场ID列表</param>
        /// <param name="excludeIds">冲突无法迁移、需显式排除的ID，避免同一批反复命中</param>
        /// <param name="limit">每批数量</param>
        public async Task<List<RefreshItem<long>>> GetBatchAsync(IReadOnlyList<long> mallIds, IReadOnlyCollection<long> excludeIds, int limit)
        {
            var filter = Filter.In(nameof(CatSendCouponRecord.MallID), mallIds);
            if (excludeIds.Count > 0)
            {
                filter = filter & Filter.Nin(nameof(CatSendCouponRecord.ID), excludeIds);
            }

            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);
            var list = await base.GetListAsync(filter, projection, (SortDefinition<CatSendCouponRecord>)null!, limit, 0, null, ReadPreference.Primary);
            return list.Select(x => new RefreshItem<long> { Id = x.ID, MallId = x.MallID }).ToList();
        }

        /// <summary>
        /// 按ID批量迁移商场ID（仅迁移源商场的记录，w1写级别），返回实际迁移条数
        /// </summary>
        public async Task<long> UpdateMallIdByIdsAsync(List<long> ids, IReadOnlyList<long> sourceMallIds, long targetMallId)
        {
            var filter = Filter.In(nameof(CatSendCouponRecord.ID), ids) & Filter.In(nameof(CatSendCouponRecord.MallID), sourceMallIds);
            var update = Update.Set(nameof(CatSendCouponRecord.MallID), targetMallId);
            var result = await base.UpdateManyAsync(filter, update, false, WriteConcern.W1);
            return result.ModifiedCount;
        }
    }
}
