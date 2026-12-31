using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
   public class UserBusinessPoolRepo : ClientUserBase_OPLog_Repository_Mongo<UserBusinessPool, long>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<UserBusinessPool>> GetList(long groupID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(groupID);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long groupID)
        {
            var filter = GetFilter(groupID);

            long count = await CountAsync(filter);
            return count;
        }
        /// <summary>
        /// 条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private FilterDefinition<UserBusinessPool> GetFilter(long groupID)
        {
            List<FilterDefinition<UserBusinessPool>> filterList = new List<FilterDefinition<UserBusinessPool>>();

            filterList.Add(Filter.Eq(x => x.GroupID, groupID));
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
