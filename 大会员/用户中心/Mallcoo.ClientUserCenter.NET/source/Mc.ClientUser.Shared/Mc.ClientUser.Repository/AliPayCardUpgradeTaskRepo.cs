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

        public Task<List<AliPayCardUpgradeTask>> QueryListAsync(IReadOnlyCollection<long> mallIds, IReadOnlyCollection<int> statuses, DateTime? start, DateTime? end)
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
            // 升级任务列表不分页，返回全部符合筛选条件的记录。
            return GetListAsync(filter, null, Sort.Descending(t => t.CreateTime), 0, 0);
        }
    }
}
