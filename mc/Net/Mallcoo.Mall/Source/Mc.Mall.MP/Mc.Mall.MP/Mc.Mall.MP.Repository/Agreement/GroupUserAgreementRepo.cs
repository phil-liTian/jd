using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.Mall.MP.Repository;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    public class GroupUserAgreementRepo : ClientUserBase_OPLog_Repository_Mongo<GroupUserAgreement, long>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<GroupUserAgreement>> GetList(long? groupId, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(groupId);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? groupId)
        {
            var filter = GetFilter(groupId);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 条件
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        private FilterDefinition<GroupUserAgreement> GetFilter(long? groupId)
        {
            List<FilterDefinition<GroupUserAgreement>> filterList = new List<FilterDefinition<GroupUserAgreement>>();

            if (groupId.HasValue && groupId.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.GroupID, groupId.Value));
            }

            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
