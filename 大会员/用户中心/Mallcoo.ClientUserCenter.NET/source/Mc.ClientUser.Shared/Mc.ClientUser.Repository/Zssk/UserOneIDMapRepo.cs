
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
#if Mc_Mall_Enum
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif

namespace Mc.ClientUser.Repository
{
    public class UserOneIDMapRepo : BaseRepository.Mongo.ClientUserBaseRepository_Mongo<UserOneIDMap, long>
    {

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallids"></param>
        /// <param name="oneUserId"></param>
        /// <param name="createTimeStart"></param>
        /// <param name="createTimeEnd"></param>
        /// <param name="userId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<UserOneIDMap>, long>> GetTupleList(List<long> mallids, string oneUserId, DateTime? createTimeStart, DateTime? createTimeEnd, long? userId, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallids, oneUserId, createTimeStart, createTimeEnd, userId);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            long count = await CountAsync(filter);
            return new Tuple<List<UserOneIDMap>, long>(list, count);
        }

        public async Task<long> GetCount(List<long> mallids, string oneUserId, DateTime? createTimeStart, DateTime? createTimeEnd, long? userId)
        {
            var filter = GetFilter(mallids, oneUserId, createTimeStart, createTimeEnd, userId);

            long count = await CountAsync(filter);
            return count;
        }

       
        private FilterDefinition<UserOneIDMap> GetFilter(List<long> mallids, string oneUserId, DateTime? createTimeStart, DateTime? createTimeEnd, long? userId)
        {
            List<FilterDefinition<UserOneIDMap>> filterList = new List<FilterDefinition<UserOneIDMap>>();


            if (mallids != null && mallids.Count > 0)
            {
                filterList.Add(Filter.In(x => x.MallID, mallids)); 
            }
            if (!string.IsNullOrEmpty(oneUserId))
            {
                filterList.Add(Filter.Eq(x => x.OneID, oneUserId));
            }
            if (createTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createTimeStart.Value));
            }
            if (createTimeEnd.HasValue)
            {
                var endtime = createTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            filterList.Add(Filter.Ne(x => x.HasLogoff, true));
            if (userId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, userId.Value));
            }
            
            var filter = Filter.And(filterList);

            return filter;
        }

    }
}
