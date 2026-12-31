using MallCoo.Framework.MongoDB;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class AliPayCardUpgradeTaskRepo : ClientUserBaseRepository_Mongo<AliPayCardUpgradeTask, long>
    {
        public Task<List<AliPayCardUpgradeTask>> GetActiveAsync()
        {
            return GetListAsync(
                t => t.Status == (int)AliPayCardUpgradeStatus.Upgrading,
                null,
                t => t.ID,
                SortType.Ascending,
                0,
                0,
                readPreference: ReadPreference.PrimaryPreferred);
        }

        public Task<List<AliPayCardUpgradeTask>> GetRecentCompletedAsync(DateTime since, int limit)
        {
            return GetListAsync(
                t => t.Status == (int)AliPayCardUpgradeStatus.Completed && t.EndTime >= since,
                null,
                t => t.EndTime,
                SortType.Descending,
                limit,
                0,
                readPreference: ReadPreference.PrimaryPreferred);
        }

        public Task<List<AliPayCardUpgradeTask>> QueryPageAsync(IReadOnlyCollection<long> mallIds, IReadOnlyCollection<int> statuses, DateTime? start, DateTime? end, int pageIndex, int pageSize)
        {
            var filters = new List<FilterDefinition<AliPayCardUpgradeTask>>();
            if (mallIds != null)
            {
                filters.Add(Filter.In(t => t.MallID, mallIds));
            }
            if (statuses != null && statuses.Count > 0)
            {
                filters.Add(Filter.In(t => t.Status, statuses));
            }
            if (start.HasValue)
            {
                filters.Add(Filter.Gte(t => t.CreateTime, start.Value));
            }
            if (end.HasValue)
            {
                filters.Add(Filter.Lt(t => t.CreateTime, end.Value.Date.AddDays(1)));
            }

            var filter = filters.Count == 0 ? Filter.Empty : Filter.And(filters);
            var skip = (Math.Max(pageIndex, 1) - 1) * pageSize;
            return GetListAsync(filter, null, Sort.Descending(t => t.CreateTime), pageSize, skip);
        }
    }
}
