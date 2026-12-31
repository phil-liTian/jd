using Mc.CatCoupon.Entity;
using Mc.CatCoupon.RefreshData.Service;
using Mc.CatCoupon.Util;
using MongoDB.Driver;

namespace Mc.CatCoupon.RefreshData.Repository
{
    /// <summary>
    /// 发券规则配置表(CatSendCoupon)商场迁移刷新仓储（有小数据量，按MallID索引查询）。
    /// 迁移时额外处理：把券领取限制里配置的源商场会员卡级ID替换为目标商场的会员卡级ID。
    /// </summary>
    public class CatSendCouponRefreshRepository : RefreshDataRepositoryBase<CatSendCoupon, long>
    {
        /// <summary>
        /// 统计源商场在ID区间内的待迁移数量（走主库）
        /// </summary>
        public Task<long> CountByMallIdsAsync(IReadOnlyList<long> mallIds, string? startId, string? endId)
        {
            var filter = Filter.In(nameof(CatSendCoupon.MallID), mallIds);
            if (!string.IsNullOrEmpty(startId))
            {
                filter = filter & Filter.Gte(nameof(CatSendCoupon.ID), long.Parse(startId));
            }
            if (!string.IsNullOrEmpty(endId))
            {
                filter = filter & Filter.Lte(nameof(CatSendCoupon.ID), long.Parse(endId));
            }
            return base.CountAsync(filter, 0, 0, null, ReadPreference.Primary);
        }

        /// <summary>
        /// 按MallID + ID区间 + 主键降序游标分页取一批记录（先取最新数据，走主库）
        /// </summary>
        /// <param name="mallIds">源商场ID列表</param>
        /// <param name="startId">区间起始ID（含，可空）</param>
        /// <param name="endId">区间结束ID（含，可空）</param>
        /// <param name="lastId">上一批的最小主键，null表示从区间上限开始</param>
        /// <param name="limit">每批数量</param>
        public async Task<List<RefreshItem<long>>> GetBatchAsync(IReadOnlyList<long> mallIds, string? startId, string? endId, string? lastId, int limit)
        {
            var filter = Filter.In(nameof(CatSendCoupon.MallID), mallIds);
            if (!string.IsNullOrEmpty(startId))
            {
                filter = filter & Filter.Gte(nameof(CatSendCoupon.ID), long.Parse(startId));
            }
            if (!string.IsNullOrEmpty(endId))
            {
                filter = filter & Filter.Lte(nameof(CatSendCoupon.ID), long.Parse(endId));
            }
            if (!string.IsNullOrEmpty(lastId))
            {
                filter = filter & Filter.Lt(nameof(CatSendCoupon.ID), long.Parse(lastId));
            }

            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);
            var list = await base.GetListAsync(filter, projection, Sort.Descending(nameof(CatSendCoupon.ID)), limit, 0, null, ReadPreference.Primary);
            return list.Select(x => new RefreshItem<long> { Id = x.ID, MallId = x.MallID }).ToList();
        }

        /// <summary>
        /// 按ID批量迁移商场ID（仅迁移源商场的记录，w1写级别），返回实际迁移条数。
        /// 配置了会员卡级映射时，先把记录领取限制里的源商场卡级ID替换为目标商场卡级ID再更新；
        /// 未配置映射的卡级ID保持原值并输出告警。
        /// </summary>
        /// <param name="ids">本批待迁移的记录ID</param>
        /// <param name="sourceMallIds">源商场ID列表</param>
        /// <param name="targetMallId">目标商场ID</param>
        /// <param name="memberCardLevelMapping">会员卡级ID映射：源商场ID -> 源卡级ID -> 目标卡级ID（为空表示不替换卡级ID）</param>
        public async Task<long> UpdateMallIdByIdsAsync(List<long> ids, IReadOnlyList<long> sourceMallIds, long targetMallId,
            Dictionary<long, Dictionary<long, long>>? memberCardLevelMapping)
        {
            if (memberCardLevelMapping == null || memberCardLevelMapping.Count == 0)
            {
                return await UpdateMallIdBatchAsync(ids, sourceMallIds, targetMallId);
            }

            // 先查出本批记录当前的领取限制配置（走主库，投影只取需要的字段）
            var inspectFilter = Filter.In(nameof(CatSendCoupon.ID), ids) & Filter.In(nameof(CatSendCoupon.MallID), sourceMallIds);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.CouponReceiveLimit);
            var records = await base.GetListAsync(inspectFilter, projection, (SortDefinition<CatSendCoupon>)null!, ids.Count, 0, null, ReadPreference.Primary);

