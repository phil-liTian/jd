using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using MongoDB.Bson;
using MongoDB.Driver;
using Repository.IEntity;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>
    /// 刷数据仓储基类：连接/库、_id 游标分页、批量更新与唯一索引冲突降级。
    /// 只读主库（ReadPreference.Primary）、写 W1。
    /// </summary>
    public abstract class RefreshRepositoryBase<TEntity, TKey, TItem>
        : MongoBaseRepository<TEntity, TKey>, IRefreshRepository<TKey, TItem>
        where TEntity : class, IEntity<TKey>, new()
        where TItem : class, IRefreshItem<TKey>
    {
        private static readonly FieldDefinition<TEntity> IdField = "_id";

        protected readonly KeyKind KeyKind;

        protected RefreshRepositoryBase(string connectionString, string dbName, KeyKind keyKind)
            : base(connectionString, dbName)
        {
            KeyKind = keyKind;
        }

        /// <summary>推进方式，默认 _id 游标；MallID 索引消费模式由子类重写。</summary>
        public virtual RefreshMode Mode => RefreshMode.Cursor;

        /// <summary>分页投影字段（BSON 元素名），子类可扩展。</summary>
        protected virtual ProjectionDefinition<TEntity> FieldsProjection
            => Builders<TEntity>.Projection.Include("_id").Include("MallID");

        /// <summary>本批中需要处理的记录数。</summary>
        public abstract int CountTodo(List<TItem> batch, IReadOnlyList<long> sourceMallIds);

        /// <summary>应用一批更新，返回迁移数与失败明细（冲突降级在内部处理）。</summary>
        public abstract Task<ApplyResult> ApplyBatchAsync(List<TItem> batch, IReadOnlyList<long> sourceMallIds,
            long targetMallId, string targetMallName, string targetMallLogo);

        /// <summary>按 _id 降序游标取一批（投影 FieldsProjection）。子类可覆写改从其它数据源取。</summary>
        public virtual async Task<List<TItem>> GetBatchAsync(IReadOnlyList<long> sourceMallIds, string lastId, string startId, string endId, int pageSize)
        {
            var filter = Builders<TEntity>.Filter.Empty;
            if (!string.IsNullOrEmpty(startId))
                filter &= Builders<TEntity>.Filter.Gte("_id", ToBson(startId));
            if (!string.IsNullOrEmpty(endId))
                filter &= Builders<TEntity>.Filter.Lte("_id", ToBson(endId));
            if (!string.IsNullOrEmpty(lastId))
                filter &= Builders<TEntity>.Filter.Lt("_id", ToBson(lastId));

            return await GetCollection(ReadPreference.Primary)
                .Find(filter)
                .Sort(Builders<TEntity>.Sort.Descending(IdField))
                .Limit(pageSize)
                .Project<TItem>(FieldsProjection)
                .ToListAsync();
        }

        /// <summary>
        /// MallID 索引消费式取一批：find({MallID:{$in:源列表}}) 不带排序，取段首 limit 条（走 MallID 索引）。
        /// 处理成功后这些文档 MallID 变为目标，自动离开源段，循环直至段空。
        /// excludedIdStrings 为已失败主键，需排除以免死循环。
        /// </summary>
        public async Task<List<TItem>> GetBatchByMallAsync(IReadOnlyList<long> sourceMallIds, int pageSize,
            IReadOnlyCollection<string> excludedIdStrings)
        {
            var filter = Builders<TEntity>.Filter.In("MallID", sourceMallIds);
            if (excludedIdStrings != null && excludedIdStrings.Count > 0)
                filter &= Builders<TEntity>.Filter.Nin("_id", excludedIdStrings.Select(ToBson).ToArray());

            return await GetCollection(ReadPreference.Primary)
                .Find(filter)
                .Limit(pageSize)
                .Project<TItem>(FieldsProjection)
                .ToListAsync();
        }

        /// <summary>取全表 _id 上下界（字符串形式），用于区间覆盖校验。</summary>
        public async Task<(string Min, string Max)> GetIdBoundsAsync()
        {
            var col = GetCollection(ReadPreference.Primary);
            var proj = Builders<TEntity>.Projection.Include("_id");
            var minDoc = await col.Find(Builders<TEntity>.Filter.Empty)
                .Sort(Builders<TEntity>.Sort.Ascending(IdField)).Limit(1).Project<BsonDocument>(proj).FirstOrDefaultAsync();
            var maxDoc = await col.Find(Builders<TEntity>.Filter.Empty)
                .Sort(Builders<TEntity>.Sort.Descending(IdField)).Limit(1).Project<BsonDocument>(proj).FirstOrDefaultAsync();
            return (minDoc?["_id"]?.ToString(), maxDoc?["_id"]?.ToString());
        }

        protected BsonValue ToBson(string id)
        {
            if (string.IsNullOrEmpty(id)) return BsonNull.Value;
            switch (KeyKind)
            {
                case KeyKind.Int64:
                    return BsonValue.Create(long.Parse(id));
                case KeyKind.ObjectIdString:
                    return BsonValue.Create(ObjectId.Parse(id));
                default:
                    return BsonValue.Create(id);
            }
        }

        protected static string ToIdString(TKey id) => id?.ToString();

        protected static bool IsDuplicateKey(Exception ex) => MongoErrors.IsDuplicateKey(ex);

        /// <summary>
        /// 按 _id 集合批量更新；命中唯一索引冲突(11000)时降级为逐条更新并返回失败明细。
        /// 非冲突异常不降级，直接抛出（由处理器判该表 Failed）。
        /// </summary>
        protected async Task<ApplyResult> UpdateManyByIdsAsync(List<TKey> ids, UpdateDefinition<TEntity> update,
            FilterDefinition<TEntity> extraFilter = null)
        {
            if (ids == null || ids.Count == 0) return ApplyResult.Empty;

            var filter = Builders<TEntity>.Filter.In("_id", ids.Select(x => ToBson(x?.ToString())).ToArray());
            if (extraFilter != null) filter &= extraFilter;

            try
            {
                var r = await UpdateManyAsync(filter, update, false, WriteConcern.W1);
                return ApplyResult.Ok(r?.ModifiedCount ?? 0, Math.Max(0, ids.Count - (r?.MatchedCount ?? 0)));
            }
            catch (Exception ex) when (IsDuplicateKey(ex))
            {
                long updated = 0, matched = 0;
                var errors = new List<string>();
                var failedIds = new List<string>();
                foreach (var id in ids)
                {
                    var one = Builders<TEntity>.Filter.Eq("_id", ToBson(ToIdString(id)));
                    if (extraFilter != null) one &= extraFilter;
                    try
                    {
                        var r = await UpdateOneAsync(one, update, false, WriteConcern.W1);
                        updated += r?.ModifiedCount ?? 0;
                        matched += r?.MatchedCount ?? 0;
                    }
                    catch (Exception e)
                    {
                        failedIds.Add(ToIdString(id));
                        errors.Add($"_id={ToIdString(id)}: {e.Message}");
                    }
                }
                return new ApplyResult(updated, errors.Count, errors, failedIds, Math.Max(0, ids.Count - matched));
            }
        }

        /// <summary>
        /// 单条按 _id 更新；冲突(11000)记为失败，不抛出；其它异常抛出。
        /// Mongo 未命中（MatchedCount=0，如来自 Doris 并入历史表的记录）不算失败，记入 Missing。
        /// </summary>
        protected async Task<ApplyResult> UpdateOneByIdAsync(TKey id, UpdateDefinition<TEntity> update,
            FilterDefinition<TEntity> extraFilter = null)
        {
            var filter = Builders<TEntity>.Filter.Eq("_id", ToBson(ToIdString(id)));
            if (extraFilter != null) filter &= extraFilter;
            try
            {
                var r = await UpdateOneAsync(filter, update, false, WriteConcern.W1);
                long matched = r?.MatchedCount ?? 0;
                return ApplyResult.Ok(r?.ModifiedCount ?? 0, matched == 0 ? 1 : 0);
            }
            catch (Exception ex) when (IsDuplicateKey(ex))
            {
                return ApplyResult.Fail(ToIdString(id), $"_id={ToIdString(id)}: duplicate key");
            }
        }

        protected static UpdateDefinition<TEntity> Combine(params UpdateDefinition<TEntity>[] updates)
            => Builders<TEntity>.Update.Combine(updates);
    }
}
