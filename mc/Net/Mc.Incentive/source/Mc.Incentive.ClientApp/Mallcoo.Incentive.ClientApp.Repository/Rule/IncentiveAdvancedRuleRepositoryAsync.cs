using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using MongoDB.Driver;

namespace Mc.Incentive.ClientApp.Repository.Rule
{
    /// <summary>
    /// 满赠详细规则表-异步仓储
    /// </summary>
    public class IncentiveAdvancedRuleRepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<IncentiveAdvancedRule, long>
    {

        /// <summary>
        /// 根据ID获取对应的满赠详细规则实体
        /// </summary>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="id">满赠详细规则主键ID</param>
        /// <param name="state">状态（不需要此条件时传None）</param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> GetByID(long ibrID, long id, Enum.StateType state = Enum.StateType.Normal)
        {
            var filter = Filter.Where(x => x.ID == id && x.IBRID == ibrID);
            if (state != Enum.StateType.None)
            {
                filter = Filter.And(filter, Filter.Where(x => x.State == state));
            }
            var projection = Projection.Exclude(x => x.CreateID).Exclude(x => x.CreateName).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdateID).Exclude(x => x.UpdateName).Exclude(x => x.UpdateTime);
            return await GetAsync(filter: filter, projection: projection);
        }

        /// <summary>
        /// 根据ID集合获取对应的实体集合
        /// </summary>
        /// <param name="ids">ID集合</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetListByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Exclude(x => x.CreateID).Exclude(x => x.CreateName).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdateID).Exclude(x => x.UpdateName).Exclude(x => x.UpdateTime);
            return await GetListAsync(filter: filter, projection: projection);
        }
    }
}