using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.Mall.MP.Repository;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 隐私协议授权仓储
    /// </summary>
    public class PrivacyAgreementAuthHistoryRepo : ClientUserBaseRepository_Mongo<PrivacyAgreementAuthHistory, long>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<PrivacyAgreementAuthHistory>> GetList(long? mallID, long? userID, long? userAgreementID, string lightUserID, DateTime? authTimeStart, DateTime? authTimeEnd, DataSource? authDataSource, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID,userID, userAgreementID,lightUserID,authTimeStart,authTimeEnd,authDataSource);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, long? userID, long? userAgreementID, string lightUserID, DateTime? authTimeStart, DateTime? authTimeEnd, DataSource? authDataSource)
        {
            var filter = GetFilter(mallID,userID, userAgreementID, lightUserID, authTimeStart, authTimeEnd, authDataSource);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private FilterDefinition<PrivacyAgreementAuthHistory> GetFilter(long? mallID,long? userID, long? userAgreementID, string lightUserID, DateTime? authTimeStart, DateTime? authTimeEnd, DataSource? authDataSource)
        {
            List<FilterDefinition<PrivacyAgreementAuthHistory>> filterList = new List<FilterDefinition<PrivacyAgreementAuthHistory>>();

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

            if (!string.IsNullOrEmpty(lightUserID))
            {
                filterList.Add(Filter.Eq(x => x.LightUserID, lightUserID));
            }

            if (authTimeStart.HasValue)
            {
                filterList.Add(Filter.Gt(x => x.CreateTime, authTimeStart.Value));
            }

            if (authTimeEnd.HasValue)
            {
                var endtime = authTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lt(x => x.CreateTime, endtime));
            }

            if (authDataSource.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.DataSource, authDataSource.Value));
            }

            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
