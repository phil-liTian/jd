using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Repository
{
    public class PrivilegeRecordRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<PrivilegeRecord, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public Task<List<PrivilegeRecord>> GetList(long mallID, long userID, string cardNo, string mobile, DateTime? startCreateTime, DateTime? endCreateTime, PrivilegeGrantChannel? useChannel, PrivilegeType? privilegeType,
            string sf = "_id", string sd = "desc", PrivilegeGrantType privilegeGrantType = 0, long privilegeID = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, userID, cardNo, mobile, startCreateTime, endCreateTime, useChannel, privilegeType, privilegeGrantType, privilegeID);

            SortDefinition<PrivilegeRecord> sort = null;
            sort = sd == "desc" ? Sort.Descending(t => t.CreateTime) : Sort.Ascending(t => t.ID);
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }
        public Task<long> GetCount(long mallID, long userID, string cardNo, string mobile, DateTime? startCreateTime, DateTime? endCreateTime
            , PrivilegeGrantChannel? useChannel, PrivilegeType? privilegeType, PrivilegeGrantType privilegeGrantType, long privilegeID)
        {
            var filter = GetListFilter(mallID, userID, cardNo, mobile, startCreateTime, endCreateTime, useChannel, privilegeType, privilegeGrantType, privilegeID);
            return CountAsync(filter);
        }

        FilterDefinition<PrivilegeRecord> GetListFilter(long mallID, long userID, string cardNo, string mobile, DateTime? startCreateTime, DateTime? endCreateTime
            , PrivilegeGrantChannel? grantChannel, PrivilegeType? privilegeType, PrivilegeGrantType privilegeGrantType, long privilegeID)
        {
            var filterList = new List<FilterDefinition<PrivilegeRecord>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Del, false));

            //前面单独换UserID来查
            //if (!string.IsNullOrEmpty(cardNo))
            //{
            //    filterList.Add(Filter.Eq(x => x.CardNo, cardNo));
            //}
            //if (!string.IsNullOrEmpty(mobile))
            //{
            //    filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            //}
            if (userID > 0)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userID));
            }


            if (startCreateTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, startCreateTime.Value));
            }
            if (endCreateTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, endCreateTime.Value));
            }

            if (grantChannel.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.GrantChannel, grantChannel.Value));
            }
            if (privilegeType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Type, privilegeType.Value));
            }

            if (privilegeGrantType > 0)
            {
                filterList.Add(Filter.Where(x => x.GrantType == privilegeGrantType));
            }
            if (privilegeID > 0)
            {
                filterList.Add(Filter.Where(x => x.PrivilegeID == privilegeID));
            }

            return Filter.And(filterList);
        }

    }
}
