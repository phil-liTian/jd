using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;
using Repository.IEntity;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>唯一索引冲突合并的目标行定位方式。</summary>
    public enum CountMergeKeyKind
    {
        /// <summary>统计表：唯一键为 Only（首段 MallID）。</summary>
        StatisticsOnly = 0,

        /// <summary>EDGetCouponRecord：唯一键为 MallID + PICMID + GetTimeCount。</summary>
        EDGetCouponRecord = 1,

        /// <summary>核销统计表：唯一键为 Only，且除 Count 外还要累加 CancelCount。</summary>
        VerifyStatisticsOnly = 2
    }

    /// <summary>
    /// 第四轮：第一轮因唯一索引冲突没迁成的行，把源行 Count 累加到同唯一键的目标行，再删除源行。
    /// 数据量极小（≤1000），逐条处理不并发。
    /// </summary>
    public class CountMergeRefreshRepository<TEntity> : RefreshRepositoryBase<TEntity, string, CountMergeRefreshItem>
        where TEntity : class, IEntity<string>, new()
    {
        private readonly CountMergeKeyKind _keyKind;

        public CountMergeRefreshRepository(string connectionString, string dbName, CountMergeKeyKind keyKind)
            : base(connectionString, dbName, KeyKind.ObjectIdString)
        {
            _keyKind = keyKind;
            Mode = RefreshMode.MallIdIndex;
        }

        public override RefreshMode Mode { get; }

        protected override ProjectionDefinition<TEntity> FieldsProjection =>
            Builders<TEntity>.Projection.Include("_id").Include("MallID")
                .Include("Only").Include("PICMID").Include("GetTimeCount")
                .Include("Count").Include("CancelCount");

        public override int CountTodo(List<CountMergeRefreshItem> batch, IReadOnlyList<long> sourceMallIds)
            => batch.Count(x => sourceMallIds.Contains(x.MallID));

        public override async Task<ApplyResult> ApplyBatchAsync(List<CountMergeRefreshItem> batch,
            IReadOnlyList<long> sourceMallIds, long targetMallId, string targetMallName, string targetMallLogo)
        {
            var result = ApplyResult.Empty;
            var collection = GetCollection(ReadPreference.Primary);

            foreach (var item in batch)
            {
                if (!sourceMallIds.Contains(item.MallID)) continue;

                try
                {
                    var targetFilter = BuildTargetFilter(item, targetMallId);
                    if (targetFilter == null)
                    {
                        result = result.Merge(ApplyResult.Fail(item.ID, $"_id={item.ID}: Only 为空，无法定位目标行"));
                        continue;
                    }

                    // 同一行不能被自己匹配到（Only 为空等异常数据）
                    targetFilter &= Builders<TEntity>.Filter.Ne("_id", ToBson(item.ID));

                    var target = await collection.Find(targetFilter).Limit(1).FirstOrDefaultAsync();
                    if (target == null)
                    {
                        result = result.Merge(ApplyResult.Fail(item.ID, $"_id={item.ID}: 未找到目标行（{DescribeKey(item)}）"));
                        continue;
                    }

                    var targetId = Builders<TEntity>.Filter.Eq("_id", ToBson(target.ID));
                    var added = false;
                    try
                    {
                        await UpdateOneAsync(targetId, BuildIncrement(item, 1), false, WriteConcern.W1);
                        added = true;

                        var deleted = await collection.DeleteOneAsync(Builders<TEntity>.Filter.Eq("_id", ToBson(item.ID)));
                        if (deleted.DeletedCount == 0)
                            throw new InvalidOperationException("源行已不存在");

                        result = result.Merge(ApplyResult.Ok(1));
                    }
                    catch (Exception ex)
                    {
                        // 删源失败时回滚累加，避免源行仍在却被重复计数
                        if (added)
                        {
                            try
                            {
                                await UpdateOneAsync(targetId, BuildIncrement(item, -1), false, WriteConcern.W1);
                            }
                            catch
                            {
                                // 回滚也失败只能保留错误明细，人工核对
                            }
                        }
                        result = result.Merge(ApplyResult.Fail(item.ID, $"_id={item.ID}: {ex.Message}"));
                    }
                }
                catch (Exception ex)
                {
                    result = result.Merge(ApplyResult.Fail(item.ID, $"_id={item.ID}: {ex.Message}"));
                }
            }

            return result;
        }

        /// <summary>累加/回滚目标行；核销统计表把 CancelCount 一并累加。</summary>
        private UpdateDefinition<TEntity> BuildIncrement(CountMergeRefreshItem item, int sign)
        {
            var update = Builders<TEntity>.Update.Inc("Count", sign * item.Count);
            if (_keyKind == CountMergeKeyKind.VerifyStatisticsOnly)
                update = update.Inc("CancelCount", sign * item.CancelCount);
            return update;
        }

        /// <summary>按唯一索引拼目标行过滤条件；统计表 Only 为空时返回 null。</summary>
        private FilterDefinition<TEntity> BuildTargetFilter(CountMergeRefreshItem item, long targetMallId)
        {
            if (_keyKind == CountMergeKeyKind.EDGetCouponRecord)
            {
                return Builders<TEntity>.Filter.Eq("MallID", targetMallId)
                    & Builders<TEntity>.Filter.Eq("PICMID", item.PICMID)
                    & Builders<TEntity>.Filter.Eq("GetTimeCount", item.GetTimeCount);
            }

            if (string.IsNullOrEmpty(item.Only)) return null;
            return Builders<TEntity>.Filter.Eq("Only",
                StatisticsRefreshRepository<TEntity>.RecomputeOnly(item.Only, targetMallId));
        }

        private static string DescribeKey(CountMergeRefreshItem item)
            => string.IsNullOrEmpty(item.Only)
                ? $"PICMID={item.PICMID}, GetTimeCount={item.GetTimeCount}"
                : $"Only={item.Only}";
    }
}
