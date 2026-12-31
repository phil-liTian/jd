using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Task.Repository.Rule
{
    /// <summary>
    /// 基础规则
    /// </summary>
    public class IncentiveBaseRuleRepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<IncentiveBaseRule, long>
    {
        /// <summary>
        /// 根据一批ID获取对应的满赠基础规则基础信息集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<IncentiveBaseRule>> GetBaseListByIds(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);

            return await GetListAsync(filter, projection);
        }
    }
}
