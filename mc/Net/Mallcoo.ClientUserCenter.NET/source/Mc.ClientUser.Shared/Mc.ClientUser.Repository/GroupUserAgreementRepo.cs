using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 集团用户协议仓储
    /// </summary>
    public class GroupUserAgreementRepo : ClientUserBaseRepository_Mongo<GroupUserAgreement, long>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mgroupID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<GroupUserAgreement>> GetList(long? mgroupID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mgroupID);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mgroupID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mgroupID)
        {
            var filter = GetFilter(mgroupID);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 条件
        /// </summary>
        /// <param name="mgroupID"></param>
        /// <returns></returns>
        private FilterDefinition<GroupUserAgreement> GetFilter(long? mgroupID)
        {
            List<FilterDefinition<GroupUserAgreement>> filterList = new List<FilterDefinition<GroupUserAgreement>>();

            if (mgroupID.HasValue && mgroupID.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.GroupID, mgroupID.Value));
            }

            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
