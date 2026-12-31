using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class BonusClearHistoryRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<BonusClearHistory, long>
    {
        /// <summary>
        /// 消费积分历史列表（pager）
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="bonusStartTime"></param>
        /// <param name="bonusEndTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<BonusClearHistory>> GetList(long? mallId, string batchID, DateTime? bonusStartTime, DateTime? bonusEndTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId: mallId, batchID: batchID, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }
        /// <summary>
        /// 获取历史Count
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallId, string batchID, DateTime? bonusStartTime, DateTime? bonusEndTime)
        {
            var filter = GetFilter(mallId: mallId, batchID: batchID, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<BonusClearHistory> GetFilter(long? mallId, string batchID, DateTime? bonusStartTime, DateTime? bonusEndTime)
        {
            List<FilterDefinition<BonusClearHistory>> filterList = new List<FilterDefinition<BonusClearHistory>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }

            if (bonusStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ClearTime, bonusStartTime.Value));
            }
            if (bonusEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.ClearTime, bonusEndTime.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
