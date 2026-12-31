using Mallcoo.BzLog.AOP;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class MemberPrivilegeRepoV2 : ClientUserBase_OPLog_Repository_Mongo<MemberPrivilegeV2, long>
    {
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.MemberPrivilegeV2")]
        public override async Task UpdateAsync(Expression<Func<MemberPrivilegeV2, bool>> filterExp, MemberPrivilegeV2 entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }

        public async Task<List<MemberPrivilegeV2>> GetListAsync(long mallID)
        {
            DateTime now = DateTime.Now;
            var list = await GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal && (t.ShowForever || t.ShowStartTime <= now && t.ShowEndTime >= now));
            if (list != null && list.Count > 0)
            {
                list = list.OrderByDescending(t => t.SortNo).ThenByDescending(t => t.CreateTime).ToList();
            }
            return list;
        }

        /// <summary>
        /// 分布查询会员权益列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="title"></param>
        /// <param name="privilegeType"></param>
        /// <param name="status"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<PageBase<MemberPrivilegeV2>> GetListAsync(long mallID, string title, PrivilegeType? privilegeType, Status? status, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 20)
        {
            var filter = GetFilter(mallID, title, privilegeType, status, startTime, endTime);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.SortNo).Descending(t => t.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            var totalCount = await CountAsync(filter);
            return new PageBase<MemberPrivilegeV2>(pageIndex, pageSize, totalCount, list);
        }

        public FilterDefinition<MemberPrivilegeV2> GetFilter(long mallID, string title, PrivilegeType? privilegeType, Status? status, DateTime? startTime, DateTime? endTime)
        {
            List<FilterDefinition<MemberPrivilegeV2>> filterList = new List<FilterDefinition<MemberPrivilegeV2>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            if (!string.IsNullOrEmpty(title))
            {
                filterList.Add(Filter.Eq(x => x.Title, title));
            }
            if (privilegeType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PrivilegeType, privilegeType.Value));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gt(x => x.ShowStartTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.ShowEndTime, endTime.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
