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
    /// 用户协议仓储
    /// </summary>
    public class UserAgreementRepo : ClientUserBaseRepository_Mongo<UserAgreement, long>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<UserAgreement>> GetList(long? mallID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID)
        {
            var filter = GetFilter(mallID);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private FilterDefinition<UserAgreement> GetFilter(long? mallID)
        {
            List<FilterDefinition<UserAgreement>> filterList = new List<FilterDefinition<UserAgreement>>();

            if (mallID.HasValue && mallID.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }

            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
