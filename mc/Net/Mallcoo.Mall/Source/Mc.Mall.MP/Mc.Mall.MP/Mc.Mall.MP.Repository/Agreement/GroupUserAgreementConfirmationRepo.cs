using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    public class GroupUserAgreementConfirmationRepo : ClientUserBaseRepository_Mongo<GroupUserAgreementConfirmation, long>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<GroupUserAgreementConfirmation>> GetList(long? groupId, long? userID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(groupId, userID);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? groupId, long? userID)
        {
            var filter = GetFilter(groupId, userID);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 条件
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        private FilterDefinition<GroupUserAgreementConfirmation> GetFilter(long? groupId, long? userID)
        {
            List<FilterDefinition<GroupUserAgreementConfirmation>> filterList = new List<FilterDefinition<GroupUserAgreementConfirmation>>();

            if (groupId.HasValue && groupId.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.GroupID, groupId.Value));
            }

            if (userID.HasValue && userID.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userID.Value));
            }

            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
