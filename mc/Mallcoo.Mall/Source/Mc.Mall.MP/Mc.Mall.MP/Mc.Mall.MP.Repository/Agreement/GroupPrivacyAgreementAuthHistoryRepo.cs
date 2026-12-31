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
    /// 集团隐私协议授权仓储
    /// </summary>
    public class GroupPrivacyAgreementAuthHistoryRepo : ClientUserBaseRepository_Mongo<GroupPrivacyAgreementAuthHistory, long>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<GroupPrivacyAgreementAuthHistory>> GetList(long? groupId, long? userID, long? userAgreementID, string lightUserID, DateTime? authTimeStart, DateTime? authTimeEnd, DataSource? authDataSource, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(groupId, userID, userAgreementID, lightUserID, authTimeStart, authTimeEnd, authDataSource);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? groupId, long? userID, long? userAgreementID, string lightUserID, DateTime? authTimeStart, DateTime? authTimeEnd, DataSource? authDataSource)
        {
            var filter = GetFilter(groupId, userID, userAgreementID, lightUserID, authTimeStart, authTimeEnd, authDataSource);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private FilterDefinition<GroupPrivacyAgreementAuthHistory> GetFilter(long? groupId, long? userID, long? userAgreementID,string lightUserID, DateTime? authTimeStart, DateTime? authTimeEnd, DataSource? authDataSource)
        {
            List<FilterDefinition<GroupPrivacyAgreementAuthHistory>> filterList = new List<FilterDefinition<GroupPrivacyAgreementAuthHistory>>();

            if (groupId.HasValue && groupId.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.GroupID, groupId.Value));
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