            long updated = 0;
            var plainIds = new List<long>();
            foreach (var record in records)
            {
                var levelIds = record.CouponReceiveLimit?.MermberCardLevelIds;
                if (levelIds == null || levelIds.Count == 0
                    || !memberCardLevelMapping.TryGetValue(record.MallID, out var levelMapping))
                {
                    plainIds.Add(record.ID);
                    continue;
                }

                // 逐项替换卡级ID；未配置映射的保持原值并告警
                var (mapped, unmapped) = MapLevelIds(levelIds, levelMapping);
                if (unmapped.Count > 0)
                {
                    Log.Warn("[{0}] ID={1}（源商场[{2}]）领取限制中的会员卡级ID未配置映射，保持原值：{3}",
                        nameof(CatSendCoupon), record.ID, record.MallID, string.Join(",", unmapped));
                }

                if (mapped.SequenceEqual(levelIds))
                {
                    plainIds.Add(record.ID);
                    continue;
                }

                // 卡级ID有替换：单条更新（此类记录很少），过滤同时校验ID与源商场，避免并发下误更新
                var filter = Filter.Eq(nameof(CatSendCoupon.ID), record.ID) & Filter.Eq(nameof(CatSendCoupon.MallID), record.MallID);
                var update = Update.Set(nameof(CatSendCoupon.MallID), targetMallId)
                    .Set($"{nameof(CatSendCoupon.CouponReceiveLimit)}.{nameof(CouponReceiveLimitEntity.MermberCardLevelIds)}", mapped);
                var result = await base.UpdateOneAsync(filter, update, false, WriteConcern.W1);
                updated += result.ModifiedCount;
            }

            if (plainIds.Count > 0)
            {
                updated += await UpdateMallIdBatchAsync(plainIds, sourceMallIds, targetMallId);
            }
            return updated;
        }

        /// <summary>
        /// 把卡级ID列表逐项替换为目标商场的卡级ID；未配置映射的保持原值并作为未映射项返回
        /// </summary>
        public static (List<long> Mapped, List<long> Unmapped) MapLevelIds(List<long> levelIds, Dictionary<long, long> levelMapping)
        {
            var mapped = new List<long>(levelIds.Count);
            var unmapped = new List<long>();
            foreach (var levelId in levelIds)
            {
                if (levelMapping.TryGetValue(levelId, out var targetLevelId))
                {
                    mapped.Add(targetLevelId);
                }
                else
                {
                    mapped.Add(levelId);
                    unmapped.Add(levelId);
                }
            }
            return (mapped, unmapped);
        }

        /// <summary>
        /// 按ID批量迁移商场ID（仅迁移源商场的记录，w1写级别），返回实际迁移条数
        /// </summary>
        private async Task<long> UpdateMallIdBatchAsync(List<long> ids, IReadOnlyList<long> sourceMallIds, long targetMallId)
        {
            var filter = Filter.In(nameof(CatSendCoupon.ID), ids) & Filter.In(nameof(CatSendCoupon.MallID), sourceMallIds);
            var update = Update.Set(nameof(CatSendCoupon.MallID), targetMallId);
            var result = await base.UpdateManyAsync(filter, update, false, WriteConcern.W1);
            return result.ModifiedCount;
        }
    }
}
