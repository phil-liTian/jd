using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.Info;
using MongoDB.Driver;
using MySqlConnector;
using Repository.IEntity;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>
    /// CardVoucherInfo 的查询匹配字段。三轮分别按 MallID / OperatorMallID / JoinMallIDList 命中。
    /// MallID 轮走 Mongo（集合有 MallID 索引），OperatorMallID 轮走 Doris（Mongo 无该字段索引）。
    /// </summary>
    public enum CardVoucherInfoMatch
    {
        /// <summary>MallID ∈ 源集合（主力，覆盖多数记录；走 Mongo 的 MallID 索引消费式）。</summary>
        MallId = 0,

        /// <summary>OperatorMallID ∈ 源集合（Mongo 无索引，走 Doris 单字段查询）。</summary>
        OperatorMallId = 1,

        /// <summary>
        /// 临时轮：JoinMallIDList 含任一源商场、但 MallID 已不是源（MallID 轮处理过的行）。
        /// 数组字段无索引，Doris 按 array_contains 全表扫，id 升序游标分页。
        /// </summary>
        JoinMallIdList = 2
    }

    /// <summary>
    /// 券信息：改 MallID+MallName、OperatorMallID+OperatorMallName、JoinMallIDList 元素。
    /// MallID 轮走 Mongo 的 MallID 索引消费式（find({MallID:{$in:源集合}})），更新后行自动离开源段；
    /// OperatorMallID 在 Mongo 无索引，该轮仍走 Doris（数据由 MongoDB 同步而来，按 OperatorMallID
    /// 单字段 IN 查 + _id 降序游标）。Doris 两轮不区分冷热来源，每个 ID 分别更新热表与冷表，
    /// OperatorMallID 轮只改操作商场 ID/名称，JoinMallIDList 轮只改适用商场列表。
    /// MallID 轮仍按 TEntity 决定 Mongo 集合，并保留三个字段组的更新。
    /// Doris 两轮只有冷热表都不存在该 ID 才计为「未命中」，不算失败。
    /// </summary>
    public class CardVoucherInfoRefreshRepository<TEntity>
        : RefreshRepositoryBase<TEntity, long, CardVoucherInfoRefreshItem>
        where TEntity : class, IEntity<long>, new()
    {
        private const string TableName = "`cardvoucherinfo`";

        /// <summary>批内并发更新条数（更新逐条往返、IO 等待型；想更快可调到 8~16，注意 Mongo 主库压力）。</summary>
        private readonly int _updateConcurrency;

        /// <summary>Doris 两轮额外更新冷表；MallID 轮仅更新当前实体对应的集合。</summary>
        private readonly IMongoCollection<TEntity> _historyCollection;

        private readonly string _dorisConnectionString;
        private readonly CardVoucherInfoMatch _match;

        public CardVoucherInfoRefreshRepository(string connectionString, string dbName, string dorisConnectionString,
            CardVoucherInfoMatch match = CardVoucherInfoMatch.MallId, int updateConcurrency = 1)
            : base(connectionString, dbName, KeyKind.Int64)
        {
            _dorisConnectionString = dorisConnectionString;
            _match = match;
            _updateConcurrency = updateConcurrency < 1 ? 1 : updateConcurrency;
            if (match != CardVoucherInfoMatch.MallId)
                _historyCollection = GetCollection(ReadPreference.Primary).Database
                    .GetCollection<TEntity>(nameof(CardVoucherInfo_history)).WithWriteConcern(WriteConcern.W1);
        }

        /// <summary>MallID 轮走 Mongo 索引消费式；OperatorMallID 轮仍走 Doris（_id 游标分页）。</summary>
        public override RefreshMode Mode => _match == CardVoucherInfoMatch.MallId
            ? RefreshMode.MallIdIndex
            : RefreshMode.Cursor;

        /// <summary>Mongo 消费式取批的投影字段（Doris 取批自带列清单，不用这里）。</summary>
        protected override ProjectionDefinition<TEntity> FieldsProjection
            => Builders<TEntity>.Projection.Include("_id").Include("MallID").Include("OperatorMallID")
                .Include("JoinMallIDList").Include("CouponCenterRuleID");

        /// <summary>按 _match 字段构造 WHERE 条件（单字段 IN 源集合，保持走索引）。</summary>
        private string WhereClause(IReadOnlyList<long> sourceMallIds)
        {
            switch (_match)
            {
                case CardVoucherInfoMatch.OperatorMallId:
                    return "OperatorMallID IN @SourceMallIds";
                case CardVoucherInfoMatch.JoinMallIdList:
                    // 临时轮：数组无索引，靠 array_contains 扫；排除 MallID 仍是源的行（MallID 轮已处理）
                    return "(" + string.Join(" OR ", sourceMallIds.Select(x => $"array_contains(joinmallidlist, {x})"))
                           + ") AND mallid NOT IN (" + string.Join(", ", sourceMallIds) + ")";
                default:
                    return "MallID IN @SourceMallIds";
            }
        }

        /// <summary>
        /// 仅 OperatorMallID / JoinMallIDList 轮使用：从 Doris 按源商场集合取一批，按 id 游标分页。
        /// 表十几亿行，单字段 IN 查以保证性能；MallID 轮走 Mongo，不经过这里。
        /// </summary>
        public override async Task<List<CardVoucherInfoRefreshItem>> GetBatchAsync(
            IReadOnlyList<long> sourceMallIds, string lastId, string startId, string endId, int pageSize)
        {
            // 临时轮（JoinMallIDList）按用户给的 SQL 走 id 升序；其余轮保持 id 降序
            var ascending = _match == CardVoucherInfoMatch.JoinMallIdList;
            var sql = new StringBuilder();
            sql.Append("SELECT id, MallID, OperatorMallID, JoinMallIDList, CouponCenterRuleID FROM ").Append(TableName);
            // Doris 统一查询冷热数据，更新时分别尝试两个 Mongo 集合。
            sql.Append(" WHERE ").Append(WhereClause(sourceMallIds));
            if (!string.IsNullOrEmpty(lastId))
                sql.Append(ascending ? " AND id > " : " AND id < ").Append(long.Parse(lastId));
            sql.Append(ascending ? " ORDER BY id ASC LIMIT " : " ORDER BY id DESC LIMIT ").Append(pageSize);

            using (var con = new MySqlConnection(_dorisConnectionString))
            {
                await con.OpenAsync();
                con.ChangeDatabase(con.Database);
                var rows = await con.QueryAsync<CardVoucherInfoRefreshItem>(sql.ToString(),
                    new { SourceMallIds = sourceMallIds });
                return rows.AsList();
            }
        }

        public override int CountTodo(List<CardVoucherInfoRefreshItem> batch, IReadOnlyList<long> sourceMallIds)
        {
            var count = 0;
            foreach (var x in batch)
            {
                if ((_match == CardVoucherInfoMatch.MallId && sourceMallIds.Contains(x.MallID))
                    || (_match != CardVoucherInfoMatch.JoinMallIdList && sourceMallIds.Contains(x.OperatorMallID))
                    || (_match != CardVoucherInfoMatch.OperatorMallId
                        && x.JoinMallIDList != null && x.JoinMallIDList.Any(sourceMallIds.Contains)))
                    count++;
            }
            return count;
        }

        public override async Task<ApplyResult> ApplyBatchAsync(List<CardVoucherInfoRefreshItem> batch,
            IReadOnlyList<long> sourceMallIds, long targetMallId, string targetMallName, string targetMallLogo)
        {
            // 批内并发：每条仍是独立的 UpdateOne（语义、幂等、强杀安全不变），只是不再一条条排队等往返
            using (var gate = new SemaphoreSlim(_updateConcurrency))
            {
                var tasks = new List<Task<ApplyResult>>(batch.Count);
                foreach (var item in batch)
                    tasks.Add(ApplyOneAsync(gate, item, sourceMallIds, targetMallId, targetMallName, targetMallLogo));

                var results = await Task.WhenAll(tasks);
                var result = ApplyResult.Empty;
                foreach (var r in results)
                    result = result.Merge(r);
                return result;
            }
        }

        private async Task<ApplyResult> ApplyOneAsync(SemaphoreSlim gate, CardVoucherInfoRefreshItem item,
            IReadOnlyList<long> sourceMallIds, long targetMallId, string targetMallName, string targetMallLogo)
        {
            await gate.WaitAsync();
            try
            {
                var updates = new List<UpdateDefinition<TEntity>>();
                var modified = false;

                if (_match == CardVoucherInfoMatch.MallId && sourceMallIds.Contains(item.MallID))
                {
                    updates.Add(Builders<TEntity>.Update.Set("MallID", targetMallId));
                    if (!string.IsNullOrEmpty(targetMallName))
                        updates.Add(Builders<TEntity>.Update.Set("MallName", targetMallName));
                    modified = true;
                }

                if (_match != CardVoucherInfoMatch.JoinMallIdList && sourceMallIds.Contains(item.OperatorMallID))
                {
                    updates.Add(Builders<TEntity>.Update.Set("OperatorMallID", targetMallId));
                    if (!string.IsNullOrEmpty(targetMallName))
                        updates.Add(Builders<TEntity>.Update.Set("OperatorMallName", targetMallName));
                    modified = true;
                }

                if (_match != CardVoucherInfoMatch.OperatorMallId
                    && item.JoinMallIDList != null && item.JoinMallIDList.Any(sourceMallIds.Contains))
                {
                    // 多源都映射到同一目标后去重，避免列表出现重复的目标商场 ID
                    var list = item.JoinMallIDList.Select(x => sourceMallIds.Contains(x) ? targetMallId : x).Distinct().ToList();
                    updates.Add(Builders<TEntity>.Update.Set("JoinMallIDList", list));
                    modified = true;
                }

                if (!modified)
                    return ApplyResult.Empty;

                var update = Builders<TEntity>.Update.Combine(updates);
                var result = await UpdateOneByIdAsync(item.ID, update);
                if (_historyCollection == null) return result;

                // 两次写都完成后才返回处理器推进游标；任一普通异常向外抛出。
                var historyResult = await UpdateHistoryByIdAsync(item.ID, update);
                var merged = result.Merge(historyResult);
                return new ApplyResult(merged.Updated, merged.Failed, merged.Errors, merged.FailedIds,
                    result.Missing > 0 && historyResult.Missing > 0 ? 1 : 0);
            }
            finally
            {
                gate.Release();
            }
        }

        private async Task<ApplyResult> UpdateHistoryByIdAsync(long id, UpdateDefinition<TEntity> update)
        {
            try
            {
                var result = await _historyCollection.UpdateOneAsync(Builders<TEntity>.Filter.Eq("_id", id),
                    update, new UpdateOptions { IsUpsert = false });
                return ApplyResult.Ok(result.ModifiedCount, result.MatchedCount == 0 ? 1 : 0);
            }
            catch (System.Exception ex) when (IsDuplicateKey(ex))
            {
                return ApplyResult.Fail(id.ToString(), $"CardVoucherInfo_history _id={id}: duplicate key");
            }
        }
    }
}
