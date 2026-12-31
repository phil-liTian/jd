using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Repository.Privilege
{
    /// <summary>
    /// 会员权益表 - 异步仓储
    /// </summary>
    public class MemberPlusPrivilegeRepositoryAsync : MemberProBaseRepositoryAsync_Mongo<MemberPlusPrivilege, long>
    {
        /// <summary>
        /// 根据ID获取其对应的会员权益实体
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">会员权益主键ID</param>
        /// <returns></returns>
        public async Task<MemberPlusPrivilege> GetByID(long mallID, long id)
        {
            return await base.GetAsync(x => x.MallID == mallID && x.ID == id);
        }

        /// <summary>
        /// 根据营销规则ID获取其对应的会员权益实体
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleID">营销规则ID</param>
        /// <returns></returns>
        public async Task<MemberPlusPrivilege> GetByRuleID(long mallID, string ruleID)
        {
            //BI得是已启用未删除的
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == 1 && !x.Del);
            filter = Filter.And(filter, Filter.ElemMatch<AutoMarketingRule>(x => x.AutoMarketingRules, f => f.RuleID == ruleID));
            return await base.GetAsync(filter);
        }
    }
}
