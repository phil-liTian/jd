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
    /// 满赠详细规则
    /// </summary>
    public class IncentiveAdvancedRuleRepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<IncentiveAdvancedRule, long>
    {
        /// <summary>
        /// 退还库存
        /// </summary>
        /// <param name="id">IARID 满赠详细规则ID</param>
        /// <param name="sendARCount">需要退还的库存数量（正数）</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task CountRollBack(long id, int sendARCount)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.StoreOverJoinCount, sendARCount);
            await UpdateOneAsync(filter: filter, update: update);
        }
    }
}
