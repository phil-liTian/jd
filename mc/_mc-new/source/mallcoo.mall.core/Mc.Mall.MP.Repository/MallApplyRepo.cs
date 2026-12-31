using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class MallApplyRepo : MallBase_OPLog_Repository_Mongo<MallApply, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<MallApply>> GetList(ApplyState? applystate, string mallname, DateTime? begintime, DateTime? endtime, string mallcity, int pageIndex = 1, int pageSize = 20)
        {
            var filter = GetFilter(applystate, mallname, begintime, endtime, mallcity);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ApplyTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 总条数
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetCount(ApplyState? applystate, string mallname, DateTime? begintime, DateTime? endtime, string mallcity)
        {
            var filter = GetFilter(applystate, mallname, begintime, endtime, mallcity);
            var list = await GetListAsync(filter);
            var count = 0;
            if (list != null && list.Count > 0)
            {
                count = list.Count;
            }
            return count;
        }

        public FilterDefinition<MallApply> GetFilter(ApplyState? applystate, string mallname, DateTime? begintime, DateTime? endtime, string mallcity)
        {
            List<FilterDefinition<MallApply>> filterList = new List<FilterDefinition<MallApply>>();
            if (applystate.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ApplyState, applystate.Value));
            }
            if (begintime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ApplyTime, begintime.Value));
            }
            if (endtime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.ApplyTime, endtime.Value));
            }
            if (!string.IsNullOrEmpty(mallname))
            {
                filterList.Add(Filter.Where(x => x.MallName.Contains(mallname)));
            }
            if (!string.IsNullOrEmpty(mallcity))
            {
                filterList.Add(Filter.Eq(x => x.MallCity, mallcity));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<bool> ModifyProjectInfo(long id,MallApply entity) {
            var filter = Filter.Eq(nameof(MallApply.ID),id);

            var update = Update.Set(nameof(MallApply.ProjectType), entity.ProjectType)
                               .Set(nameof(MallApply.GroupID), entity.GroupID)
                               .Set(nameof(MallApply.AddGroupName), entity.AddGroupName)
                               .Set(nameof(MallApply.GroupCRMType), entity.GroupCRMType)
                               .Set(nameof(MallApply.PrivateCRMGroupID), entity.PrivateCRMGroupID)
                               .Set(nameof(MallApply.Desc), entity.Desc)
                               .Set(nameof(MallApply.PrivateCRMMallID), entity.PrivateCRMMallID)
                               .Set(nameof(MallApply.MainID), entity.MainID)
                               //.Set(nameof(MallApply.UserBusinessMemberPoolID), entity.UserBusinessMemberPoolID)
                               .Set(nameof(MallApply.UserBusinessBonusPoolID), entity.UserBusinessBonusPoolID)
                               .Set(nameof(MallApply.UserBusinessMemberBonusPoolID), entity.UserBusinessMemberBonusPoolID)
                               .Set(nameof(MallApply.MemberBonusOrMemberPoolID), entity.MemberBonusOrMemberPoolID)
                               .Set(nameof(MallApply.UserBusinessMemberPoolName), entity.UserBusinessMemberPoolName)
                               .Set(nameof(MallApply.UserBusinessBonusPoolName), entity.UserBusinessBonusPoolName)
                               .Set(nameof(MallApply.UserBusinessMemberBonusPoolName), entity.UserBusinessMemberBonusPoolName)
                               .Set(nameof(MallApply.GroupBonusType), entity.GroupBonusType)
                               .Set(nameof(MallApply.BusinessPoolType), entity.BusinessPoolType);

            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        } 
    }
}
