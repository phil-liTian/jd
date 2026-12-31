using Mc.CatCoupon.Entity;
using Mc.CatCoupon.RefreshData.Service;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Mc.CatCoupon.RefreshData.Repository
{
    /// <summary>
    /// 每日发放数量记录表(EDSendCountRecord)商场迁移刷新仓储（主键为ObjectId字符串）。
    /// MallID无索引，只能按主键区间全表游标分页，更新时再按MallID过滤。
    /// </summary>
    public class EDSendCountRecordRefreshRepository : RefreshDataRepositoryBase<EDSendCountRecord, string>
    {
        /// <summary>
        /// 按ID区间 + 主键降序游标分页取一批记录（全表扫描，先取最新数据，走主库），主键为ObjectId
        /// </summary>
        /// <param name="startId">区间起始ID（含，ObjectId字符串，可空）</param>
        /// <param name="endId">区间结束ID（含，ObjectId字符串，可空）</param>
        /// <param name="lastId">上一批的最小主键，null表示从区间上限开始</param>
        /// <param name="limit">每批数量</param>
        public async Task<List<RefreshItem<string>>> GetBatchAsync(string? startId, string? endId, string? lastId, int limit)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(startId))
            {
                filter = filter & Filter.Gte(nameof(EDSendCountRecord.ID), ObjectId.Parse(startId));
            }
            if (!string.IsNullOrEmpty(endId))
            {
                filter = filter & Filter.Lte(nameof(EDSendCountRecord.ID), ObjectId.Parse(endId));
            }
            if (!string.IsNullOrEmpty(lastId))
            {
                filter = filter & Filter.Lt(nameof(EDSendCountRecord.ID), ObjectId.Parse(lastId));
            }

            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);
            var list = await base.GetListAsync(filter, projection, Sort.Descending(nameof(EDSendCountRecord.ID)), limit, 0, null, ReadPreference.Primary);
            return list.Select(x => new RefreshItem<string> { Id = x.ID, MallId = x.MallID }).ToList();
        }

        /// <summary>
        /// 按ID批量迁移商场ID（仅迁移源商场的记录，w1写级别），返回实际迁移条数
        /// </summary>
        public async Task<long> UpdateMallIdByIdsAsync(List<string> ids, IReadOnlyList<long> sourceMallIds, long targetMallId)
        {
            var filter = Filter.In(nameof(EDSendCountRecord.ID), ids) & Filter.In(nameof(EDSendCountRecord.MallID), sourceMallIds);
            var update = Update.Set(nameof(EDSendCountRecord.MallID), targetMallId);
            var result = await base.UpdateManyAsync(filter, update, false, WriteConcern.W1);
            return result.ModifiedCount;
        }
    }
}
