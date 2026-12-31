using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity;
using MongoDB.Driver;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>PutInChannel：MallIDList 中源商场改为目标商场。</summary>
    public class PutInChannelRefreshRepository
        : RefreshRepositoryBase<PutInChannel, long, PutInChannelRefreshItem>
    {
        public PutInChannelRefreshRepository(string connectionString, string dbName)
            : base(connectionString, dbName, KeyKind.Int64)
        {
        }

        protected override ProjectionDefinition<PutInChannel> FieldsProjection =>
            Builders<PutInChannel>.Projection.Include("_id").Include("MallIDList");

        public override int CountTodo(List<PutInChannelRefreshItem> batch, IReadOnlyList<long> sourceMallIds)
            => batch.Count(x => x.MallIDList != null && x.MallIDList.Any(sourceMallIds.Contains));

        public override async Task<ApplyResult> ApplyBatchAsync(List<PutInChannelRefreshItem> batch, IReadOnlyList<long> sourceMallIds,
            long targetMallId, string targetMallName, string targetMallLogo)
        {
            var result = ApplyResult.Empty;
            foreach (var item in batch)
            {
                if (item.MallIDList == null || !item.MallIDList.Any(sourceMallIds.Contains)) continue;

                // 多源都映射到同一目标后去重，避免列表出现重复的目标商场 ID
                var list = item.MallIDList.Select(x => sourceMallIds.Contains(x) ? targetMallId : x).Distinct().ToList();
                var update = Builders<PutInChannel>.Update.Set("MallIDList", list);
                var r = await UpdateOneByIdAsync(item.ID, update);
                result = result.Merge(r);
            }
            return result;
        }
    }
}
