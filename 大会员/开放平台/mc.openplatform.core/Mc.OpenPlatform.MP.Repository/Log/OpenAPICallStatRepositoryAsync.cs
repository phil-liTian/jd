using Mc.OpenPlatform.Entity.Log;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository
{
    /// <summary>
    /// 开放平台接口调用量。按小时整批覆盖，不在原次数上累加。
    /// </summary>
    public class OpenAPICallStatRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<OpenAPICallStat, string>
    {
        private const int BatchSize = 500;
        private static int _indexReady;

        /// <summary>
        /// 按小时范围分页查询。startHour、endHour 为 yyyyMMddHH，endExclusive 为 true 时不包含 endHour。
        /// </summary>
        public async Task<Tuple<List<OpenAPICallStat>, long, long>> GetPageAsync(string startHour, string endHour, bool endExclusive, string appId, string apiName, int pageIndex, int pageSize)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            if (pageSize < 1)
            {
                pageSize = 10;
            }
            if (pageSize > 100)
            {
                pageSize = 100;
            }

            var filter = Filter.Empty;
            if (!string.IsNullOrWhiteSpace(startHour))
            {
                filter &= Filter.Gte(nameof(OpenAPICallStat.StatHour), startHour);
            }
            if (!string.IsNullOrWhiteSpace(endHour))
            {
                filter &= endExclusive
                    ? Filter.Lt(nameof(OpenAPICallStat.StatHour), endHour)
                    : Filter.Lte(nameof(OpenAPICallStat.StatHour), endHour);
            }
            if (!string.IsNullOrWhiteSpace(appId))
            {
                filter &= Filter.Eq(nameof(OpenAPICallStat.AppID), appId.Trim());
            }
            if (!string.IsNullOrWhiteSpace(apiName))
            {
                filter &= Filter.Regex(nameof(OpenAPICallStat.APIName), new BsonRegularExpression(Regex.Escape(apiName.Trim()), "i"));
            }

            var count = await CountAsync(filter: filter);
            var list = await GetListAsync(
                filter: filter,
                sort: Sort.Descending(x => x.StatHour).Ascending(x => x.AppID).Ascending(x => x.APIName),
                skip: (pageIndex - 1) * pageSize,
                limit: pageSize);
            var callCount = await SumCallCountAsync(filter);
            return new Tuple<List<OpenAPICallStat>, long, long>(list ?? new List<OpenAPICallStat>(), count, callCount);
        }

        private async Task<long> SumCallCountAsync(FilterDefinition<OpenAPICallStat> filter)
        {
            var collection = ResolveCollection();
            if (collection == null)
            {
                return 0;
            }

            var doc = await collection.Aggregate()
                .Match(filter)
                .Group(new BsonDocument
                {
                    { "_id", BsonNull.Value },
                    { "total", new BsonDocument("$sum", "$CallCount") }
                })
                .FirstOrDefaultAsync();
            if (doc == null || !doc.Contains("total") || doc["total"].IsBsonNull)
            {
                return 0;
            }
            return doc["total"].ToInt64();
        }

        /// <summary>
        /// 删除该小时的全部统计行，再插入本次聚合结果。
        /// </summary>
        public async Task ReplaceHourAsync(string statHour, List<OpenAPICallStat> rows)
        {
            EnsureIndexes();
            var filter = Filter.Eq(nameof(OpenAPICallStat.StatHour), statHour);
            await DeleteManyAsync(filter, writeConcern: WriteConcern.Acknowledged);
            if (rows == null || rows.Count == 0)
            {
                return;
            }

            for (var i = 0; i < rows.Count; i += BatchSize)
            {
                var batch = rows.Skip(i).Take(BatchSize).ToList();
                await InsertBatchAsync(batch);
            }
        }

        private void EnsureIndexes()
        {
            if (Interlocked.Exchange(ref _indexReady, 1) == 1)
            {
                return;
            }

            try
            {
                var collection = ResolveCollection();
                if (collection == null)
                {
                    return;
                }

                var keys = Builders<OpenAPICallStat>.IndexKeys;
                collection.Indexes.CreateMany(new[]
                {
                    new CreateIndexModel<OpenAPICallStat>(
                        keys.Combine(keys.Ascending(x => x.AppID), keys.Ascending(x => x.APIName), keys.Ascending(x => x.StatHour)),
                        new CreateIndexOptions { Unique = true, Name = "UX_AppID_APIName_StatHour" }),
                    new CreateIndexModel<OpenAPICallStat>(
                        keys.Ascending(x => x.StatHour),
                        new CreateIndexOptions { Name = "IX_StatHour" }),
                    new CreateIndexModel<OpenAPICallStat>(
                        keys.Combine(keys.Ascending(x => x.AppID), keys.Ascending(x => x.StatDate)),
                        new CreateIndexOptions { Name = "IX_AppID_StatDate" })
                });
            }
            catch
            {
                // 索引创建失败不阻断写入。_id 和按小时先删后插仍然保证同一小时不会累加。
            }
        }

        private IMongoCollection<OpenAPICallStat> ResolveCollection()
        {
            var type = GetType();
            while (type != null)
            {
                var property = type.GetProperty("Collection", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (property != null && typeof(IMongoCollection<OpenAPICallStat>).IsAssignableFrom(property.PropertyType))
                {
                    return property.GetValue(this) as IMongoCollection<OpenAPICallStat>;
                }

                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                foreach (var field in fields)
                {
                    if (typeof(IMongoCollection<OpenAPICallStat>).IsAssignableFrom(field.FieldType))
                    {
                        return field.GetValue(this) as IMongoCollection<OpenAPICallStat>;
                    }
                }

                type = type.BaseType;
            }

            return null;
        }
    }
}
