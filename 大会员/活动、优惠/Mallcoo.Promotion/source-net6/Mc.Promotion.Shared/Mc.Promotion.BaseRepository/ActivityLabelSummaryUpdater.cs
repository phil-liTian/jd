using MongoDB.Bson;
using MongoDB.Driver;

namespace Mc.Promotion.BaseRepository
{
    /// <summary>在活动更新的事务中同步用户身份计数。</summary>
    public static class ActivityLabelSummaryUpdater
    {
    public const string SummaryCollectionName = "ActivityLabelSummary";

    /// <summary>活动文档中用户身份字段的位置，与两仓活动实体的 UserIdentityList 一致。</summary>
    public const string IdentityPath = "UserIdentityList";

        private static readonly TransactionOptions Transaction = new TransactionOptions(
            readConcern: ReadConcern.Snapshot, readPreference: ReadPreference.Primary, writeConcern: WriteConcern.WMajority);

        public static async Task<TResult> UpdateActivityAsync<TEntity, TSummary, TResult>(IMongoCollection<TEntity> activities,
            IMongoCollection<TSummary> summaries, long activityId, FilterDefinition<TEntity> filter, bool writesLabels,
            Func<IClientSessionHandle, FilterDefinition<TEntity>, CancellationToken, Task<TResult>> update,
            Func<TResult, bool> matched)
        {
            if (!writesLabels)
            {
                // 和写入一起判断，避免另一个请求刚添加身份又被覆盖时漏减计数。
                FilterDefinition<TEntity> noLabels = new BsonDocument("$nor", new BsonArray
                {
                    new BsonDocument(IdentityPath, new BsonRegularExpression(@"\S"))
                });
                var direct = await update(null, filter & noLabels, CancellationToken.None);
                if (matched(direct))
                {
                    return direct;
                }
            }

            // MP 和 MPAPI 的活动实体不同，从同一活动文档投影身份和状态。
            var source = activities.Database.GetCollection<BsonDocument>(activities.CollectionNamespace.CollectionName);
            var eligible = new BsonDocument
            {
                { "_id", activityId },
                { "MallID", new BsonDocument("$gt", 0) },
                { "UsedForType", 1 }, // 活动
                { "Status", 1 }, // 启用
                { "NotShowInList", false }
            };
            using var session = await activities.Database.Client.StartSessionAsync();
            return await session.WithTransactionAsync(async (transaction, token) =>
            {
                var before = await ReadTitlesAsync(source, transaction, eligible, token);
                var result = await update(transaction, filter, token);
                if (!matched(result))
                {
                    return result;
                }
                var after = await ReadTitlesAsync(source, transaction, eligible, token);
                if (before.MallId == after.MallId)
                {
                    await UpdateCountsAsync(summaries, transaction, before.MallId, before.Titles, after.Titles, token);
                }
                else
                {
                    await UpdateCountsAsync(summaries, transaction, before.MallId, before.Titles, Array.Empty<string>(), token);
                    await UpdateCountsAsync(summaries, transaction, after.MallId, Array.Empty<string>(), after.Titles, token);
                }
                return result;
            }, Transaction);
        }

        private static async Task UpdateCountsAsync<TSummary>(IMongoCollection<TSummary> summaries, IClientSessionHandle session,
            long mallId, string[] before, string[] after, CancellationToken token)
        {
            var filters = Builders<TSummary>.Filter;
            var updates = Builders<TSummary>.Update;
            foreach (var delta in GetDeltas(before, after).OrderBy(x => x.Key, StringComparer.Ordinal))
            {
                var key = filters.Eq("MallID", mallId) & filters.Eq("Title", delta.Key);
                var filter = delta.Value < 0 ? key & filters.Gt("ActivityCount", 0L) : key;
                var count = await summaries.UpdateOneAsync(session, filter, updates.Inc("ActivityCount", (long)delta.Value),
                    new UpdateOptions { IsUpsert = delta.Value > 0 }, token);
                if (delta.Value < 0 && count.MatchedCount == 0)
                {
                    await summaries.UpdateOneAsync(session, key, updates.Set("ActivityCount", 0L),
                        new UpdateOptions { IsUpsert = true }, token);
                }
            }
        }

        private static async Task<(long MallId, string[] Titles)> ReadTitlesAsync(IMongoCollection<BsonDocument> source,
            IClientSessionHandle session, BsonDocument eligible, CancellationToken token)
        {
            var activity = await source.Find(session, eligible)
                .Project(Builders<BsonDocument>.Projection.Include("MallID").Include(IdentityPath).Exclude("_id"))
                .FirstOrDefaultAsync(token);
            if (activity == null || !activity.TryGetValue(IdentityPath, out var identities) || !identities.IsBsonArray)
            {
                return (0, Array.Empty<string>());
            }

            var titles = identities.AsBsonArray
                .Where(identity => identity.IsString)
                .Select(identity => identity.AsString)
                .ToArray();
            return (activity["MallID"].ToInt64(), titles);
        }

        private static Dictionary<string, int> GetDeltas(IEnumerable<string> before, IEnumerable<string> after)
        {
            var previous = new HashSet<string>(before.Where(x => !string.IsNullOrWhiteSpace(x)), StringComparer.Ordinal);
            var current = new HashSet<string>(after.Where(x => !string.IsNullOrWhiteSpace(x)), StringComparer.Ordinal);
            var deltas = previous.Except(current).ToDictionary(x => x, _ => -1, StringComparer.Ordinal);
            foreach (var title in current.Except(previous))
            {
                deltas.Add(title, 1);
            }
            return deltas;
        }
    }
}
