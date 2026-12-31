using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.Mall.MP.Repository;
using Mc.ClientUser.Entity;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 用户协议确认仓储
    /// </summary>
    public class UserAgreementConfirmationRepo : ClientUserBaseRepository_Mongo<UserAgreementConfirmation, long>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<UserAgreementConfirmation>> GetList(long? mallID, long? userID, long? userAgreementID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID,userID, userAgreementID);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, long? userID, long? userAgreementID)
        {
            var filter = GetFilter(mallID,userID, userAgreementID);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private FilterDefinition<UserAgreementConfirmation> GetFilter(long? mallID,long? userID, long? userAgreementID)
        {
            List<FilterDefinition<UserAgreementConfirmation>> filterList = new List<FilterDefinition<UserAgreementConfirmation>>();

            if (mallID.HasValue && mallID.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }

            if (userID.HasValue && userID.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userID.Value));
            }

            if (userAgreementID.HasValue && userAgreementID.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.UserAgreementID, userAgreementID.Value));
            }

            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
